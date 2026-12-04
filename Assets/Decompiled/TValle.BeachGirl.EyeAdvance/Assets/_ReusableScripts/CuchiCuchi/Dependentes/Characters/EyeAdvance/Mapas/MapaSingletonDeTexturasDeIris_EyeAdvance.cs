using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.EyeAdvance.Mapas
{
	[CreateAssetMenu(fileName = "MapaSingletonDeTexturasDeIris", menuName = "Objetos/Eye Advance/Mapa Singleton De Texturas De Iris")]
	public class MapaSingletonDeTexturasDeIris_EyeAdvance : MapaSingleton<MapaSingletonDeTexturasDeIris_EyeAdvance>
	{
		[SerializeField]
		private List<AssetReference> m_addresses = new List<AssetReference>();

		public IReadOnlyList<AssetReference> addresses => m_addresses;

		protected override void OnJuegoLanzado()
		{
			for (int i = 0; i < m_addresses.Count; i++)
			{
				if (m_addresses[i] == null)
				{
					Debug.LogError("Missing reference in index: " + i, this);
				}
			}
		}
	}
}
