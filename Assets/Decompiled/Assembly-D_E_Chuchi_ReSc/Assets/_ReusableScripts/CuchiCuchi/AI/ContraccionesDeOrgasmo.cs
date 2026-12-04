using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public class ContraccionesDeOrgasmo : CustomMonobehaviour, IContraccionesDeOrgasmo
	{
		[ReadOnlyUI]
		[SerializeField]
		private int m_currentContraccionesDeOrgasmo = 24;

		private CoolDown m_coolDownParaRecalcular = new CoolDown();

		private Personalidad m_personalidad;

		private IDuracionDeOrgasmo m_DuracionDeOrgasmo;

		protected float contracionesDeOrgasmoMod => m_personalidad.GetTraitScore(TraitHumano.orgasmoContraciones) switch
		{
			HumanTraitScore.normal => 1f, 
			HumanTraitScore.alto => 1.25f, 
			HumanTraitScore.muyAlto => 1.5f, 
			HumanTraitScore.bajo => 0.8f, 
			HumanTraitScore.muyBajo => 2f / 3f, 
			_ => throw new ArgumentOutOfRangeException(m_personalidad.GetTraitScore(TraitHumano.orgasmoContraciones).ToString()), 
		};

		public int currentContraccionesDeOrgasmo
		{
			get
			{
				if (m_coolDownParaRecalcular.isOn)
				{
					return m_currentContraccionesDeOrgasmo;
				}
				int num = Mathf.CeilToInt(24f * contracionesDeOrgasmoMod);
				m_currentContraccionesDeOrgasmo = UnityEngine.Random.Range(num - 2, num + 3);
				m_currentContraccionesDeOrgasmo = Mathf.Clamp(m_currentContraccionesDeOrgasmo, 1, int.MaxValue);
				m_coolDownParaRecalcular.ApplyNext(m_DuracionDeOrgasmo.currentDuracionTotalDeOrgasmo * 0.5f);
				return m_currentContraccionesDeOrgasmo;
			}
		}

		public AnimationCurve contraccionCurva => Singleton<CollecionDeCurvasParaEmocionesReacciones>.instance.ObtenerCurvaMaxValue(ReaccionHumana.placer);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
			}
			m_DuracionDeOrgasmo = this.GetComponentEnRoot<IDuracionDeOrgasmo>();
			if (m_DuracionDeOrgasmo == null)
			{
				throw new ArgumentNullException("m_DuracionDeOrgasmo", "m_DuracionDeOrgasmo null reference.");
			}
		}
	}
}
