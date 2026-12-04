using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public sealed class JointAxisAdmin : BaseJointAdminNoUpdateEvent<JointAxisAdmin.Configuracion>
	{
		[Serializable]
		public class Configuracion : BaseConfig
		{
			public Vector3 localUpAxis = Vector3.up;

			public Vector3 localRightAxis = Vector3.right;
		}

		private Vector3 m_LocalF;

		private Vector3 m_LocalR;

		private Vector3 m_LocalU;

		public Vector3 localForward => m_LocalF;

		public Vector3 worldForward => base.ownTransform.TransformDirection(m_LocalF).normalized;

		public Vector3 jointForward => m_LocalF;

		public Vector3 jointUp => base.joint.secondaryAxis;

		public Vector3 jointRight => base.joint.axis;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			RecalculeAxis();
		}

		protected override void OnFix()
		{
			RecalculeAxis();
		}

		public void RecalculeAxis()
		{
			if (!(base.joint.connectedBody == null))
			{
				Transform target = base.joint.connectedBody.transform;
				RecalculeAxisTo(target);
			}
		}

		public void RecalculeAxisTo(Transform target)
		{
			RecalculeAxisTo(target.position);
		}

		public void RecalculeAxisTo(Vector3 worldPosition)
		{
			if (!Mathf.Approximately(1f, base.configuracion.localUpAxis.sqrMagnitude))
			{
				base.configuracion.localUpAxis = base.configuracion.localUpAxis.normalized;
			}
			if (!Mathf.Approximately(1f, base.configuracion.localRightAxis.sqrMagnitude))
			{
				base.configuracion.localRightAxis = base.configuracion.localRightAxis.normalized;
			}
			Vector3 normalized = (worldPosition - base.ownTransform.position).normalized;
			if (normalized == Vector3.zero)
			{
				normalized = Vector3.Cross(base.ownTransform.TransformDirection(base.configuracion.localRightAxis), base.ownTransform.TransformDirection(base.configuracion.localUpAxis)).normalized;
			}
			Vector3 vector = (m_LocalF = base.ownTransform.InverseTransformDirection(normalized).normalized);
			Vector3 localUpAxis = base.configuracion.localUpAxis;
			Vector3 normalized2 = Vector3.Cross(localUpAxis, vector).normalized;
			localUpAxis = Vector3.Cross(vector, normalized2).normalized;
			Vector3 localR = (base.joint.axis = normalized2);
			m_LocalR = localR;
			localR = (base.joint.secondaryAxis = localUpAxis);
			m_LocalU = localR;
			if (Application.isEditor)
			{
				if (m_LocalR == Vector3.zero)
				{
					Debug.LogError("axis primario de joint es zero", base.joint);
				}
				if (m_LocalU == Vector3.zero)
				{
					Debug.LogError("secondaryAxis  de joint es zero", base.joint);
				}
			}
		}

		private void OnDrawGizmosSelected()
		{
			if (!(base.joint == null) && !(base.joint.connectedBody == null))
			{
				_ = base.transform;
				Transform obj = base.joint.connectedBody.transform;
				Vector3 position = base.ownTransform.position;
				float magnitude = (obj.position - position).magnitude;
				Vector3 vector = base.ownTransform.TransformDirection(base.joint.secondaryAxis);
				Vector3 vector2 = base.ownTransform.TransformDirection(base.joint.axis);
				Vector3 normalized = Vector3.Cross(vector2, vector).normalized;
				DebugExtension.DrawArrow(position, vector * (magnitude * 0.25f + 0.01f), Color.green);
				DebugExtension.DrawArrow(position, vector2 * (magnitude * 0.25f + 0.01f), Color.red);
				DebugExtension.DrawArrow(position, normalized * (magnitude * 0.25f + 0.01f), Color.blue);
			}
		}
	}
}
