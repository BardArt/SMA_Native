using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Plugins.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime;
using SmaLanguage = Assets.TValle.Tools.Runtime.Language;
using Assets.TValle.Tools.Runtime.Moddding;
using Assets.TValle.Tools.Runtime.Moddding.Clothing.Maps;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Miscellaneous;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public static class ClothingModsLoader
	{
		private class ResourceLocationComparer : IEqualityComparer<IResourceLocation>
		{
			public bool Equals(IResourceLocation x, IResourceLocation y)
			{
				return x.InternalId == y.InternalId;
			}

			public int GetHashCode(IResourceLocation obj)
			{
				return obj.InternalId.GetHashCode();
			}
		}

		public static IEnumerator LoadModsRutine(Action<ClothingItemMap[], MaterialMap[], MapaDeRopa, MapaDeMaterialesParaRopa> onCompleted)
		{
			string[] catalogosExitentesPaths = ArchivosEnDisco.GetCatalogosExitentesPaths(GameFolders.Tipo.moddingRopa);
			IEnumerator[] array = new IEnumerator[catalogosExitentesPaths.Length];
			List<IResourceLocator> locatorsResult = new List<IResourceLocator>();
			for (int i = 0; i < catalogosExitentesPaths.Length; i++)
			{
				array[i] = LoadCatalogRutine(catalogosExitentesPaths[i], OnFailCatalog, null, locatorsResult);
			}
			yield return ArchivosEnDisco.AsyncLoader(OnCatalogError, OnCatalogComplete, catalogosExitentesPaths, array);
			HashSet<IResourceLocation> hashSet = new HashSet<IResourceLocation>(new ResourceLocationComparer());
			HashSet<IResourceLocation> hashSet2 = new HashSet<IResourceLocation>(new ResourceLocationComparer());
			foreach (IResourceLocator item in locatorsResult)
			{
				foreach (object key in item.Keys)
				{
					if (item.Locate(key, typeof(ClothingItemMap), out var locations))
					{
						hashSet.UnionWith(locations);
					}
					if (item.Locate(key, typeof(MaterialMap), out var locations2))
					{
						hashSet2.UnionWith(locations2);
					}
				}
			}
			IResourceLocation[] locationsClothingItemMaps = hashSet.ToArray();
			IResourceLocation[] locationsMaterialMaps = hashSet2.ToArray();
			ClothingItemMap[] ClothingItemMaps = new ClothingItemMap[locationsClothingItemMaps.Length];
			MaterialMap[] MaterialMaps = new MaterialMap[locationsMaterialMaps.Length];
			IEnumerator[] array2 = new IEnumerator[locationsClothingItemMaps.Length];
			for (int j = 0; j < locationsClothingItemMaps.Length; j++)
			{
				array2[j] = LoadMapRutine(locationsClothingItemMaps[j], OnFailMap, j, ClothingItemMaps);
			}
			IEnumerator[] locationsMaterialMapsLoaders = new IEnumerator[locationsMaterialMaps.Length];
			for (int k = 0; k < locationsMaterialMaps.Length; k++)
			{
				locationsMaterialMapsLoaders[k] = LoadMapRutine(locationsMaterialMaps[k], OnFailMap, k, MaterialMaps);
			}
			yield return ArchivosEnDisco.AsyncLoader(OnMapError, OnMapComplete, locationsClothingItemMaps, array2);
			yield return ArchivosEnDisco.AsyncLoader(OnMapError, OnMapComplete, locationsMaterialMaps, locationsMaterialMapsLoaders);
			IEnumerable<ClothingItemMap> source = ClothingItemMaps.Where(delegate(ClothingItemMap m)
			{
				if (!m.TryInitID())
				{
					int num2 = ClothingItemMaps.IndexOf(m);
					Singleton<ModalWindow>.instance.AcumularErrores("ClothingItem: " + locationsClothingItemMaps[num2].InternalId + ", does not have a valid id");
					Debug.LogError("material in index " + num2 + " of garment id: " + locationsClothingItemMaps[num2].InternalId + ", does not have a valid id");
					return false;
				}
				return true;
			});
			MaterialMaps.ForEach(delegate(MaterialMap m)
			{
				m.TryInitID();
			});
			IEnumerable<IGrouping<string, ClothingItemMap>> enumerable = from m in source
				group m by m.id;
			enumerable.ForEach(delegate(IGrouping<string, ClothingItemMap> g)
			{
				if (g.Count() > 1)
				{
					Singleton<ModalWindow>.instance.AcumularErrores("ClothingItems contains duplicated IDs: " + g.First().id);
					Debug.LogError("ClothingItems contains duplicated IDs: " + g.First().id);
				}
			});
			(from m in MaterialMaps
				group m by m.id).ForEach(delegate(IGrouping<string, MaterialMap> g)
			{
				if (!string.IsNullOrWhiteSpace(g.First().id) && g.Count() > 1)
				{
					Singleton<ModalWindow>.instance.AcumularErrores("MaterialMaps contains duplicated IDs: " + g.First().id);
					Debug.LogError("MaterialMaps contains duplicated IDs: " + g.First().id);
				}
			});
			List<ClothingItemMap> desordenados = enumerable.Select((IGrouping<string, ClothingItemMap> g) => g.First()).ToList();
			OrganizarDePadresAHijos(ref desordenados, out var padresDeIndex);
			Dictionary<string, MapaDeRopa.RopaData> dictionary = new Dictionary<string, MapaDeRopa.RopaData>();
			Dictionary<string, MaterialParaRopaData> dictionary2 = new Dictionary<string, MaterialParaRopaData>();
			for (int num = 0; num < desordenados.Count; num++)
			{
				ClothingItemMap map = desordenados[num];
				ClothingItemMap clothingItemMap = padresDeIndex[num];
				MapaDeRopa.RopaData padre = ((clothingItemMap != null) ? dictionary.GetValueOrDefault(clothingItemMap.id) : null);
				Parce(map, padre, dictionary2, dictionary);
			}
			MapaDeRopa mapaDeRopa = ScriptableObject.CreateInstance<MapaDeRopa>();
			mapaDeRopa.piezas.AddRange(dictionary.Values);
			MapaDeMaterialesParaRopa mapaDeMaterialesParaRopa = ScriptableObject.CreateInstance<MapaDeMaterialesParaRopa>();
			mapaDeMaterialesParaRopa.materiales.AddRange(dictionary2.Values);
			onCompleted?.Invoke(ClothingItemMaps, MaterialMaps, mapaDeRopa, mapaDeMaterialesParaRopa);
		}

		public static IEnumerator LoadModsRutineV2(Action<ClothingItemMap[], MaterialMap[], MapaDeRopa, MapaDeMaterialesParaRopa> onCompleted)
		{
			string[] catalogosExitentesPaths = ArchivosEnDisco.GetCatalogosExitentesPaths(GameFolders.Tipo.moddingRopa);
			List<IResourceLocator> locatorsResult = new List<IResourceLocator>();
			yield return ArchivosEnDisco.LoadCatalogsParallel(OnCatalogError, OnCatalogComplete, catalogosExitentesPaths, locatorsResult);
			HashSet<IResourceLocation> hashSet = new HashSet<IResourceLocation>(new ResourceLocationComparer());
			HashSet<IResourceLocation> locationsMaterialMapsSet = new HashSet<IResourceLocation>(new ResourceLocationComparer());
			foreach (IResourceLocator item in locatorsResult)
			{
				foreach (object key in item.Keys)
				{
					if (item.Locate(key, typeof(ClothingItemMap), out var locations))
					{
						hashSet.UnionWith(locations);
					}
					if (item.Locate(key, typeof(MaterialMap), out var locations2))
					{
						locationsMaterialMapsSet.UnionWith(locations2);
					}
				}
			}
			IResourceLocation[] locationsClothingItemMaps = hashSet.ToArray();
			ClothingItemMap[] ClothingItemMaps = new ClothingItemMap[locationsClothingItemMaps.Length];
			yield return ArchivosEnDisco.Load(locationsClothingItemMaps, ClothingItemMaps, OnFailMap, OnMapComplete);
			IResourceLocation[] array = locationsMaterialMapsSet.ToArray();
			MaterialMap[] MaterialMaps = new MaterialMap[array.Length];
			yield return ArchivosEnDisco.Load(array, MaterialMaps, OnFailMap, OnMapComplete);
			IEnumerable<ClothingItemMap> source = ClothingItemMaps.Where(delegate(ClothingItemMap m)
			{
				if (!m.TryInitID())
				{
					int num2 = ClothingItemMaps.IndexOf(m);
					Singleton<ModalWindow>.instance.AcumularErrores("ClothingItem: " + locationsClothingItemMaps[num2].InternalId + ", does not have a valid id");
					Debug.LogError("material in index " + num2 + " of garment id: " + locationsClothingItemMaps[num2].InternalId + ", does not have a valid id");
					return false;
				}
				return true;
			});
			MaterialMaps.ForEach(delegate(MaterialMap m)
			{
				m.TryInitID();
			});
			IEnumerable<IGrouping<string, ClothingItemMap>> enumerable = from m in source
				group m by m.id;
			enumerable.ForEach(delegate(IGrouping<string, ClothingItemMap> g)
			{
				if (g.Count() > 1)
				{
					Singleton<ModalWindow>.instance.AcumularErrores("ClothingItems contains duplicated IDs: " + g.First().id);
					Debug.LogError("ClothingItems contains duplicated IDs: " + g.First().id);
				}
			});
			(from m in MaterialMaps
				group m by m.id).ForEach(delegate(IGrouping<string, MaterialMap> g)
			{
				if (!string.IsNullOrWhiteSpace(g.First().id) && g.Count() > 1)
				{
					Singleton<ModalWindow>.instance.AcumularErrores("MaterialMaps contains duplicated IDs: " + g.First().id);
					Debug.LogError("MaterialMaps contains duplicated IDs: " + g.First().id);
				}
			});
			List<ClothingItemMap> desordenados = enumerable.Select((IGrouping<string, ClothingItemMap> g) => g.First()).ToList();
			OrganizarDePadresAHijos(ref desordenados, out var padresDeIndex);
			Dictionary<string, MapaDeRopa.RopaData> dictionary = new Dictionary<string, MapaDeRopa.RopaData>();
			Dictionary<string, MaterialParaRopaData> dictionary2 = new Dictionary<string, MaterialParaRopaData>();
			for (int num = 0; num < desordenados.Count; num++)
			{
				ClothingItemMap map = desordenados[num];
				ClothingItemMap clothingItemMap = padresDeIndex[num];
				MapaDeRopa.RopaData padre = ((clothingItemMap != null) ? dictionary.GetValueOrDefault(clothingItemMap.id) : null);
				Parce(map, padre, dictionary2, dictionary);
			}
			MapaDeRopa mapaDeRopa = ScriptableObject.CreateInstance<MapaDeRopa>();
			mapaDeRopa.piezas.AddRange(dictionary.Values);
			MapaDeMaterialesParaRopa mapaDeMaterialesParaRopa = ScriptableObject.CreateInstance<MapaDeMaterialesParaRopa>();
			mapaDeMaterialesParaRopa.materiales.AddRange(dictionary2.Values);
			onCompleted?.Invoke(ClothingItemMaps, MaterialMaps, mapaDeRopa, mapaDeMaterialesParaRopa);
		}

		private static IEnumerator LoadMapRutine<TMap>(IResourceLocation location, Action<IResourceLocation> onFaild, int index, IList<TMap> locatorsResult)
		{
			AsyncOperationHandle<TMap> oper = Addressables.LoadAssetAsync<TMap>(location);
			yield return oper;
			if (oper.Result == null)
			{
				onFaild?.Invoke(location);
			}
			else
			{
				locatorsResult[index] = oper.Result;
			}
		}

		private static IEnumerator LoadCatalogRutine(string catalogPath, Action<string, object> onFaild, object context, List<IResourceLocator> locatorsResult)
		{
			AsyncOperationHandle<IResourceLocator> handle = Addressables.LoadContentCatalogAsync(catalogPath, autoReleaseHandle: false);
			yield return handle;
			if (handle.Result == null)
			{
				Addressables.Release(handle);
				onFaild?.Invoke(catalogPath, context);
			}
			else
			{
				Addressables.AddResourceLocator(handle.Result);
				locatorsResult.Add(handle.Result);
				Addressables.Release(handle);
			}
		}

		private static void OnFailMap(IResourceLocation location)
		{
			Debug.LogError("Failed to modding Map : " + location.InternalId);
			Singleton<ModalWindow>.instance.AcumularErrores("Failed to modding Map : " + location.InternalId);
		}

		private static void OnMapError(object context, int index, Exception e)
		{
			IList<IResourceLocation> list = (IList<IResourceLocation>)context;
			Debug.LogError("Error loadding modding Map: " + list[index].InternalId + " -> " + e.Message);
			Singleton<ModalWindow>.instance.AcumularErrores("Error loadding modding Map: " + list[index].InternalId + " -> " + e.Message);
		}

		private static void OnMapComplete(object context, int index, Exception e)
		{
			IList<IResourceLocation> list = (IList<IResourceLocation>)context;
			Debug.Log("Mod map: " + list[index].InternalId + " was loaded");
		}

		private static void OnFailCatalog(string path, object context)
		{
			Debug.LogError("Failed to load modding catalog: " + path);
			Singleton<ModalWindow>.instance.AcumularErrores("Failed to load modding catalog: " + path);
		}

		private static void OnCatalogError(object context, int index, Exception e)
		{
			string[] array = (string[])context;
			Debug.LogError("Error loadding modding catalog: " + array[index] + " -> " + e.Message);
			Singleton<ModalWindow>.instance.AcumularErrores("Error loadding modding catalog: " + array[index] + " -> " + e.Message);
		}

		private static void OnCatalogComplete(object context, int index, Exception e)
		{
			string[] array = (string[])context;
			Debug.Log("Mod: " + array[index] + " was loaded");
		}

		private static void OrganizarDePadresAHijos(ref List<ClothingItemMap> desordenados, out List<ClothingItemMap> padresDeIndex)
		{
			IEnumerable<ClothingItemMap> hijos = (from inte in desordenados.SelectMany((ClothingItemMap m) => m.interactionsToSubClothingItems)
				select inte.subClothingItemMap).Distinct();
			IEnumerable<ClothingItemMap> enumerable = desordenados.Where((ClothingItemMap m) => !hijos.Contains(m));
			HashSet<ClothingItemMap> hashSet = new HashSet<ClothingItemMap>(desordenados.Count);
			Dictionary<ClothingItemMap, ClothingItemMap> dictionary = new Dictionary<ClothingItemMap, ClothingItemMap>(desordenados.Count);
			foreach (ClothingItemMap item in enumerable)
			{
				if (hashSet.Add(item))
				{
					dictionary.Add(item, null);
				}
			}
			foreach (ClothingItemMap item2 in enumerable)
			{
				AddChildren(item2, hashSet, dictionary);
			}
			desordenados = new List<ClothingItemMap>();
			padresDeIndex = new List<ClothingItemMap>();
			foreach (KeyValuePair<ClothingItemMap, ClothingItemMap> item3 in dictionary)
			{
				desordenados.Add(item3.Key);
				padresDeIndex.Add(item3.Value);
			}
		}

		private static void AddChildren(ClothingItemMap map, ISet<ClothingItemMap> children, IDictionary<ClothingItemMap, ClothingItemMap> padreDechildren)
		{
			if (map.interactionsToSubClothingItems == null)
			{
				return;
			}
			for (int i = 0; i < map.interactionsToSubClothingItems.Count; i++)
			{
				ClothingItemMap subClothingItemMap = map.interactionsToSubClothingItems[i].subClothingItemMap;
				if (!(subClothingItemMap == null))
				{
					if (children.Add(subClothingItemMap))
					{
						padreDechildren.Add(subClothingItemMap, map);
					}
					AddChildren(subClothingItemMap, children, padreDechildren);
				}
			}
		}

		private static void Parce(ClothingItemMap map, MapaDeRopa.RopaData padre, Dictionary<string, MaterialParaRopaData> matsDataCreados, Dictionary<string, MapaDeRopa.RopaData> ropaDataCreados)
		{
			map.TryInitID();
			if (ropaDataCreados.ContainsKey(map.id))
			{
				Singleton<ModalWindow>.instance.AcumularErrores("Clothing mods contains duplicate ids: " + map.id);
				Debug.LogError("Clothing mods contains duplicate ids: " + map.id);
				return;
			}
			padre?.TryInitID();
			MapaDeRopa.RopaData ropaData = new MapaDeRopa.RopaData();
			ropaData.organizacion = map.organization;
			ropaData.categoria = map.category;
			ropaData.nombreCompleto = map.fullName;
			InGameName inGameName = map.inGameNames.FirstOrDefault((InGameName n) => n.language == SmaLanguage.en);
			ropaData.nombreCorto = inGameName?.name ?? ropaData.nombreCompleto;
			ropaData.version = map.version;
			ropaData.displayAutorsOnUsed = map.displayAuthorsOnUsed;
			ropaData.autores = map.authors.Select((Autor a) => new BaseGlobalUserData.Autor
			{
				name = a.name,
				URL = a.URL
			}).ToList();
			ropaData.nombreEsSingular = inGameName == null || !inGameName.isPlural;
			ropaData.nombreEsPlural = inGameName?.isPlural ?? false;
			ropaData.cantidadDeMateriales = map.materialsPerIndex.Count;
			ropaData.comoInstanciar = MapaDeRopa.RopaData.InstanceOptions.todoElPrefab;
			ropaData.tipo = null;
			ropaData.customScripts = (from c in map.customScripts
				where !string.IsNullOrEmpty(c.assemblyQualifiedName)
				select new MapaDeRopa.RopaData.CustomScript
				{
					assemblyQualifiedName = c.assemblyQualifiedName
				}).ToList();
			ropaData.idParaMaterialesString = ((map.materialsPerIndex.Count > 0) ? null : padre?.stringId);
			ropaData.semenDistanceCastAdd = map.semenDistanceCastAdd;
			ropaData.prefabAddress = map.address;
			ropaData.armatureAddress = map.customArmatureAddress;
			ropaData.skinsToColliders = map.customColliders.Select((ClothingItemMap.CustomCollider c) => new MapaDeRopa.RopaData.SkinCollider
			{
				tipoDeMontura = (MapaDeRopa.RopaData.SkinCollider.TipoDeMontura)c.animationArmature,
				rendererAddress = c.address
			}).ToList();
			ropaData.layer = (RopaLayer)map.layer;
			ropaData.itemQuality = (Assets.Base.Plugins.Runtime.ItemQuality)map.itemQuality;
			ropaData.itemQuality = ((ropaData.itemQuality == Assets.Base.Plugins.Runtime.ItemQuality.None) ? Assets.Base.Plugins.Runtime.ItemQuality.Epic : ropaData.itemQuality);
			ropaData.posicion = (RopaPosicion)map.selfUndressingPosition;
			ropaData.cubreFlag = (RopaCubre)map.covers;
			ropaData.paraSexo = (Sexo)map.sex;
			ropaData.tipoDePrenda = (MapaDeRopa.TipoDePrenda)map.type;
			ropaData.interacciones = map.interactionsToSubClothingItems.Select(delegate(ClothingItemMap.Interaction sub)
			{
				sub.subClothingItemMap.TryInitID();
				return new MapaDeRopa.RopaData.Interacciones
				{
					id = (MapaDeRopa.Interaciones)sub.animation,
					shapeName = sub.toSubClothingItemShapeName,
					subPrendaIDString = sub.subClothingItemMap.id,
					fixes = sub.corrections.Select((ClothingItemMap.Interaction.CorrectiveShapes c) => new MapaDeRopa.RopaData.Interacciones.FixShapes
					{
						inOut1x1Curve = c.inOut1x1Curve,
						shapeName = c.correctiveShapeName
					}).ToList()
				};
			}).ToList();
			ropaData.probabilidadConfig = new MapaDeRopa.RopaData.ProbabilidadConfig
			{
				chance = map.chance
			};
			ropaData.skinConfig = new SkinConfig
			{
				canBeBakedIntoACollider = map.canCollideAgainstSemen,
				canTriangleSurfaceAttachment = map.canCollideAgainstSemen,
				clonarMateriales = false,
				copiaShapesDe = new List<string> { MapaSingleton<MapaSingletonDeMainSkins>.instance.body },
				forceNoNormalRecalculation = map.forceNoNormalRecalculation,
				recalculadores = (from NormalRecalculadorBoneMap.Tipo e in Enum.GetValues(typeof(NormalRecalculadorBoneMap.Tipo))
					where e switch
					{
						NormalRecalculadorBoneMap.Tipo.None => false, 
						NormalRecalculadorBoneMap.Tipo.senoR => map.normalRecalculators.HasFlag(ClothingItemMap.NormalRecalculators.rightBreast), 
						NormalRecalculadorBoneMap.Tipo.senoL => map.normalRecalculators.HasFlag(ClothingItemMap.NormalRecalculators.leftBreast), 
						NormalRecalculadorBoneMap.Tipo.anusApertureR => map.normalRecalculators.HasFlag(ClothingItemMap.NormalRecalculators.rightAnusOpening), 
						NormalRecalculadorBoneMap.Tipo.anusApertureL => map.normalRecalculators.HasFlag(ClothingItemMap.NormalRecalculators.leftAnusOpening), 
						NormalRecalculadorBoneMap.Tipo.nalgaR => map.normalRecalculators.HasFlag(ClothingItemMap.NormalRecalculators.rightGluteus), 
						NormalRecalculadorBoneMap.Tipo.nalgaL => map.normalRecalculators.HasFlag(ClothingItemMap.NormalRecalculators.leftGluteus), 
						_ => throw new ArgumentOutOfRangeException(e.ToString()), 
					}
					select e).ToList(),
				usarTessellation = map.gameConfigsTessellation,
				usarVertExmotion = true,
				usarVertExmotionVB = true
			};
			ropaData.shoesConfig = new MapaDeRopa.RopaData.ShoesConfig
			{
				puedeTenerMedias = map.canWearStockings,
				heelHeigth = map.heelConfig.heelHeigth / 100f,
				toeHeigth = map.heelConfig.toeHeigth / 100f,
				heelPoseWeigth = map.heelConfig.heelPoseWeigth,
				toePoseWeigth = map.heelConfig.toePoseWeigth
			};
			ropaData.senosConfig = new MapaDeRopa.RopaData.SenosConfig
			{
				distanciar = map.breastConfig.distanceBetweenModifier,
				modificadorDeFirmeza = map.breastConfig.siffnessModifier,
				modificadorDeLargoDePunta = map.breastConfig.nippleProjectionModifier,
				modificadorDeShapeDePezonV2 = map.breastConfig.nippleShapeModifier
			};
			ropaData.nalgasConfig = new MapaDeRopa.RopaData.NalgasConfig
			{
				modificadorDeFirmeza = map.assConfig.siffnessModifier
			};
			ropaData.vagConfig = new MapaDeRopa.RopaData.VagConfig
			{
				estrechuraHorizontal = map.vaginaConfig.shrinker,
				estrechuraVertical = map.vaginaConfig.labiaShrinker,
				modificadorDeDesgaste = map.vaginaConfig.wearModifier
			};
			ropaData.anusConfig = new MapaDeRopa.RopaData.AnusConfig
			{
				modificadorDeDesgaste = map.anusConfig.wearModifier
			};
			ropaDataCreados.Add(map.id, ropaData);
			ParceMats(map, matsDataCreados);
		}

		private static void ParceMats(ClothingItemMap clothingMap, Dictionary<string, MaterialParaRopaData> matsDataCreados)
		{
			foreach (ClothingItemMap.MaterialData item in clothingMap.materialsPerIndex)
			{
				int materialIndex = item.materialIndex;
				foreach (MaterialMap material in item.materials)
				{
					if (!material.TryInitID() || string.IsNullOrWhiteSpace(material.id))
					{
						Singleton<ModalWindow>.instance.AcumularErrores("material in index " + materialIndex + " of ClothingItem id: " + clothingMap.id + ", does not have a valid id");
						Debug.LogError("material in index " + materialIndex + " of ClothingItem id: " + clothingMap.id + ", does not have a valid id");
						continue;
					}
					if (!matsDataCreados.TryGetValue(material.id, out var value))
					{
						value = new MaterialParaRopaData();
						value.organizacion = material.organization;
						value.categoria = material.category;
						value.nombreCompleto = material.fullName;
						InGameName inGameName = material.inGameNames.FirstOrDefault((InGameName n) => n.language == SmaLanguage.en);
						value.nombreCorto = inGameName?.name ?? value.nombreCompleto;
						value.version = material.version;
						value.displayAutorsOnUsed = material.displayAuthorsOnUsed;
						value.autores = material.authors.Select((Autor a) => new BaseGlobalUserData.Autor
						{
							name = a.name,
							URL = a.URL
						}).ToList();
						value.address = material.materialAddress;
						value.diffusionProfile = material.diffusionProfilesAddress;
						value.puedeTenerCustomColor = material.canBeCustomColor;
						value.esTransparente = material.canBeCustomOpacity;
						value.itemQuality = (Assets.Base.Plugins.Runtime.ItemQuality)material.itemQuality;
						value.itemQuality = ((value.itemQuality == Assets.Base.Plugins.Runtime.ItemQuality.None) ? Assets.Base.Plugins.Runtime.ItemQuality.Rare : value.itemQuality);
						value.chanceMaterial = material.chance;
						value.indexes.Clear();
						matsDataCreados.Add(material.id, value);
					}
					if (!value.indexes.Contains(materialIndex))
					{
						value.indexes.Add(materialIndex);
					}
					if (!string.IsNullOrWhiteSpace(clothingMap.id) && !value.paraPrendasID.Contains(clothingMap.id))
					{
						value.paraPrendasID.Add(clothingMap.id);
					}
				}
			}
		}

		public static void DestroyModdingMap(ref MapaDeRopa map)
		{
			if (!(map == null))
			{
				UnityEngine.Object.Destroy(map);
				map = null;
			}
		}

		public static void DestroyModdingMap(ref MapaDeMaterialesParaRopa map)
		{
			if (!(map == null))
			{
				UnityEngine.Object.Destroy(map);
				map = null;
			}
		}
	}
}
