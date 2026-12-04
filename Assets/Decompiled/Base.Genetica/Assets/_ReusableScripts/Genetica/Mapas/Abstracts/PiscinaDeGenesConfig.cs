using System;
using UnityEngine;

namespace Assets._ReusableScripts.Genetica.Mapas.Abstracts
{
	[Serializable]
	public class PiscinaDeGenesConfig
	{
		[Serializable]
		public class DeteccionDeGemelosConfig
		{
			public bool detectar = true;

			[NonSerialized]
			[Range(0f, 1f)]
			public float umbralGeneEsIgual = 0.0666f;

			[NonSerialized]
			[Range(0f, 100f)]
			public float porcentajeGenesSonIguales = 72f;
		}

		public const int MinSujetosCount = 2;

		public const int padresPorcentaje = 20;

		public const int descartePorcentaje = 20;

		public float chancesMod = 1f;

		public DeteccionDeGemelosConfig deteccionDeGemelosConfig = new DeteccionDeGemelosConfig();

		[NonSerialized]
		public PorcentageModificable chanceDeMutarPorGene = new PorcentageModificable(0.25f);

		[NonSerialized]
		public PorcentageModificable chanceDeConvinarPorGene = new PorcentageModificable(33f);

		[NonSerialized]
		public PorcentageModificable chanceDeUsarPadreGene = new PorcentageModificable(75f);

		[NonSerialized]
		public PorcentageModificable changeDeError1DeGene = new PorcentageModificable(0.4f);

		[NonSerialized]
		public PorcentageModificable porcentajeDeModificacionEnError1DeGene = new PorcentageModificable(27f);

		[NonSerialized]
		public PorcentageModificable changeDeError2DeGene = new PorcentageModificable(2f);

		[NonSerialized]
		public PorcentageModificable porcentajeDeModificacionEnError2DeGene = new PorcentageModificable(9f);

		[NonSerialized]
		public PorcentageModificable changeDeError3DeGene = new PorcentageModificable(10f);

		[NonSerialized]
		public PorcentageModificable porcentajeDeModificacionEnError3DeGene = new PorcentageModificable(3f);
	}
}
