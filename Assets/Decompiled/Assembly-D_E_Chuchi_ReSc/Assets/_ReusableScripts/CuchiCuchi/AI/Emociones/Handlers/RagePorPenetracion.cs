using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public sealed class RagePorPenetracion : CalculoDeEstimuloPorPenetracionRecibida
	{
		private Personalidad m_personalidad;

		private ConsentToHero m_ConcentToHeroV2;

		private Arousal m_arousalV2;

		private ConsentNecesario m_ConcentNecesario;

		private ConsentCorrupted m_ConsentForzado;

		private ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio;

		protected override PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana => PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor;

		protected override DatosDeUmbral datosDeUmbralPenetracion => m_emocionesDeOwner.mapas.umbralData.rage_Penetracion.porPenetracion;

		protected override PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo => m_emocionesDeOwner.mapas.gruposDePartesEstimulantes.privacidad;

		protected override PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo => m_emocionesDeOwner.mapas.gruposDePartesHumanas.privacidad;

		protected override FloatPorGrupoDicc maxEmocionValuePorGrupo => null;

		protected override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion_Velocidad => null;

		protected override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento_Velocidad => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.privacidad.incPorPenetracion;

		protected override FloatPorGrupoDicc parteEstimulada_EmocionGeneradaModPorGrupo => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.privacidadEstimulados;

		protected override FloatPorGrupoDicc parteEstimulante_EmocionGeneradaModPorGrupo => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.privacidadEstimulantes;

		protected override float bufferParaGenerarEstimuloPorPenetracion => TiempoDeResistenciaDeHoleAtributos();

		private float TiempoDeResistenciaDeHoleAtributos()
		{
			float num = m_arousalV2.value.mod + 1f;
			float t = MathfExtension.InverseLerpConMedio(0f, 0.3333333f, 1f, m_personalidad.optimismo);
			t = MathfExtension.LerpConMedio(0f, 1f, 4.8f, t);
			return t * num;
		}

		protected override bool EmocionPadreEsValida(Emocion emo)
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

		protected sealed override void OnPostUmbralCalculoPenetracion(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada)
		{
		}

		protected sealed override void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, GrupoQueCompartenValores estimulante, EstimuloPenetrante estimulo, ref float maxEmotionValue)
		{
		}

		protected sealed override void OnPreUmbralCalculoPenetracion(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambioSuavizado, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			if (!emocionesValoresMods.loaded)
			{
				emocionesValoresMods = m_emocionesDeOwner.ObtenerModsFemeninos();
			}
			ModifcadorDeIntervalo cambioVsArousal = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.rage.porPenetracion.cambioVsArousal;
			intervalo = cambioVsArousal.Modificar(intervalo, emocionesValoresMods.arousal);
			ParteDelCuerpoHumano parteDelCuerpoHumano = penetracion.estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana);
			if (parteDelCuerpoHumano != ParteDelCuerpoHumano.bocaInterno && (uint)(parteDelCuerpoHumano - 31) > 1u)
			{
				throw new NotSupportedException("penetracion es de tipo " + parteDelCuerpoHumano.ToString() + " la cual no es soportada");
			}
			if (m_ConcentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.All, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, penetracion.estimulanteParte, out var _, out var necesario, 1f, emocionesValoresMods))
			{
				estimulacionGenerada.moded = 0f;
				return;
			}
			float num = emocionesValoresMods.consentToHero * 100f;
			float value = Mathf.Abs(necesario - num);
			float num2 = Mathf.InverseLerp(0f, 5f, value).OutPow(3f);
			estimulacionGenerada.moded *= num2;
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesMix modificador = m_modificablesDeInteraccio.GetModificador(penetracion.estimulo, parteDelCuerpoHumano, penetracion.estimulanteParte);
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

		protected override bool MaximoAlcanzado(CalculoDeEstimuloPorPenetracionHoleResultado data, GrupoQueCompartenValores grupoDeParte, GrupoQueCompartenValores grupoDeParteEstimulante, EstimuloPenetrante estimulo, float valorDeEmovionActual, out float maxEmoValueDeGrupo)
		{
			if (base.MaximoAlcanzado(data, grupoDeParte, grupoDeParteEstimulante, estimulo, valorDeEmovionActual, out maxEmoValueDeGrupo))
			{
				return true;
			}
			if (m_ConsentForzado.EsCorrupted(data.estimulo, data.data.estimulanteParte, data.data.tag))
			{
				maxEmoValueDeGrupo = valorDeEmovionActual;
				return true;
			}
			return false;
		}

		protected override float GetNextCoolDown()
		{
			return 0f;
		}
	}
}
