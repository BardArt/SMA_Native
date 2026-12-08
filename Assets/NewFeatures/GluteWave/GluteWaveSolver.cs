using UnityEngine;

namespace Assets.NewFeatures.GluteWave
{
	public sealed class GluteWaveSolver
	{
		public readonly Vector3[] Position = new Vector3[3];

		private readonly Vector3[] velocity = new Vector3[3];

		public int LimitHits { get; private set; }

		public void Reset()
		{
			for (int i = 0; i < 3; i++)
			{
				velocity[i] = Vector3.zero;
				Position[i] = Vector3.zero;
			}
			LimitHits = 0;
		}

		public void Step(Vector3 acceleration, float dt, float strength, float coupling, float damping, float limit)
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
			float num = Mathf.Clamp(coupling, 0f, 300f);
			float num2 = Mathf.Clamp(damping, 0.3f, 3f);
			float num3 = Mathf.Clamp(limit, 0.001f, 0.06f);
			Vector3 vector = -Vector3.ClampMagnitude(acceleration, 30f) * Mathf.Clamp(strength, 0f, 1.5f);
			int num4 = Mathf.CeilToInt(dt * 240f);
			float num5 = dt / (float)num4;
			for (int i = 0; i < num4; i++)
			{
				Vector3 vector2 = Position[0] * -400f + (Position[1] - Position[0]) * num - velocity[0] * (18f * num2) + vector * 0.18f;
				Vector3 vector3 = Position[1] * -100f + (Position[0] + Position[2] - Position[1] * 2f) * num - velocity[1] * (9f * num2) + vector;
				Vector3 vector4 = Position[2] * -50f + (Position[1] - Position[2]) * num - velocity[2] * (7f * num2);
				velocity[0] += vector2 * num5;
				velocity[1] += vector3 * num5;
				velocity[2] += vector4 * num5;
				for (int j = 0; j < 3; j++)
				{
					Position[j] += velocity[j] * num5;
					if (Position[j].sqrMagnitude > num3 * num3)
					{
						Position[j] = Vector3.ClampMagnitude(Position[j], num3);
						Vector3 normalized = Position[j].normalized;
						float num6 = Mathf.Max(0f, Vector3.Dot(velocity[j], normalized));
						velocity[j] -= normalized * num6;
						LimitHits++;
					}
				}
			}
		}

		public static Vector3 Weights(float topToBottom, float tissueWeight)
		{
			float num = Mathf.Clamp01(topToBottom) * 2f;
			float num2;
			float num3;
			float num4;
			if (num <= 1f)
			{
				float num5 = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(num));
				num2 = 1f - num5;
				num3 = num5;
				num4 = 0f;
			}
			else
			{
				float num6 = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(num - 1f));
				num2 = 0f;
				num3 = 1f - num6;
				num4 = num6;
			}
			float num7 = Mathf.Clamp01(tissueWeight);
			return new Vector3(num2 * num7, num3 * num7, num4 * num7);
		}
	}
}
