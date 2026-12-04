using System;
using UnityEngine;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Rangos
{
	public static class DiccionarioDeRangosDeColores
	{
		[Serializable]
		public class RangosDecolor
		{
			[Range(-360f, 360f)]
			public float minHue;

			[Range(-360f, 360f)]
			public float maxHue = 360f;

			[Range(0f, 100f)]
			public float minSaturation;

			[Range(0f, 100f)]
			public float maxSaturation = 100f;

			[Range(0f, 100f)]
			public float minBrightness;

			[Range(0f, 100f)]
			public float maxBrightness = 100f;

			[Range(0f, 100f)]
			public float minAlpha;

			[Range(0f, 100f)]
			public float maxAlpha = 100f;
		}

		public static RangosDecolor pubes = new RangosDecolor
		{
			minHue = 0f,
			maxHue = 360f,
			minSaturation = 0f,
			maxSaturation = 100f,
			minBrightness = 0f,
			maxBrightness = 100f,
			minAlpha = 100f,
			maxAlpha = 100f
		};
	}
}
