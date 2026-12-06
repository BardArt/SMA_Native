using System;
using UnityEngine;

namespace TValleCustomClases
{
	public static class LauchAngleCalcule
	{
		public enum Tipo
		{
			direct,
			parabolic
		}

		private const float minTargetVelocityToBallistics = 1f;

		private const float minTargetDistanceToBallistics = 10f;

		public static bool IsDirectLaunchPosible(Transform sight, Vector3 targetPosition, out Vector3 localLaunchDirection, out ProyectilLaunchCalculeResult resultEmulated)
		{
			resultEmulated = default(ProyectilLaunchCalculeResult);
			Vector3 vector = targetPosition - sight.position;
			localLaunchDirection = sight.InverseTransformDirection(vector);
			resultEmulated.altitude = localLaunchDirection.y;
			resultEmulated.initialVelocity = float.PositiveInfinity;
			resultEmulated.launchAngle = Mathf.Atan2(localLaunchDirection.y, localLaunchDirection.z) * 57.29578f;
			resultEmulated.range = ProyectilLaunchCalcule.Range(vector);
			return true;
		}

		public static bool IsParabolicLaunchPosible(Transform sight, Vector3 targetPosition, ProyectilLaunchMode mode, float initialVelocity, out Vector3 localLaunchDirection, out ProyectilLaunchCalculeResult proyectilLaunchCalculeResult)
		{
			localLaunchDirection = default(Vector3);
			proyectilLaunchCalculeResult = default(ProyectilLaunchCalculeResult);
			if (initialVelocity <= 0f)
			{
				return false;
			}
			Vector3 vector = targetPosition - sight.position;
			if (ProyectilLaunchCalcule.Calculate(initialVelocity, vector, mode, out proyectilLaunchCalculeResult))
			{
				Vector3 direction = CalculeLaunchDir(vector, proyectilLaunchCalculeResult.launchAngle);
				localLaunchDirection = sight.InverseTransformDirection(direction);
				return true;
			}
			return false;
		}

		public static bool IsDirectBallisticLaunchPosible(Transform sight, Rigidbody target, Transform targetTransform, Rigidbody launcher, float initialVelocity, out Vector3 worldTargetFuturePosition, out Vector3 localLaunchDirection, out ProyectilLaunchCalculeResult resultEmulated)
		{
			worldTargetFuturePosition = target.position;
			localLaunchDirection = default(Vector3);
			resultEmulated = default(ProyectilLaunchCalculeResult);
			if (initialVelocity <= 0f)
			{
				return false;
			}
			if (targetTransform == null)
			{
				return false;
			}
			if (!IsBallisticsPosibleDirect(target, targetTransform, sight, initialVelocity, out var futurePosition, launcher))
			{
				return false;
			}
			Vector3 vector = futurePosition - sight.position;
			worldTargetFuturePosition = futurePosition;
			localLaunchDirection = sight.InverseTransformDirection(vector);
			resultEmulated.altitude = localLaunchDirection.y;
			resultEmulated.initialVelocity = initialVelocity;
			resultEmulated.launchAngle = Mathf.Atan2(localLaunchDirection.y, localLaunchDirection.z) * 57.29578f;
			resultEmulated.range = ProyectilLaunchCalcule.Range(vector);
			return true;
		}

		public static bool IsParabolicBallisticLaunchPosible(Transform sight, Rigidbody target, Transform targetTransform, Rigidbody launcher, ProyectilLaunchMode mode, float initialVelocity, out Vector3 worldTargetFuturePosition, out Vector3 localLaunchDirection, out ProyectilLaunchCalculeResult proyectilLaunchCalculeResult)
		{
			worldTargetFuturePosition = target.position;
			localLaunchDirection = default(Vector3);
			proyectilLaunchCalculeResult = default(ProyectilLaunchCalculeResult);
			if (initialVelocity <= 0f)
			{
				return false;
			}
			if (targetTransform == null)
			{
				return false;
			}
			if (!IsBallisticsPosibleParabolic(target, targetTransform, sight, initialVelocity, out var futurePosition, launcher, mode))
			{
				return false;
			}
			worldTargetFuturePosition = futurePosition;
			Vector3 vector = futurePosition - sight.position;
			if (ProyectilLaunchCalcule.Calculate(initialVelocity, vector, mode, out proyectilLaunchCalculeResult))
			{
				Vector3 direction = CalculeLaunchDir(vector, proyectilLaunchCalculeResult.launchAngle);
				localLaunchDirection = sight.InverseTransformDirection(direction);
				return true;
			}
			return false;
		}

		public static float GetXAngle(Vector3 LocalTargetDirection)
		{
			LocalTargetDirection.y = 0f;
			return Vector3.Angle(Vector3.forward, LocalTargetDirection) * GetHpolarity(LocalTargetDirection);
		}

		public static float GetYAngle(Vector3 LocalTargetDirection)
		{
			LocalTargetDirection.x = 0f;
			return Vector3.Angle(Vector3.forward, LocalTargetDirection) * GetVpolarity(LocalTargetDirection);
		}

		private static float GetVpolarity(Vector3 invertDir)
		{
			if (invertDir.y >= 0f)
			{
				return -1f;
			}
			return 1f;
		}

		private static float GetHpolarity(Vector3 invertDir)
		{
			if (invertDir.x >= 0f)
			{
				return 1f;
			}
			return -1f;
		}

		public static float GetCurrentSightAngle(Vector3 SightForward)
		{
			Vector3 vector = SightForward;
			vector.y = 0f;
			return Vector3.Angle(vector, SightForward) * (float)((SightForward.y > 0f) ? 1 : (-1));
		}

		[Obsolete("if direct launch, the angle is not needed ")]
		private static float GetAngleDirectLaunch(Vector3 TargetDirecction)
		{
			Vector3 vector = TargetDirecction;
			vector.y = 0f;
			return Vector3.Angle(vector, TargetDirecction) * (float)((TargetDirecction.y > 0f) ? 1 : (-1));
		}

		private static bool IsBallisticsPosibleDirect(Rigidbody target, Transform targetTransform, Transform sight, float proyectilInitialVelocity, out Vector3 futurePosition, Rigidbody launcher)
		{
			if (proyectilInitialVelocity <= 0f)
			{
				throw new InvalidOperationException();
			}
			if (target == null && launcher == null)
			{
				throw new ArgumentNullException();
			}
			Vector3 vector = (futurePosition = targetTransform.position);
			Vector3 velocity = target.linearVelocity;
			velocity -= launcher.linearVelocity;
			Vector3 targetDirection = vector - sight.position;
			if (velocity.sqrMagnitude < 1f && targetDirection.sqrMagnitude < 100f)
			{
				futurePosition = vector;
				return true;
			}
			if (BallisticsCalcule.TryGetFuturePositionDirect(proyectilInitialVelocity, targetDirection, vector, velocity, out futurePosition))
			{
				return true;
			}
			return false;
		}

		private static bool IsBallisticsPosibleParabolic(Rigidbody target, Transform targetTransform, Transform sight, float proyectilInitialVelocity, out Vector3 futurePosition, Rigidbody launcher, ProyectilLaunchMode mode)
		{
			if (proyectilInitialVelocity <= 0f)
			{
				throw new InvalidOperationException();
			}
			if (target == null && launcher == null)
			{
				throw new ArgumentNullException();
			}
			Vector3 vector = (futurePosition = targetTransform.position);
			Vector3 velocity = target.linearVelocity;
			velocity -= launcher.linearVelocity;
			Vector3 vector2 = vector - sight.position;
			if (velocity.sqrMagnitude < 1f || vector2.sqrMagnitude < 100f)
			{
				futurePosition = vector;
				return true;
			}
			if (!ProyectilLaunchCalcule.Calculate(proyectilInitialVelocity, vector2, mode, out float launchAngle))
			{
				return false;
			}
			if (BallisticsCalcule.TryGetFuturePositionParabolic(proyectilInitialVelocity, ProyectilLaunchCalcule.Range(vector2), launchAngle, vector, velocity, out futurePosition))
			{
				return true;
			}
			return false;
		}

		[Obsolete]
		private static bool IsBallisticsPosible(Rigidbody target, Transform targetTransform, Transform sight, float proyectilInitialVelocity, Tipo tipo, out Vector3 futurePosition, Rigidbody launcher)
		{
			futurePosition = default(Vector3);
			if (proyectilInitialVelocity <= 0f || target == null)
			{
				return false;
			}
			if (target == null && launcher == null)
			{
				return false;
			}
			Vector3 position = targetTransform.position;
			Vector3 targetVelocity = Vector3.zero;
			if (target != null)
			{
				targetVelocity = target.linearVelocity;
			}
			if (launcher != null)
			{
				targetVelocity -= launcher.linearVelocity;
			}
			Vector3 targetDirection = position - sight.position;
			if (targetVelocity.sqrMagnitude < 1f && targetDirection.sqrMagnitude < 100f)
			{
				futurePosition = position;
				return true;
			}
			switch (tipo)
			{
			case Tipo.direct:
				if (BallisticsCalcule.TryGetFuturePositionDirect(proyectilInitialVelocity, targetDirection, position, targetVelocity, out futurePosition))
				{
					return true;
				}
				break;
			case Tipo.parabolic:
			{
				float currentSightAngle = GetCurrentSightAngle(sight.forward);
				if (BallisticsCalcule.TryGetFuturePositionParabolic(proyectilInitialVelocity, ProyectilLaunchCalcule.Range(targetDirection), currentSightAngle, position, targetVelocity, out futurePosition))
				{
					return true;
				}
				break;
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
			return false;
		}

		private static Vector3 CalculeLaunchDir(Vector3 TargetDirecction, float AngleLaunch)
		{
			return getRot(TargetDirecction, AngleLaunch) * Vector3.forward;
		}

		private static Quaternion getRot(Vector3 TargetDirecction, float AngleLaunch)
		{
			Vector3 forward = TargetDirecction;
			forward.y = 0f;
			Quaternion quaternion = Quaternion.LookRotation(forward);
			Quaternion quaternion2 = Quaternion.AngleAxis(AngleLaunch, -Vector3.right);
			return quaternion * quaternion2;
		}
	}
}
