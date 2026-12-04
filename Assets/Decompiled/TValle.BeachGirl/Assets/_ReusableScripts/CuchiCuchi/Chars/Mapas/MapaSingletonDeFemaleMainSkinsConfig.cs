using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Mapas
{
	[CreateAssetMenu(fileName = "MapaSingletonDeFemaleMainSkinsConfig", menuName = "Objetos/Characters/Mapa Singleton De Main Skins Config ")]
	public class MapaSingletonDeFemaleMainSkinsConfig : MapaSingleton<MapaSingletonDeFemaleMainSkinsConfig>
	{
		[Serializable]
		public class MainSkinConfig : SkinConfig
		{
			[Serializable]
			public class LayerConfig
			{
				public bool overrideLayer;

				public int overridingLayer;
			}

			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeMainSkins), "fieldsEditor")]
			private string m_name;

			[StringSelector(typeof(MapaSingletonDeFemaleMateriales), "fieldsEditor")]
			public List<string> ignorarTessellationEn = new List<string>();

			public float phongSmoothingMod = 1f;

			public LayerConfig layerConfig = new LayerConfig();

			public bool esValido => !string.IsNullOrEmpty(m_name);

			public string ObtenerSkinName()
			{
				return MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerValorDeField(m_name);
			}
		}

		[NonSerialized]
		private List<MainSkinConfig> m_mainSkins;

		public MainSkinConfig head;

		public MainSkinConfig body;

		public MainSkinConfig scalp;

		public MainSkinConfig cejas;

		[NonSerialized]
		[Obsolete("", true)]
		public MainSkinConfig cejaR;

		[NonSerialized]
		[Obsolete("", true)]
		public MainSkinConfig cejaL;

		public MainSkinConfig ojos;

		public MainSkinConfig lengua;

		public MainSkinConfig dientes;

		public MainSkinConfig pesones;

		public MainSkinConfig xRayPelvis;

		public MainSkinConfig xRayBoca;

		public MainSkinConfig pubes;

		public List<MainSkinConfig> mainSkins
		{
			get
			{
				if (m_mainSkins == null || m_mainSkins.Count == 0)
				{
					Init();
				}
				return m_mainSkins;
			}
		}

		private void Init()
		{
			m_mainSkins = new List<MainSkinConfig>();
			Add(head);
			Add(body);
			Add(scalp);
			Add(cejas);
			Add(ojos);
			Add(lengua);
			Add(dientes);
			Add(pesones);
			Add(xRayPelvis);
			Add(xRayBoca);
			Add(pubes);
		}

		private void Add(MainSkinConfig msk)
		{
			if (msk.esValido)
			{
				m_mainSkins.Add(msk);
			}
		}

		protected override void OnJuegoLanzado()
		{
		}
	}
}
