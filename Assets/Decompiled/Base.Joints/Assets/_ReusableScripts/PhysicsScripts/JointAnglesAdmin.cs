using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public sealed class JointAnglesAdmin : BaseJointAdminNoUpdateEvent<JointAnglesAdmin.Configuracion>
	{
		[Serializable]
		public class Configuracion : BaseConfig
		{
			[Serializable]
			public class Target
			{
				[Tooltip("usa los axis del joint")]
				public Vector3 axis = Vector3.zero;

				[Range(-180f, 180f)]
				public float angle;
			}

			public float lowAngularXLimit;

			public float highAngularXLimit;

			public float angularYLimit;

			public float angularZLimit;

			public Target target = new Target();
		}

		[SerializeField]
		[ReadOnlyUI]
		private Quaternion m_JointTransformInitialRotation;

		[SerializeField]
		[ReadOnlyUI]
		private Quaternion m_ConnectedTransformInitialRotation;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			UpdateInitialJointRotations();
		}

		protected override void OnFix()
		{
			base.joint.lowAngularXLimit = new SoftJointLimit
			{
				contactDistance = Mathf.Abs(base.configuracion.lowAngularXLimit * 0.5f),
				limit = base.configuracion.lowAngularXLimit
			};
			base.joint.highAngularXLimit = new SoftJointLimit
			{
				contactDistance = base.configuracion.highAngularXLimit * 0.5f,
				limit = base.configuracion.highAngularXLimit
			};
			base.joint.angularYLimit = new SoftJointLimit
			{
				contactDistance = base.configuracion.angularYLimit * 0.5f,
				limit = base.configuracion.angularYLimit
			};
			base.joint.angularZLimit = new SoftJointLimit
			{
				contactDistance = base.configuracion.angularZLimit * 0.5f,
				limit = base.configuracion.angularZLimit
			};
			Configuracion.Target target = base.configuracion.target;
			if (target.angle != 0f && target.axis != Vector3.zero)
			{
				base.joint.targetRotation = Quaternion.AngleAxis(target.angle, target.axis);
			}
			else
			{
				base.joint.targetRotation = Quaternion.identity;
			}
		}

		public void ResetConnectedTransformRotation()
		{
			Quaternion quaternion = Quaternion.LookRotation(Vector3.Cross(base.joint.axis, base.joint.secondaryAxis).normalized, base.joint.secondaryAxis);
			base.joint.connectedBody.transform.rotation = base.joint.transform.rotation * quaternion * m_ConnectedTransformInitialRotation;
		}

		public void ResetJointTransformRotation()
		{
			Quaternion rotation = Quaternion.LookRotation(Vector3.Cross(base.joint.axis, base.joint.secondaryAxis).normalized, base.joint.secondaryAxis);
			base.joint.transform.rotation = base.joint.connectedBody.transform.rotation * Quaternion.Inverse(rotation) * m_JointTransformInitialRotation;
		}

		public void ClearTargetRotation()
		{
			base.joint.targetRotation = Quaternion.identity;
		}

		public void UpdateInitialJointRotations()
		{
			UpdateInitialJointRotationsFormPoses(base.joint.transform.rotation, base.joint.connectedBody.transform.rotation);
		}

		public void UpdateInitialJointRotationsFormPoses(Quaternion jointTransformWorldRotation, Quaternion jointConnectedWorldRotation, Vector3? localJointRotationOffset = null)
		{
			CalculeJointInitialRotation(out m_JointTransformInitialRotation, out m_ConnectedTransformInitialRotation, base.joint, jointTransformWorldRotation, jointConnectedWorldRotation, localJointRotationOffset);
		}

		public void SetTargetRotation(Quaternion worldSpaceRotation, Vector3? localJointRotationOffset = null)
		{
			base.joint.targetRotation = CalculeJointRotationTarget(base.joint, base.joint.transform, worldSpaceRotation, m_ConnectedTransformInitialRotation, localJointRotationOffset);
		}

		public void SetTargetRotation(Transform target)
		{
			SetTargetRotation(target.rotation);
		}

		public static void CalculeJointInitialRotation(out Quaternion m_JointTransformInitialRotation, out Quaternion m_ConnectedTransformInitialRotation, ConfigurableJoint joint, Quaternion jointTransformWorldRotation, Quaternion jointConnectedWorldRotation, Vector3? localJointRotationOffset = null)
		{
			Quaternion quaternion = Quaternion.LookRotation(Vector3.Cross(joint.axis, joint.secondaryAxis).normalized, joint.secondaryAxis);
			if (localJointRotationOffset.HasValue)
			{
				quaternion *= Quaternion.Euler(localJointRotationOffset.Value);
			}
			m_JointTransformInitialRotation = Quaternion.Inverse(jointConnectedWorldRotation * Quaternion.Inverse(quaternion)) * jointTransformWorldRotation;
			m_ConnectedTransformInitialRotation = Quaternion.Inverse(jointTransformWorldRotation * quaternion) * jointConnectedWorldRotation;
		}

		public static Quaternion CalculeJointRotationTarget(ConfigurableJoint joint, Transform jointTransform, Quaternion worldSpaceRotation, Quaternion m_ConnectedTransformInitialRotation, Vector3? localJointRotationOffset = null)
		{
			Quaternion quaternion = Quaternion.LookRotation(Vector3.Cross(joint.axis, joint.secondaryAxis).normalized, joint.secondaryAxis);
			if (localJointRotationOffset.HasValue)
			{
				quaternion *= Quaternion.Euler(localJointRotationOffset.Value);
			}
			return Quaternion.Inverse(jointTransform.rotation * quaternion * m_ConnectedTransformInitialRotation) * worldSpaceRotation;
		}
	}
}
