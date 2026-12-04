using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.EmulatedConstraintsV2
{
	public abstract class JointLinearMotionConstraintBase : JointConstraint
	{
		public enum MotionConstraint
		{
			X,
			Y,
			Z
		}

		public bool debugDrawPlaneSolved;

		public bool debugDrawJointMotion;

		public bool activarSiEstaLocked;

		public MotionConstraint motionConstraint;

		public float limitModPositivo = 6f;

		public float limitModNegativo = 1.5f;

		[Range(0f, 1f)]
		public float reduccionDeDistanciaLimiteAlAplicar = 0.95f;

		public bool limited
		{
			get
			{
				switch (motionConstraint)
				{
				case MotionConstraint.X:
					if (joint.xMotion != ConfigurableJointMotion.Limited)
					{
						if (activarSiEstaLocked)
						{
							return joint.xMotion == ConfigurableJointMotion.Locked;
						}
						return false;
					}
					return true;
				case MotionConstraint.Y:
					if (joint.yMotion != ConfigurableJointMotion.Limited)
					{
						if (activarSiEstaLocked)
						{
							return joint.yMotion == ConfigurableJointMotion.Locked;
						}
						return false;
					}
					return true;
				case MotionConstraint.Z:
					if (joint.zMotion != ConfigurableJointMotion.Limited)
					{
						if (activarSiEstaLocked)
						{
							return joint.zMotion == ConfigurableJointMotion.Locked;
						}
						return false;
					}
					return true;
				default:
					throw new ArgumentOutOfRangeException(motionConstraint.ToString());
				}
			}
		}

		protected override void OnUpdate()
		{
			if (limited)
			{
				if (joint.swapBodies)
				{
					throw new NotSupportedException();
				}
				if (joint.configuredInWorldSpace)
				{
					throw new NotSupportedException();
				}
				if (isInverted)
				{
					throw new NotSupportedException("TODO");
				}
				NotInvertedSolveV3();
			}
		}

		private void NotInvertedSolveV3()
		{
			Transform transform = joint.transform;
			Vector3 position = transform.position;
			Matrix4x4 matrix4x = distanceAdmin.ObtenerJointNotInvertedLocalToWolrdMatrix();
			Vector3 vector = matrix4x.MultiplyPoint3x4(Vector3.zero);
			Vector3 normalized = matrix4x.MultiplyVector(LocalMotionVector()).normalized;
			_ = debugDrawJointMotion;
			Vector3 vector2 = Math3d.ProjectPointOnPlane(normalized, vector, position);
			Vector3 vector3 = position - vector2;
			float magnitude = vector3.magnitude;
			if (ExtendedMonoBehaviour.AlmostEqual(magnitude, 0f, 0.0001f))
			{
				return;
			}
			float num = Vector3.Dot(-normalized, vector3.normalized);
			if (ExtendedMonoBehaviour.AlmostEqual(num, 0f))
			{
				return;
			}
			bool flag = num > 0f;
			float num2 = ((!flag) ? (joint.linearLimit.limit * limitModNegativo) : (joint.linearLimit.limit * limitModPositivo));
			if (!(magnitude <= num2))
			{
				Vector3 planePoint = vector + -normalized * num2 * (flag ? 1 : (-1)) * reduccionDeDistanciaLimiteAlAplicar;
				Vector3 vector4 = Math3d.ProjectPointOnPlane(normalized, planePoint, position);
				if (debugDrawPlaneSolved)
				{
					_ = vector4 - transform.position;
				}
				transform.position = vector4;
			}
		}

		[Obsolete]
		private void NotInvertedSolveV2()
		{
			Transform transform = joint.transform;
			Vector3 planePoint = distanceAdmin.ObtenerDefaultPositionDeJoint();
			Vector3 position = transform.position;
			Vector3 normalized = WorldMotionVector().normalized;
			Vector3 vector = Math3d.ProjectPointOnPlane(normalized, planePoint, position);
			Vector3 vector2 = position - vector;
			float magnitude = vector2.magnitude;
			if (ExtendedMonoBehaviour.AlmostEqual(magnitude, 0f, 0.0001f))
			{
				return;
			}
			float num = Vector3.Dot(-normalized, vector2.normalized);
			if (!ExtendedMonoBehaviour.AlmostEqual(num, 0f))
			{
				bool flag = num > 0f;
				float num2 = ((!flag) ? (joint.linearLimit.limit * limitModNegativo) : (joint.linearLimit.limit * limitModPositivo));
				if (!(magnitude <= num2))
				{
					Vector3 planePoint2 = vector + -normalized * num2 * (flag ? 1 : (-1));
					Vector3 vector3 = Math3d.ProjectPointOnPlane(normalized, planePoint2, position);
					_ = vector3 - transform.position;
					transform.position = vector3;
				}
			}
		}

		[Obsolete("asi es para cuando esta invertido, necesita testings")]
		private void NotInvertedSolve()
		{
			Transform transform = joint.connectedBody.transform;
			Vector3 planePoint = distanceAdmin.ObtenerDefaultPositionDeJoint();
			Vector3 position = transform.position;
			Vector3 normalized = WorldMotionVector().normalized;
			Vector3 vector = Math3d.ProjectPointOnPlane(normalized, planePoint, position);
			Vector3 vector2 = position - vector;
			float magnitude = vector2.magnitude;
			if (ExtendedMonoBehaviour.AlmostEqual(magnitude, 0f, 0.0001f))
			{
				return;
			}
			float num = Vector3.Dot(normalized, vector2.normalized);
			if (!ExtendedMonoBehaviour.AlmostEqual(num, 0f))
			{
				bool flag = num > 0f;
				float num2 = ((!flag) ? (joint.linearLimit.limit * limitModNegativo) : (joint.linearLimit.limit * limitModPositivo));
				if (!(magnitude <= num2))
				{
					Vector3 position2 = vector + normalized * num2 * (flag ? 1 : (-1));
					transform.position = position2;
				}
			}
		}

		private Vector3 LocalMotionVector()
		{
			return motionConstraint switch
			{
				MotionConstraint.X => Vector3.right, 
				MotionConstraint.Y => Vector3.up, 
				MotionConstraint.Z => Vector3.forward, 
				_ => throw new ArgumentOutOfRangeException(motionConstraint.ToString()), 
			};
		}

		private Vector3 WorldMotionVector()
		{
			return motionConstraint switch
			{
				MotionConstraint.X => joint.transform.TransformDirection(joint.axis), 
				MotionConstraint.Y => joint.transform.TransformDirection(joint.secondaryAxis), 
				MotionConstraint.Z => joint.transform.TransformDirection(Vector3.Cross(joint.axis, joint.secondaryAxis).normalized), 
				_ => throw new ArgumentOutOfRangeException(motionConstraint.ToString()), 
			};
		}
	}
}
