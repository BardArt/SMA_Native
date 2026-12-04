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
	public abstract class SkinRangesDataBase : IRangesParaInterpretadores
	{
		protected class Data
		{
			public List<RangeValueV2> intervalosPainTactiles = new List<RangeValueV2>();

			public List<RangeValueV2> intervalosPleasureTactiles = new List<RangeValueV2>();

			public List<(UmbralBasico.Estado, UmbralBasico.Estado)> minMaxPain = new List<(UmbralBasico.Estado, UmbralBasico.Estado)>();

			public List<(UmbralBasico.Estado, UmbralBasico.Estado)> minMaxPleasure = new List<(UmbralBasico.Estado, UmbralBasico.Estado)>();

			public List<(UmbralBasico.Estado, UmbralBasico.Estado)> minMaxRage = new List<(UmbralBasico.Estado, UmbralBasico.Estado)>();

			public List<float> pleasureMaxValuesTactiles = new List<float>();

			public List<float> favorabilidadesVisual = new List<float>();

			public List<float> favorabilidadesTactil = new List<float>();

			public List<float> favorabilidadesExposure = new List<float>();
		}

		[Header("Sensibilidad")]
		public float painSensibilidad_MinWorldRango_Tactil;

		public float pleasureSensibilidad_MinWorldRango_Tactil;

		public float pleasureSensibilidad_MinMaxWorldDistanceRango_Tactil;

		[Header("Max Values")]
		public float pleasureMaxValue_Tactil;

		[Header("Gain")]
		public float painGain_MaxGeneracion;

		public float pleasureGain_MaxGeneracion;

		public float rageGain_MaxGeneracion;

		[Header("Favorabilidad")]
		public float visualFavoravility;

		public float tactilFavoravility;

		public float exposureFavoravility;

		protected abstract IReadOnlyList<ParteDelCuerpoHumano> partesDeInteraccion { get; }

		float IRangesParaInterpretadores.painSensibilidad_MinWorldRango_Tactil => painSensibilidad_MinWorldRango_Tactil;

		float IRangesParaInterpretadores.pleasureSensibilidad_MinWorldRango_Tactil => pleasureSensibilidad_MinWorldRango_Tactil;

		float IRangesParaInterpretadores.painGain_MaxGeneracion => painGain_MaxGeneracion;

		float IRangesParaInterpretadores.pleasureGain_MaxGeneracion => pleasureGain_MaxGeneracion;

		float IRangesParaInterpretadores.rageGain_MaxGeneracion => rageGain_MaxGeneracion;

		float IRangesParaInterpretadores.visualFavoravility => visualFavoravility;

		float IRangesParaInterpretadores.tactilFavoravility => tactilFavoravility;

		float IRangesParaInterpretadores.exposureFavoravility => exposureFavoravility;

		float IRangesParaInterpretadores.pleasureSensibilidad_MinMaxWorldDistanceRango_Tactil => pleasureSensibilidad_MinMaxWorldDistanceRango_Tactil;

		float IRangesParaInterpretadores.pleasure_MaxValue => pleasureMaxValue_Tactil;

		public virtual void Generate(HelperDeInterpretadorBase helper)
		{
			Data data = new Data();
			EmocionesFemeninasValues aceptanceValores = EmocionesFemeninasValues.emptyValid;
			aceptanceValores.humanasValues.placer = 0.25f;
			Load(partesDeInteraccion, helper, data, ref aceptanceValores);
			painSensibilidad_MinWorldRango_Tactil = data.intervalosPainTactiles.Average((RangeValueV2 inter) => inter.min);
			pleasureSensibilidad_MinWorldRango_Tactil = data.intervalosPleasureTactiles.Average((RangeValueV2 inter) => inter.min);
			pleasureSensibilidad_MinMaxWorldDistanceRango_Tactil = data.intervalosPleasureTactiles.Average((RangeValueV2 inter) => Mathf.Abs(inter.max - inter.min));
			painGain_MaxGeneracion = data.minMaxPain.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			pleasureGain_MaxGeneracion = data.minMaxPleasure.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			rageGain_MaxGeneracion = data.minMaxRage.Average(((UmbralBasico.Estado, UmbralBasico.Estado) par) => par.Item2.estimulacionGeneradaEnFrame);
			visualFavoravility = data.favorabilidadesVisual.Average();
			tactilFavoravility = data.favorabilidadesTactil.Average();
			exposureFavoravility = data.favorabilidadesExposure.Average();
			pleasureMaxValue_Tactil = data.pleasureMaxValuesTactiles.Average();
			OnGenerated(helper, data);
		}

		protected virtual void OnGenerated(HelperDeInterpretadorBase helper, Data data)
		{
		}

		private static void Load(IReadOnlyList<ParteDelCuerpoHumano> partes, HelperDeInterpretadorBase helper, Data data, ref EmocionesFemeninasValues aceptanceValores)
		{
			foreach (ParteDelCuerpoHumano parte in partes)
			{
				LoadParte(parte, ref aceptanceValores, helper, ParteQuePuedeEstimularHelper.puedenVer, ParteQuePuedeEstimularHelper.puedenTocar, ParteQuePuedeEstimularHelper.puedenDesvestir, data);
			}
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
	}
}
