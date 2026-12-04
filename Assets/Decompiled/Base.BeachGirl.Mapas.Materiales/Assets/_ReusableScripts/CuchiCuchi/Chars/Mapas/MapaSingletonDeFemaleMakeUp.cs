using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.TValle.Adresables.Runtime;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Mapas
{
	[CreateAssetMenu(fileName = "MapaSingletonDeFemaleMakeUp", menuName = "Objetos/Texturas/MapaSingletonDeFemaleMakeUp")]
	public sealed class MapaSingletonDeFemaleMakeUp : MapaSingleton<MapaSingletonDeFemaleMakeUp>, IAddressablesPorIndex
	{
		[Serializable]
		public class MakeUpItem
		{
			[Range(0f, 1f)]
			public float eyeShadowWeigth;

			[Range(0f, 1f)]
			public float cheeksWeigth;

			public AssetReference assetReference;
		}

		[Header("No modificar orden ni reducir tamaño a no ser q sea necesario, se pueden añadir items, pero al final de la lista")]
		[SerializeField]
		private List<MakeUpItem> m_AdressV2 = new List<MakeUpItem>();

		public int Count => m_AdressV2.Count;

		public IReadOnlyList<MakeUpItem> makeUps => m_AdressV2;

		protected override void OnJuegoLanzado()
		{
		}

		public AssetReference Obtener(int index)
		{
			if (!m_AdressV2.ContieneIndex(index))
			{
				throw new InvalidOperationException();
			}
			return m_AdressV2[index].assetReference;
		}

		public static void Load(string rendererName, IReadOnlyList<string> materialsNames, Animator anim, Texture textura, IList<int> fields, ICollection<string> ignorarMateriales = null)
		{
			TextureFieldMaterialLoader.LoadOnFemale(rendererName, materialsNames, anim, textura, fields, ignorarMateriales);
		}
	}
}
