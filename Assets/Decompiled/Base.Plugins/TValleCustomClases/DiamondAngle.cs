using System;
using UnityEngine;

namespace TValleCustomClases
{
	public static class DiamondAngle
	{
		public static float FastAngleCalcule(Vector2 invertDirection)
		{
			return DiamondAngleToDegrees(Angle(invertDirection.x, invertDirection.y));
		}

		public static float FastAngleCalcule(float right, float up)
		{
			return DiamondAngleToDegrees(Angle(right, up));
		}

		public static float FastAngleCalculeAbsolute(Vector2 invertDirection)
		{
			return absolute(DiamondAngleToDegrees(Angle(invertDirection.x, invertDirection.y)));
		}

		public static float FastAngleCalculeAbsolute(float right, float up)
		{
			return absolute(DiamondAngleToDegrees(Angle(right, up)));
		}

		[Obsolete]
		private static float FastAngleCalcule(Vector3 invertDirection)
		{
			return absolute(DiamondAngleToDegrees(Angle((invertDirection.x + invertDirection.y) / 2f, invertDirection.z)));
		}

		public static float Angle(float right, float up)
		{
			if (right == 0f && up == 0f)
			{
				return 0f;
			}
			if (right >= 0f)
			{
				if (!(up >= 0f))
				{
					return 1f - up / (0f - up + right);
				}
				return right / (up + right);
			}
			if (!(up < 0f))
			{
				return 3f + up / (up - right);
			}
			return 2f - right / (0f - up - right);
		}

		public static float RadiansToDiamondAngle(float rad)
		{
			Vector2 vector = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
			return Angle(vector.y, vector.x);
		}

		public static float DiamondAngleToRadians(float dia)
		{
			Vector2 vector = DiamondAngleToPoint(dia);
			return Mathf.Atan2(vector.y, vector.x);
		}

		public static Vector2 DiamondAngleToPoint(float dia)
		{
			return new Vector2((dia < 2f) ? (1f - dia) : (dia - 3f), (!(dia < 3f)) ? (dia - 4f) : ((dia > 1f) ? (2f - dia) : dia));
		}

		public static float DegreesToRadians(float degrees)
		{
			return degrees * (MathF.PI / 180f);
		}

		public static float RadiansToDegrees(float radians)
		{
			return radians * 57.29578f;
		}

		public static float DiamondAngleToDegrees(float dia)
		{
			if (dia < 0f || dia > 4f)
			{
				throw new ArgumentOutOfRangeException("DiamondAngleToDegrees");
			}
			if (dia < 2f)
			{
				return dia * 180f / 2f;
			}
			return -180f + (dia - 2f) * 180f / 2f;
		}

		private static float absolute(float v)
		{
			if (v < 0f)
			{
				return v * -1f;
			}
			return v;
		}
	}
}
