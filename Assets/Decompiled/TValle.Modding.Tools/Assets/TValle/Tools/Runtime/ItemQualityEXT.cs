using System;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime
{
	public static class ItemQualityEXT
	{
		public static ItemQuality LerpToItemQuality(this float t)
		{
			return (ItemQuality)Mathf.RoundToInt(Lerp(1f, 7f, 13f, t));
		}

		public static int Polarize(this ItemQuality itemQuality)
		{
			return (int)(itemQuality - 7);
		}

		private static float Lerp(float a, float middle, float b, float t)
		{
			t = Mathf.Clamp01(t);
			if (t == 0.5f)
			{
				return middle;
			}
			if (t > 0.5f)
			{
				return Mathf.Lerp(middle, b, Mathf.InverseLerp(0.5f, 1f, t));
			}
			if (t < 0.5f)
			{
				return Mathf.Lerp(a, middle, Mathf.InverseLerp(0f, 0.5f, t));
			}
			throw new ArgumentOutOfRangeException();
		}
	}
}
