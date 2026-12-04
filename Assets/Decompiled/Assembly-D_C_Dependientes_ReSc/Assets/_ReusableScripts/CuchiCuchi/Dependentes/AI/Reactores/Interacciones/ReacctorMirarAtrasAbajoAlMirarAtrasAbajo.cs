using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Interacciones
{
	public class ReacctorMirarAtrasAbajoAlMirarAtrasAbajo : ReacctorDeInteracciones<ICalculoDeInteracionEstimulante>
	{
		private AnimatorCharacter m_AnimatorCharacter;

		private Personalidad m_Personalidad;

		public float modProbPorToque = 3f;

		public float modProbPorCoito = 4f;

		public float duracion = 10f;

		[Obsolete]
		[Range(0f, 1f)]
		public float scoreParCambiarDeLado = 0.2f;

		[Obsolete]
		private bool m_puedeElegirLadoLibremente = true;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_InteractuandoIzquierda;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_cambioDeLado;

		[ReadOnlyUI]
		[SerializeField]
		private Interaccion m_Interacting;

		[SerializeField]
		private VisionScore m_PorDetrasAbajoScore = new VisionScore();

		private Func<Interaccion, Vector3, bool> m_whileDelegate;

		private ILookAtIK m_ILookAt;

		public float porFijacionMod
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.fijacion);
				return traitScore switch
				{
					HumanTraitScore.normal => 1f, 
					HumanTraitScore.alto => 1.25f, 
					HumanTraitScore.muyAlto => 1.5f, 
					HumanTraitScore.bajo => 0.8f, 
					HumanTraitScore.muyBajo => 2f / 3f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		public float porCuriosidadMod
		{
			get
			{
				HumanTraitScore traitScore = m_Personalidad.GetTraitScore(TraitHumano.curiosidad);
				return traitScore switch
				{
					HumanTraitScore.normal => 1f, 
					HumanTraitScore.alto => 1.1f, 
					HumanTraitScore.muyAlto => 1.2f, 
					HumanTraitScore.bajo => 0.9090909f, 
					HumanTraitScore.muyBajo => 5f / 6f, 
					_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
				};
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_whileDelegate = WhileDelegate;
			m_AnimatorCharacter = GetComponentInParent<AnimatorCharacter>();
			if (m_AnimatorCharacter == null)
			{
				throw new ArgumentNullException("m_AnimatorCharacter", "m_AnimatorCharacter null reference.");
			}
			m_Personalidad = m_AnimatorCharacter.GetComponentInChildren<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_ILookAt = m_AnimatorCharacter.GetComponentInChildren<ILookAtIK>();
			if (m_ILookAt == null)
			{
				throw new ArgumentNullException("m_ILookAt", "m_ILookAt null reference.");
			}
			m_ILookAt.onCambioDeOrientacionHorizontal += M_ILookAt_onCambioDeOrientacionHorizontal;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_cambioDeLado = false;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_cambioDeLado = true;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_ILookAt != null)
			{
				m_ILookAt.onCambioDeOrientacionHorizontal -= M_ILookAt_onCambioDeOrientacionHorizontal;
			}
		}

		protected override bool CalculoEsValido(ICalculoDeInteracionEstimulante calculo)
		{
			if (!base.CalculoEsValido(calculo))
			{
				return false;
			}
			if (!m_ILookAt.estaMirando)
			{
				return false;
			}
			if (calculo.estimuloBasico.tipo != DireccionDeEstimulo.recibida)
			{
				return false;
			}
			return true;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeInteracionEstimulante calculo)
		{
			return 1f / porCuriosidadMod;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeInteracionEstimulante calculo)
		{
			float num = 1f;
			if (calculo.estimuloBasico.tipoDeEstimulo.EsIntercambioCoital())
			{
				num = modProbPorCoito;
			}
			else if (calculo.estimuloBasico.tipoDeEstimulo.EsIntercambioFisico())
			{
				num = modProbPorToque;
			}
			return porCuriosidadMod * porFijacionMod * num;
		}

		private bool WhileDelegate(Interaccion interaccion, Vector3 posicionGlobalDelEstimulo)
		{
			if (!m_ILookAt.estaMirando)
			{
				return false;
			}
			UpdateScoreV2(m_ILookAt.mirandoWorldPosition, 1.1f);
			if (!ScoreEsValido())
			{
				return false;
			}
			if (CambioDeLado())
			{
				return false;
			}
			return true;
		}

		private void UpdateScoreV2(Vector3 puntoObservadoPorHeroina, float scoreMods)
		{
			Vector3 vector = Vector3.Lerp(m_AnimatorCharacter.bones.chest.posicionFinal, m_AnimatorCharacter.bones.neck.posicionFinal, 0.666f);
			Vector3 lookForwardDirection = vector - puntoObservadoPorHeroina;
			Quaternion currentWorldRotation = m_AnimatorCharacter.bones.chest.currentWorldRotation;
			if (m_PorDetrasAbajoScore.debugDrawHorizontal || m_PorDetrasAbajoScore.debugDrawVertical)
			{
				m_PorDetrasAbajoScore.SetDebugDrawData(0.333f, vector);
			}
			m_PorDetrasAbajoScore.Update(currentWorldRotation, lookForwardDirection, scoreMods);
		}

		private bool ScoreEsValido()
		{
			if (m_PorDetrasAbajoScore.esScoreRange && m_PorDetrasAbajoScore.esPorDetras)
			{
				return m_PorDetrasAbajoScore.esPorAbajo;
			}
			return false;
		}

		private bool CambioDeLado()
		{
			return m_cambioDeLado;
		}

		private void M_ILookAt_onCambioDeOrientacionHorizontal(ILookAtIK sender)
		{
			if (m_InteractuandoIzquierda != sender.estaMirandoIzquierda)
			{
				m_cambioDeLado = true;
			}
		}

		protected override bool ReaccionarCalculo(ICalculoDeInteracionEstimulante calculo)
		{
			GlobalUpdater.UpdateType? currentEvent = GlobalUpdater.instancia.currentEvent;
			if (!currentEvent.HasValue)
			{
				throw new NotSupportedException();
			}
			UpdateScoreV2(m_ILookAt.mirandoWorldPosition, 1f);
			if (!ScoreEsValido())
			{
				return false;
			}
			m_InteractuandoIzquierda = m_ILookAt.estaMirandoIzquierda;
			InteraccionSegundariaName interaccionSegundariaName = ((!m_InteractuandoIzquierda) ? InteraccionSegundariaName.mirarAtrasAbajoDerecha : InteraccionSegundariaName.mirarAtrasAbajoIzquierda);
			m_InteraccionesBasicasDeFemale.TryObtenerSiEsValida(interaccionSegundariaName, out m_Interacting);
			if (m_Interacting == null)
			{
				return false;
			}
			int prioridad = ReactorSegundario.PrioridadParcer(calculo);
			if (m_Interacting.EjecutarWhile(currentEvent.Value, Vector3.zero, m_whileDelegate, 0.333f, prioridad, duracion.Random(0.1f) * porFijacionMod, ControllerPrioridadConfig.prioridad))
			{
				return true;
			}
			return false;
		}

		protected override void Reaccionado(bool resultado)
		{
			base.Reaccionado(resultado);
			if (resultado)
			{
				m_cambioDeLado = false;
			}
			else
			{
				m_Interacting = null;
			}
		}
	}
}
