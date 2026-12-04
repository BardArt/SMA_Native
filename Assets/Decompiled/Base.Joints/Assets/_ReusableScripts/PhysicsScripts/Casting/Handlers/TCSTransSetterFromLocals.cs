using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Casting.Handlers
{
	public sealed class TCSTransSetterFromLocals : CustomUpdatedMonobehaviourBase, IToColliderSurfaceFinalPositionRotationSetter, ITCSInicializable
	{
		[Header("empty to parent")]
		[SerializeField]
		private Transform m_from;

		public float translationSpeed = 0.1f;

		public float rotationSpeed = 250f;

		private Vector3 m_localPositionTarget;

		private Quaternion m_localRotationTarget;

		private Vector3 m_SmoothLocalPositionTarget;

		private Quaternion m_SmoothlocalRotationTarget;

		public void TCSInicializar()
		{
			if (m_from == null)
			{
				m_localPositionTarget = base.transform.localPosition;
				m_localRotationTarget = base.transform.localRotation;
			}
			else
			{
				m_localPositionTarget = m_from.InverseTransformPoint(base.transform.position);
				m_localRotationTarget = Quaternion.Inverse(m_from.rotation) * base.transform.rotation;
			}
			m_SmoothLocalPositionTarget = m_localPositionTarget;
			m_SmoothlocalRotationTarget = m_localRotationTarget;
		}

		public void Registrar(Vector3 position, Quaternion rotation)
		{
			if (m_from == null)
			{
				m_localPositionTarget = base.transform.parent.InverseTransformPoint(position);
				m_localRotationTarget = Quaternion.Inverse(base.transform.parent.rotation) * rotation;
			}
			else
			{
				m_localPositionTarget = m_from.InverseTransformPoint(position);
				m_localRotationTarget = Quaternion.Inverse(m_from.rotation) * rotation;
			}
		}

		public void Actualizar()
		{
			m_SmoothLocalPositionTarget = Vector3.MoveTowards(m_SmoothLocalPositionTarget, m_localPositionTarget, Time.deltaTime * translationSpeed);
			m_SmoothlocalRotationTarget = Quaternion.RotateTowards(m_SmoothlocalRotationTarget, m_localRotationTarget, Time.deltaTime * rotationSpeed);
			Vector3 position;
			Quaternion rotation;
			if (m_from == null)
			{
				position = base.transform.parent.TransformPoint(m_SmoothLocalPositionTarget);
				rotation = base.transform.parent.rotation * m_SmoothlocalRotationTarget;
			}
			else
			{
				position = m_from.InverseTransformPoint(m_SmoothLocalPositionTarget);
				rotation = m_from.rotation * m_SmoothlocalRotationTarget;
			}
			base.transform.SetPositionAndRotation(position, rotation);
		}
	}
}
