using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class IKConstraintBend
	{
		public Transform bone1;

		public Transform bone2;

		public Transform bone3;

		public Transform bendGoal;

		public Vector3 direction = Vector3.right;

		public Quaternion rotationOffset;

		[Range(0f, 1f)]
		public float weight;

		public Vector3 defaultLocalDirection;

		public Vector3 defaultChildDirection;

		[NonSerialized]
		public float clampF = 0.505f;

		private int chainIndex1;

		private int nodeIndex1;

		private int chainIndex2;

		private int nodeIndex2;

		private int chainIndex3;

		private int nodeIndex3;

		public float usarCurrentPoseWeight;

		public float usaroverridenBendGoalPositionWeight;

		public Vector3 overridenBendGoalPosition = Vector3.zero;

		public Vector3 globalOffset = Vector3.zero;

		public bool initiated { get; private set; }

		public bool IsValid(IKSolverFullBody solver, Warning.Logger logger)
		{
			if (bone1 == null || bone2 == null || bone3 == null)
			{
				logger?.Invoke("Bend Constraint contains a null reference.");
				return false;
			}
			if (solver.GetPoint(bone1) == null)
			{
				logger?.Invoke("Bend Constraint is referencing to a bone '" + bone1.name + "' that does not excist in the Node Chain.");
				return false;
			}
			if (solver.GetPoint(bone2) == null)
			{
				logger?.Invoke("Bend Constraint is referencing to a bone '" + bone2.name + "' that does not excist in the Node Chain.");
				return false;
			}
			if (solver.GetPoint(bone3) == null)
			{
				logger?.Invoke("Bend Constraint is referencing to a bone '" + bone3.name + "' that does not excist in the Node Chain.");
				return false;
			}
			return true;
		}

		public IKConstraintBend()
		{
		}

		public IKConstraintBend(Transform bone1, Transform bone2, Transform bone3)
		{
			SetBones(bone1, bone2, bone3);
		}

		public void SetBones(Transform bone1, Transform bone2, Transform bone3)
		{
			this.bone1 = bone1;
			this.bone2 = bone2;
			this.bone3 = bone3;
		}

		public void Initiate(IKSolverFullBody solver)
		{
			solver.GetChainAndNodeIndexes(bone1, out chainIndex1, out nodeIndex1);
			solver.GetChainAndNodeIndexes(bone2, out chainIndex2, out nodeIndex2);
			solver.GetChainAndNodeIndexes(bone3, out chainIndex3, out nodeIndex3);
			direction = OrthoToBone1(solver, OrthoToLimb(solver, bone2.position - bone1.position));
			defaultLocalDirection = Quaternion.Inverse(bone1.rotation) * direction;
			Vector3 vector = Vector3.Cross((bone3.position - bone1.position).normalized, direction);
			defaultChildDirection = Quaternion.Inverse(bone3.rotation) * vector;
			initiated = true;
		}

		public void SetLimbOrientation(Vector3 upper, Vector3 lower, Vector3 last)
		{
			if (upper == Vector3.zero)
			{
				Debug.LogError("Attempting to set limb orientation to Vector3.zero axis");
			}
			if (lower == Vector3.zero)
			{
				Debug.LogError("Attempting to set limb orientation to Vector3.zero axis");
			}
			if (last == Vector3.zero)
			{
				Debug.LogError("Attempting to set limb orientation to Vector3.zero axis");
			}
			defaultLocalDirection = upper.normalized;
			defaultChildDirection = last.normalized;
		}

		public void LimitBend(float solverWeight, float positionWeight)
		{
			if (initiated)
			{
				Vector3 vector = bone1.rotation * -defaultLocalDirection;
				Vector3 fromDirection = bone3.position - bone2.position;
				bool changed = false;
				Vector3 toDirection = V3Tools.ClampDirection(fromDirection, vector, clampF * solverWeight, 0, out changed);
				Quaternion rotation = bone3.rotation;
				if (changed)
				{
					Quaternion quaternion = Quaternion.FromToRotation(fromDirection, toDirection);
					bone2.rotation = quaternion * bone2.rotation;
				}
				if (positionWeight > 0f)
				{
					Vector3 normal = bone2.position - bone1.position;
					Vector3 tangent = bone3.position - bone2.position;
					Vector3.OrthoNormalize(ref normal, ref tangent);
					Quaternion quaternion2 = Quaternion.FromToRotation(tangent, vector);
					bone2.rotation = Quaternion.Lerp(bone2.rotation, quaternion2 * bone2.rotation, positionWeight * solverWeight);
				}
				if (changed || positionWeight > 0f)
				{
					bone3.rotation = rotation;
				}
			}
		}

		private Vector3 _GetDir(IKSolverFullBody solver)
		{
			if (!initiated)
			{
				return Vector3.zero;
			}
			float num = weight * solver.IKPositionWeight;
			if (bendGoal != null)
			{
				Vector3 vector = bendGoal.position - solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
				if (vector != Vector3.zero)
				{
					direction = vector;
				}
			}
			if (num >= 1f)
			{
				return direction.normalized;
			}
			Vector3 vector2 = solver.GetNode(chainIndex3, nodeIndex3).solverPosition - solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
			Vector3 vector3 = Quaternion.FromToRotation(bone3.position - bone1.position, vector2) * (bone2.position - bone1.position);
			if (solver.GetNode(chainIndex3, nodeIndex3).effectorRotationWeight > 0f)
			{
				Vector3 b = -Vector3.Cross(vector2, solver.GetNode(chainIndex3, nodeIndex3).solverRotation * defaultChildDirection);
				vector3 = Vector3.Lerp(vector3, b, solver.GetNode(chainIndex3, nodeIndex3).effectorRotationWeight);
			}
			if (rotationOffset != Quaternion.identity)
			{
				vector3 = Quaternion.FromToRotation(rotationOffset * vector2, vector2) * rotationOffset * vector3;
			}
			if (num <= 0f)
			{
				return vector3;
			}
			return Vector3.Lerp(vector3, direction.normalized, num);
		}

		private Vector3 OrthoToLimb(IKSolverFullBody solver, Vector3 tangent)
		{
			Vector3 normal = solver.GetNode(chainIndex3, nodeIndex3).solverPosition - solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
			Vector3.OrthoNormalize(ref normal, ref tangent);
			return tangent;
		}

		private Vector3 OrthoToBone1(IKSolverFullBody solver, Vector3 tangent)
		{
			Vector3 normal = solver.GetNode(chainIndex2, nodeIndex2).solverPosition - solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
			Vector3.OrthoNormalize(ref normal, ref tangent);
			return tangent;
		}

		public Vector3 GetStabilizedAnimatedBendDirection()
		{
			Vector3 limb = bone3.position - bone1.position;
			Vector3 upper = bone2.position - bone1.position;
			Vector3 lower = bone3.position - bone2.position;
			Vector3 geomDir = Vector3.ProjectOnPlane(upper, limb);
			float geomSqr = geomDir.sqrMagnitude;
			if (geomSqr > 1E-08f)
			{
				geomDir /= Mathf.Sqrt(geomSqr);
			}
			if (!initiated || defaultLocalDirection.sqrMagnitude <= 1E-08f)
			{
				return (geomSqr > 1E-08f) ? geomDir : upper;
			}
			float bendAngle = Vector3.Angle(upper, lower);
			if (bendAngle >= 15f && geomSqr > 1E-08f)
			{
				return geomDir;
			}
			Vector3 defaultDir = Vector3.ProjectOnPlane(bone1.rotation * defaultLocalDirection, limb);
			float defaultSqr = defaultDir.sqrMagnitude;
			if (defaultSqr <= 1E-08f)
			{
				return (geomSqr > 1E-08f) ? geomDir : (bone1.rotation * defaultLocalDirection);
			}
			defaultDir /= Mathf.Sqrt(defaultSqr);
			if (geomSqr <= 1E-08f || bendAngle <= 3f)
			{
				return defaultDir;
			}
			float t = Mathf.InverseLerp(3f, 15f, bendAngle);
			t = t * t * (3f - 2f * t);
			if (Vector3.Dot(defaultDir, geomDir) < -0.999f)
			{
				return (t < 0.5f) ? defaultDir : geomDir;
			}
			Vector3 blended = Vector3.Slerp(defaultDir, geomDir, t);
			return (blended.sqrMagnitude > 1E-08f) ? blended.normalized : defaultDir;
		}

		public Vector3 GetDir(IKSolverFullBody solver)
		{
			if (!initiated)
			{
				globalOffset = Vector3.zero;
				return Vector3.zero;
			}
			float num = weight * solver.IKPositionWeight;
			if (bendGoal != null)
			{
				Vector3 vector = bendGoal.position + globalOffset - solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
				if (vector != Vector3.zero)
				{
					direction = vector;
				}
			}
			if (usaroverridenBendGoalPositionWeight > 0f)
			{
				Vector3 vector2 = overridenBendGoalPosition + globalOffset - solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
				if (vector2 != Vector3.zero)
				{
					direction = Vector3.Slerp(direction, vector2, usaroverridenBendGoalPositionWeight);
				}
			}
			if (usarCurrentPoseWeight > 0f)
			{
				Vector3 position = bone1.position;
				Vector3 position2 = bone2.position;
				Vector3 position3 = bone3.position;
				float num2 = Vector3.Distance(position, position2) + Vector3.Distance(position2, position3);
				Vector3 vector3 = Math3dCopy.ProjectPointOnLineSegment(position, position3, position2);
				Vector3 vector4 = bone2.position - vector3;
				if (vector4 != Vector3.zero)
				{
					Vector3 b = bone2.position + vector4.normalized * num2 * 10f - position;
					direction = Vector3.Slerp(direction, b, usarCurrentPoseWeight);
				}
			}
			globalOffset = Vector3.zero;
			if (num >= 1f)
			{
				return direction.normalized;
			}
			Vector3 vector5 = solver.GetNode(chainIndex3, nodeIndex3).solverPosition - solver.GetNode(chainIndex1, nodeIndex1).solverPosition;
			Vector3 animBendDir = GetStabilizedAnimatedBendDirection();
			Vector3 vector6 = Vector3.ProjectOnPlane(Quaternion.FromToRotation(bone3.position - bone1.position, vector5) * animBendDir, vector5);
			if (vector6.sqrMagnitude > 1E-08f)
			{
				vector6.Normalize();
			}
			else
			{
				vector6 = Quaternion.FromToRotation(bone3.position - bone1.position, vector5) * (bone2.position - bone1.position);
			}
			float effRotW = solver.GetNode(chainIndex3, nodeIndex3).effectorRotationWeight;
			if (effRotW > 0f)
			{
				Vector3 b2 = -Vector3.Cross(vector5, solver.GetNode(chainIndex3, nodeIndex3).solverRotation * defaultChildDirection);
				if (b2.sqrMagnitude > 1E-08f)
				{
					b2.Normalize();
					if (vector6.sqrMagnitude > 1E-08f)
					{
						vector6 = Vector3.Slerp(vector6, b2, effRotW);
					}
					else
					{
						vector6 = b2;
					}
				}
			}
			if (rotationOffset != Quaternion.identity)
			{
				vector6 = Quaternion.FromToRotation(rotationOffset * vector5, vector5) * rotationOffset * vector6;
			}
			if (num <= 0f)
			{
				return vector6;
			}
			return Vector3.Lerp(vector6, direction.normalized, num);
		}
	}
}
