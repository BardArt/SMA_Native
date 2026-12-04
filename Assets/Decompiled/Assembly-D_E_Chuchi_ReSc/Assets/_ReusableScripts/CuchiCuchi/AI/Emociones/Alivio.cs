using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	public sealed class Alivio : Emocion
	{
		public enum Estado
		{
			None,
			disminuyendo,
			aumentando
		}

		public float disminucionPorSegundo = 25f;

		public float aumentoPorSegundo = 20f;

		public Estado estado;

		private Personalidad m_personalidad;

		private CoolDown m_coolDownParaCambioDeEstado = new CoolDown();

		protected override bool modificadoresPuedenSubirHastaMaxValue => true;

		protected override bool limiteMinimoPuedeAlcanzar100 => true;

		public override float prioridad => 1f;

		public override ReaccionHumana reaccion => ReaccionHumana.alivio;

		[Obsolete("reemplazado por modificadorDeEmocion", true)]
		public float sensivilidadMod
		{
			get
			{
				HumanTraitScore traitScore = m_personalidad.GetTraitScore(TraitHumano.sensibilidadV2);
				return traitScore switch
				{
					HumanTraitScore.normal => 1f, 
					HumanTraitScore.alto => 1.3333334f, 
					HumanTraitScore.muyAlto => 2f, 
					HumanTraitScore.bajo => 0.75f, 
					HumanTraitScore.muyBajo => 0.5f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		[Obsolete("reemplazado por modificadorDeEmocion", true)]
		public float estadoFisicoMod
		{
			get
			{
				HumanTraitScore traitScore = m_personalidad.GetTraitScore(TraitHumano.estadoFisico);
				return traitScore switch
				{
					HumanTraitScore.normal => 1f, 
					HumanTraitScore.alto => 1.3333334f, 
					HumanTraitScore.muyAlto => 2f, 
					HumanTraitScore.bajo => 0.75f, 
					HumanTraitScore.muyBajo => 0.5f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		protected override float modificadorDeAumentoDeEmocionPorPersonalidad => m_Personalidad.alivioGananciaPorPersonalidad;

		protected override float modificadorDeDisminucionEmocionPorPersonalidad => 1f / modificadorDeAumentoDeEmocionPorPersonalidad;

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			estado = Estado.None;
		}

		protected override void UpdateValue(ref float aumento, ref float aumentoCrudo, ref float valorACambiar)
		{
			float dolorGananciaPorPersonalidad = m_personalidad.dolorGananciaPorPersonalidad;
			try
			{
				aumento *= Singleton<ConfiguracionGeneralDeCheats>.instance.reliefGainMod;
				aumentoCrudo = aumento;
				if (puedeDismunuir() && valorACambiar < 0f)
				{
					aumento -= disminucionPorSegundo * Time.deltaTime;
					estado = Estado.disminuyendo;
					m_coolDownParaCambioDeEstado.ApplyNext(2f * dolorGananciaPorPersonalidad);
				}
			}
			finally
			{
				if (puedeAumentar() && aumento == 0f && base.value.total < 100f)
				{
					aumento = aumentoPorSegundo * Time.deltaTime;
					estado = Estado.aumentando;
					m_coolDownParaCambioDeEstado.ApplyNext(2f * dolorGananciaPorPersonalidad);
				}
			}
		}

		private bool puedeDismunuir()
		{
			return true;
		}

		private bool puedeAumentar()
		{
			return estado switch
			{
				Estado.None => true, 
				Estado.disminuyendo => !m_coolDownParaCambioDeEstado.isOn, 
				Estado.aumentando => true, 
				_ => throw new ArgumentOutOfRangeException(estado.ToString()), 
			};
		}

		protected override void IncreaseValueNextUpdatePostMod(ref float amount)
		{
			amount *= Singleton<ConfiguracionGeneralDeCheats>.instance.reliefGainMod;
		}
	}
}
