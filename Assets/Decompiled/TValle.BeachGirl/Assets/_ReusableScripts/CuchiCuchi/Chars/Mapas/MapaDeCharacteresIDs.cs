using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Mapas
{
	[CreateAssetMenu(fileName = "MapaDeCharacteresIDs", menuName = "Objetos/Characters/Mapas/Mapa De Characteres IDs")]
	public class MapaDeCharacteresIDs : AplicableScriptable
	{
		[Serializable]
		public class Par
		{
			public string nombre;

			public int ID;
		}

		[SerializeField]
		private List<Par> m_characteres = new List<Par>();

		public IReadOnlyList<Par> lista => m_characteres;
	}
}
