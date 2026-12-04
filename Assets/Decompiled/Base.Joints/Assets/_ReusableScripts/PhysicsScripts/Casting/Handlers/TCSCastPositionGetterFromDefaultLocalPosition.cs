using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Casting.Handlers
{
	public sealed class TCSCastPositionGetterFromDefaultLocalPosition : CustomUpdatedMonobehaviourBase, IToColliderSurfaceCastPositionGetter, ITCSInicializable
	{
		[Header("empty to parent")]
		[SerializeField]
		private Transform m_from;

		private Vector3 m_localDefaultPosition;

		public void TCSInicializar()
		{
			if (m_from == null)
			{
				m_localDefaultPosition = base.transform.localPosition;
			}
			else
			{
				m_localDefaultPosition = m_from.InverseTransformPoint(base.transform.position);
			}
		}

		public Vector3 ObtenerCastPosition()
		{
			if (m_from == null)
			{
				return base.transform.parent.TransformPoint(m_localDefaultPosition);
			}
			return m_from.TransformPoint(m_localDefaultPosition);
		}
	}
}
