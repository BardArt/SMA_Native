using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[Serializable]
	public class Suavizacion
	{
		[NonSerialized]
		[Obsolete("", true)]
		public float distanciaMaximaMod;

		[Range(0f, 1f)]
		public float penetracionDeParteWParaMaxValores = 0.99f;

		[NonSerialized]
		[Obsolete("", true)]
		public float modMinimo;

		[NonSerialized]
		[Obsolete("", true)]
		public float modMinimoSiEsPunta;

		public float inPower = 2f;

		[Range(0f, 1f)]
		public float mod = 1f;
	}
}
