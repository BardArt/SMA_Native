using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Menus.Maps
{
	[CreateAssetMenu(fileName = "PrefabRadialMenuMap", menuName = "Objetos/Activities/PrefabRadialMenuMap")]
	public class PrefabRadialMenuMap : RadialMenuMap, IRadialMenuMap
	{
		[SerializeField]
		private GameObject m_prefab;

		public GameObject prefab => m_prefab;
	}
}
