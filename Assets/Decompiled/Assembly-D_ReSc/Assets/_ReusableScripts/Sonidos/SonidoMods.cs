using System;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos
{
	[Serializable]
	public struct SonidoMods
	{
		public Vector3 posicionOffset;

		public float input;

		public float volumen;

		public float pitch;

		public static SonidoMods @default => new SonidoMods
		{
			pitch = 1f,
			input = 1f,
			volumen = 1f
		};
	}
}
