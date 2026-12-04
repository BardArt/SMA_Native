using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public sealed class RagePorSerVistoPorMain : CalculoDeEmocionesPorSerVisto
	{
		private Personalidad m_personalidad;

		private ConsentToHero m_ConcentToHeroV2;

		private Arousal m_arousalV2;

		private ConsentNecesario m_ConcentNecesario;

		private ConsentCorrupted m_ConsentForzado;

		private ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio;

		protected override PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana => PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor;

		protected sealed override float maxEmocionValuePorGrupoMod => 1f;

		protected sealed override DatosDeUmbral datosDeUmbral => m_emocionesDeOwner.mapas.umbralData.rage_Vision.siendoMirado;

		protected sealed override PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo => m_emocionesDeOwner.mapas.gruposDePartesHumanas.privacidadVisual;

		protected sealed override PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo => m_emocionesDeOwner.mapas.gruposDePartesEstimulantes.privacidad;

		protected sealed override FloatPorGrupoDicc maxEmocionValuePorGrupo => null;

		protected sealed override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulada => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.privacidadEstimulados;

		protected sealed override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulante => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.privacidadVisualEstimulantes;

		protected override float bufferParaGenerarEstimulo => TiempoDeResistenciaDeHoleAtributos();

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		protected sealed override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfiguracion.cambiarValorDeEmocionDespuesDeTiempo = 1.5f;
		}

		private float TiempoDeResistenciaDeHoleAtributos()
		{
			float num = m_arousalV2.value.mod + 1f;
			float t = MathfExtension.InverseLerpConMedio(0f, 0.3333333f, 1f, m_personalidad.optimismo);
			t = MathfExtension.LerpConMedio(0f, 1f, 4.8f, t);
			return t * num;
		}

		protected sealed override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is Rage;
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ConcentToHeroV2 = m_emocionesDeOwner.GetComponentInChildren<ConsentToHero>();
			if (m_ConcentToHeroV2 == null)
			{
				throw new ArgumentNullException("m_ConcentToHero", "m_ConcentToHero null reference.");
			}
			m_arousalV2 = m_emocionesDeOwner.GetComponentInChildren<Arousal>();
			if (m_arousalV2 == null)
			{
				throw new ArgumentNullException("m_arousal", "m_arousal null reference.");
			}
			m_ConcentNecesario = this.GetComponentEnRoot<ConsentNecesario>();
			if (m_ConcentNecesario == null)
			{
				throw new ArgumentNullException("m_ConcentNecesario", "m_ConcentNecesario null reference.");
			}
			m_personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
			}
			m_ConsentForzado = this.GetComponentEnRoot<ConsentCorrupted>();
			if (m_ConsentForzado == null)
			{
				throw new ArgumentNullException("m_ConsentCorrupted", "m_ConsentCorrupted null reference.");
			}
			m_modificablesDeInteraccio = base.emo.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
		}

		protected sealed override void OnPostUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, EstimuloVisual estimulo, ref float estimulacionGenerada)
		{
		}

		protected sealed override void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, GrupoQueCompartenValores estimulante, ParteQuePuedeEstimular parteEstimulante, EstimuloVisual estimulo, ref float maxEmotionValue)
		{
		}

		protected sealed override void OnPreUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, ParteDelCuerpoHumano parteEstimulada, EstimuloVisual estimulo, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada, ref EmocionesFemeninasValues? emocionesValoresMods)
		{
			emocionesValoresMods = emocionesValoresMods ?? m_emocionesDeOwner.ObtenerModsFemeninos();
			ModifcadorDeIntervalo cambioVsArousal = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.rage.porSiendoVisto.cambioVsArousal;
			intervalo = cambioVsArousal.Modificar(intervalo, emocionesValoresMods.Value.arousal);
			if (m_ConcentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.All, TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana), parteEstimulante, out var _, out var necesario, 1f, emocionesValoresMods))
			{
				estimulacionGenerada.moded = 0f;
				return;
			}
			float num = emocionesValoresMods.Value.consentToHero * 100f;
			float value = Mathf.Abs(necesario - num);
			float num2 = Mathf.InverseLerp(0f, 15f, value).OutPow(2f);
			estimulacionGenerada.moded *= num2;
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesMix modificador = m_modificablesDeInteraccio.GetModificador(estimulo, parteEstimulada, parteEstimulante);
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced advanced = modificador.advanced;
			if (advanced != null)
			{
				estimulacionGenerada.moded *= advanced.gainModificable.ModificarValor(1f);
			}
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesTradicional tradicional = modificador.tradicional;
			if (tradicional != null)
			{
				estimulacionGenerada.moded *= tradicional.gainModificable.ModificarValor(1f);
			}
		}

		protected override bool MaximoAlcanzado(CalculoDeEstimuloVisualResultado data, float valorDeEmovionActual, out float maxEmoValueDeGrupo)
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
	}
}
