using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.AI.ParaReactores
{
	public class ParaReactorDeAchiquitamientoDeOjosPorArousal : ReactorPadre
	{
		private OjosExpresionController m_Controllador;

		private Personalidad m_Personalidad;

		private EmocionesFemeninas m_EmocionesHumanas;

		public float tiempoModIn = 5f;

		public float tiempoModOut = 5f;

		[SerializeField]
		private float m_duracion = 3f;

		protected override bool puedeReaccionarANullos => true;

		public float expresividadPower
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.reaccionDeArousal);
				return traitScore switch
				{
					HumanTraitScore.normal => 3f, 
					HumanTraitScore.alto => 4f, 
					HumanTraitScore.muyAlto => 5f, 
					HumanTraitScore.bajo => 2f, 
					HumanTraitScore.muyBajo => 1f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.probabilidadPorSegundo = 100f;
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_EmocionesHumanas = this.GetComponentEnCharacter<EmocionesFemeninas>();
			m_Controllador = this.GetComponentEnCharacter<OjosExpresionController>();
			m_Personalidad = this.GetComponentEnCharacter<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			if (m_Controllador == null)
			{
				throw new ArgumentNullException("m_Controllador", "m_Controllador null reference.");
			}
			if (m_EmocionesHumanas == null)
			{
				throw new ArgumentNullException("m_EmocionesHumanas", "m_EmocionesHumanas null reference.");
			}
		}

		public override bool ReactorPadrePuedeReaccionar(ReactorPadre padre, object arg, out bool negarTodos)
		{
			negarTodos = false;
			return true;
		}

		protected sealed override bool ArgumentoEsValido(object arg)
		{
			return true;
		}

		protected sealed override float ModificadorDeCoolDown(object arg)
		{
			return 1f;
		}

		protected override float ModificadorDeProbabilidadPorSegundo(object arg)
		{
			return 1f;
		}

		protected sealed override bool ReaccionarArgumento(object arg)
		{
			float num = Mathf.Lerp(0f, 66.666f, m_EmocionesHumanas.arousal.value.mod.OutPow(expresividadPower));
			if (num <= 0f)
			{
				return false;
			}
			bool num2 = m_Controllador.Cambiar(OjosExpresionController.Tipo.achiquitar, -1, m_duracion, ControllerPrioridadConfig.baja, num, tiempoModIn, tiempoModOut);
			if (num2)
			{
				baseConfig.coolDownGeneral = m_duracion * 0.333f;
			}
			return num2;
		}
	}
}
