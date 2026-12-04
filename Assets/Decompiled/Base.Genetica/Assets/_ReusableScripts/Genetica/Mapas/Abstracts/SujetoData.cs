using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.Genetica.Mapas.Abstracts
{
	public struct SujetoData
	{
		public ISujeto sujeto;

		public SujetoGenesData genes;

		public static SujetoData Nuevo(ISujeto sujeto, IReadOnlyDictionary<object, GeneItem> genesData, float fitness)
		{
			if (sujeto == null)
			{
				throw new ArgumentNullException("sujeto", "sujeto null reference.");
			}
			SujetoData result = new SujetoData
			{
				sujeto = sujeto
			};
			int valueOrDefault = ((sujeto as ISujetoNivel)?.nivel).GetValueOrDefault();
			result.genes = SujetoGenesData.Nuevo(valueOrDefault, fitness, genesData);
			return result;
		}

		public static SujetoData Nuevo(ISujeto sujeto, IReadOnlyDictionary<string, IReadOnlyDictionary<int, GeneItem>> genesData, float fitness)
		{
			if (sujeto == null)
			{
				throw new ArgumentNullException("sujeto", "sujeto null reference.");
			}
			SujetoData result = new SujetoData
			{
				sujeto = sujeto
			};
			int valueOrDefault = ((sujeto as ISujetoNivel)?.nivel).GetValueOrDefault();
			result.genes = SujetoGenesData.Nuevo(valueOrDefault, fitness, genesData);
			return result;
		}
	}
}
