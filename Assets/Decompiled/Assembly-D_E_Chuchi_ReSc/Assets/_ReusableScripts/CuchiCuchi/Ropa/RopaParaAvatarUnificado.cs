using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.Moddding.Clothing.Maps;
using Assets._ReusableScripts.Modding.Singletones;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	[ProveedorPiezasDeRopaID("ids", "labels")]
	public sealed class RopaParaAvatarUnificado : RopaParaAvatarBase<RopaParaAvatarUnificado>
	{
		[SerializeField]
		private bool m_loadMods = true;

		[SerializeField]
		private IntKeyStringValueDictionary m_conversorDeIDs = new IntKeyStringValueDictionary();

		[SerializeReference]
		private ModificadorDeBool m_hideLoadingPanel;

		[SerializeField]
		[ReadOnlyUI]
		private MapaDeRopa m_moddingRopaMap;

		[SerializeField]
		[ReadOnlyUI]
		private MapaDeMaterialesParaRopa m_moddingMaterialMap;

		[SerializeField]
		[ReadOnlyUI]
		private ClothingItemMap[] m_loadedClothingMaps;

		[SerializeField]
		[ReadOnlyUI]
		private MaterialMap[] m_loadedMaterialMaps;

		public string ConvertirID(int ID)
		{
			if (!m_conversorDeIDs.TryGetValue(ID, out var value))
			{
				Debug.LogWarning("no se pudo convertir id antigua: " + ID + " a id nueva");
				return null;
			}
			return value;
		}

		public void InyectMap(MapaDeRopa map)
		{
			if (map == null)
			{
				throw new ArgumentNullException("map", "map null reference.");
			}
			m_mapas.Add(map);
		}

		protected override IEnumerator PreInitData()
		{
			if (m_loadMods)
			{
				if (Singleton<LoadingPanel>.IsInScene)
				{
					m_hideLoadingPanel = Singleton<LoadingPanel>.instance.hidingModificable.ObtenerModificadorNotNull(this);
					m_hideLoadingPanel.valor.valor = false;
					Singleton<LoadingPanel>.instance.nextUserText = "Loading Mods...";
				}
				Singleton<CustomScriptsModsLoader>.TryIniciar();
				yield return ClothingModsLoader.LoadModsRutineV2(delegate(ClothingItemMap[] cmaps, MaterialMap[] mmaps, MapaDeRopa r, MapaDeMaterialesParaRopa m)
				{
					m_loadedClothingMaps = cmaps;
					m_loadedMaterialMaps = mmaps;
					m_moddingRopaMap = r;
					m_moddingMaterialMap = m;
				});
				FixCubreAndSex(m_moddingRopaMap);
				InyectMap(m_moddingRopaMap);
				AsyncSingleton<MaterialesParaRopa>.inyectableDataInstance.InyectMap(m_moddingMaterialMap);
				if (m_hideLoadingPanel != null)
				{
					m_hideLoadingPanel.valor.valor = true;
				}
			}
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			ClothingModsLoader.DestroyModdingMap(ref m_moddingRopaMap);
			ClothingModsLoader.DestroyModdingMap(ref m_moddingMaterialMap);
		}
	}
}
