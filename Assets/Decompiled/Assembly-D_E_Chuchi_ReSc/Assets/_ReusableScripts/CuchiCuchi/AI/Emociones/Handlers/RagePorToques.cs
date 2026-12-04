using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public sealed class RagePorToques : CalculoDeEstimuloPorTactilesRecibidos
	{
		private Personalidad m_personalidad;

		private ConsentToHero m_ConcentToHeroV2;

		private Arousal m_arousalV2;

		private ConsentNecesario m_ConcentNecesario;

		private ConsentCorrupted m_ConsentForzado;

		private ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio;

		protected override bool estimuloEsValidoSiEsEstimuloDado => false;

		protected override PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana => PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor;

		protected sealed override DatosDeUmbral datosDeUmbral => m_emocionesDeOwner.mapas.umbralData.rage_Caricias.porCaricias;

		protected sealed override PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo => m_emocionesDeOwner.mapas.gruposDePartesEstimulantes.privacidad;

		protected sealed override PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo => m_emocionesDeOwner.mapas.gruposDePartesHumanas.privacidad;

		protected sealed override FloatPorGrupoDicc maxEmocionValuePorGrupo => null;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion => null;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.privacidad.incPorCaricias;

		protected sealed override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulada => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.privacidadEstimulados;

		protected sealed override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulante => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.privacidadEstimulantes;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulante_Expancion => null;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulante_Incremento => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupoEstimulante.privacidad.incPorCaricias;

		protected override float bufferParaGenerarEstimulo => TiempoDeResistenciaDeHoleAtributos();

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		protected override UmbralBasico.TipoDeCambio ObtenerTipoDeCambio()
		{
			return UmbralBasico.TipoDeCambio.porSegundo;
		}

		private float TiempoDeResistenciaDeHoleAtributos()
		{
			float num = m_arousalV2.value.mod + 1f;
			float t = MathfExtension.InverseLerpConMedio(0f, 0.3333333f, 1f, m_personalidad.optimismo);
			t = MathfExtension.LerpConMedio(0f, 1f, 4.8f, t);
			return t * num;
		}

		protected override bool EstimuloEsValidoV2(ParteQuePuedeEstimular estimulanteParte, (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido)) par)
		{
			return base.EstimuloEsValidoV2(estimulanteParte, par);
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

		protected sealed override void OnPostUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, EstimuloTactil estimulo, ref float estimulacionGenerada)
		{
		}

		protected override void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, GrupoQueCompartenValores estimulante, ParteQuePuedeEstimular parteEstimulante, EstimuloTactil estimulo, ref float maxEmotionValue)
		{
		}

		protected sealed override void OnPreUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, ParteDelCuerpoHumano parteEstimulada, EstimuloTactil estimulo, ref float cambioSuavizado, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada, ref EmocionesFemeninasValues? emocionesValoresMods)
		{
			emocionesValoresMods = emocionesValoresMods ?? m_emocionesDeOwner.ObtenerModsFemeninos();
			ModifcadorDeIntervalo cambioVsArousal = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.rage.porCaricias.cambioVsArousal;
			intervalo = cambioVsArousal.Modificar(intervalo, emocionesValoresMods.Value.arousal);
			float consentRequeridoMod;
			if (parteEstimulante == ParteQuePuedeEstimular.semen)
			{
				if (estimulo is EstimuloTactilDeSemen)
				{
					EstimuloTactilDeSemen estimuloTactilDeSemen = (EstimuloTactilDeSemen)estimulo;
					switch (estimuloTactilDeSemen.tipoDeSemen)
					{
					case TipoDeSemen.semen:
						consentRequeridoMod = 1f;
						estimulacionGenerada.moded *= 10f;
						break;
					case TipoDeSemen.water:
						consentRequeridoMod = 0.1f;
						estimulacionGenerada.moded *= 0.1f;
						break;
					case TipoDeSemen.lubricante:
						consentRequeridoMod = 0.5f;
						estimulacionGenerada.moded *= 0.5f;
						break;
					case TipoDeSemen.orine:
						consentRequeridoMod = 0.75f;
						estimulacionGenerada.moded *= 5f;
						break;
					default:
						throw new ArgumentOutOfRangeException(estimuloTactilDeSemen.tipoDeSemen.ToString());
					}
				}
				else
				{
					consentRequeridoMod = 1f;
					estimulacionGenerada.moded *= 10f;
				}
			}
			else
			{
				consentRequeridoMod = 1f;
			}
			if (m_ConcentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.All, TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana), parteEstimulante, out var _, out var necesario, consentRequeridoMod, emocionesValoresMods))
			{
				estimulacionGenerada.moded = 0f;
				return;
			}
			float num = emocionesValoresMods.Value.consentToHero * 100f;
			float value = Mathf.Abs(necesario - num);
			float num2 = Mathf.InverseLerp(0f, 10f, value).OutPow(3f);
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

		protected override bool MaximoAlcanzado(CalculoDeEstimuloPorCariciasResultado data, float valorDeEmovionActual, out float maxEmoValueDeGrupo)
		{
			if (base.MaximoAlcanzado(data, valorDeEmovionActual, out maxEmoValueDeGrupo))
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
	}
}
