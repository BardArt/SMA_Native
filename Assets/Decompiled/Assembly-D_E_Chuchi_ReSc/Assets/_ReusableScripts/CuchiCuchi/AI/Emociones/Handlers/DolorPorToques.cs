using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public sealed class DolorPorToques : CalculoDeEstimuloPorTactilesRecibidos
	{
		private Personalidad m_personalidad;

		private Arousal m_arousalV2;

		private Placer m_PlacerV2;

		private List<IModDeInterDeGenTactil> m_modificadoresDeIntervaloVel = new List<IModDeInterDeGenTactil>();

		private ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio;

		protected override bool estimuloEsValidoSiEsEstimuloDado => true;

		protected override PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana => PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor;

		protected sealed override DatosDeUmbral datosDeUmbral => m_emocionesDeOwner.mapas.umbralData.dolor_Caricias.porCaricias;

		protected sealed override PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo => m_emocionesDeOwner.mapas.gruposDePartesEstimulantes.seinsibilidad;

		protected sealed override PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo => m_emocionesDeOwner.mapas.gruposDePartesHumanas.seinsibilidad;

		protected sealed override FloatPorGrupoDicc maxEmocionValuePorGrupo => null;

		protected sealed override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulada => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.seinsibilidadEstimulados;

		protected sealed override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulante => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.seinsibilidadEstimulantes;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.sensibilidad.porCaricias.expancion;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.sensibilidad.porCaricias.incremento;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulante_Expancion => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupoEstimulante.sensibilidad.porCaricias.expancion;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulante_Incremento => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupoEstimulante.sensibilidad.porCaricias.incremento;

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
			if (!base.EstimuloEsValidoV2(estimulanteParte, par))
			{
				return false;
			}
			if (estimulanteParte != ParteQuePuedeEstimular.semen)
			{
				return true;
			}
			if (par.original.ContineParte(ParteDelCuerpoHumano.globosOculares))
			{
				return true;
			}
			return false;
		}

		protected override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is Dolor;
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_arousalV2 = m_emocionesDeOwner.GetComponentInChildren<Arousal>();
			if (m_arousalV2 == null)
			{
				throw new ArgumentNullException("m_arousal", "m_arousal null reference.");
			}
			m_PlacerV2 = m_emocionesDeOwner.GetComponentInChildren<Placer>();
			if (m_PlacerV2 == null)
			{
				throw new ArgumentNullException("Placer", "Placer null reference.");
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

		protected sealed override void OnPostUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, EstimuloTactil estimulo, ref float estimulacionGenerada)
		{
		}

		protected override void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, GrupoQueCompartenValores estimulante, ParteQuePuedeEstimular parteEstimulante, EstimuloTactil estimulo, ref float maxEmotionValue)
		{
		}

		protected sealed override void OnPreUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, ParteDelCuerpoHumano parteEstimulada, EstimuloTactil estimulo, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada, ref EmocionesFemeninasValues? emocionesValoresMods)
		{
			ModificarUmbralesDeCalculo(parteEstimulante, parteEstimulada, estimulo, ref cambio, ref intervalo, ref estimulacionGenerada, ref emocionesValoresMods);
		}

		public void ModificarUmbralesDeCalculo(ParteQuePuedeEstimular parteEstimulante, ParteDelCuerpoHumano parteEstimulada, InteracionEstimulanteBasica estimulo, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada, ref EmocionesFemeninasValues? emocionesValoresMods)
		{
			emocionesValoresMods = emocionesValoresMods ?? m_emocionesDeOwner.ObtenerModsFemeninos();
			if (estimulo.ContineParte(ParteDelCuerpoHumano.globosOculares))
			{
				intervalo.Expandir(15f);
				estimulacionGenerada.moded = 3f;
				return;
			}
			MapaDeEmociones.ModificadoresDeIntervalosSegunEmocion.ModificadoresSegunPlacerArousal porCaricias = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.dolor.porCaricias;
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
				m_modificadoresDeIntervaloVel[i].StackIfGreater(m_Emo.reaccion, parteEstimulada, parteEstimulante, ref intervalo);
			}
			if (estimulo.ContineParte(ParteDelCuerpoHumano.clitoris))
			{
				intervalo.Increase(0.45f);
				estimulacionGenerada.percentModed += 100f;
			}
			if (estimulo.tipo == DireccionDeEstimulo.dada)
			{
				intervalo.Increase(3f);
				estimulacionGenerada.percentModed += -99f;
			}
		}
	}
}
