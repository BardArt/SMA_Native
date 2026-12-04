using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Casting.Handlers
{
	public sealed class TCSCastDirectionGetterFromDefaultLocalAxis : CustomUpdatedMonobehaviourBase, IToColliderSurfaceCastDirectionGetter, ITCSInicializable
	{
		[Header("empty to parent")]
		[SerializeField]
		private Transform m_from;

		[SerializeField]
		private Vector3 m_LocalAxis;

		private Vector3 m_localDefaultAxis;

		public void TCSInicializar()
		{
			if (m_LocalAxis == Vector3.zero)
			{
				throw new InvalidOperationException();
			}
			if (m_from == null)
			{
				m_localDefaultAxis = base.transform.parent.InverseTransformDirection(base.transform.TransformDirection(m_LocalAxis));
			}
			else
			{
				m_localDefaultAxis = m_from.InverseTransformDirection(base.transform.TransformDirection(m_LocalAxis));
			}
		}

		public Vector3 ObtenerCastDirection(Vector3 castPosition)
		{
			if (m_from == null)
			{
				return base.transform.parent.TransformDirection(m_localDefaultAxis);
			}
			return m_from.TransformDirection(m_localDefaultAxis);
		}

		private void OnDrawGizmosSelected()
		{
			if (!(m_LocalAxis == Vector3.zero) && !Application.isPlaying)
			{
				Vector3 direction = ((!(m_from == null)) ? m_from.InverseTransformDirection(base.transform.TransformDirection(m_LocalAxis)) : base.transform.parent.InverseTransformDirection(base.transform.TransformDirection(m_LocalAxis)));
				Vector3 normalized = ((!(m_from == null)) ? m_from.TransformDirection(direction) : base.transform.parent.TransformDirection(direction)).normalized;
				DebugExtension.DrawArrow(base.transform.position, normalized * 0.2f, Color.magenta);
				DebugExtension.DrawArrow(base.transform.position, -normalized * 0.2f, Color.magenta);
			}
		}
	}
}
