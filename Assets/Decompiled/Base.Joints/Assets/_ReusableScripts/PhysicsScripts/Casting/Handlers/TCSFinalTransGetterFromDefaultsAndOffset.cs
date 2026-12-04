using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Casting.Handlers
{
	public sealed class TCSFinalTransGetterFromDefaultsAndOffset : CustomUpdatedMonobehaviourBase, IToColliderSurfaceFinalPositionRotationGetter, ITCSInicializable
	{
		[Range(0f, 1f)]
		public float xPlaneFixWeight = 0.8f;

		[Range(0f, 1f)]
		public float normalRotationWeight = 0.5f;

		[SerializeField]
		private Vector3 m_xLocalPlane;

		[SerializeField]
		private Vector3 m_yLocalPlane;

		[Header("empty to parent")]
		[SerializeField]
		private Transform m_from;

		public Vector3 rotationOffSet;

		public Vector3 positionOffSet;

		private Vector3 m_localDefaultPosition;

		private Quaternion m_localDefaultRotation;

		public void TCSInicializar()
		{
			if (m_xLocalPlane == Vector3.zero)
			{
				throw new InvalidOperationException();
			}
			if (m_yLocalPlane == Vector3.zero)
			{
				throw new InvalidOperationException();
			}
			if (m_from == null)
			{
				m_localDefaultPosition = base.transform.localPosition;
				m_localDefaultRotation = base.transform.localRotation;
			}
			else
			{
				m_localDefaultPosition = m_from.InverseTransformPoint(base.transform.position);
				m_localDefaultRotation = Quaternion.Inverse(m_from.rotation) * base.transform.rotation;
			}
		}

		public void ObtenerOnFail(out Vector3 position, out Quaternion rotation, Vector3 castPosition, Vector3 castDirection, float castDistance)
		{
			if (m_from == null)
			{
				position = base.transform.parent.TransformPoint(m_localDefaultPosition);
				rotation = base.transform.parent.rotation * m_localDefaultRotation;
			}
			else
			{
				position = m_from.TransformPoint(m_localDefaultPosition);
				rotation = m_from.rotation * m_localDefaultRotation;
			}
		}

		public void Obtener(out Vector3 position, out Quaternion rotation, RaycastHit hit, Vector3 castPosition, Vector3 castDirection, float castDistance)
		{
			position = hit.point;
			Quaternion quaternion = ((!(m_from == null)) ? (m_from.rotation * m_localDefaultRotation) : (base.transform.parent.rotation * m_localDefaultRotation));
			position += quaternion * positionOffSet;
			Vector3 b = Math3d.ProjectVectorOnPlane(quaternion * m_xLocalPlane, -hit.normal);
			b = Vector3.Slerp(-hit.normal, b, xPlaneFixWeight).normalized;
			Quaternion b2 = Quaternion.Inverse(Quaternion.LookRotation(quaternion * -m_yLocalPlane)) * Quaternion.LookRotation(b);
			rotation = quaternion * Quaternion.Slerp(Quaternion.identity, b2, normalRotationWeight);
			rotation *= Quaternion.Euler(rotationOffSet);
		}
	}
}
