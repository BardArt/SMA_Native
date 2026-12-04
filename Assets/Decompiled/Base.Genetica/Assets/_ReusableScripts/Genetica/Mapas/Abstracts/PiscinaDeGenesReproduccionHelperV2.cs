using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.Genetica.Mapas.Abstracts
{
	public static class PiscinaDeGenesReproduccionHelperV2
	{
		public static Dictionary<object, GeneItem> Reproducir(PiscinaDeGenesConfig config, SujetoGenesData.TipoDeGenesData tipo, ref SujetoGenesData padre, ref SujetoGenesData madre, IReadOnlyCollection<object> identificadores)
		{
			Dictionary<object, GeneItem> dictionary = new Dictionary<object, GeneItem>(identificadores.Count());
			switch (tipo)
			{
			case SujetoGenesData.TipoDeGenesData.identificador_Gene:
				if (padre.genePorIdentificador == null || padre.genePorIdentificador.Count == 0)
				{
					Debug.LogError("Padre No contiene data de genes");
				}
				if (madre.genePorIdentificador == null || madre.genePorIdentificador.Count == 0)
				{
					Debug.LogError("Madre No contiene data de genes");
				}
				Reproducir(config, padre.genePorIdentificador, madre.genePorIdentificador, identificadores, dictionary);
				break;
			case SujetoGenesData.TipoDeGenesData.nombre_index_Gene:
				if (!(identificadores is IReadOnlyCollection<string>))
				{
					throw new NotSupportedException("identificadores no son nombres");
				}
				if (padre.genePorNombreIndex == null || padre.genePorNombreIndex.Count == 0)
				{
					Debug.LogError("Padre No contiene data de genes");
				}
				if (madre.genePorNombreIndex == null || madre.genePorNombreIndex.Count == 0)
				{
					Debug.LogError("Madre No contiene data de genes");
				}
				Reproducir(config, padre.genePorNombreIndex, madre.genePorNombreIndex, identificadores, dictionary);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			return dictionary;
		}

		public static void Reproducir(PiscinaDeGenesConfig config, IReadOnlyDictionary<string, IReadOnlyDictionary<int, GeneItem>> padre, IReadOnlyDictionary<string, IReadOnlyDictionary<int, GeneItem>> madre, IReadOnlyCollection<object> nombres, IDictionary<object, GeneItem> resultado)
		{
			if (resultado == null)
			{
				throw new ArgumentNullException("resultado", "resultado null reference.");
			}
			foreach (string nombre in nombres)
			{
				if (!padre.TryGetValue(nombre, out var value) || !madre.TryGetValue(nombre, out var value2))
				{
					continue;
				}
				foreach (KeyValuePair<int, GeneItem> item in value)
				{
					if (value2.TryGetValue(item.Key, out var value3))
					{
						GeneItem value4 = item.Value;
						GeneItem value5 = Reproducir(config, value4, value3);
						Tuple<string, int> key = new Tuple<string, int>(nombre, item.Key);
						resultado.Add(key, value5);
					}
				}
			}
		}

		public static Dictionary<object, GeneItem> Reproducir(PiscinaDeGenesConfig config, IReadOnlyDictionary<object, GeneItem> padre, IReadOnlyDictionary<object, GeneItem> madre, IReadOnlyCollection<object> identificadores)
		{
			Dictionary<object, GeneItem> dictionary = new Dictionary<object, GeneItem>(identificadores.Count());
			Reproducir(config, padre, madre, identificadores, dictionary);
			return dictionary;
		}

		public static void Reproducir(PiscinaDeGenesConfig config, IReadOnlyDictionary<object, GeneItem> padre, IReadOnlyDictionary<object, GeneItem> madre, IReadOnlyCollection<object> identificadores, IDictionary<object, GeneItem> resultado)
		{
			if (resultado == null)
			{
				throw new ArgumentNullException("resultado", "resultado null reference.");
			}
			foreach (object identificadore in identificadores)
			{
				if (padre.TryGetValue(identificadore, out var value) && madre.TryGetValue(identificadore, out var value2))
				{
					GeneItem value3 = Reproducir(config, value, value2);
					resultado.Add(identificadore, value3);
				}
			}
		}

		public static GeneItem Reproducir(PiscinaDeGenesConfig config, GeneItem padreGene, GeneItem madreGene)
		{
			GeneItem result = new GeneItem
			{
				identificador = padreGene.identificador
			};
			float num = 1f;
			if (padreGene.volatil)
			{
				num *= 2.236f;
			}
			if (madreGene.volatil)
			{
				num *= 2.236f;
			}
			if (padreGene.sensible)
			{
				num /= 2.236f;
			}
			if (madreGene.sensible)
			{
				num /= 2.236f;
			}
			if ((config.chanceDeMutarPorGene.total * config.chancesMod * num).ProcPorcentaje())
			{
				result.valor = UnityEngine.Random.value;
			}
			else if (config.chanceDeUsarPadreGene.total.ProcPorcentaje())
			{
				result.valor = padreGene.valor;
			}
			else if ((config.chanceDeConvinarPorGene.total * config.chancesMod * num).ProcPorcentaje())
			{
				result.valor = Mathf.Lerp(padreGene.valor, madreGene.valor, 0.333f);
			}
			else
			{
				result.valor = madreGene.valor;
			}
			if ((config.changeDeError1DeGene.total * config.chancesMod * num).ProcPorcentaje())
			{
				float mod = config.porcentajeDeModificacionEnError1DeGene.mod;
				mod *= num;
				result.valor = result.valor.Random01Range(mod);
			}
			else if ((config.changeDeError2DeGene.total * config.chancesMod * num).ProcPorcentaje())
			{
				float mod2 = config.porcentajeDeModificacionEnError2DeGene.mod;
				mod2 *= num;
				result.valor = result.valor.Random01Range(mod2);
			}
			else if ((config.changeDeError3DeGene.total * config.chancesMod * num).ProcPorcentaje())
			{
				float mod3 = config.porcentajeDeModificacionEnError3DeGene.mod;
				mod3 *= num;
				result.valor = result.valor.Random01Range(mod3);
			}
			return result;
		}
	}
}
