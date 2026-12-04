using UnityEngine;

namespace Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff
{
	public static class IFloatValuableBuffEXT
	{
		public static bool ValueIsValid(this IFloatValuableBuff valuable)
		{
			return float.IsFinite(valuable.buffValue);
		}

		public static int CalcAddingValuePriority(this IFloatValuableBuff valuable, float worstSubs, float bestAdds)
		{
			return CalcValuePriority(valuable.buffValue, worstSubs, bestAdds);
		}

		public static int CalcMultiplyValuePriority(this IFloatValuableBuff valuable, float worstPercent, float bestPercent)
		{
			return CalcValuePriority((valuable.buffValue - 1f) * 100f, worstPercent, bestPercent);
		}

		private static int CalcValuePriority(float value, float worst, float best, float @default = 0f)
		{
			return InverseLerp(worst, @default, best, value).LerpToItemQuality().Polarize();
		}

		private static float InverseLerp(float min, float middle, float max, float value)
		{
			bool num = min > max;
			if (num)
			{
				float num2 = min;
				min = max;
				max = num2;
			}
			float num3 = ((value > middle) ? Mathf.Lerp(0.5f, 1f, Mathf.InverseLerp(middle, max, value)) : ((!(value < middle)) ? 0.5f : Mathf.Lerp(0f, 0.5f, Mathf.InverseLerp(min, middle, value))));
			if (num)
			{
				num3 = 1f - num3;
			}
			return num3;
		}
	}
}
