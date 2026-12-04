using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Textos.Mapa
{
	[CreateAssetMenu(fileName = "MapaDeSinonimos", menuName = "Objetos/Textos/Mapa De Sinonimos")]
	public class MapaDeSinonimos : ScriptableObject
	{
		public List<Sinonimos> sinonimos = new List<Sinonimos>();

		private void Awake()
		{
			Debug.Log("MapaDeSinonimos Awake");
		}
	}
}
