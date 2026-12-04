using System;
using UnityEngine;

namespace TValleCustomClases
{
	public static class ProyectilLaunchCalcule
	{
		public static float g => 0f - Physics.gravity.y;

		public static bool Calculate(float velocity, Vector3 direction, ProyectilLaunchMode launchType, out ProyectilLaunchCalculeResult result)
		{
			float num = Range(direction);
			float y = direction.y;
			float angle;
			bool launchAngle = GetLaunchAngle(num, velocity, y, launchType, out angle);
			result = default(ProyectilLaunchCalculeResult);
			result.altitude = y;
			result.range = num;
			result.initialVelocity = velocity;
			if (launchAngle)
			{
				result.launchAngle = angle;
				return launchAngle;
			}
			result.launchAngle = 45f;
			return launchAngle;
		}

		public static bool Calculate(float velocity, Vector3 direction, ProyectilLaunchMode launchType, out float launchAngle)
		{
			float r = Range(direction);
			float y = direction.y;
			return GetLaunchAngle(r, velocity, y, launchType, out launchAngle);
		}

		public static float Range(Vector3 targetDirection)
		{
			return Mathf.Sqrt(targetDirection.z * targetDirection.z + targetDirection.x * targetDirection.x);
		}

		public static bool GetLaunchAngle(float r, float v, float a, ProyectilLaunchMode LaunchAngle, out float angle)
		{
			float num = g;
			angle = 0f;
			float num2 = num * r;
			float num3 = v * v;
			float num4 = num2 * r;
			float num5 = 2f * a * v * v;
			float num6 = num3 * v * v - num * (num4 + num5);
			if (num6 < 0f)
			{
				return false;
			}
			switch (LaunchAngle)
			{
			case ProyectilLaunchMode.low:
				angle = Mathf.Atan((num3 - Mathf.Sqrt(num6)) / num2) / (MathF.PI / 180f);
				break;
			case ProyectilLaunchMode.hi:
				angle = Mathf.Atan((num3 + Mathf.Sqrt(num6)) / num2) / (MathF.PI / 180f);
				break;
			}
			return true;
		}
	}
}
