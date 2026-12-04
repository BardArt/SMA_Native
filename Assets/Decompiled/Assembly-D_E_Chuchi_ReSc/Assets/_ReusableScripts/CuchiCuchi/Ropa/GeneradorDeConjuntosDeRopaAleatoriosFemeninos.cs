using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Plugins.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public sealed class GeneradorDeConjuntosDeRopaAleatoriosFemeninos : Singleton<GeneradorDeConjuntosDeRopaAleatoriosFemeninos>
	{
		public abstract class BaseRopaIDsDeTipoDePrenda
		{
			public MapaDeRopa.TipoDePrenda tipoDePrenda;

			public abstract List<int> Obtener();
		}

		[Serializable]
		public class RopaPreSetIDsDeTipoDePrenda : BaseRopaIDsDeTipoDePrenda
		{
			public List<MapaDeRopa.RopaPreSetId> ropaPreSetId;

			public override List<int> Obtener()
			{
				List<int> list = new List<int>(ropaPreSetId.Count);
				for (int i = 0; i < ropaPreSetId.Count; i++)
				{
					list.Add((int)ropaPreSetId[i]);
				}
				return list;
			}
		}

		public enum TipoDeColor
		{
			None,
			neutral,
			igual,
			bajoCambioDeContraste,
			altoCambioDeContraste
		}

		public enum TipoDeConjunto
		{
			normal,
			normalConExterior,
			soloRopaInterior,
			soloVestidoDeBano,
			soloVestidoDeBanoEInferior
		}

		public static readonly List<Color> coloresNeutralesParaZapatos = new List<Color>
		{
			Color.white,
			Color.black
		};

		public static readonly List<Color> coloresNeutralesParaInterior = new List<Color>
		{
			Color.white,
			Color.black
		};

		public static readonly List<Color> coloresNeutralesParaNormal = new List<Color>
		{
			Color.white,
			Color.black
		};

		public static readonly List<Color> coloresNeutralesParaExterior = new List<Color>
		{
			Color.white,
			Color.black
		};

		public static readonly List<Color> coloresNeutralesParaGlases = new List<Color>
		{
			Color.black,
			Color.red,
			Color.Lerp(Color.red, Color.white, 0.5f)
		};

		public static readonly List<Color> coloresNeutralesParaAccesorios = new List<Color>
		{
			Color.black,
			Color.white,
			Color.red,
			Color.Lerp(Color.red, Color.white, 0.5f),
			Color.Lerp(Color.blue, Color.white, 0.5f)
		};

		[Obsolete("", true)]
		private DiccionaryEnumLong<MapaDeRopa.TipoDePrenda, HashSetList<string>> m_IDsDePrendasDeTipoDePrenda;

		[NonSerialized]
		private DiccionaryEnum<TipoDeConjunto, List<MapaDeRopa.TipoDePrenda>> m_TiposDePrendaDeConjunto = new DiccionaryEnum<TipoDeConjunto, List<MapaDeRopa.TipoDePrenda>>((TipoDeConjunto x) => (int)x)
		{
			{
				TipoDeConjunto.normal,
				new List<MapaDeRopa.TipoDePrenda>
				{
					MapaDeRopa.TipoDePrenda.inferior,
					MapaDeRopa.TipoDePrenda.shoes,
					MapaDeRopa.TipoDePrenda.superior,
					MapaDeRopa.TipoDePrenda.underwearInferior,
					MapaDeRopa.TipoDePrenda.underwearSuperior,
					MapaDeRopa.TipoDePrenda.underwearSuperiorAccessories,
					MapaDeRopa.TipoDePrenda.underwearInferiorAccessories,
					MapaDeRopa.TipoDePrenda.glases,
					MapaDeRopa.TipoDePrenda.accessories,
					MapaDeRopa.TipoDePrenda.gloves,
					MapaDeRopa.TipoDePrenda.hat,
					MapaDeRopa.TipoDePrenda.socks
				}
			},
			{
				TipoDeConjunto.soloVestidoDeBanoEInferior,
				new List<MapaDeRopa.TipoDePrenda>
				{
					MapaDeRopa.TipoDePrenda.inferior,
					MapaDeRopa.TipoDePrenda.shoes,
					MapaDeRopa.TipoDePrenda.swimsuit,
					MapaDeRopa.TipoDePrenda.glases,
					MapaDeRopa.TipoDePrenda.accessories,
					MapaDeRopa.TipoDePrenda.underwearSuperiorAccessories,
					MapaDeRopa.TipoDePrenda.underwearInferiorAccessories,
					MapaDeRopa.TipoDePrenda.gloves,
					MapaDeRopa.TipoDePrenda.hat,
					MapaDeRopa.TipoDePrenda.socks
				}
			}
		};

		private static List<MaterialParaRopaData> m_materialsDataTemp = new List<MaterialParaRopaData>();

		private static HashSet<string> m_piezasAddedID = new HashSet<string>();

		private static List<string> m_IDsTemp = new List<string>();

		private static List<IGrouping<int, MapaDeRopa.RopaData>> m_gruposDePiezasemp = new List<IGrouping<int, MapaDeRopa.RopaData>>();

		private static List<MaterialParaRopaData> m_MatTemp = new List<MaterialParaRopaData>();

		private static List<MaterialParaRopaData> m_MatDeIndexTemp = new List<MaterialParaRopaData>();

		private static List<IGrouping<int, MaterialParaRopaData>> m_gruposDeMaterialesTemp = new List<IGrouping<int, MaterialParaRopaData>>();

		protected override void InitData(bool esEditorTime)
		{
		}

		public static TipoDeColor ObtenerTipoAleatoriamente()
		{
			return (TipoDeColor)typeof(TipoDeColor).GetEnumRandomIgnoranzoPrimero();
		}

		public static Color ObtenerColor(TipoDeColor tipo, MapaDeRopa.TipoDePrenda tipoDePrenda, Color? @base)
		{
			if (!@base.HasValue)
			{
				@base = Color.white;
			}
			switch (tipo)
			{
			case TipoDeColor.None:
			case TipoDeColor.neutral:
				switch (tipoDePrenda)
				{
				case MapaDeRopa.TipoDePrenda.None:
					return Color.white;
				case MapaDeRopa.TipoDePrenda.underwearInferior:
				case MapaDeRopa.TipoDePrenda.underwearSuperior:
				case MapaDeRopa.TipoDePrenda.socks:
				case MapaDeRopa.TipoDePrenda.gloves:
					if (coloresNeutralesParaInterior.Count == 0)
					{
						return Color.white;
					}
					return coloresNeutralesParaInterior.RandomItem();
				case MapaDeRopa.TipoDePrenda.inferior:
				case MapaDeRopa.TipoDePrenda.superior:
					if (coloresNeutralesParaNormal.Count == 0)
					{
						return Color.white;
					}
					return coloresNeutralesParaNormal.RandomItem();
				case MapaDeRopa.TipoDePrenda.shoes:
					if (coloresNeutralesParaZapatos.Count == 0)
					{
						return Color.white;
					}
					return coloresNeutralesParaZapatos.RandomItem();
				case MapaDeRopa.TipoDePrenda.superiorExterior:
				case MapaDeRopa.TipoDePrenda.hat:
					if (coloresNeutralesParaExterior.Count == 0)
					{
						return Color.white;
					}
					return coloresNeutralesParaExterior.RandomItem();
				case MapaDeRopa.TipoDePrenda.swimsuit:
					if (coloresNeutralesParaInterior.Count == 0)
					{
						return Color.white;
					}
					return coloresNeutralesParaInterior.RandomItem();
				case MapaDeRopa.TipoDePrenda.glases:
					if (coloresNeutralesParaGlases.Count == 0)
					{
						return Color.black;
					}
					return coloresNeutralesParaGlases.RandomItem();
				case MapaDeRopa.TipoDePrenda.accessories:
				case MapaDeRopa.TipoDePrenda.underwearSuperiorAccessories:
				case MapaDeRopa.TipoDePrenda.underwearInferiorAccessories:
					if (coloresNeutralesParaAccesorios.Count == 0)
					{
						return Color.black;
					}
					return coloresNeutralesParaAccesorios.RandomItem();
				default:
					throw new ArgumentOutOfRangeException(tipoDePrenda.ToString());
				}
			case TipoDeColor.igual:
				return @base.Value;
			case TipoDeColor.bajoCambioDeContraste:
			{
				Color.RGBToHSV(@base.Value, out var H2, out var S2, out var V2);
				H2 = Mathf.InverseLerp(0f, 360f, Mathf.Lerp(0f, 360f, H2).Random360(20f));
				S2 = S2.Random01Lerp(0.333f);
				V2 = V2.Random01Lerp(0.333f);
				return Color.HSVToRGB(H2, S2, V2);
			}
			case TipoDeColor.altoCambioDeContraste:
			{
				Color.RGBToHSV(@base.Value, out var H, out var S, out var V);
				H = Mathf.InverseLerp(0f, 360f, Mathf.Lerp(0f, 360f, H).Random360(45f));
				S = S.Random01Lerp(0.75f);
				V = V.Random01Lerp(0.75f);
				return Color.HSVToRGB(H, S, V);
			}
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		public static void Colores(out Color superior, out Color inferior, out Color interioresSuperior, out Color interioresInferior, out Color exteriores, out Color medias, out Color zapatos, out Color glases, out Color accessorios)
		{
			TipoDeColor tipo = ObtenerTipoAleatoriamente();
			TipoDeColor tipoDeColor = ObtenerTipoAleatoriamente();
			if (tipoDeColor == TipoDeColor.altoCambioDeContraste)
			{
				tipoDeColor = TipoDeColor.bajoCambioDeContraste;
			}
			TipoDeColor tipo2 = ObtenerTipoAleatoriamente();
			TipoDeColor tipoDeColor2 = ObtenerTipoAleatoriamente();
			if (tipoDeColor2 == TipoDeColor.altoCambioDeContraste)
			{
				tipoDeColor2 = TipoDeColor.bajoCambioDeContraste;
			}
			TipoDeColor tipo3 = ObtenerTipoAleatoriamente();
			TipoDeColor tipo4 = ObtenerTipoAleatoriamente();
			TipoDeColor tipoDeColor3 = ObtenerTipoAleatoriamente();
			if (tipoDeColor3 == TipoDeColor.igual || tipoDeColor3 == TipoDeColor.bajoCambioDeContraste)
			{
				tipoDeColor3 = TipoDeColor.altoCambioDeContraste;
			}
			TipoDeColor tipoDeColor4 = ObtenerTipoAleatoriamente();
			if (tipoDeColor4 == TipoDeColor.igual || tipoDeColor4 == TipoDeColor.bajoCambioDeContraste)
			{
				tipoDeColor4 = TipoDeColor.altoCambioDeContraste;
			}
			TipoDeColor tipoDeColor5 = ObtenerTipoAleatoriamente();
			if (tipoDeColor5 == TipoDeColor.igual || tipoDeColor5 == TipoDeColor.bajoCambioDeContraste)
			{
				tipoDeColor5 = TipoDeColor.altoCambioDeContraste;
			}
			Color value = UnityEngine.Random.ColorHSV(0f, 1f, 0f, 1f, 0f, 1f, 1f, 1f);
			inferior = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.clothingHueConstraint.Apply(ObtenerColor(tipo, MapaDeRopa.TipoDePrenda.inferior, value));
			superior = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.clothingHueConstraint.Apply(ObtenerColor(tipoDeColor, MapaDeRopa.TipoDePrenda.superior, inferior));
			interioresInferior = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.underwearHueConstraint.Apply(ObtenerColor(tipo2, MapaDeRopa.TipoDePrenda.underwearInferior, value));
			interioresSuperior = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.underwearHueConstraint.Apply(ObtenerColor(tipoDeColor2, MapaDeRopa.TipoDePrenda.underwearSuperior, interioresInferior));
			exteriores = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.clothingHueConstraint.Apply(ObtenerColor(tipo3, MapaDeRopa.TipoDePrenda.superiorExterior, value));
			zapatos = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.clothingHueConstraint.Apply(ObtenerColor(tipo4, MapaDeRopa.TipoDePrenda.shoes, value));
			medias = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.clothingHueConstraint.Apply(ObtenerColor(tipoDeColor3, MapaDeRopa.TipoDePrenda.socks, value));
			glases = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.clothingHueConstraint.Apply(ObtenerColor(tipoDeColor4, MapaDeRopa.TipoDePrenda.glases, value));
			accessorios = Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.clothingHueConstraint.Apply(ObtenerColor(tipoDeColor5, MapaDeRopa.TipoDePrenda.accessories, value));
		}

		public void GenerarRandom(List<Pieza> resultado, bool incluirShoes, ItemQuality lookingFor, float lookingForPrecisionPercentage)
		{
			GenerarRandom(Sexo.femenino, m_TiposDePrendaDeConjunto, resultado, incluirShoes, lookingFor, lookingForPrecisionPercentage);
		}

		public static void GenerarRandom(Sexo paraSexo, DiccionaryEnum<TipoDeConjunto, List<MapaDeRopa.TipoDePrenda>> tiposDePrendaDeConjunto, List<Pieza> resultado, bool incluirShoes, ItemQuality lookingFor, float lookingForPrecisionPercentage)
		{
			try
			{
				KeyValuePair<int, List<MapaDeRopa.TipoDePrenda>> keyValuePair = tiposDePrendaDeConjunto.ElementAt(tiposDePrendaDeConjunto.RandomIndexConPreferenciaAlPrimero(90f));
				Colores(out var superior, out var inferior, out var interioresSuperior, out var interioresInferior, out var exteriores, out var medias, out var zapatos, out var glases, out var accessorios);
				resultado.Clear();
				bool flag = true;
				foreach (MapaDeRopa.TipoDePrenda item in keyValuePair.Value)
				{
					if (item == MapaDeRopa.TipoDePrenda.shoes && !incluirShoes)
					{
						continue;
					}
					int num = CantiadadDePrendasPorTipoDePrenda(item);
					num = UnityEngine.Random.Range(1, num + 1);
					for (int i = 0; i < num; i++)
					{
						try
						{
							if (!ObtenerMaterialIDParaTipoDePrendaV2(paraSexo, item, m_piezasAddedID, out var prendaData, ref m_materialsDataTemp, out var prendaID, lookingFor, lookingForPrecisionPercentage) || m_piezasAddedID.Contains(prendaID))
							{
								continue;
							}
							flag &= prendaData?.shoesConfig?.puedeTenerMedias ?? true;
							if (item == MapaDeRopa.TipoDePrenda.socks && !flag)
							{
								continue;
							}
							Pieza pieza = new Pieza
							{
								ropaIDString = prendaID,
								materiales = new List<SlotDeMaterialDeRopa>()
							};
							for (int j = 0; j < m_materialsDataTemp.Count; j++)
							{
								MaterialParaRopaData materialParaRopaData = m_materialsDataTemp[j];
								Color color;
								if (!materialParaRopaData.puedeTenerCustomColor)
								{
									color = Color.white;
								}
								else
								{
									switch (item)
									{
									case MapaDeRopa.TipoDePrenda.None:
										color = Color.white;
										break;
									case MapaDeRopa.TipoDePrenda.underwearInferior:
										color = interioresInferior;
										break;
									case MapaDeRopa.TipoDePrenda.underwearSuperior:
										color = interioresSuperior;
										break;
									case MapaDeRopa.TipoDePrenda.inferior:
										color = inferior;
										break;
									case MapaDeRopa.TipoDePrenda.superior:
										color = superior;
										break;
									case MapaDeRopa.TipoDePrenda.shoes:
										color = zapatos;
										break;
									case MapaDeRopa.TipoDePrenda.superiorExterior:
									case MapaDeRopa.TipoDePrenda.hat:
										color = exteriores;
										break;
									case MapaDeRopa.TipoDePrenda.swimsuit:
										color = interioresInferior;
										break;
									case MapaDeRopa.TipoDePrenda.socks:
									case MapaDeRopa.TipoDePrenda.gloves:
										color = medias;
										break;
									case MapaDeRopa.TipoDePrenda.glases:
										color = glases;
										break;
									case MapaDeRopa.TipoDePrenda.accessories:
									case MapaDeRopa.TipoDePrenda.underwearSuperiorAccessories:
									case MapaDeRopa.TipoDePrenda.underwearInferiorAccessories:
										color = accessorios;
										break;
									default:
										throw new ArgumentOutOfRangeException(item.ToString());
									}
								}
								if (materialParaRopaData.esTransparente)
								{
									color.a = UnityEngine.Random.Range(0.8f, 1f);
								}
								pieza.materiales.Add(new SlotDeMaterialDeRopa(materialParaRopaData.stringId)
								{
									añadirUnaCopia = true,
									materialSlot = j,
									color = color
								});
							}
							m_piezasAddedID.Add(pieza.ropaIDString);
							resultado.Add(pieza);
						}
						finally
						{
							m_materialsDataTemp.Clear();
						}
					}
				}
			}
			finally
			{
				m_piezasAddedID.Clear();
			}
		}

		public static Pieza GenerarPiezaDeRopa(string prendaID, List<MaterialParaRopaData> materialsData)
		{
			Pieza pieza = new Pieza
			{
				ropaIDString = prendaID,
				materiales = new List<SlotDeMaterialDeRopa>()
			};
			for (int i = 0; i < materialsData.Count; i++)
			{
				MaterialParaRopaData materialParaRopaData = materialsData[i];
				Color color;
				if (!materialParaRopaData.puedeTenerCustomColor)
				{
					color = Color.white;
				}
				else
				{
					color = UnityEngine.Random.ColorHSV();
					color.a = 1f;
				}
				if (materialParaRopaData.esTransparente)
				{
					color.a = UnityEngine.Random.Range(0.8f, 1f);
				}
				pieza.materiales.Add(new SlotDeMaterialDeRopa(materialParaRopaData.stringId)
				{
					añadirUnaCopia = true,
					materialSlot = i,
					color = color
				});
			}
			return pieza;
		}

		public static int CantiadadDePrendasPorTipoDePrenda(MapaDeRopa.TipoDePrenda tipo)
		{
			switch (tipo)
			{
			case MapaDeRopa.TipoDePrenda.None:
			case MapaDeRopa.TipoDePrenda.underwearInferior:
			case MapaDeRopa.TipoDePrenda.underwearSuperior:
			case MapaDeRopa.TipoDePrenda.inferior:
			case MapaDeRopa.TipoDePrenda.superior:
			case MapaDeRopa.TipoDePrenda.shoes:
			case MapaDeRopa.TipoDePrenda.superiorExterior:
			case MapaDeRopa.TipoDePrenda.swimsuit:
			case MapaDeRopa.TipoDePrenda.glases:
				return 1;
			case MapaDeRopa.TipoDePrenda.underwearSuperiorAccessories:
			case MapaDeRopa.TipoDePrenda.underwearInferiorAccessories:
				return 5;
			case MapaDeRopa.TipoDePrenda.accessories:
				return 5;
			case MapaDeRopa.TipoDePrenda.socks:
			case MapaDeRopa.TipoDePrenda.gloves:
			case MapaDeRopa.TipoDePrenda.hat:
				return 1;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		[Obsolete("", true)]
		public static IRopaParaAvatar ObtenerMapa()
		{
			if (AsyncSingleton<RopaParaAvatarUnificado>.IsInScene)
			{
				return AsyncSingleton<RopaParaAvatarUnificado>.instance;
			}
			return null;
		}

		public int RenderQueueAdicionDeTipoDePrenda(MapaDeRopa.TipoDePrenda tipo)
		{
			return 0;
		}

		public static bool ObtenerMaterialIDParaTipoDePrendaV2(Sexo paraSexo, MapaDeRopa.TipoDePrenda tipo, IReadOnlyCollection<string> piesasAdded, out MapaDeRopa.RopaData prendaData, ref List<MaterialParaRopaData> materialsData, out string prendaID, ItemQuality lookingFor, float lookingForPrecisionPercentage)
		{
			try
			{
				RopaParaAvatarUnificado mapaDeRopaData = AsyncSingleton<RopaParaAvatarUnificado>.instance;
				IReadOnlyList<MapaDeRopa.RopaData> readOnlyList = mapaDeRopaData.prendasPorTipo[tipo];
				m_gruposDePiezasemp.AddRange(from m in readOnlyList
					where m.paraSexo == paraSexo && mapaDeRopaData.PiezaEsMainPrenda(m.stringId) && !piesasAdded.Contains(m.stringId)
					group m by Mathf.Abs(m.itemQuality - lookingFor));
				m_gruposDePiezasemp.Shuffle();
				m_gruposDePiezasemp.Sort((IGrouping<int, MapaDeRopa.RopaData> g1, IGrouping<int, MapaDeRopa.RopaData> g2) => g1.Key.CompareTo(g2.Key));
				for (int num = 0; num < m_gruposDePiezasemp.Count; num++)
				{
					foreach (MapaDeRopa.RopaData item in m_gruposDePiezasemp[num])
					{
						if (item.probabilidadConfig.chance.ProcPorcentaje())
						{
							m_IDsTemp.Add(item.stringId);
						}
					}
				}
				if (m_IDsTemp.Count == 0)
				{
					if (readOnlyList.Count > 0 && tipo.EsEsencial(paraSexo))
					{
						MapaDeRopa.RopaData ropaData = readOnlyList.RandomItemReadOnly();
						if (ropaData != null)
						{
							m_IDsTemp.Add(ropaData.stringId);
						}
					}
					if (m_IDsTemp.Count == 0)
					{
						prendaID = null;
						prendaData = null;
						return false;
					}
				}
				prendaID = m_IDsTemp.RandomItemConPreferenciaAlPrimeroNoChaceMod(lookingForPrecisionPercentage);
				ObtenerMaterialesParaPrenda(prendaID, out prendaData, ref materialsData, lookingFor, lookingForPrecisionPercentage);
				return true;
			}
			finally
			{
				m_gruposDePiezasemp.Clear();
				m_IDsTemp.Clear();
			}
		}

		public static void ObtenerMaterialesParaPrenda(string prendaID, out MapaDeRopa.RopaData prendaData, ref List<MaterialParaRopaData> materialsData, ItemQuality lookingFor, float lookingForPrecisionPercentage)
		{
			if (materialsData == null)
			{
				materialsData = new List<MaterialParaRopaData>();
			}
			if (materialsData.Count > 0)
			{
				materialsData.Clear();
			}
			try
			{
				RopaParaAvatarUnificado ropaParaAvatarUnificado = AsyncSingleton<RopaParaAvatarUnificado>.instance;
				prendaData = ropaParaAvatarUnificado.ObtenerData(prendaID);
				string key = (string.IsNullOrWhiteSpace(prendaData.idParaMaterialesString) ? prendaID : prendaData.idParaMaterialesString);
				if (AsyncSingleton<MaterialesParaRopa>.instance.materialesDePrenda.TryGetValue(key, out var value))
				{
					m_MatTemp.AddRange(value);
				}
				if (m_MatTemp.Count <= 0)
				{
					return;
				}
				m_MatTemp.Shuffle();
				int num = Mathf.Clamp(prendaData.cantidadDeMateriales, 0, 100);
				for (int i = 0; i < num; i++)
				{
					try
					{
						foreach (MaterialParaRopaData item in m_MatTemp)
						{
							if (item.indexes.Contains(i))
							{
								m_MatDeIndexTemp.Add(item);
							}
						}
						if (m_MatDeIndexTemp.Count == 0)
						{
							materialsData.Add(null);
							continue;
						}
						if (m_MatDeIndexTemp.Count == 1)
						{
							materialsData.Add(m_MatDeIndexTemp[0]);
							continue;
						}
						m_gruposDeMaterialesTemp.AddRange(from m in m_MatDeIndexTemp
							group m by Mathf.Abs(m.itemQuality - lookingFor));
						m_gruposDeMaterialesTemp.Sort((IGrouping<int, MaterialParaRopaData> g1, IGrouping<int, MaterialParaRopaData> g2) => g1.Key.CompareTo(g2.Key));
						bool flag = false;
						int num2 = 10;
						while (!flag && num2 > 0)
						{
							num2--;
							foreach (MaterialParaRopaData item2 in m_gruposDeMaterialesTemp.RandomItemConPreferenciaAlPrimeroNoChaceMod(lookingForPrecisionPercentage))
							{
								if (item2.chanceMaterial.ProcPorcentaje())
								{
									flag = true;
									materialsData.Add(item2);
									break;
								}
							}
						}
						if (!flag && m_MatDeIndexTemp.Count > 0)
						{
							materialsData.Add(m_MatDeIndexTemp.RandomItem());
						}
					}
					finally
					{
						m_gruposDeMaterialesTemp.Clear();
						m_MatDeIndexTemp.Clear();
					}
				}
			}
			finally
			{
				m_MatTemp.Clear();
			}
		}

		[Obsolete("", true)]
		public void LoadMaterialesParaPrenda(string prendaID, List<MaterialParaRopaData> resultado)
		{
			RopaParaAvatarUnificado ropaParaAvatarUnificado = AsyncSingleton<RopaParaAvatarUnificado>.instance;
			MaterialesParaRopa materialesParaRopa = AsyncSingleton<MaterialesParaRopa>.instance;
			if (!ropaParaAvatarUnificado.Contiene(prendaID))
			{
				return;
			}
			for (int i = 0; i < materialesParaRopa.dataDeMateriales.Count; i++)
			{
				MaterialParaRopaData materialParaRopaData = materialesParaRopa.dataDeMateriales[i];
				if (materialParaRopaData.EsParaRopaId(prendaID))
				{
					resultado.Add(materialParaRopaData);
				}
			}
		}
	}
}
