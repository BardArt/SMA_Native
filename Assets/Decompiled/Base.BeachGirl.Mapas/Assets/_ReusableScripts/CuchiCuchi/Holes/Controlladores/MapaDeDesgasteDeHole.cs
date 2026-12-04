using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores
{
	[CreateAssetMenu(fileName = "MapaDeDesgasteDeHole", menuName = "Objetos/Mapas/Desgaste Maps/Mapa De Desgaste De Hole")]
	public class MapaDeDesgasteDeHole : ScriptableObject
	{
		[Serializable]
		public class Modificadores
		{
			public PointMod _12 = new PointMod();

			public PointMod _1030 = new PointMod();

			public PointMod _130 = new PointMod();

			public PointMod _9 = new PointMod();

			public PointMod _3 = new PointMod();

			public PointMod _730 = new PointMod();

			public PointMod _430 = new PointMod();

			public PointMod _6 = new PointMod();
		}

		[Serializable]
		public class PointMod
		{
			[Range(0f, 1f)]
			public float value = 1f;
		}

		public Modificadores modificadores = new Modificadores();
	}
}
