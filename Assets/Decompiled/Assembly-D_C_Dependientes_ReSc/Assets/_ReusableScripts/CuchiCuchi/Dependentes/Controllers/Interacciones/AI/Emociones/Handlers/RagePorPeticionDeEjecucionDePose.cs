using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers
{
	public sealed class RagePorPeticionDeEjecucionDePose : CalculoDeEmocionesPorPeticionEjecutarDePose
	{
		private ConsentToHero m_ConcentToHero;

		private Arousal m_arousal;

		private ConsentNecesario m_ConcentNecesario;

		private ConsentCorrupted m_ConsentForzado;

		protected override PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana => PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor;

		protected sealed override float maxEmocionValuePorGrupoMod => 1f;

		protected sealed override DatosDeUmbral datosDeUmbral => m_emocionesDeOwner.mapas.umbralData.rage_EjecucionDePose.porSiMismo;

		protected sealed override PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo => m_emocionesDeOwner.mapas.gruposDePartesHumanas.privacidadVisual;

		protected sealed override FloatPorGrupoDicc maxEmocionValuePorGrupo => null;

		protected sealed override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulada => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.privacidadEstimulados;

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		protected sealed override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is Rage;
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ConcentToHero = m_emocionesDeOwner.GetComponentInChildren<ConsentToHero>();
			if (m_ConcentToHero == null)
			{
				throw new ArgumentNullException("m_ConcentToHero", "m_ConcentToHero null reference.");
			}
			m_arousal = m_emocionesDeOwner.GetComponentInChildren<Arousal>();
			if (m_arousal == null)
			{
				throw new ArgumentNullException("m_arousal", "m_arousal null reference.");
			}
			m_ConcentNecesario = this.GetComponentEnRoot<ConsentNecesario>();
			if (m_ConcentNecesario == null)
			{
				throw new ArgumentNullException("m_ConcentNecesario", "m_ConcentNecesario null reference.");
			}
			m_ConsentForzado = this.GetComponentEnRoot<ConsentCorrupted>();
			if (m_ConsentForzado == null)
			{
				throw new ArgumentNullException("m_ConsentForzado", "m_ConsentForzado null reference.");
			}
		}

		protected override void OnPreUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, ParteDelCuerpoHumano parteEstimulada, EstimuloPorCambiarPose estimulo, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada)
		{
			EmocionesFemeninasValues value = m_emocionesDeOwner.ObtenerModsFemeninos();
			if (m_ConcentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.All, TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana), parteEstimulante, out var _, out var necesario, 1f, value))
			{
				estimulacionGenerada.moded = 0f;
				return;
			}
			float num = value.consentToHero * 100f;
			float value2 = Mathf.Abs(necesario - num);
			float num2 = Mathf.InverseLerp(0f, 20f, value2).OutPow(2f);
			estimulacionGenerada.moded *= num2;
		}

		protected override bool MaximoAlcanzado(CalculoDeEstimuloCambioDePoseResultado data, float valorDeEmovionActual, out float maxEmoValueDeGrupo)
		{
			if (base.MaximoAlcanzado(data, valorDeEmovionActual, out maxEmoValueDeGrupo))
			{
				return true;
			}
			if (m_ConsentForzado.EsCorrupted(data.estimuloBasico, data.estimulanteParte, data.tag))
			{
				maxEmoValueDeGrupo = valorDeEmovionActual;
				return true;
			}
			return false;
		}

		protected override void OnPostUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, EstimuloPorCambiarPose estimulo, ref float estimulacionGenerada)
		{
		}

		protected override void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, ParteQuePuedeEstimular parteEstimulante, EstimuloPorCambiarPose estimulo, ref float maxEmotionValue)
		{
		}
	}
}
