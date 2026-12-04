using System;
using UnityEngine;

namespace Assets
{
	public static class Math3dTvalle
	{
		public static Vector3 TransformPointUnscaled(this Transform transform, Transform scaleProxy, Vector3 position)
		{
			return Matrix4x4.TRS(transform.position, transform.rotation, scaleProxy.lossyScale).MultiplyPoint3x4(position);
		}

		public static Vector3 InverseTransformPointUnscaled(this Transform transform, Transform scaleProxy, Vector3 position)
		{
			return Matrix4x4.TRS(transform.position, transform.rotation, scaleProxy.lossyScale).inverse.MultiplyPoint3x4(position);
		}

		public static bool PuntoEstaDelanteDePlano(Vector3 planeNormal, Vector3 planePoint, Vector3 point)
		{
			Vector3 normalized = (point - planePoint).normalized;
			return !(Vector3.Dot(planeNormal, normalized) <= 0f);
		}

		public static Matrix4x4 Invert_LocalAToLocalB(Matrix4x4 localAToLocalB, Matrix4x4 bLocalToWorldMatrix)
		{
			return bLocalToWorldMatrix * localAToLocalB.inverse;
		}

		public static Matrix4x4 LocalAToLocalB(Matrix4x4 aLocalToWorldMatrix, Matrix4x4 bWorldToLocalMatrix)
		{
			return bWorldToLocalMatrix * aLocalToWorldMatrix;
		}

		public static Matrix4x4 LocalAToLocalB(Transform a, Transform b)
		{
			return b.worldToLocalMatrix * a.localToWorldMatrix;
		}

		public static Matrix4x4 WorldIsTransform(Transform transform, Transform newWorld)
		{
			return newWorld.worldToLocalMatrix * transform.localToWorldMatrix;
		}

		public static Vector3 LimitDirectionAngleV2(Vector3 forward, Vector3 directionToTarget, float maxAngle, Vector3? debug_WoldPos = null)
		{
			float maxRadiansDelta = maxAngle * (MathF.PI / 180f);
			return Vector3.RotateTowards(forward, directionToTarget, maxRadiansDelta, 1f);
		}

		public static Vector3 LimitDirectionAngleOnPlaneV2(Vector3 forward, Vector3 directionToTarget, Vector3 planeNormal, float maxAngle, Vector3? debug_WoldPos = null)
		{
			float maxRadiansDelta = maxAngle * (MathF.PI / 180f);
			if (planeNormal.sqrMagnitude != 1f)
			{
				planeNormal = planeNormal.normalized;
			}
			Vector3 target = Math3d.ProjectVectorOnPlane(planeNormal, directionToTarget);
			return Vector3.RotateTowards(forward, target, maxRadiansDelta, 1f);
		}

		public static bool AngleOnPlaneExcedidoV2(Vector3 forward, Vector3 directionToTarget, Vector3 planeNormal, float maxAngle, Vector3 debug_WoldPos)
		{
			if (planeNormal.sqrMagnitude != 1f)
			{
				planeNormal = planeNormal.normalized;
			}
			Vector3 vector = Math3d.ProjectVectorOnPlane(planeNormal, directionToTarget);
			Vector3 to = Math3d.ProjectVectorOnPlane(planeNormal, forward);
			return Vector3.Angle(vector, to) > maxAngle;
		}

		[Obsolete("usar var2", true)]
		public static Vector3 ConstraintInsideCone(Vector3 coneNormal, Vector3 conePoint, float coneAngle, float coneDistance, Vector3 point)
		{
			throw new NotSupportedException();
		}

		public static Vector3 ProjectPointOnConeSurface(Vector3 coneNormal, Vector3 conePoint, float coneAngle, float coneDistance, Vector3 point, bool invertDirection = false)
		{
			if (coneNormal.sqrMagnitude != 1f)
			{
				coneNormal = coneNormal.normalized;
			}
			Vector3 vector = Math3d.ProjectPointOnPlane(coneNormal, conePoint, point);
			if (coneAngle == 90f)
			{
				return vector;
			}
			if (conePoint == point)
			{
				return conePoint + coneNormal * coneDistance;
			}
			Quaternion quaternion2;
			if (!MathfExtension.AlmostEqual(vector, conePoint, 0.0001f))
			{
				Vector3 normalized = (vector - conePoint).normalized;
				Quaternion quaternion = ((!invertDirection) ? Quaternion.LookRotation(normalized, coneNormal) : Quaternion.LookRotation(-normalized, coneNormal));
				quaternion2 = quaternion * Quaternion.AngleAxis(90f - coneAngle, -Vector3.right);
			}
			else
			{
				quaternion2 = Quaternion.LookRotation(coneNormal);
			}
			float a = Vector3.Distance(conePoint, point);
			return conePoint + quaternion2 * Vector3.forward * Mathf.Min(a, coneDistance);
		}

		public static Vector3 ProjectPointInsideCone(Vector3 coneNormal, Vector3 conePoint, float coneAngle, float coneDistance, Vector3 point)
		{
			if (coneNormal.sqrMagnitude != 1f)
			{
				coneNormal = coneNormal.normalized;
			}
			Vector3 to = point - conePoint;
			if (Vector3.Angle(coneNormal, to) <= coneAngle)
			{
				return point;
			}
			Vector3 vector = Math3d.ProjectPointOnPlane(coneNormal, conePoint, point);
			if (coneAngle == 90f)
			{
				return vector;
			}
			if (conePoint == point)
			{
				return point;
			}
			if (!MathfExtension.AlmostEqual(vector, conePoint, 0.0001f))
			{
				Quaternion quaternion = Quaternion.LookRotation((vector - conePoint).normalized, coneNormal) * Quaternion.AngleAxis(coneAngle, Vector3.right);
				Vector3 planeNormal = quaternion * Vector3.forward;
				Vector3 rhs = quaternion * Vector3.up;
				if (Vector3.Dot(to.normalized, rhs) <= 0f)
				{
					return conePoint;
				}
				return Math3d.ProjectPointOnPlane(planeNormal, conePoint, point);
			}
			return conePoint;
		}

		public static float AngleOnPlane(Vector3 planeNormal, Vector3 planePoint, Vector3 aDirection, Vector3 bDirection, bool debug = false)
		{
			aDirection = Math3d.ProjectVectorOnPlane(planeNormal, aDirection);
			bDirection = Math3d.ProjectVectorOnPlane(planeNormal, bDirection);
			return Vector3.Angle(aDirection, bDirection);
		}

		public static Quaternion ClampRotation(Quaternion from, Quaternion to, float maxDegrees)
		{
			return Quaternion.RotateTowards(from, to, maxDegrees);
		}

		public static Vector3 LimitDirectionAngle(Vector3 directionToTarget, float maxAngle)
		{
			Quaternion.LookRotation(directionToTarget).ToAngleAxis(out var angle, out var axis);
			if (angle < 0f)
			{
				throw new NotSupportedException();
			}
			return Quaternion.AngleAxis(Mathf.Clamp(angle, 0f, maxAngle), axis) * Vector3.forward;
		}

		public static Vector3 LimitDirectionAngleOnPlane(Vector3 forward, Vector3 up, Vector3 directionToTarget, Vector3 planeNormal, float maxAngle, Vector3? debug_WoldPos = null)
		{
			Vector3 toDirection = Math3d.ProjectVectorOnPlane(planeNormal, directionToTarget);
			Quaternion.FromToRotation(forward, toDirection).ToAngleAxis(out var angle, out var axis);
			if (angle < 0f)
			{
				throw new NotSupportedException();
			}
			Vector3 result = Quaternion.LookRotation(forward, up) * Quaternion.AngleAxis(Mathf.Clamp(angle, 0f, maxAngle), axis) * Vector3.forward;
			if (debug_WoldPos.HasValue)
			{
				_ = debug_WoldPos.Value;
			}
			return result;
		}

		public static float GetAngleOnNormal(Vector3 planeNormal, Vector3 planePoint, Vector3 targetPosition, bool debug = false)
		{
			Vector3 vector = targetPosition - planePoint;
			Vector3 to = Math3d.ProjectPointOnPlane(planeNormal, planePoint, targetPosition) - planePoint;
			return Vector3.Angle(vector, to);
		}

		public static float GetAngleOnNormalPolarity(Vector3 planeNormal, Vector3 planePoint, Vector3 targetPosition, Vector3 planeCross, bool debug = false)
		{
			Vector3 vector = targetPosition - planePoint;
			Vector3 vector2 = Math3d.ProjectPointOnPlane(planeNormal, planePoint, targetPosition) - planePoint;
			float num = Vector3.Angle(vector, vector2);
			Vector3 rhs = Vector3.Cross(vector, vector2);
			if (Vector3.Dot(planeCross, rhs) < 0f)
			{
				num *= -1f;
			}
			return num;
		}

		public static float GetHorizontalAngle(Transform own, Transform target, bool polarity = false)
		{
			return GetHorizontalAngle(own, target.position, polarity);
		}

		public static float GetHorizontalAngle(Transform own, Vector3 worldPosition, bool polarity = false)
		{
			Vector3 vector = own.InverseTransformPoint(worldPosition);
			float num = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
			if (!polarity)
			{
				num = Mathf.Abs(num);
			}
			return num;
		}

		public static float GetHorizontalAngle(Quaternion ownWorldRotation, Vector3 ownWorldPosition, Vector3 targetWorldPosition, bool polarity = false)
		{
			Vector3 worldDirection = targetWorldPosition - ownWorldPosition;
			return GetHorizontalDirectionAngle(ownWorldRotation, worldDirection, polarity);
		}

		public static float GetHorizontalAngle(Vector3 worldForward, Vector3 worldUp, Vector3 ownWorldPosition, Vector3 targetWorldPosition, bool polarity = false)
		{
			return GetHorizontalAngle(Quaternion.LookRotation(worldForward, worldUp), ownWorldPosition, targetWorldPosition, polarity);
		}

		public static float GetHorizontalDirectionAngle(Quaternion ownWorldRotation, Vector3 WorldDirection, bool polarity = false)
		{
			Vector3 vector = Quaternion.Inverse(ownWorldRotation) * WorldDirection;
			float num = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
			if (!polarity)
			{
				num = Mathf.Abs(num);
			}
			return num;
		}

		public static float GetHorizontalDirectionAngle(Vector3 worldForward, Vector3 worldUp, Vector3 WorldDirection, bool polarity = false)
		{
			return GetHorizontalDirectionAngle(Quaternion.LookRotation(worldForward, worldUp), WorldDirection, polarity);
		}

		public static void GetDirectionAngle(out float vertical, out float horizontal, Quaternion ownWorldRotation, Vector3 WorldDirection, bool polarity = false)
		{
			Vector3 vector = Quaternion.Inverse(ownWorldRotation) * WorldDirection;
			horizontal = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
			if (!polarity)
			{
				horizontal = Mathf.Abs(horizontal);
			}
			vertical = GetAngleOnNormal(ownWorldRotation * Vector3.up, Vector3.zero, WorldDirection);
			if (polarity)
			{
				vertical *= ((vector.y < 0f) ? (-1f) : 1f);
			}
		}

		public static void GetDirectionAngle(out float vertical, out float verticalOnPlane, out float horizontal, Quaternion ownWorldRotation, Vector3 WorldDirection, bool polarity = false)
		{
			Vector3 vector = Quaternion.Inverse(ownWorldRotation) * WorldDirection;
			horizontal = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
			Vector3 vector2 = Math3d.ProjectVectorOnPlane(ownWorldRotation * Vector3.right, WorldDirection);
			if (!polarity)
			{
				horizontal = Mathf.Abs(horizontal);
			}
			vertical = GetAngleOnNormal(ownWorldRotation * Vector3.up, Vector3.zero, WorldDirection);
			verticalOnPlane = GetAngleOnNormal(ownWorldRotation * Vector3.up, Vector3.zero, vector2);
			if (polarity)
			{
				vertical *= ((vector.y < 0f) ? (-1f) : 1f);
				verticalOnPlane *= (((Quaternion.Inverse(ownWorldRotation) * vector2).y < 0f) ? (-1f) : 1f);
			}
		}

		public static void GetVerticalAndHorizontalAngleOnPlane(out float vertical, out float horizontal, Vector3 worldForward, Vector3 worldUp, Vector3 ownWorldPosition, Vector3 targetWorldPosition, bool polarity = false)
		{
			Vector3 vector = Math3d.ProjectPointOnPlane(worldForward, ownWorldPosition, targetWorldPosition) - ownWorldPosition;
			Vector3 vector2 = Quaternion.Inverse(Quaternion.LookRotation(worldForward, worldUp)) * vector;
			vector2.z = 0f;
			vector2 = vector2.normalized;
			vertical = Mathf.Asin(vector2.y) * 57.29578f;
			horizontal = Mathf.Asin(vector2.x) * 57.29578f;
			if (!polarity)
			{
				vertical = Mathf.Abs(vertical);
				horizontal = Mathf.Abs(horizontal);
			}
		}
	}
}
