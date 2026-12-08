using UnityEngine;

namespace Assets.NewFeatures.TorsoWave
{
	public static class TorsoWaveConfig
	{
		public static bool Enabled = true;

		public static bool BreastsEnabled = true;

		public static bool BellyEnabled = true;

		public static float BreastStrength = 1.35f;

		public static float BreastLimit = 0.045f;

		public static float BreastDamping = 1f;

		public static float BellyStrength = 0.8f;

		public static float BellyLimit = 0.025f;

		public static float BellyDamping = 1.5f;

		public static float ContactImpact = 6f;

		public static float VelocitySmooth = 0.06f;

		public static float BreastWaveGain = 3f;

		public static float BellyWaveGain = 6f;

		public static Vector3 WaveDisplacement(Vector3 state, float gain, float limit)
		{
			Vector3 vector = state * Mathf.Clamp(gain, 0f, 12f);
			float num = Mathf.Clamp(limit, 0f, 0.06f);
			float sqrMagnitude = vector.sqrMagnitude;
			if (sqrMagnitude > num * num)
			{
				float num2 = Mathf.Sqrt(sqrMagnitude);
				vector = vector / num2 * num;
			}
			return vector;
		}
	}
}
