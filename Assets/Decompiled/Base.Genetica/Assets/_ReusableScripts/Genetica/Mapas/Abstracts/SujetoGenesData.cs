using System.Collections.Generic;

namespace Assets._ReusableScripts.Genetica.Mapas.Abstracts
{
	public struct SujetoGenesData
	{
		public enum TipoDeGenesData
		{
			identificador_Gene,
			nombre_index_Gene
		}

		public int nivel;

		public float fitness;

		public TipoDeGenesData tipoDeGeneData;

		public IReadOnlyDictionary<object, GeneItem> genePorIdentificador;

		public IReadOnlyDictionary<string, IReadOnlyDictionary<int, GeneItem>> genePorNombreIndex;

		public static SujetoGenesData Nuevo(int Nivel, float Fitness, IReadOnlyDictionary<object, GeneItem> Genes)
		{
			return new SujetoGenesData
			{
				fitness = Fitness,
				nivel = Nivel,
				genePorIdentificador = Genes,
				tipoDeGeneData = TipoDeGenesData.identificador_Gene
			};
		}

		public static SujetoGenesData Nuevo(int Nivel, float Fitness, IReadOnlyDictionary<string, IReadOnlyDictionary<int, GeneItem>> Genes)
		{
			return new SujetoGenesData
			{
				fitness = Fitness,
				nivel = Nivel,
				genePorNombreIndex = Genes,
				tipoDeGeneData = TipoDeGenesData.nombre_index_Gene
			};
		}
	}
}
