using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.Genetica.Mapas.Abstracts
{
	public static class PiscinaDeSujetosReproduccionHelperV2
	{
		private static List<SujetoData> m_padres_TEMP = new List<SujetoData>();

		private static List<SujetoData> m_madres_TEMP = new List<SujetoData>();

		private static float ObtenerDescarteMod(int countGrupos, List<ISujeto> resultado)
		{
			float result = 1f;
			if (countGrupos > 0)
			{
				result = Mathf.InverseLerp(resultado.Count / 2, resultado.Count, countGrupos);
			}
			return result;
		}

		public static void Reproducir(PiscinaDeGenesConfig config, SujetoGenesData.TipoDeGenesData tipoDeGenesData, float descarteMod, string conjuntoName, IReadOnlyCollection<object> identificadoresDeConjunto, List<SujetoData> genesSujetosInput, List<SujetoGenesData> genesSujetosOutput, Func<SujetoData> GetterRandomSujetoData, UnityEngine.Object context)
		{
			List<SujetoData> list = new List<SujetoData>();
			try
			{
				if (GetterRandomSujetoData == null)
				{
					throw new InvalidOperationException();
				}
				if (genesSujetosOutput == null || genesSujetosOutput.Count > 0)
				{
					throw new InvalidOperationException();
				}
				genesSujetosInput.Sort((SujetoData x, SujetoData y) => y.genes.fitness.CompareTo(x.genes.fitness));
				int count = genesSujetosInput.Count;
				if (genesSujetosInput[genesSujetosInput.Count - 1].genes.fitness < 0f)
				{
					Debug.LogWarning("Existen sujetos con fitness menor a zero. en conjunto " + conjuntoName, context);
				}
				int value = count / 5;
				int num = count / 5;
				num = Mathf.RoundToInt((float)num * descarteMod);
				value = Mathf.Clamp(value, 1, int.MaxValue);
				int num2 = count - value;
				if (num2 - num <= 0)
				{
					throw new InvalidOperationException();
				}
				int num3 = Mathf.Max(value * 2, 2);
				if (count < num3)
				{
					throw new InvalidOperationException();
				}
				for (int num4 = 0; num4 < value; num4++)
				{
					SujetoData item = genesSujetosInput[num4];
					if (item.genes.fitness > 0f)
					{
						m_padres_TEMP.Add(item);
						continue;
					}
					SujetoData item2 = GetterRandomSujetoData();
					item2.genes.fitness = item.genes.fitness;
					m_padres_TEMP.Add(item2);
					list.Add(item2);
				}
				int num5 = 0;
				while (m_madres_TEMP.Count < num2)
				{
					int num6 = num5;
					if (num6 >= count)
					{
						num6 = num5 % count;
					}
					SujetoData ma = genesSujetosInput[num6];
					if (m_padres_TEMP.FirstOrDefault((SujetoData p) => p.sujeto == ma.sujeto).sujeto == null)
					{
						if (ma.genes.fitness > 0f)
						{
							m_madres_TEMP.Add(ma);
						}
						else
						{
							SujetoData item3 = GetterRandomSujetoData();
							item3.genes.fitness = ma.genes.fitness;
							m_madres_TEMP.Add(item3);
							list.Add(item3);
						}
					}
					num5++;
				}
				m_madres_TEMP.Sort((SujetoData x, SujetoData y) => y.genes.fitness.CompareTo(x.genes.fitness));
				for (int num7 = 0; num7 < num; num7++)
				{
					m_madres_TEMP.RemoveAt(m_madres_TEMP.Count - 1);
				}
				int num8 = Mathf.FloorToInt((float)m_padres_TEMP.Count / 2f);
				if (num8 >= 1)
				{
					SujetoData sujetoData = m_padres_TEMP[0];
					int nivel = sujetoData.genes.nivel;
					for (int num9 = 0; num9 < num8; num9++)
					{
						try
						{
							int num10 = num9 + 1;
							if (num10 >= m_padres_TEMP.Count)
							{
								num10 %= m_padres_TEMP.Count;
							}
							if (num10 <= 0)
							{
								num10 = 1;
							}
							SujetoData sujetoData2 = m_padres_TEMP[num10];
							int nivel2 = sujetoData2.genes.nivel;
							if (sujetoData2.sujeto == sujetoData.sujeto)
							{
								Debug.LogException(new InvalidOperationException("estan mal hechos las listas de padres y madres"), context);
								continue;
							}
							Dictionary<object, GeneItem> dictionary = PiscinaDeGenesReproduccionHelperV2.Reproducir(config, tipoDeGenesData, ref sujetoData.genes, ref sujetoData2.genes, identificadoresDeConjunto);
							int nivel3 = Mathf.Clamp(Mathf.CeilToInt((float)(nivel + nivel2) / 2f), 0, 2147483646);
							float fitness = (sujetoData.genes.fitness + sujetoData2.genes.fitness) / 2f;
							SujetoGenesData item4 = SujetoGenesData.Nuevo(nivel3, fitness, dictionary);
							if (dictionary.Count == 0)
							{
								Debug.LogError("conjunto: " + conjuntoName + ", no estaba contenido en genes de " + sujetoData2.sujeto.name + " o " + sujetoData.sujeto.name);
							}
							genesSujetosOutput.Add(item4);
						}
						catch (Exception)
						{
							throw;
						}
					}
				}
				int num11 = count - genesSujetosOutput.Count;
				for (int num12 = 0; num12 < num11; num12++)
				{
					try
					{
						int num13 = num12;
						if (num13 >= m_padres_TEMP.Count)
						{
							num13 = num12 % m_padres_TEMP.Count;
						}
						SujetoData sujetoData3 = m_padres_TEMP[num13];
						int nivel4 = sujetoData3.genes.nivel;
						float fitness2 = sujetoData3.genes.fitness;
						int num14 = num12;
						if (num14 >= m_madres_TEMP.Count)
						{
							num14 = num12 % m_madres_TEMP.Count;
						}
						SujetoData sujetoData4 = m_madres_TEMP[num14];
						int nivel5 = sujetoData4.genes.nivel;
						float fitness3 = sujetoData4.genes.fitness;
						if (sujetoData3.sujeto == sujetoData4.sujeto)
						{
							Debug.LogException(new InvalidOperationException("estan mal hechos las listas de padres y madres"), context);
							num11++;
							continue;
						}
						Dictionary<object, GeneItem> dictionary2 = PiscinaDeGenesReproduccionHelperV2.Reproducir(config, tipoDeGenesData, ref sujetoData3.genes, ref sujetoData4.genes, identificadoresDeConjunto);
						int nivel6 = Mathf.Clamp(Mathf.RoundToInt(FloatExt.PromedioNormalizado(nivel4, nivel5)), 0, 2147483646);
						float fitness4 = (fitness2 + fitness3) / 2f;
						SujetoGenesData item5 = SujetoGenesData.Nuevo(nivel6, fitness4, dictionary2);
						if (dictionary2.Count == 0)
						{
							Debug.LogError("conjunto: " + conjuntoName + ", no estaba contenido en genes de " + sujetoData4.sujeto.name + " o " + sujetoData3.sujeto.name);
						}
						genesSujetosOutput.Add(item5);
					}
					catch (Exception)
					{
						throw;
					}
				}
				if (genesSujetosOutput.Count != genesSujetosInput.Count)
				{
					throw new InvalidOperationException("Cantidad de reporduccion no esperada.");
				}
				genesSujetosOutput.Sort((SujetoGenesData x, SujetoGenesData y) => y.fitness.CompareTo(x.fitness));
			}
			finally
			{
				m_padres_TEMP.Clear();
				m_madres_TEMP.Clear();
				foreach (SujetoData item6 in list)
				{
					item6.sujeto?.Destruir();
				}
			}
		}

		public static void AvanzarUnaGeneracion(PiscinaDeGenesBase piscina, int countGrupos, Func<ISujeto> GetterRandomSujeto, List<ISujeto> genesSource, List<ISujeto> resultado, IReadOnlyDictionary<string, IReadOnlyCollection<object>> conjuntos)
		{
			if (genesSource.Count != resultado.Count)
			{
				throw new InvalidOperationException();
			}
			if (GetterRandomSujeto == null)
			{
				throw new InvalidOperationException();
			}
			float descarteMod = ObtenerDescarteMod(countGrupos, resultado);
			Dictionary<ISujeto, SujetoData> dictionary = new Dictionary<ISujeto, SujetoData>(genesSource.Count);
			for (int i = 0; i < genesSource.Count; i++)
			{
				ISujeto sujeto = genesSource[i];
				IReadOnlyDictionary<string, IReadOnlyDictionary<int, GeneItem>> genesData = sujeto.Decodificar1();
				dictionary.Add(sujeto, SujetoData.Nuevo(sujeto, genesData, 0f));
			}
			List<SujetoGenesData> list = new List<SujetoGenesData>();
			for (int j = 0; j < resultado.Count; j++)
			{
				list.Add(SujetoGenesData.Nuevo(0, 0f, new Dictionary<object, GeneItem>()));
			}
			List<SujetoGenesData> list2 = new List<SujetoGenesData>(genesSource.Count);
			List<SujetoData> list3 = new List<SujetoData>();
			foreach (KeyValuePair<string, IReadOnlyCollection<object>> conjunto in conjuntos)
			{
				try
				{
					string key = conjunto.Key;
					IReadOnlyCollection<object> value = conjunto.Value;
					for (int k = 0; k < genesSource.Count; k++)
					{
						ISujeto sujeto2 = genesSource[k];
						SujetoData item = dictionary[sujeto2];
						if (!sujeto2.conjuntoPorNombre.TryGetValue(key, out var value2))
						{
							Debug.LogError("Sujeto: " + sujeto2.name + " no contiene conjunto de genes: " + key, piscina);
						}
						item.genes.fitness = (value2?.fitnes).GetValueOrDefault();
						list3.Add(item);
					}
					Func<SujetoData> getterRandomSujetoData = delegate
					{
						ISujeto sujeto4 = GetterRandomSujeto();
						IReadOnlyDictionary<string, IReadOnlyDictionary<int, GeneItem>> genesData2 = sujeto4.Decodificar1();
						return SujetoData.Nuevo(sujeto4, genesData2, 0f);
					};
					Reproducir(piscina.config, SujetoGenesData.TipoDeGenesData.nombre_index_Gene, descarteMod, key, value, list3, list2, getterRandomSujetoData, piscina);
					if (list2.Count != list.Count)
					{
						throw new InvalidOperationException();
					}
					for (int num = 0; num < list2.Count; num++)
					{
						SujetoGenesData value3 = list[num];
						SujetoGenesData sujetoGenesData = list2[num];
						foreach (KeyValuePair<object, GeneItem> item2 in sujetoGenesData.genePorIdentificador)
						{
							if (value3.genePorIdentificador.ContainsKey(item2.Key))
							{
								Debug.LogError("Conjunto " + key + " tiene identificador repetido con algun otro conjunto, identificador: " + item2.Key, piscina);
							}
							else
							{
								((Dictionary<object, GeneItem>)value3.genePorIdentificador).Add(item2.Key, item2.Value);
							}
						}
						value3.nivel += sujetoGenesData.nivel;
						value3.fitness += sujetoGenesData.fitness;
						list[num] = value3;
					}
					for (int num2 = 0; num2 < list.Count; num2++)
					{
						SujetoGenesData sujetoGenesData2 = list[num2];
						ISujeto sujeto3 = resultado[num2];
						sujetoGenesData2.fitness /= conjuntos.Count;
						sujetoGenesData2.nivel /= conjuntos.Count;
						float t = Mathf.InverseLerp(0f, 5f, sujetoGenesData2.nivel);
						t = Mathf.Lerp(1f, 0.666f, t);
						sujeto3.Codificar(sujetoGenesData2.genePorIdentificador);
						sujeto3.FixSymetria(t);
						for (int num3 = 0; num3 < sujeto3.conjuntos.Count; num3++)
						{
							sujeto3.conjuntos[num3].ResetFitnes();
						}
						if (sujeto3 is ISujetoNivel sujetoNivel)
						{
							sujetoNivel.nivel = sujetoGenesData2.nivel + 1;
						}
					}
				}
				finally
				{
					list3.Clear();
					list2.Clear();
				}
			}
		}

		public static void AvanzarUnaGeneracionSinConjuntos(PiscinaDeGenesBase piscina, int countGrupos, Func<ISujeto> GetterRandomSujeto, List<ISujeto> genesSource, List<ISujeto> resultado)
		{
			if (genesSource.Count != resultado.Count)
			{
				throw new InvalidOperationException();
			}
			if (GetterRandomSujeto == null)
			{
				throw new ArgumentNullException("GetterRandomSujeto", "GetterRandomSujeto null reference.");
			}
			float descarteMod = ObtenerDescarteMod(countGrupos, resultado);
			HashSet<object> hashSet = new HashSet<object>();
			List<SujetoData> list = new List<SujetoData>(genesSource.Count);
			for (int i = 0; i < genesSource.Count; i++)
			{
				ISujeto sujeto = genesSource[i];
				float num = 0f;
				if (sujeto.conjuntos.Count <= 0)
				{
					Debug.LogError("Sujeto " + sujeto.name + " no tiene conjuntos de genes, su fitness sera siempre zero", sujeto as UnityEngine.Object);
				}
				else
				{
					for (int j = 0; j < sujeto.conjuntos.Count; j++)
					{
						num += sujeto.conjuntos[j].fitnes;
					}
					num /= (float)sujeto.conjuntos.Count;
				}
				Dictionary<object, GeneItem> dictionary = new Dictionary<object, GeneItem>();
				sujeto.Decodificar(dictionary);
				SujetoData item = SujetoData.Nuevo(sujeto, dictionary, num);
				list.Add(item);
				hashSet.UnionWith(item.genes.genePorIdentificador.Keys);
			}
			Func<SujetoData> getterRandomSujetoData = delegate
			{
				ISujeto sujeto3 = GetterRandomSujeto();
				IReadOnlyDictionary<object, GeneItem> genesData = sujeto3.Decodificar2();
				return SujetoData.Nuevo(sujeto3, genesData, 0f);
			};
			List<SujetoGenesData> list2 = new List<SujetoGenesData>();
			Reproducir(piscina.config, SujetoGenesData.TipoDeGenesData.identificador_Gene, descarteMod, "NoConjuntoRepro", hashSet, list, list2, getterRandomSujetoData, piscina);
			if (list2.Count != resultado.Count)
			{
				throw new InvalidOperationException("Cantidad de reporduccion no esperada.");
			}
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				SujetoGenesData sujetoGenesData = list2[num2];
				ISujeto sujeto2 = resultado[num2];
				float t = Mathf.InverseLerp(0f, 5f, sujetoGenesData.nivel);
				t = Mathf.Lerp(1f, 0.666f, t);
				sujeto2.Codificar(sujetoGenesData.genePorIdentificador);
				sujeto2.FixSymetria(t);
				for (int num3 = 0; num3 < sujeto2.conjuntos.Count; num3++)
				{
					sujeto2.conjuntos[num3].ResetFitnes();
				}
				if (sujeto2 is ISujetoNivel sujetoNivel)
				{
					sujetoNivel.nivel = sujetoGenesData.nivel + 1;
				}
			}
		}
	}
}
