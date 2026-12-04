using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Helpers
{
	[Serializable]
	public class HoleRangesData : IHoleRangesParaInterpretadores
	{
		private class Data
		{
			public List<RangeValueV2> intervalosPainTactiles = new List<RangeValueV2>();

			public List<RangeValueV2> intervalosPleasureTactiles = new List<RangeValueV2>();

			public List<(UmbralBasico.Estado, UmbralBasico.Estado)> minMaxPain = new List<(UmbralBasico.Estado, UmbralBasico.Estado)>();

			public List<(UmbralBasico.Estado, UmbralBasico.Estado)> minMaxPleasure = new List<(UmbralBasico.Estado, UmbralBasico.Estado)>();

			public List<(UmbralBasico.Estado, UmbralBasico.Estado)> minMaxRage = new List<(UmbralBasico.Estado, UmbralBasico.Estado)>();

			public List<RangeValueV2> intervalosPainCoital = new List<RangeValueV2>();

			public List<RangeValueV2> intervalosPleasureCoital = new List<RangeValueV2>();

			public List<(UmbralBasico.Estado, UmbralBasico.Estado)> minMaxPainCoital = new List<(UmbralBasico.Estado, UmbralBasico.Estado)>();

			public List<(UmbralBasico.Estado, UmbralBasico.Estado)> minMaxPleasureCoital = new List<(UmbralBasico.Estado, UmbralBasico.Estado)>();

			public List<(UmbralBasico.Estado, UmbralBasico.Estado)> minMaxRageCoital = new List<(UmbralBasico.Estado, UmbralBasico.Estado)>();

			public List<float> pleasureMaxValuesTactiles = new List<float>();

			public List<float> pleasureMaxValuesCoitales = new List<float>();

			public List<float> favorabilidadesVisual = new List<float>();

			public List<float> favorabilidadesTactil = new List<float>();

			public List<float> favorabilidadesExposure = new List<float>();

			public List<float> favorabilidadesCoital = new List<float>();
		}

		[Header("Sensibilidad")]
		public float oralPainSensibilidad_MinWorldRango_Tactil;

		public float oralPainSensibilidad_MinWorldRango_Coital;

		public float vaginalPainSensibilidad_MinWorldRango_Tactil;

		public float vaginalPainSensibilidad_MinWorldRango_Coital;

		public float analPainSensibilidad_MinWorldRango_Tactil;

		public float analPainSensibilidad_MinWorldRango_Coital;

		public float oralPleasureSensibilidad_MinWorldRango_Tactil;

		public float oralPleasureSensibilidad_MinWorldRango_Coital;

		public float oralPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil;

		public float oralPleasureSensibilidad_MinMaxDistanceWorldRango_Coital;

		public float vaginalPleasureSensibilidad_MinWorldRango_Tactil;

		public float vaginalPleasureSensibilidad_MinWorldRango_Coital;

		public float vaginalPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil;

		public float vaginalPleasureSensibilidad_MinMaxDistanceWorldRango_Coital;

		public float analPleasureSensibilidad_MinWorldRango_Tactil;

		public float analPleasureSensibilidad_MinWorldRango_Coital;

		public float analPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil;

		public float analPleasureSensibilidad_MinMaxDistanceWorldRango_Coital;

		[Header("Max Values")]
		public float oralPleasureMaxValue_Tactil;

		public float oralPleasureMaxValue_Coital;

		public float vaginalPleasureMaxValue_Tactil;

		public float vaginalPleasureMaxValue_Coital;

		public float analPleasureMaxValue_Tactil;

		public float analPleasureMaxValue_Coital;

		[Header("Gain")]
		public float oralPainGain_MaxGeneracion_Coital;

		public float oralPainGain_MaxGeneracion;

		public float oralPleasureGain_MaxGeneracion_Coital;

		public float oralPleasureGain_MaxGeneracion;

		public float oralRageGain_MaxGeneracion_Coital;

		public float oralRageGain_MaxGeneracion;

		public float vaginalPainGain_MaxGeneracion_Coital;

		public float vaginalPainGain_MaxGeneracion;

		public float vaginalPleasureGain_MaxGeneracion_Coital;

		public float vaginalPleasureGain_MaxGeneracion;

		public float vaginalRageGain_MaxGeneracion_Coital;

		public float vaginalRageGain_MaxGeneracion;

		public float analPainGain_MaxGeneracion_Coital;

		public float analPainGain_MaxGeneracion;

		public float analPleasureGain_MaxGeneracion_Coital;

		public float analPleasureGain_MaxGeneracion;

		public float analRageGain_MaxGeneracion_Coital;

		public float analRageGain_MaxGeneracion;

		[Header("Favoravilidad")]
		public float oralVisualFavoravility;

		public float oralTactilFavoravility;

		public float oralExposureFavoravility;

		public float oralCoitalFavoravility;

		public float vaginalVisualFavoravility;

		public float vaginalTactilFavoravility;

		public float vaginalExposureFavoravility;

		public float vaginalCoitalFavoravility;

		public float analVisualFavoravility;

		public float analTactilFavoravility;

		public float analExposureFavoravility;

		public float analCoitalFavoravility;

		float IHoleRangesParaInterpretadores.oralPainSensibilidad_MinWorldRango_Tactil => oralPainSensibilidad_MinWorldRango_Tactil;

		float IHoleRangesParaInterpretadores.oralPainSensibilidad_MinWorldRango_Coital => oralPainSensibilidad_MinWorldRango_Coital;

		float IHoleRangesParaInterpretadores.vaginalPainSensibilidad_MinWorldRango_Tactil => vaginalPainSensibilidad_MinWorldRango_Tactil;

		float IHoleRangesParaInterpretadores.vaginalPainSensibilidad_MinWorldRango_Coital => vaginalPainSensibilidad_MinWorldRango_Coital;

		float IHoleRangesParaInterpretadores.analPainSensibilidad_MinWorldRango_Tactil => analPainSensibilidad_MinWorldRango_Tactil;

		float IHoleRangesParaInterpretadores.analPainSensibilidad_MinWorldRango_Coital => analPainSensibilidad_MinWorldRango_Coital;

		float IHoleRangesParaInterpretadores.oralPleasureSensibilidad_MinWorldRango_Tactil => oralPleasureSensibilidad_MinWorldRango_Tactil;

		float IHoleRangesParaInterpretadores.oralPleasureSensibilidad_MinWorldRango_Coital => oralPleasureSensibilidad_MinWorldRango_Coital;

		float IHoleRangesParaInterpretadores.vaginalPleasureSensibilidad_MinWorldRango_Tactil => vaginalPleasureSensibilidad_MinWorldRango_Tactil;

		float IHoleRangesParaInterpretadores.vaginalPleasureSensibilidad_MinWorldRango_Coital => vaginalPleasureSensibilidad_MinWorldRango_Coital;

		float IHoleRangesParaInterpretadores.analPleasureSensibilidad_MinWorldRango_Tactil => analPleasureSensibilidad_MinWorldRango_Tactil;

		float IHoleRangesParaInterpretadores.analPleasureSensibilidad_MinWorldRango_Coital => analPleasureSensibilidad_MinWorldRango_Coital;

		float IHoleRangesParaInterpretadores.oralPainGain_MaxGeneracion_Coital => oralPainGain_MaxGeneracion_Coital;

		float IHoleRangesParaInterpretadores.oralPainGain_MaxGeneracion => oralPainGain_MaxGeneracion;

		float IHoleRangesParaInterpretadores.oralPleasureGain_MaxGeneracion_Coital => oralPleasureGain_MaxGeneracion_Coital;

		float IHoleRangesParaInterpretadores.oralPleasureGain_MaxGeneracion => oralPleasureGain_MaxGeneracion;

		float IHoleRangesParaInterpretadores.oralRageGain_MaxGeneracion_Coital => oralRageGain_MaxGeneracion_Coital;

		float IHoleRangesParaInterpretadores.oralRageGain_MaxGeneracion => oralRageGain_MaxGeneracion;

		float IHoleRangesParaInterpretadores.vaginalPainGain_MaxGeneracion_Coital => vaginalPainGain_MaxGeneracion_Coital;

		float IHoleRangesParaInterpretadores.vaginalPainGain_MaxGeneracion => vaginalPainGain_MaxGeneracion;

		float IHoleRangesParaInterpretadores.vaginalPleasureGain_MaxGeneracion_Coital => vaginalPleasureGain_MaxGeneracion_Coital;

		float IHoleRangesParaInterpretadores.vaginalPleasureGain_MaxGeneracion => vaginalPleasureGain_MaxGeneracion;

		float IHoleRangesParaInterpretadores.vaginalRageGain_MaxGeneracion_Coital => vaginalRageGain_MaxGeneracion_Coital;

		float IHoleRangesParaInterpretadores.vaginalRageGain_MaxGeneracion => vaginalRageGain_MaxGeneracion;

		float IHoleRangesParaInterpretadores.analPainGain_MaxGeneracion_Coital => analPainGain_MaxGeneracion_Coital;

		float IHoleRangesParaInterpretadores.analPainGain_MaxGeneracion => analPainGain_MaxGeneracion;

		float IHoleRangesParaInterpretadores.analPleasureGain_MaxGeneracion_Coital => analPleasureGain_MaxGeneracion_Coital;

		float IHoleRangesParaInterpretadores.analPleasureGain_MaxGeneracion => analPleasureGain_MaxGeneracion;

		float IHoleRangesParaInterpretadores.analRageGain_MaxGeneracion_Coital => analRageGain_MaxGeneracion_Coital;

		float IHoleRangesParaInterpretadores.analRageGain_MaxGeneracion => analRageGain_MaxGeneracion;

		float IHoleRangesParaInterpretadores.oralVisualFavoravility => oralVisualFavoravility;

		float IHoleRangesParaInterpretadores.oralTactilFavoravility => oralTactilFavoravility;

		float IHoleRangesParaInterpretadores.oralExposureFavoravility => oralExposureFavoravility;

		float IHoleRangesParaInterpretadores.oralCoitalFavoravility => oralCoitalFavoravility;

		float IHoleRangesParaInterpretadores.vaginalVisualFavoravility => vaginalVisualFavoravility;

		float IHoleRangesParaInterpretadores.vaginalTactilFavoravility => vaginalTactilFavoravility;

		float IHoleRangesParaInterpretadores.vaginalExposureFavoravility => vaginalExposureFavoravility;

		float IHoleRangesParaInterpretadores.vaginalCoitalFavoravility => vaginalCoitalFavoravility;

		float IHoleRangesParaInterpretadores.analVisualFavoravility => analVisualFavoravility;

		float IHoleRangesParaInterpretadores.analTactilFavoravility => analTactilFavoravility;

		float IHoleRangesParaInterpretadores.analExposureFavoravility => analExposureFavoravility;

		float IHoleRangesParaInterpretadores.analCoitalFavoravility => analCoitalFavoravility;

		float IHoleRangesParaInterpretadores.oralPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil => oralPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil;

		float IHoleRangesParaInterpretadores.oralPleasureSensibilidad_MinMaxDistanceWorldRango_Coital => oralPleasureSensibilidad_MinMaxDistanceWorldRango_Coital;

		float IHoleRangesParaInterpretadores.vaginalPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil => vaginalPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil;

		float IHoleRangesParaInterpretadores.vaginalPleasureSensibilidad_MinMaxDistanceWorldRango_Coital => vaginalPleasureSensibilidad_MinMaxDistanceWorldRango_Coital;

		float IHoleRangesParaInterpretadores.analPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil => analPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil;

		float IHoleRangesParaInterpretadores.analPleasureSensibilidad_MinMaxDistanceWorldRango_Coital => analPleasureSensibilidad_MinMaxDistanceWorldRango_Coital;

		float IHoleRangesParaInterpretadores.vaginalPleasure_MaxValue_Tactil => vaginalPleasureMaxValue_Tactil;

		float IHoleRangesParaInterpretadores.vaginalPleasure_MaxValue_Coital => vaginalPleasureMaxValue_Coital;

		float IHoleRangesParaInterpretadores.analPleasure_MaxValue_Tactil => analPleasureMaxValue_Tactil;

		float IHoleRangesParaInterpretadores.analPleasure_MaxValue_Coital => analPleasureMaxValue_Coital;

		float IHoleRangesParaInterpretadores.oralPleasure_MaxValue_Tactil => oralPleasureMaxValue_Tactil;

		float IHoleRangesParaInterpretadores.oralPleasure_MaxValue_Coital => oralPleasureMaxValue_Coital;

		public void Generate(HelperDeInterpretadorBase helper)
		{
			Data data = new Data();
			Data data2 = new Data();
			Data data3 = new Data();
			EmocionesFemeninasValues aceptanceValores = EmocionesFemeninasValues.emptyValid;
			aceptanceValores.humanasValues.placer = 0.25f;
			Load(ParteDelCuerpoHumanoHelper.partesDeInteraccionOral, helper.boca, ParteDelCuerpoHumano.bocaInterno, FemalePenetracionTipo.facial, helper, data, ref aceptanceValores);
			Load(ParteDelCuerpoHumanoHelper.partesDeInteraccionVaginal, helper.vag, ParteDelCuerpoHumano.vag, FemalePenetracionTipo.vag, helper, data2, ref aceptanceValores);
			Load(ParteDelCuerpoHumanoHelper.partesDeInteraccionAnal, helper.anus, ParteDelCuerpoHumano.ano, FemalePenetracionTipo.anus, helper, data3, ref aceptanceValores);
			oralPainSensibilidad_MinWorldRango_Tactil = data.intervalosPainTactiles.Average((RangeValueV2 inter) => inter.min);
			oralPainSensibilidad_MinWorldRango_Coital = data.intervalosPainCoital.Average((RangeValueV2 inter) => inter.min);
			vaginalPainSensibilidad_MinWorldRango_Tactil = data2.intervalosPainTactiles.Average((RangeValueV2 inter) => inter.min);
			vaginalPainSensibilidad_MinWorldRango_Coital = data2.intervalosPainCoital.Average((RangeValueV2 inter) => inter.min);
			analPainSensibilidad_MinWorldRango_Tactil = data3.intervalosPainTactiles.Average((RangeValueV2 inter) => inter.min);
			analPainSensibilidad_MinWorldRango_Coital = data3.intervalosPainCoital.Average((RangeValueV2 inter) => inter.min);
			oralPleasureSensibilidad_MinWorldRango_Tactil = data.intervalosPleasureTactiles.Average((RangeValueV2 inter) => inter.min);
			oralPleasureSensibilidad_MinWorldRango_Coital = data.intervalosPleasureCoital.Average((RangeValueV2 inter) => inter.min);
			oralPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil = data.intervalosPleasureTactiles.Average((RangeValueV2 inter) => Mathf.Abs(inter.max - inter.min));
			oralPleasureSensibilidad_MinMaxDistanceWorldRango_Coital = data.intervalosPleasureCoital.Average((RangeValueV2 inter) => Mathf.Abs(inter.max - inter.min));
			vaginalPleasureSensibilidad_MinWorldRango_Tactil = data2.intervalosPleasureTactiles.Average((RangeValueV2 inter) => inter.min);
			vaginalPleasureSensibilidad_MinWorldRango_Coital = data2.intervalosPleasureCoital.Average((RangeValueV2 inter) => inter.min);
			vaginalPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil = data2.intervalosPleasureTactiles.Average((RangeValueV2 inter) => Mathf.Abs(inter.max - inter.min));
			vaginalPleasureSensibilidad_MinMaxDistanceWorldRango_Coital = data2.intervalosPleasureCoital.Average((RangeValueV2 inter) => Mathf.Abs(inter.max - inter.min));
			analPleasureSensibilidad_MinWorldRango_Tactil = data3.intervalosPleasureTactiles.Average((RangeValueV2 inter) => inter.min);
			analPleasureSensibilidad_MinWorldRango_Coital = data3.intervalosPleasureCoital.Average((RangeValueV2 inter) => inter.min);
			analPleasureSensibilidad_MinMaxDistanceWorldRango_Tactil = data3.intervalosPleasureTactiles.Average((RangeValueV2 inter) => Mathf.Abs(inter.max - inter.min));
			analPleasureSensibilidad_MinMaxDistanceWorldRango_Coital = data3.intervalosPleasureCoital.Average((RangeValueV2 inter) => Mathf.Abs(inter.max - inter.min));
			oralPainGain_MaxGeneracion_Coital = data.minMaxPainCoital.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			oralPainGain_MaxGeneracion = data.minMaxPain.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			oralPleasureGain_MaxGeneracion_Coital = data.minMaxPleasureCoital.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			oralPleasureGain_MaxGeneracion = data.minMaxPleasure.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			oralRageGain_MaxGeneracion_Coital = data.minMaxRageCoital.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			oralRageGain_MaxGeneracion = data.minMaxRage.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			vaginalPainGain_MaxGeneracion_Coital = data2.minMaxPainCoital.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			vaginalPainGain_MaxGeneracion = data2.minMaxPain.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			vaginalPleasureGain_MaxGeneracion_Coital = data2.minMaxPleasureCoital.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			vaginalPleasureGain_MaxGeneracion = data2.minMaxPleasure.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			vaginalRageGain_MaxGeneracion_Coital = data2.minMaxRageCoital.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			vaginalRageGain_MaxGeneracion = data2.minMaxRage.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			analPainGain_MaxGeneracion_Coital = data3.minMaxPainCoital.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			analPainGain_MaxGeneracion = data3.minMaxPain.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			analPleasureGain_MaxGeneracion_Coital = data3.minMaxPleasureCoital.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			analPleasureGain_MaxGeneracion = data3.minMaxPleasure.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			analRageGain_MaxGeneracion_Coital = data3.minMaxRageCoital.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			analRageGain_MaxGeneracion = data3.minMaxRage.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			oralVisualFavoravility = data.favorabilidadesVisual.Average();
			oralTactilFavoravility = data.favorabilidadesTactil.Average();
			oralExposureFavoravility = data.favorabilidadesExposure.Average();
			oralCoitalFavoravility = data.favorabilidadesCoital.Average();
			vaginalVisualFavoravility = data2.favorabilidadesVisual.Average();
			vaginalTactilFavoravility = data2.favorabilidadesTactil.Average();
			vaginalExposureFavoravility = data2.favorabilidadesExposure.Average();
			vaginalCoitalFavoravility = data2.favorabilidadesCoital.Average();
			analVisualFavoravility = data3.favorabilidadesVisual.Average();
			analTactilFavoravility = data3.favorabilidadesTactil.Average();
			analExposureFavoravility = data3.favorabilidadesExposure.Average();
			analCoitalFavoravility = data3.favorabilidadesCoital.Average();
			oralPleasureMaxValue_Tactil = data.pleasureMaxValuesTactiles.Average();
			oralPleasureMaxValue_Coital = data.pleasureMaxValuesCoitales.Average();
			vaginalPleasureMaxValue_Tactil = data2.pleasureMaxValuesTactiles.Average();
			vaginalPleasureMaxValue_Coital = data2.pleasureMaxValuesCoitales.Average();
			analPleasureMaxValue_Tactil = data3.pleasureMaxValuesTactiles.Average();
			analPleasureMaxValue_Coital = data3.pleasureMaxValuesCoitales.Average();
		}

		private static void Load(IReadOnlyList<ParteDelCuerpoHumano> partes, IHole hole, ParteDelCuerpoHumano holeEstimulado, FemalePenetracionTipo tipoDeHole, HelperDeInterpretadorBase helper, Data data, ref EmocionesFemeninasValues aceptanceValores)
		{
			foreach (ParteDelCuerpoHumano parte in partes)
			{
				LoadParte(parte, ref aceptanceValores, helper, ParteQuePuedeEstimularHelper.puedenVer, ParteQuePuedeEstimularHelper.puedenTocar, ParteQuePuedeEstimularHelper.puedenDesvestir, data);
			}
			LoadParteCoital(hole.worldScaleReal, holeEstimulado, tipoDeHole, ref aceptanceValores, helper, ParteQuePuedeEstimularHelper.puedenPenetrar, data);
		}

		private static void LoadParte(ParteDelCuerpoHumano estimulada, ref EmocionesFemeninasValues aceptanceValores, HelperDeInterpretadorBase helper, IReadOnlyList<ParteQuePuedeEstimular> puedenVer, IReadOnlyList<ParteQuePuedeEstimular> puedenTocar, IReadOnlyList<ParteQuePuedeEstimular> puedenDesvestir, Data data)
		{
			foreach (ParteQuePuedeEstimular item5 in puedenVer)
			{
				float item = ConsentNecesario.ParaSinJerarquia(ConsentNecesario.Contextos.None, helper.consentNecesario, TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, estimulada, item5, ref aceptanceValores, helper.personalidad);
				data.favorabilidadesVisual.Add(item);
			}
			foreach (ParteQuePuedeEstimular item6 in puedenTocar)
			{
				float item2 = ConsentNecesario.ParaSinJerarquia(ConsentNecesario.Contextos.None, helper.consentNecesario, TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, estimulada, item6, ref aceptanceValores, helper.personalidad);
				data.favorabilidadesTactil.Add(item2);
				helper.dolorPorToques.SimularGlobal(item6, estimulada, 1f, out var intervalo, out var minGenerado, out var maxGenerado, out var _, out var _, aceptanceValores);
				data.intervalosPainTactiles.Add(intervalo);
				data.minMaxPain.Add((minGenerado, maxGenerado));
				helper.dolorPorGolpes.SimularGlobal(item6, estimulada, 1f, out var intervalo2, out var minGenerado2, out var maxGenerado2, out var _, out var _, aceptanceValores);
				data.intervalosPainTactiles.Add(intervalo2);
				data.minMaxPain.Add((minGenerado2, maxGenerado2));
				helper.placerPorToques.SimularGlobal(item6, estimulada, 1f, out var intervalo3, out var minGenerado3, out var maxGenerado3, out var maxEmoValue3, out var _, aceptanceValores);
				data.intervalosPleasureTactiles.Add(intervalo3);
				data.minMaxPleasure.Add((minGenerado3, maxGenerado3));
				data.pleasureMaxValuesTactiles.Add(maxEmoValue3);
				helper.ragePorToques.SimularGlobal(item6, estimulada, 1f, out var _, out var minGenerado4, out var maxGenerado4, out var _, out var _, aceptanceValores);
				data.minMaxRage.Add((minGenerado4, maxGenerado4));
				helper.ragePorGolpes.SimularGlobal(item6, estimulada, 1f, out var _, out var minGenerado5, out var maxGenerado5, out var _, out var _, aceptanceValores);
				data.minMaxRage.Add((minGenerado5, maxGenerado5));
			}
			foreach (ParteQuePuedeEstimular item7 in puedenDesvestir)
			{
				float item3 = ConsentNecesario.ParaSinJerarquia(ConsentNecesario.Contextos.None, helper.consentNecesario, TipoDeEstimulo.desvestidura, DireccionDeEstimulo.recibida, estimulada, item7, ref aceptanceValores, helper.personalidad);
				float item4 = ConsentNecesario.ParaSinJerarquia(ConsentNecesario.Contextos.None, helper.consentNecesario, TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, estimulada, item7, ref aceptanceValores, helper.personalidad);
				data.favorabilidadesExposure.Add(item3);
				data.favorabilidadesExposure.Add(item4);
			}
		}

		private static void LoadParteCoital(float holeScale, ParteDelCuerpoHumano holeEstimulado, FemalePenetracionTipo tipoDeHole, ref EmocionesFemeninasValues aceptanceValores, HelperDeInterpretadorBase helper, IReadOnlyList<ParteQuePuedeEstimular> puedenPenetrar, Data data)
		{
			foreach (ParteQuePuedeEstimular item2 in puedenPenetrar)
			{
				float item = ConsentNecesario.ParaSinJerarquia(ConsentNecesario.Contextos.None, helper.consentNecesario, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, holeEstimulado, item2, ref aceptanceValores, helper.personalidad);
				data.favorabilidadesCoital.Add(item);
				helper.dolorPorPenetracion.SimularPenetracion(item2, tipoDeHole, 1f, out var intervalo, out var minGenerado, out var maxGenerado, out var _, ref aceptanceValores);
				data.intervalosPainCoital.Add(RangeValueV2.Scale(ref intervalo, holeScale));
				data.minMaxPainCoital.Add((minGenerado, maxGenerado));
				helper.placerPorPenetraciones.SimularPenetracion(item2, tipoDeHole, 1f, out var intervalo2, out var minGenerado2, out var maxGenerado2, out var maxEmoValue2, ref aceptanceValores);
				data.intervalosPleasureCoital.Add(RangeValueV2.Scale(ref intervalo2, holeScale));
				data.minMaxPleasureCoital.Add((minGenerado2, maxGenerado2));
				data.pleasureMaxValuesCoitales.Add(maxEmoValue2);
				helper.ragePorPenetracion.SimularPenetracion(item2, tipoDeHole, 1f, out var _, out var minGenerado3, out var maxGenerado3, out var _, ref aceptanceValores);
				data.minMaxRageCoital.Add((minGenerado3, maxGenerado3));
			}
		}
	}
}
