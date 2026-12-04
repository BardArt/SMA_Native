using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters;
using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters.Globales;
using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters.Mapas;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public class DuracionDeOrgasmo : CustomMonobehaviour, IDuracionDeOrgasmo
	{
		[ReadOnlyUI]
		[SerializeField]
		private bool m_nextOrgasmApretaraBoca;

		[ReadOnlyUI]
		[SerializeField]
		private ExpresionVerbalData m_nextOrgasmSound;

		[ReadOnlyUI]
		[SerializeField]
		private ExpresionVerbalData m_lastOrgasmSound;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentDuracionDeOrgasmo = 9f;

		private CoolDown m_coolDownParaRecalcular = new CoolDown();

		private Personalidad m_personalidad;

		private CharacterPitchDeExpulsiones m_CharacterPitchDeExpulsiones;

		private EmocionesFemeninas m_emos;

		[Range(0f, 100f)]
		public float probabilidadDeExpresionConSonidoSiEsRespetuosa = 20f;

		protected float duracionDeOrgasmoMod => m_personalidad.GetTraitScore(TraitHumano.orgasmoDuracion) switch
		{
			HumanTraitScore.normal => 1f, 
			HumanTraitScore.alto => 1.2f, 
			HumanTraitScore.muyAlto => 1.4f, 
			HumanTraitScore.bajo => 5f / 6f, 
			HumanTraitScore.muyBajo => 0.71428573f, 
			_ => throw new ArgumentOutOfRangeException(m_personalidad.GetTraitScore(TraitHumano.orgasmoDuracion).ToString()), 
		};

		public float currentDuracionTotalDeOrgasmo => GetCurrentDuracionTotalDeOrgasmo();

		public ExpresionVerbalData nextOrgasmSound
		{
			get
			{
				GetCurrentDuracionTotalDeOrgasmo();
				if (m_nextOrgasmSound == null)
				{
					throw new InvalidOperationException("mapa de orgas nunca deberia ser null");
				}
				return m_nextOrgasmSound;
			}
		}

		public bool nextOrgasmApretaraBoca
		{
			get
			{
				GetCurrentDuracionTotalDeOrgasmo();
				return m_nextOrgasmApretaraBoca;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
			}
			m_CharacterPitchDeExpulsiones = this.GetComponentEnRoot<CharacterPitchDeExpulsiones>();
			if (m_CharacterPitchDeExpulsiones == null)
			{
				throw new ArgumentNullException("m_CharacterPitchDeExpulsiones", "m_CharacterPitchDeExpulsiones null reference.");
			}
			m_emos = this.GetComponentEnRoot<EmocionesFemeninas>();
			if (m_emos == null)
			{
				throw new ArgumentNullException("m_emos", "m_emos null reference.");
			}
		}

		public void FlagSonidoDeOrgasmoUsado(ExpresionVerbalData usado)
		{
			m_lastOrgasmSound = usado;
		}

		private float GetCurrentDuracionTotalDeOrgasmo()
		{
			if (m_coolDownParaRecalcular.isOn)
			{
				return m_currentDuracionDeOrgasmo;
			}
			m_nextOrgasmSound = Singleton<MapasDeSonidosDeExpresionesVerbalesSexuales>.instance.ObtenerMapaDeOrgasmo(m_CharacterPitchDeExpulsiones.expresionesSonidosIndex, m_lastOrgasmSound);
			if (m_nextOrgasmSound == null)
			{
				throw new InvalidOperationException("mapa de orgas nunca deberia ser null");
			}
			float mod = m_emos.arousal.value.mod;
			bool flag = (!m_personalidad.respetuoso && !m_personalidad.timido && !m_personalidad.sumiso) || m_personalidad.extrovertido || m_personalidad.pervertido || m_personalidad.exhibicionista || Mathf.Lerp(probabilidadDeExpresionConSonidoSiEsRespetuosa, 100f, mod.OutPow(3f)).ProcPorcentaje();
			m_nextOrgasmApretaraBoca = !flag;
			float num = m_nextOrgasmSound.Length(m_CharacterPitchDeExpulsiones.pitchDeVocal);
			float num2 = 9f * duracionDeOrgasmoMod;
			m_currentDuracionDeOrgasmo = UnityEngine.Random.Range(num2 * 0.9f, num2 * 1.1f);
			if (m_currentDuracionDeOrgasmo < num)
			{
				m_currentDuracionDeOrgasmo = num;
			}
			m_coolDownParaRecalcular.ApplyNext(m_currentDuracionDeOrgasmo * 0.5f);
			return m_currentDuracionDeOrgasmo;
		}
	}
}
