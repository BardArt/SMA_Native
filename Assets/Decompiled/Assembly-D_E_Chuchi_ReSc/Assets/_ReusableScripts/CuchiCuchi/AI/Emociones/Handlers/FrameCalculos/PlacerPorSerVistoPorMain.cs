using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public class PlacerPorSerVistoPorMain : CalculoDeEmocionesPorSerVisto
	{
		private Arousal m_arousalV2;

		private ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio;

		protected override PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana => PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor;

		protected sealed override DatosDeUmbral datosDeUmbral => m_emocionesDeOwner.mapas.umbralData.placer_Vision.siendoMirado;

		protected sealed override PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo => m_emocionesDeOwner.mapas.gruposDePartesHumanas.erogenoVisual;

		protected sealed override PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo => m_emocionesDeOwner.mapas.gruposDePartesEstimulantes.erogeno;

		protected sealed override FloatPorGrupoDicc maxEmocionValuePorGrupo => m_emocionesDeOwner.mapas.maxEmocionValuePorGrupo.placer;

		protected sealed override float maxEmocionValuePorGrupoMod => 0.25f;

		protected sealed override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulada => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.erogenoVisualEstimulados;

		protected sealed override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulante => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.erogenoEstimulantes;

		protected override float bufferParaGenerarEstimulo => 0f;

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		protected sealed override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfiguracion.cambiarValorDeEmocionDespuesDeTiempo = 1.5f;
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_arousalV2 = m_emocionesDeOwner.GetComponentInChildren<Arousal>();
			if (m_arousalV2 == null)
			{
				throw new ArgumentNullException("m_arousal", "m_arousal null reference.");
			}
			m_modificablesDeInteraccio = base.emo.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
		}

		protected sealed override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is Placer;
		}

		protected sealed override void OnPostUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, EstimuloVisual estimulo, ref float estimulacionGenerada)
		{
		}

		protected sealed override void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, GrupoQueCompartenValores estimulante, ParteQuePuedeEstimular parteEstimulante, EstimuloVisual estimulo, ref float maxEmotionValue)
		{
			FloatPorGrupoDicc placerModificacionAlArousalMaximo = m_emocionesDeOwner.mapas.maxEmocionValuePorGrupo.placerModificacionAlArousalMaximo;
			if (!(placerModificacionAlArousalMaximo == null))
			{
				float valor = placerModificacionAlArousalMaximo[grupoEstimulado].valor;
				maxEmotionValue = Mathf.Lerp(maxEmotionValue, maxEmotionValue * valor, m_arousalV2.value.mod);
			}
		}

		protected sealed override void OnPreUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, ParteDelCuerpoHumano parteEstimulada, EstimuloVisual estimulo, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada, ref EmocionesFemeninasValues? emocionesValoresMods)
		{
			emocionesValoresMods = emocionesValoresMods ?? m_emocionesDeOwner.ObtenerModsFemeninos();
			MapaDeEmociones.ModificadoresDeIntervalosSegunEmocion.ModificadoresSegunPlacerArousal porSiendoVisto = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.placer.porSiendoVisto;
			intervalo = porSiendoVisto.vsArousal.Modificar(intervalo, emocionesValoresMods.Value.arousal);
			intervalo = porSiendoVisto.vsPlacer.Modificar(intervalo, emocionesValoresMods.Value.humanasValues.placer);
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesMix modificador = m_modificablesDeInteraccio.GetModificador(estimulo, parteEstimulada, parteEstimulante);
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced advanced = modificador.advanced;
			if (advanced != null)
			{
				estimulacionGenerada.moded *= advanced.gainModificable.ModificarValor(1f);
				intervalo.Expandir(advanced.interExpandModificable.ModificarValor(1f));
				intervalo.Increase(advanced.interPositionMinMaxModificable.ModificarValor(1f));
				intervalo.IncreaseMinAndKeepLenght(advanced.interPositionMinModificable.ModificarValor(1f));
				intervalo.IncreaseMaxAndKeepLenght(advanced.interPositionMaxModificable.ModificarValor(1f));
			}
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesTradicional tradicional = modificador.tradicional;
			if (tradicional != null)
			{
				estimulacionGenerada.moded *= tradicional.gainModificable.ModificarValor(1f);
				intervalo.Expandir(tradicional.interExpandModificable.ModificarValor(1f));
				intervalo.Increase(tradicional.interPositionMinMaxModificable.ModificarValor(1f));
				intervalo.IncreaseMinAndKeepLenght(tradicional.interPositionMinModificable.ModificarValor(1f));
				intervalo.IncreaseMaxAndKeepLenght(tradicional.interPositionMaxModificable.ModificarValor(1f));
			}
		}
	}
}
