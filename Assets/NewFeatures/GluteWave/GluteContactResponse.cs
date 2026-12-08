using UnityEngine;

namespace Assets.NewFeatures.GluteWave
{
	public sealed class GluteContactResponse
	{
		private float dentVel;

		private float bulgeVel;

		public float Dent { get; private set; }

		public float Bulge { get; private set; }

		public void Reset()
		{
			Dent = 0f;
			Bulge = 0f;
			dentVel = 0f;
			bulgeVel = 0f;
		}

		public void ApplyImpulse(float velocity)
		{
			if (!float.IsNaN(velocity) && !float.IsInfinity(velocity))
			{
				dentVel = Mathf.Clamp(dentVel + Mathf.Max(0f, velocity), -2f, 2f);
			}
		}

		public static float CompressionFromForce(float forceNewtons, float halfForce, float strength)
		{
			if (float.IsNaN(forceNewtons) || float.IsInfinity(forceNewtons))
			{
				return 0f;
			}
			float num = Mathf.Max(0f, forceNewtons);
			float num2 = Mathf.Clamp(strength, 0f, 2f);
			float num3 = num2 * num;
			return 0.02f * num3 / (Mathf.Max(0.1f, halfForce) + num3);
		}

		public void Step(float targetDent, float dt, float bulgeRatio)
		{
			if (dt <= 0f)
			{
				return;
			}
			if (dt > 0.25f)
			{
				Reset();
				return;
			}
			float num = Mathf.Clamp(targetDent, 0f, 0.04f);
			float num2 = Mathf.Clamp(bulgeRatio, 0f, 2f);
			int num3 = Mathf.CeilToInt(dt * 240f);
			float num4 = dt / (float)num3;
			float num5 = Dent;
			float num6 = dentVel;
			float num7 = Bulge;
			float num8 = bulgeVel;
			for (int i = 0; i < num3; i++)
			{
				float num9 = (num - num5) * 900f - num6 * 60f;
				num6 += num9 * num4;
				num5 = Mathf.Clamp(num5 + num6 * num4, 0f, 0.04f);
				if ((num5 >= 0.04f && num6 > 0f) || (num5 <= 0f && num6 < 0f))
				{
					num6 = 0f;
				}
				float num10 = (num2 * num5 - num7) * 144f - num8 * 12f;
				num8 += num10 * num4;
				num7 = Mathf.Clamp(num7 + num8 * num4, -0.01f, 0.05f);
				if ((num7 >= 0.05f && num8 > 0f) || (num7 <= -0.01f && num8 < 0f))
				{
					num8 = 0f;
				}
			}
			Dent = num5;
			dentVel = num6;
			Bulge = num7;
			bulgeVel = num8;
		}
	}
}
