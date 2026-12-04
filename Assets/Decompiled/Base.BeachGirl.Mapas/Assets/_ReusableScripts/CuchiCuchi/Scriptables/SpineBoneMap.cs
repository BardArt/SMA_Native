using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scriptables
{
	[CreateAssetMenu(fileName = "SpineBoneMap", menuName = "Objetos/Mapas/Mapa de bones de female Spine")]
	public class SpineBoneMap : BoneMap
	{
		[Serializable]
		public class Chain
		{
			[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
			public string bone1;

			[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
			public string bone2;

			[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
			public string bone3;
		}

		public Chain cuello = new Chain();

		public Chain columna = new Chain();
	}
}
