using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scriptables
{
	[CreateAssetMenu(fileName = "LenguaBoneMap", menuName = "Mapas/Lengua Bone Map")]
	public class LenguaBoneMap : BoneMap
	{
		[Serializable]
		public class Medidas
		{
			public float baseAncho = 0.04f;

			public float baseAlto = 0.02f;

			public float medioAncho = 0.03f;

			public float medioAlto = 0.025f;

			public float puntaAncho = 0.02f;

			public float puntaAlto = 0.02f;

			public float puntaLargo = 0.02f;
		}

		public string lenguaBase;

		public string lenguaMedio;

		public string lenguaPunta;

		public Medidas medidas = new Medidas();
	}
}
