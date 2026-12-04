using System;
using UnityEngine;

namespace TValleCustomClases
{
	public static class BallisticsCalcule
	{
		private const float maxSqrTargetVelocity = 90000f;

		private const float maxTimeOfFlight = 60f;

		public static float MaxTargetVelocity => Mathf.Sqrt(90000f);

		private static float abs(float v)
		{
			if (v < 0f)
			{
				return v * -1f;
			}
			return v;
		}

		private static float timeOfFlightDirect(float velocity, float distance)
		{
			return distance / velocity;
		}

		private static float timeOfFlight(float velocity, float range, float angle)
		{
			float num = Mathf.Cos(angle * (MathF.PI / 180f));
			float num2 = velocity * num;
			return range / num2;
		}

		private static Vector3 FuturePositionDirect(float velocity, float Distance, Vector3 position, Vector3 targetVelocity)
		{
			Vector3 vector = timeOfFlightDirect(velocity, Distance) * targetVelocity;
			return position + vector;
		}

		private static Vector3 FuturePositionParabolic(float velocity, float range, float angle, Vector3 position, Vector3 targetVelocity)
		{
			angle = abs(angle);
			if (angle >= 90f)
			{
				return position;
			}
			float num = timeOfFlight(velocity, range, angle);
			if (num > 60f)
			{
				return position;
			}
			Vector3 vector = num * targetVelocity;
			return position + vector;
		}

		public static bool TryGetFuturePositionDirect(float velocity, Vector3 targetDirection, Vector3 currentTargetposition, Vector3 targetVelocity, out Vector3 futurePosition)
		{
			if (90000f < targetVelocity.sqrMagnitude || velocity <= 0f)
			{
				futurePosition = Vector3.zero;
				return false;
			}
			futurePosition = FuturePositionDirect(velocity, targetDirection.magnitude, currentTargetposition, targetVelocity);
			if (float.IsNaN(futurePosition.x) || float.IsNaN(futurePosition.y) || float.IsNaN(futurePosition.z) || float.IsPositiveInfinity(targetVelocity.sqrMagnitude))
			{
				futurePosition = Vector3.zero;
				return false;
			}
			return true;
		}

		public static bool TryGetFuturePositionParabolic(float velocity, float range, float angleLaunch, Vector3 currentTargetposition, Vector3 targetVelocity, out Vector3 futurePosition)
		{
			if (90000f < targetVelocity.sqrMagnitude || velocity <= 0f)
			{
				futurePosition = Vector3.zero;
				return false;
			}
			futurePosition = FuturePositionParabolic(velocity, range, angleLaunch, currentTargetposition, targetVelocity);
			if (float.IsNaN(futurePosition.x) || float.IsNaN(futurePosition.y) || float.IsNaN(futurePosition.z) || float.IsPositiveInfinity(targetVelocity.sqrMagnitude))
			{
				futurePosition = Vector3.zero;
				return false;
			}
			return true;
		}
	}
}
