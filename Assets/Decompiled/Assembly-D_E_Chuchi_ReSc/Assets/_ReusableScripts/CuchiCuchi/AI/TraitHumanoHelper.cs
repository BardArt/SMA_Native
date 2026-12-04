using System.Collections.Generic;
using System.Linq;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public static class TraitHumanoHelper
	{
		public static readonly IReadOnlyCollection<int> traitsDeServicing = new HashSet<int> { 92, 101, 102 };

		public static readonly IReadOnlyCollection<int> traitsDeGustosPorHombres = new HashSet<int>
		{
			42, 43, 44, 45, 46, 104, 105, 21, 26, 22,
			24, 23, 25, 27, 28, 29
		};

		public static bool EsTraitsDeServicing(this TraitHumano trait)
		{
			return traitsDeServicing.Contains((int)trait);
		}

		public static bool EsTraitsDeGustoPorHombres(this TraitHumano trait)
		{
			return traitsDeGustosPorHombres.Contains((int)trait);
		}
	}
}
