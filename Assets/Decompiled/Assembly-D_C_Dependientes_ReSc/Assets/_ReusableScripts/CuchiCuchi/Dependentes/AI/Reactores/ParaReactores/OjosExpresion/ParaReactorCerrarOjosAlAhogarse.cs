using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using Assets._ReusableScripts.Respiracion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.ParaReactores.OjosExpresion
{
	public sealed class ParaReactorCerrarOjosAlAhogarse : ParaReactor
	{
		private OjosExpresionController m_Controllador;

		private Personalidad m_Personalidad;

		private RespiracionEngine m_RespiracionEngine;

		public float tiempoModIn = 5f;

		public float tiempoModOut = 5f;

		[SerializeField]
		private float m_duracion = 10f;

		public float expresividadPower
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.expresividad);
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
			m_RespiracionEngine = this.GetComponentEnCharacter<RespiracionEngine>();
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
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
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
			float ahogadoWeight = m_RespiracionEngine.ahogadoWeight;
			if (ahogadoWeight <= 0f)
			{
				return false;
			}
			float target = Mathf.Lerp(0f, 75f, ahogadoWeight.OutPow(expresividadPower));
			bool num = m_Controllador.Cambiar(OjosExpresionController.Tipo.cerrar, -1, m_duracion, ControllerPrioridadConfig.baja, target, tiempoModIn, tiempoModOut);
			if (num)
			{
				baseConfig.coolDownGeneral = m_duracion * 0.05f;
			}
			return num;
		}
	}
}
