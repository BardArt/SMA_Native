using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public sealed class RagePorGolpes : CalculoDeEstimuloPorTactilesRecibidos
	{
		private Arousal m_arousalV2;

		private Placer m_PlacerV2;

		private ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio;

		protected override bool estimuloEsValidoSiEsEstimuloDado => false;

		public override bool esGolpe => true;

		protected override bool removerDataSiEstaNoTieneEstimulo => true;

		protected override PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana => PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor;

		protected sealed override DatosDeUmbral datosDeUmbral => m_emocionesDeOwner.mapas.umbralData.rage_Caricias.porGolpes;

		protected sealed override PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo => m_emocionesDeOwner.mapas.gruposDePartesEstimulantes.seinsibilidad;

		protected sealed override PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo => m_emocionesDeOwner.mapas.gruposDePartesHumanas.seinsibilidad;

		protected sealed override FloatPorGrupoDicc maxEmocionValuePorGrupo => null;

		protected sealed override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulada => null;

		protected sealed override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulante => null;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion => null;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupo.sensibilidad.porCaricias.incremento;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulante_Expancion => null;

		protected sealed override FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulante_Incremento => m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunGrupoEstimulante.sensibilidad.porCaricias.incremento;

		protected override float bufferParaGenerarEstimulo => 0f;

		protected override void OnDataAdded(CalculoDeEstimuloPorCariciasResultado data)
		{
			base.OnDataAdded(data);
		}

		protected override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is Rage;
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
			m_modificablesDeInteraccio = base.emo.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
			suavizar = false;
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

		protected override void AlterarDataGenerada(CalculoDeEstimuloPorCariciasResultado data)
		{
			base.AlterarDataGenerada(data);
			data.estimulo.SetTipoDeEstimuloTactil(data.estimulo.ObtenerTipoDeEstimuloTactil(contextoDePrioridadDeParteHumana, data.data.estimulanteParte, esGolpe: true));
			if (data.estimulo.tieneCopiaInvertida && data.estimuloInvertido != null)
			{
				data.estimuloInvertido.SetTipoDeEstimuloTactil(data.estimulo.tipoDeEstimuloTactil);
			}
			data.data.tag = "golpe";
		}

		protected sealed override void OnPostUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, EstimuloTactil estimulo, ref float estimulacionGenerada)
		{
		}

		protected override void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, GrupoQueCompartenValores estimulante, ParteQuePuedeEstimular parteEstimulante, EstimuloTactil estimulo, ref float maxEmotionValue)
		{
		}

		protected sealed override void OnPreUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, ParteDelCuerpoHumano parteEstimulada, EstimuloTactil estimulo, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada, ref EmocionesFemeninasValues? emocionesValoresMods)
		{
			if (parteEstimulante == ParteQuePuedeEstimular.semen)
			{
				estimulacionGenerada.moded *= 8f;
			}
			emocionesValoresMods = emocionesValoresMods ?? m_emocionesDeOwner.ObtenerModsFemeninos();
			MapaDeEmociones.ModificadoresDeIntervalosSegunEmocion.ModificadoresSegunPlacerArousal porCaricias = m_emocionesDeOwner.mapas.modificadoresDeIntervalosSegunEmocion.rage_Golpes.porCaricias;
			intervalo = porCaricias.vsArousal.Modificar(intervalo, emocionesValoresMods.Value.arousal);
			intervalo = porCaricias.vsPlacer.Modificar(intervalo, emocionesValoresMods.Value.humanasValues.placer);
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesMix modificador = m_modificablesDeInteraccio.GetModificador(estimulo, parteEstimulada, parteEstimulante, esGolpe: true);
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

		protected override UmbralBasico.TipoDeCambio ObtenerTipoDeCambio()
		{
			return UmbralBasico.TipoDeCambio.unico;
		}

		protected override float GetNextCoolDown()
		{
			return 0.5f;
		}
	}
}
