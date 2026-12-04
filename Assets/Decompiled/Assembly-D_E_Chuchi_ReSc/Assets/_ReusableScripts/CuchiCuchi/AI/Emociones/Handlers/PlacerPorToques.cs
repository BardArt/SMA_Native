using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public sealed class PlacerPorToques : CalculoDeEstimuloPorTactilesRecibidos
	{
		public bool aplicarModsDeIntercalosVsEmocion = true;

		private Personalidad m_personalidad;

		private Arousal m_arousalV2;

		private List<IModDeInterDeGenTactil> m_modificadoresDeIntervaloVel = new List<IModDeInterDeGenTactil>();

		private ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio;

		protected override bool estimuloEsValidoSiEsEstimuloDado => true;

		protected override PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana => PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor;

		protected sealed override PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo => m_emocionesDeOwner.mapas.gruposDePartesHumanas.erogeno;

		protected sealed override PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo => m_emocionesDeOwner.mapas.gruposDePartesEstimulantes.erogeno;

		protected sealed override DatosDeUmbral datosDeUmbral => m_emocionesDeOwner.mapas.umbralData.placer_Caricias.porCaricias;

		protected sealed override FloatPorGrupoDicc maxEmocionValuePorGrupo => m_emocionesDeOwner.mapas.maxEmocionValuePorGrupo.placer;

		protected sealed override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulante => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.erogenoEstimulantes;

		protected sealed override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulada => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.erogenoEstimulados;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.erogeno.porCaricias.incremento;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.erogeno.porCaricias.expancion;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulante_Incremento => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupoEstimulante.erogeno.porCaricias.incremento;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulante_Expancion => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupoEstimulante.erogeno.porCaricias.expancion;

		protected override float bufferParaGenerarEstimulo => 0f;

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		protected override UmbralBasico.TipoDeCambio ObtenerTipoDeCambio()
		{
			return UmbralBasico.TipoDeCambio.porSegundo;
		}

		protected sealed override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is Placer;
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_arousalV2 = m_emocionesDeOwner.GetComponentInChildren<Arousal>();
			if (m_arousalV2 == null)
			{
				throw new ArgumentNullException("m_arousal", "m_arousal null reference.");
			}
			m_personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_personalidad == null)
			{
				throw new ArgumentNullException("m_personalidad", "m_personalidad null reference.");
			}
			m_modificablesDeInteraccio = base.emo.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_emocionesDeOwner.GetComponentsInChildren(m_modificadoresDeIntervaloVel);
		}

		protected override bool EstimuloEsValidoV2(ParteQuePuedeEstimular estimulanteParte, (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido)) par)
		{
			if (!base.EstimuloEsValidoV2(estimulanteParte, par))
			{
				return false;
			}
			return par.original.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana) != ParteDelCuerpoHumano.globosOculares;
		}

		protected override void AlterarDataGenerada(CalculoDeEstimuloPorCariciasResultado data)
		{
			base.AlterarDataGenerada(data);
			if (data.data.estimulanteParte == ParteQuePuedeEstimular.semen)
			{
				data.data.estado.SetEstimulacionGeneradaEnFrame(Mathf.Clamp(data.data.estado.estimulacionGeneradaEnFrame, 0.01f, 100f));
				data.data.estado.SetEstimulacionGeneradaTotal(Mathf.Clamp(data.data.estado.estimulacionGeneradaTotal, 0.01f, 100f));
			}
		}

		protected sealed override void OnPreUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, ParteDelCuerpoHumano parteEstimulada, EstimuloTactil estimulo, ref float cambioSuavizado, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada, ref EmocionesFemeninasValues? emocionesValoresMods)
		{
			if (aplicarModsDeIntercalosVsEmocion)
			{
				emocionesValoresMods = emocionesValoresMods ?? m_emocionesDeOwner.ObtenerModsFemeninos();
				MapaDeEmociones.ModificadoresDeIntervalosSegunEmocion.ModificadoresSegunPlacerArousal porCaricias = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.placer.porCaricias;
				intervalo = porCaricias.vsArousal.Modificar(intervalo, emocionesValoresMods.Value.arousal);
				intervalo = porCaricias.vsPlacer.Modificar(intervalo, emocionesValoresMods.Value.humanasValues.placer);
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
				for (int i = 0; i < m_modificadoresDeIntervaloVel.Count; i++)
				{
					m_modificadoresDeIntervaloVel[i].Max(m_Emo.reaccion, parteEstimulada, parteEstimulante, ref intervalo);
				}
				if (parteEstimulante == ParteQuePuedeEstimular.semen)
				{
					intervalo.Expandir(1000f);
				}
				if (estimulo.ContineParte(ParteDelCuerpoHumano.clitoris))
				{
					intervalo.Increase(0.333f);
					intervalo.Expandir(1.75f);
					estimulacionGenerada.percentModed += 100f;
				}
			}
		}

		protected sealed override void OnPostUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, EstimuloTactil estimulo, ref float estimulacionGenerada)
		{
		}

		protected sealed override void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, GrupoQueCompartenValores estimulante, ParteQuePuedeEstimular parteEstimulante, EstimuloTactil estimulo, ref float maxEmotionValue)
		{
			FloatPorGrupoDicc placerModificacionAlArousalMaximo = m_emocionesDeOwner.mapas.maxEmocionValuePorGrupo.placerModificacionAlArousalMaximo;
			if (!(placerModificacionAlArousalMaximo == null))
			{
				float valor = placerModificacionAlArousalMaximo[grupoEstimulado].valor;
				maxEmotionValue = Mathf.Lerp(maxEmotionValue, maxEmotionValue * valor, m_arousalV2.value.mod);
			}
		}
	}
}
