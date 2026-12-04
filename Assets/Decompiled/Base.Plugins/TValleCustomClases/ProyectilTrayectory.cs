using System;
using UnityEngine;

namespace TValleCustomClases
{
	public static class ProyectilTrayectory
	{
		public static float GetRelativeY0(Vector3 startPosition, Vector3 targetPosition)
		{
			float y = startPosition.y;
			float y2 = targetPosition.y;
			if (y2 >= y)
			{
				return 0f;
			}
			return y - y2;
		}

		public static float HeightAtX(float xRange, float initialVelocity, float launchAngle, float g, float y0 = 0f)
		{
			float num = Mathf.Tan(launchAngle * (MathF.PI / 180f));
			float num2 = Mathf.Cos(launchAngle * (MathF.PI / 180f));
			float num3 = xRange * num;
			float num4 = g * (xRange * xRange);
			float num5 = initialVelocity * num2;
			float num6 = num5 * num5 * 2f;
			float num7 = num4 / num6;
			return y0 + num3 - num7;
		}

		public static float MaxHorizontalDistanceTraveled(float initialVelocity, float launchAngle, float g)
		{
			if (launchAngle <= 0f)
			{
				return 0f;
			}
			float num = Mathf.Sin(2f * launchAngle * (MathF.PI / 180f));
			float num2 = initialVelocity * initialVelocity;
			return num * num2 / g;
		}

		public static float MaxHorizontalDistanceTraveled(float initialVelocity, float launchAngle, float g, float y0)
		{
			float num = Mathf.Sin(launchAngle * (MathF.PI / 180f));
			float num2 = Mathf.Cos(launchAngle * (MathF.PI / 180f));
			float num3 = num * initialVelocity;
			float num4 = num2 * initialVelocity;
			float num5 = Mathf.Pow(num3, 2f);
			float num6 = 2f * g * y0;
			float num7 = Mathf.Sqrt(num5 + num6);
			float num8 = num3 + num7;
			return num4 / g * num8;
		}
	}
}
