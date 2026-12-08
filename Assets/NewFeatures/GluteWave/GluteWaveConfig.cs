using UnityEngine;

namespace Assets.NewFeatures.GluteWave
{
	public static class GluteWaveConfig
	{
		public static bool Enabled = true;

		public static float Strength = 0.4f;

		public static float Coupling = 90f;

		public static float Damping = 1f;

		public static float MaxDisplacement = 0.035f;

		public static float VelocitySmooth = 0.06f;

		public static bool ContactEnabled = true;

		public static float ContactStrength = 2f;

		public static float ContactBulge = 1.5f;

		public static float ContactRadius = 0.12f;

		public static bool ContactForceDriven = true;

		public static float ContactHalfForce = 10f;

		public static float ContactHold = 0.35f;

		public static float ContactImpact = 8f;

		public static float YSoftGain = 0.05f;

		public static float YLowGain = 0.12f;

		public static float YMidGain = 0.2f;

		public static float YFullSpeed = 4f;

		public static float GainForYSpeed(float speed)
		{
			if (speed < 0f || float.IsNaN(speed) || float.IsInfinity(speed))
			{
				return 1f;
			}
			float num = Mathf.Clamp01(YSoftGain);
			float num2 = Mathf.Clamp(YLowGain, num, 1f);
			float num3 = Mathf.Clamp(YMidGain, num2, 1f);
			if (speed <= 1f)
			{
				return num;
			}
			if (speed <= 2f)
			{
				return Mathf.SmoothStep(num, num2, Mathf.Clamp01(speed - 1f));
			}
			if (speed <= 2.3f)
			{
				return Mathf.SmoothStep(num2, num3, Mathf.Clamp01((speed - 2f) / 0.3f));
			}
			float b = Mathf.Max(2.4f, YFullSpeed);
			return Mathf.SmoothStep(num3, 1f, Mathf.InverseLerp(2.3f, b, speed));
		}
	}
}
