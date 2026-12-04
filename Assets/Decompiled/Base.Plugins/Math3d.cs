using System;
using UnityEngine;

public static class Math3d
{
	public static Vector3 EnsureNormalized(Vector3 v)
	{
		float sqrMagnitude = v.sqrMagnitude;
		if (sqrMagnitude < Mathf.Epsilon)
		{
			return Vector3.zero;
		}
		if (Mathf.Abs(sqrMagnitude - 1f) < 0.0001f)
		{
			return v;
		}
		return v / Mathf.Sqrt(sqrMagnitude);
	}

	public static Vector3 ProjectIfFacing(Vector3 vector, Vector3 onNormal)
	{
		onNormal = EnsureNormalized(onNormal);
		if (onNormal == Vector3.zero)
		{
			return Vector3.zero;
		}
		float num = Vector3.Dot(vector, onNormal);
		if (num <= 0f)
		{
			return Vector3.zero;
		}
		return onNormal * num;
	}

	public static Vector3 ProjectPointOnConeSurfaceOrInside(Vector3 coneNormal, Vector3 conePoint, float coneAngle, Vector3 posicion, bool debugDraw, float maxDistance = float.PositiveInfinity)
	{
		Vector3 direction = posicion - conePoint;
		if (direction.sqrMagnitude > maxDistance * maxDistance)
		{
			return posicion;
		}
		Vector3 vector = ProjectDirectionOnConeSurfaceOrInside(coneNormal, coneAngle, direction);
		return conePoint + vector;
	}

	public static Vector3 ProjectDirectionOnConeSurfaceOrInside(Vector3 coneNormal, float coneAngle, Vector3 direction)
	{
		coneNormal = coneNormal.normalized;
		float num = Vector3.Angle(coneNormal, direction);
		if (num <= coneAngle)
		{
			return direction;
		}
		float magnitude = direction.magnitude;
		direction = direction.normalized;
		Vector3 normalized = Vector3.Cross(coneNormal, direction).normalized;
		Quaternion b = Quaternion.LookRotation(direction, normalized);
		Quaternion a = Quaternion.LookRotation(coneNormal, normalized);
		float t = Mathf.InverseLerp(0f, num, coneAngle);
		direction = Quaternion.Slerp(a, b, t) * Vector3.forward;
		return direction.SetMagnitud(magnitude);
	}

	public static Vector3 CalculateSurfaceNormalDirection(Vector3 v1, Vector3 v2, Vector3 v3)
	{
		Vector3 vector = v2 - v1;
		Vector3 vector2 = v3 - v1;
		return new Vector3
		{
			x = vector.y * vector2.z - vector.z * vector2.y,
			y = vector.z * vector2.x - vector.x * vector2.z,
			z = vector.x * vector2.y - vector.y * vector2.x
		};
	}

	public static Vector3 CalculateSurfaceNormal(Vector3 v1, Vector3 v2, Vector3 v3)
	{
		return CalculateSurfaceNormalDirection(v1, v2, v3).normalized;
	}

	public static Vector3 CalculateBarycentricCoordinate(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
	{
		Vector3 vector = b - a;
		Vector3 vector2 = c - a;
		Vector3 lhs = p - a;
		float num = Dot(vector, vector);
		float num2 = Dot(vector, vector2);
		float num3 = Dot(vector2, vector2);
		float num4 = Dot(lhs, vector);
		float num5 = Dot(lhs, vector2);
		float num6 = num * num3 - num2 * num2;
		Vector3 result = default(Vector3);
		result.y = (num3 * num4 - num2 * num5) / num6;
		result.z = (num * num5 - num2 * num4) / num6;
		result.x = 1f - result.y - result.z;
		return result;
	}

	public static float Dot(Vector3 lhs, Vector3 rhs)
	{
		return lhs.x * rhs.x + lhs.y * rhs.y + lhs.z * rhs.z;
	}

	public static Vector3 AddVectorLength(Vector3 vector, float size)
	{
		float num = Vector3.Magnitude(vector);
		float num2 = (num + size) / num;
		return vector * num2;
	}

	public static Vector3 SetVectorLength(Vector3 vector, float size)
	{
		return Vector3.Normalize(vector) * size;
	}

	public static Quaternion SubtractRotation(Quaternion B, Quaternion A)
	{
		return Quaternion.Inverse(A) * B;
	}

	public static Quaternion AddRotation(Quaternion A, Quaternion B)
	{
		return A * B;
	}

	public static Vector3 TransformDirectionMath(Quaternion rotation, Vector3 vector)
	{
		return rotation * vector;
	}

	public static Vector3 InverseTransformDirectionMath(Quaternion rotation, Vector3 vector)
	{
		return Quaternion.Inverse(rotation) * vector;
	}

	public static Vector3 RotateVectorFromTo(Quaternion from, Quaternion to, Vector3 vector)
	{
		Quaternion quaternion = SubtractRotation(to, from);
		Vector3 vector2 = InverseTransformDirectionMath(from, vector);
		Vector3 vector3 = quaternion * vector2;
		return TransformDirectionMath(from, vector3);
	}

	public static bool PlanePlaneIntersection(out Vector3 linePoint, out Vector3 lineVec, Vector3 plane1Normal, Vector3 plane1Position, Vector3 plane2Normal, Vector3 plane2Position)
	{
		linePoint = Vector3.zero;
		lineVec = Vector3.zero;
		lineVec = Vector3.Cross(plane1Normal, plane2Normal);
		Vector3 vector = Vector3.Cross(plane2Normal, lineVec);
		float num = Vector3.Dot(plane1Normal, vector);
		if (Mathf.Abs(num) > 0.006f)
		{
			Vector3 rhs = plane1Position - plane2Position;
			float num2 = Vector3.Dot(plane1Normal, rhs) / num;
			linePoint = plane2Position + num2 * vector;
			return true;
		}
		return false;
	}

	public static bool LinePlaneIntersection(out Vector3 intersection, Vector3 linePoint, Vector3 lineVec, Vector3 planeNormal, Vector3 planePoint)
	{
		intersection = Vector3.zero;
		float num = Vector3.Dot(planePoint - linePoint, planeNormal);
		float num2 = Vector3.Dot(lineVec, planeNormal);
		if (num2 != 0f)
		{
			float size = num / num2;
			Vector3 vector = SetVectorLength(lineVec, size);
			intersection = linePoint + vector;
			return true;
		}
		return false;
	}

	public static bool LineLineIntersection(out Vector3 intersection, Vector3 linePoint1, Vector3 lineVec1, Vector3 linePoint2, Vector3 lineVec2)
	{
		Vector3 lhs = linePoint2 - linePoint1;
		Vector3 rhs = Vector3.Cross(lineVec1, lineVec2);
		Vector3 lhs2 = Vector3.Cross(lhs, lineVec2);
		if (Mathf.Abs(Vector3.Dot(lhs, rhs)) < 0.0001f && rhs.sqrMagnitude > 0.0001f)
		{
			float num = Vector3.Dot(lhs2, rhs) / rhs.sqrMagnitude;
			intersection = linePoint1 + lineVec1 * num;
			return true;
		}
		intersection = Vector3.zero;
		return false;
	}

	public static bool ClosestPointsOnTwoLines(out Vector3 closestPointLine1, out Vector3 closestPointLine2, Vector3 linePoint1, Vector3 lineVec1, Vector3 linePoint2, Vector3 lineVec2)
	{
		closestPointLine1 = Vector3.zero;
		closestPointLine2 = Vector3.zero;
		float num = Vector3.Dot(lineVec1, lineVec1);
		float num2 = Vector3.Dot(lineVec1, lineVec2);
		float num3 = Vector3.Dot(lineVec2, lineVec2);
		float num4 = num * num3 - num2 * num2;
		if (num4 != 0f)
		{
			Vector3 rhs = linePoint1 - linePoint2;
			float num5 = Vector3.Dot(lineVec1, rhs);
			float num6 = Vector3.Dot(lineVec2, rhs);
			float num7 = (num2 * num6 - num5 * num3) / num4;
			float num8 = (num * num6 - num5 * num2) / num4;
			closestPointLine1 = linePoint1 + lineVec1 * num7;
			closestPointLine2 = linePoint2 + lineVec2 * num8;
			return true;
		}
		return false;
	}

	public static Vector3 ProjectPointOnLine(Vector3 linePoint, Vector3 lineVec, Vector3 point)
	{
		if (Mathf.Abs(lineVec.sqrMagnitude - 1f) > 1E-06f)
		{
			lineVec = lineVec.normalized;
		}
		float num = Vector3.Dot(point - linePoint, lineVec);
		return linePoint + lineVec * num;
	}

	public static Vector3 ProjectPointOnLineSegment(Vector3 linePoint1, Vector3 linePoint2, Vector3 point)
	{
		Vector3 vector = ProjectPointOnLine(linePoint1, (linePoint2 - linePoint1).normalized, point);
		return PointOnWhichSideOfLineSegment(linePoint1, linePoint2, vector) switch
		{
			0 => vector, 
			1 => linePoint1, 
			2 => linePoint2, 
			_ => Vector3.zero, 
		};
	}

	public static Vector3 ProjectPointOnPlane(Vector3 planeNormal, Vector3 planePoint, Vector3 point)
	{
		float num = SignedDistancePlanePoint(planeNormal, planePoint, point);
		num *= -1f;
		Vector3 vector = SetVectorLength(planeNormal, num);
		return point + vector;
	}

	public static Vector3 ProjectPointOnPlaneCone(Vector3 planeNormal, Vector3 planePoint, Vector3 point, float angleToPlane, float distance, bool invertDirection = false)
	{
		Vector3 vector = ProjectPointOnPlane(planeNormal, planePoint, point);
		if (angleToPlane == 90f)
		{
			return vector;
		}
		if (planePoint == point)
		{
			return planePoint + planeNormal.normalized * distance;
		}
		Quaternion quaternion;
		if (MathfExtension.AlmostEqual(vector, planePoint, 0.0001f))
		{
			quaternion = Quaternion.identity;
		}
		else
		{
			Vector3 vector2 = vector - planePoint;
			quaternion = ((!invertDirection) ? Quaternion.LookRotation(vector2, planeNormal) : Quaternion.LookRotation(-vector2, planeNormal));
		}
		Quaternion quaternion2 = quaternion * Quaternion.AngleAxis(90f - angleToPlane, -Vector3.right);
		return planePoint + quaternion2 * Vector3.forward * distance;
	}

	public static Vector3 ProjectVectorOnPlane(Vector3 planeNormal, Vector3 vector)
	{
		if (planeNormal.sqrMagnitude > 1.0001f)
		{
			planeNormal = planeNormal.normalized;
		}
		return vector - Vector3.Dot(vector, planeNormal) * planeNormal;
	}

	public static float SignedDistancePlanePoint(Vector3 planeNormal, Vector3 planePoint, Vector3 point)
	{
		return Vector3.Dot(planeNormal, point - planePoint);
	}

	public static float SignedDotProduct(Vector3 vectorA, Vector3 vectorB, Vector3 normal)
	{
		return Vector3.Dot(Vector3.Cross(normal, vectorA), vectorB);
	}

	public static float SignedVectorAngle(Vector3 referenceVector, Vector3 otherVector, Vector3 normal)
	{
		Vector3 lhs = Vector3.Cross(normal, referenceVector);
		return Vector3.Angle(referenceVector, otherVector) * Mathf.Sign(Vector3.Dot(lhs, otherVector));
	}

	public static float AngleVectorPlane(Vector3 vector, Vector3 normal)
	{
		float num = (float)Math.Acos(Vector3.Dot(vector, normal));
		return MathF.PI / 2f - num;
	}

	public static float DotProductAngle(Vector3 vec1, Vector3 vec2)
	{
		double num = Vector3.Dot(vec1, vec2);
		if (num < -1.0)
		{
			num = -1.0;
		}
		if (num > 1.0)
		{
			num = 1.0;
		}
		return (float)Math.Acos(num);
	}

	public static void PlaneFrom3Points(out Vector3 planeNormal, out Vector3 planePoint, Vector3 pointA, Vector3 pointB, Vector3 pointC)
	{
		planeNormal = Vector3.zero;
		planePoint = Vector3.zero;
		Vector3 vector = pointB - pointA;
		Vector3 vector2 = pointC - pointA;
		planeNormal = Vector3.Normalize(Vector3.Cross(vector, vector2));
		Vector3 vector3 = pointA + vector / 2f;
		Vector3 vector4 = pointA + vector2 / 2f;
		Vector3 lineVec = pointC - vector3;
		Vector3 lineVec2 = pointB - vector4;
		ClosestPointsOnTwoLines(out planePoint, out var _, vector3, lineVec, vector4, lineVec2);
	}

	public static Vector3 GetForwardVector(Quaternion q)
	{
		return q * Vector3.forward;
	}

	public static Vector3 GetUpVector(Quaternion q)
	{
		return q * Vector3.up;
	}

	public static Vector3 GetRightVector(Quaternion q)
	{
		return q * Vector3.right;
	}

	public static Quaternion QuaternionFromMatrix(Matrix4x4 m)
	{
		return Quaternion.LookRotation(m.GetColumn(2), m.GetColumn(1));
	}

	public static Vector3 PositionFromMatrix(Matrix4x4 m)
	{
		Vector4 column = m.GetColumn(3);
		return new Vector3(column.x, column.y, column.z);
	}

	public static void LookRotationExtended(ref GameObject gameObjectInOut, Vector3 alignWithVector, Vector3 alignWithNormal, Vector3 customForward, Vector3 customUp)
	{
		Quaternion quaternion = Quaternion.LookRotation(alignWithVector, alignWithNormal);
		Quaternion rotation = Quaternion.LookRotation(customForward, customUp);
		gameObjectInOut.transform.rotation = quaternion * Quaternion.Inverse(rotation);
	}

	public static void PreciseAlign(ref GameObject gameObjectInOut, Vector3 alignWithVector, Vector3 alignWithNormal, Vector3 alignWithPosition, Vector3 triangleForward, Vector3 triangleNormal, Vector3 trianglePosition)
	{
		LookRotationExtended(ref gameObjectInOut, alignWithVector, alignWithNormal, triangleForward, triangleNormal);
		Vector3 vector = gameObjectInOut.transform.TransformPoint(trianglePosition);
		Vector3 translation = alignWithPosition - vector;
		gameObjectInOut.transform.Translate(translation, Space.World);
	}

	public static void VectorsToTransform(ref GameObject gameObjectInOut, Vector3 positionVector, Vector3 directionVector, Vector3 normalVector)
	{
		gameObjectInOut.transform.position = positionVector;
		gameObjectInOut.transform.rotation = Quaternion.LookRotation(directionVector, normalVector);
	}

	public static int PointOnWhichSideOfLineSegment(Vector3 linePoint1, Vector3 linePoint2, Vector3 point)
	{
		Vector3 rhs = linePoint2 - linePoint1;
		Vector3 lhs = point - linePoint1;
		if (Vector3.Dot(lhs, rhs) > 0f)
		{
			if (lhs.magnitude <= rhs.magnitude)
			{
				return 0;
			}
			return 2;
		}
		return 1;
	}

	public static int PointOnWhichSideOfLineSegmentProyected(Vector3 linePoint1, Vector3 linePoint2, Vector3 point)
	{
		Vector3 point2 = ProjectPointOnLine(linePoint1, (linePoint2 - linePoint1).normalized, point);
		return PointOnWhichSideOfLineSegment(linePoint1, linePoint2, point2);
	}

	public static float MouseDistanceToLine(Vector3 linePoint1, Vector3 linePoint2)
	{
		Camera main = Camera.main;
		Vector3 mousePosition = Input.mousePosition;
		Vector3 linePoint3 = main.WorldToScreenPoint(linePoint1);
		Vector3 linePoint4 = main.WorldToScreenPoint(linePoint2);
		Vector3 vector = ProjectPointOnLineSegment(linePoint3, linePoint4, mousePosition);
		vector = new Vector3(vector.x, vector.y, 0f);
		return (vector - mousePosition).magnitude;
	}

	public static float MouseDistanceToCircle(Vector3 point, float radius)
	{
		Camera main = Camera.main;
		Vector3 mousePosition = Input.mousePosition;
		Vector3 vector = main.WorldToScreenPoint(point);
		vector = new Vector3(vector.x, vector.y, 0f);
		return (vector - mousePosition).magnitude - radius;
	}

	public static bool IsLineInRectangle(Vector3 linePoint1, Vector3 linePoint2, Vector3 rectA, Vector3 rectB, Vector3 rectC, Vector3 rectD)
	{
		bool flag = false;
		bool num = IsPointInRectangle(linePoint1, rectA, rectC, rectB, rectD);
		if (!num)
		{
			flag = IsPointInRectangle(linePoint2, rectA, rectC, rectB, rectD);
		}
		if (!num && !flag)
		{
			bool num2 = AreLineSegmentsCrossing(linePoint1, linePoint2, rectA, rectB);
			bool flag2 = AreLineSegmentsCrossing(linePoint1, linePoint2, rectB, rectC);
			bool flag3 = AreLineSegmentsCrossing(linePoint1, linePoint2, rectC, rectD);
			bool flag4 = AreLineSegmentsCrossing(linePoint1, linePoint2, rectD, rectA);
			if (num2 || flag2 || flag3 || flag4)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public static bool IsPointInRectangle(Vector3 point, Vector3 rectA, Vector3 rectC, Vector3 rectB, Vector3 rectD)
	{
		Vector3 vector = rectC - rectA;
		float size = 0f - vector.magnitude / 2f;
		vector = AddVectorLength(vector, size);
		Vector3 linePoint = rectA + vector;
		Vector3 vector2 = rectB - rectA;
		float num = vector2.magnitude / 2f;
		Vector3 vector3 = rectD - rectA;
		float num2 = vector3.magnitude / 2f;
		float magnitude = (ProjectPointOnLine(linePoint, vector2.normalized, point) - point).magnitude;
		if ((ProjectPointOnLine(linePoint, vector3.normalized, point) - point).magnitude <= num && magnitude <= num2)
		{
			return true;
		}
		return false;
	}

	public static bool AreLineSegmentsCrossing(Vector3 pointA1, Vector3 pointA2, Vector3 pointB1, Vector3 pointB2)
	{
		Vector3 vector = pointA2 - pointA1;
		Vector3 vector2 = pointB2 - pointB1;
		if (ClosestPointsOnTwoLines(out var closestPointLine, out var closestPointLine2, pointA1, vector.normalized, pointB1, vector2.normalized))
		{
			int num = PointOnWhichSideOfLineSegment(pointA1, pointA2, closestPointLine);
			int num2 = PointOnWhichSideOfLineSegment(pointB1, pointB2, closestPointLine2);
			if (num == 0 && num2 == 0)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public static float LinearFunction2DBasic(float x, float Qx, float Qy)
	{
		return x * (Qy / Qx);
	}

	public static float LinearFunction2DFull(float x, float Px, float Py, float Qx, float Qy)
	{
		float num = Qy - Py;
		float num2 = Qx - Px;
		float num3 = num / num2;
		return Py + num3 * (x - Px);
	}

	public static Vector3 RotDiffToSpeedVec(Quaternion rotation, float deltaTime)
	{
		float num = ((!(rotation.eulerAngles.x <= 180f)) ? (rotation.eulerAngles.x - 360f) : rotation.eulerAngles.x);
		float num2 = ((!(rotation.eulerAngles.y <= 180f)) ? (rotation.eulerAngles.y - 360f) : rotation.eulerAngles.y);
		return new Vector3(z: ((!(rotation.eulerAngles.z <= 180f)) ? (rotation.eulerAngles.z - 360f) : rotation.eulerAngles.z) / deltaTime, x: num / deltaTime, y: num2 / deltaTime);
	}

	public static Quaternion LookAtLocalVerticalPriority(Transform transform, Vector3 diretionToLookAt, Vector3 initialLocalRight, bool drawAxis = false)
	{
		Vector3 rhs = transform.parent.TransformDirection(initialLocalRight);
		Vector3 normalized = Vector3.Cross(diretionToLookAt, rhs).normalized;
		Quaternion result = Quaternion.LookRotation(diretionToLookAt, normalized);
		if (drawAxis)
		{
			Debug.DrawRay(transform.position, transform.right * 0.1f, Color.red, Time.deltaTime, depthTest: false);
			Debug.DrawRay(transform.position, transform.up * 0.1f, Color.green, Time.deltaTime, depthTest: false);
			Debug.DrawRay(transform.position, transform.forward * 0.1f, Color.blue, Time.deltaTime, depthTest: false);
		}
		return result;
	}

	public static Quaternion LookAtLocalLateralPriority(Transform transform, Vector3 diretionToLookAt, Vector3 initialLocalUp, bool drawAxis = false)
	{
		Vector3 upwards = transform.parent.TransformDirection(initialLocalUp);
		Quaternion result = Quaternion.LookRotation(diretionToLookAt, upwards);
		if (drawAxis)
		{
			Debug.DrawRay(transform.position, transform.right * 0.1f, Color.red, Time.deltaTime, depthTest: false);
			Debug.DrawRay(transform.position, transform.up * 0.1f, Color.green, Time.deltaTime, depthTest: false);
			Debug.DrawRay(transform.position, transform.forward * 0.1f, Color.blue, Time.deltaTime, depthTest: false);
		}
		return result;
	}

	public static Quaternion LookAtLocalTwistSameAsTarget(Vector3 ownPosition, Vector3 targetPosition, Vector3 targetUp)
	{
		return Quaternion.LookRotation(targetPosition - ownPosition, targetUp);
	}

	public static Quaternion DampedTrackRotationInsideArmature(Transform own, Transform target, Quaternion ownInitialLocalRotation, Vector3 axis, bool drawAxis)
	{
		if (own.parent == null)
		{
			throw new ArgumentNullException("own.parent", "se requiere un transform con padre.");
		}
		return DampedTrackRotation(own, target, ownInitialLocalRotation, own.parent.rotation, axis, drawAxis);
	}

	public static Quaternion DampedTrackRotation(Transform own, Transform target, Quaternion ownInitialLocalRotation, Vector3 axis, bool drawAxis)
	{
		return DampedTrackRotation(own.position, target, ownInitialLocalRotation, own.parent.rotation, axis, drawAxis);
	}

	public static Quaternion DampedTrackRotation(Transform own, Transform target, Quaternion ownInitialLocalRotation, Quaternion ownParentRotation, Vector3 axis, bool drawAxis)
	{
		return DampedTrackRotation(own.position, target, ownInitialLocalRotation, ownParentRotation, axis, drawAxis);
	}

	public static Quaternion DampedTrackRotation(Vector3 ownWorldPosition, Transform target, Quaternion ownInitialLocalRotation, Quaternion ownParentRotation, Vector3 axis, bool drawAxis)
	{
		return DampedTrackRotation(ownWorldPosition, target.position, ownInitialLocalRotation, ownParentRotation, axis, drawAxis);
	}

	public static Quaternion DampedTrackRotation(Vector3 ownWorldPosition, Vector3 targetWorldPosition, Quaternion ownInitialLocalRotation, Quaternion ownParentRotation, Vector3 axis, bool drawAxis)
	{
		Vector3 vector = axis;
		vector = (ownParentRotation * ownInitialLocalRotation * vector).normalized;
		if (vector.sqrMagnitude == 0f)
		{
			vector = axis;
		}
		Vector3 lhs = (targetWorldPosition - ownWorldPosition).normalized;
		if (lhs.sqrMagnitude == 0f)
		{
			lhs = vector;
		}
		Vector3 axis2 = Vector3.Cross(lhs, vector);
		float b = Vector3.Dot(lhs, vector);
		b = Mathf.Acos(Mathf.Max(-1f, Mathf.Min(1f, b))) * 57.29578f;
		Quaternion quaternion = Quaternion.Inverse(Quaternion.AngleAxis(b, axis2)) * ownParentRotation * ownInitialLocalRotation;
		if (drawAxis)
		{
			Debug.DrawRay(ownWorldPosition, quaternion * Vector3.right * 0.1f, Color.red, Time.deltaTime, depthTest: false);
			Debug.DrawRay(ownWorldPosition, quaternion * Vector3.up * 0.1f, Color.green, Time.deltaTime, depthTest: false);
			Debug.DrawRay(ownWorldPosition, quaternion * Vector3.forward * 0.1f, Color.blue, Time.deltaTime, depthTest: false);
		}
		return quaternion;
	}
}
