using System;
using UnityEngine;

namespace Assets.Base.BeachGirl.Mapas.Runtime
{
	[CreateAssetMenu(fileName = "MapaDeContraccionDeHole8", menuName = "Objetos/Mapas/Desgaste Maps/Mapa De Contraccion De Hole")]
	public class MapaDeContraccionDeHole8 : ScriptableObject
	{
		[Serializable]
		public class Point
		{
			[Range(0f, 2f)]
			public float contraccionDistanceMod = 1f;

			public Vector3 direction;
		}

		public Point _12 = new Point();

		public Point _1030 = new Point();

		public Point _130 = new Point();

		public Point _9 = new Point();

		public Point _3 = new Point();

		public Point _730 = new Point();

		public Point _430 = new Point();

		public Point _6 = new Point();

		public void Normalize()
		{
			_12.direction = _12.direction.normalized;
			_1030.direction = _1030.direction.normalized;
			_130.direction = _130.direction.normalized;
			_9.direction = _9.direction.normalized;
			_3.direction = _3.direction.normalized;
			_730.direction = _730.direction.normalized;
			_430.direction = _430.direction.normalized;
			_6.direction = _6.direction.normalized;
		}
	}
}
