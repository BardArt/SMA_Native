using UnityEngine;

namespace TValleCustomClases
{
	public class CalculeAimAngleLimits
	{
		public static float LocalVerticalAngle(Vector3 localDirectionToTarget)
		{
			float x = Mathf.Sqrt(localDirectionToTarget.z * localDirectionToTarget.z + localDirectionToTarget.x * localDirectionToTarget.x);
			float num = Mathf.Atan2(localDirectionToTarget.y, x) * 57.29578f;
			if (num > 90f)
			{
				num = 90f - (num - 90f);
			}
			else if (num < -90f)
			{
				num = -90f - (num + 90f);
			}
			return num;
		}

		public static float LocalHorizontalAngle(Vector3 localDirectionToTarget)
		{
			float num = Mathf.Atan2(localDirectionToTarget.x, localDirectionToTarget.z) * 57.29578f;
			if (num < 0f)
			{
				return num * -1f;
			}
			return num;
		}

		public static float LocalHorizontalAngleRaw(Vector3 localDirectionToTarget)
		{
			return Mathf.Atan2(localDirectionToTarget.x, localDirectionToTarget.z) * 57.29578f;
		}
	}
}
