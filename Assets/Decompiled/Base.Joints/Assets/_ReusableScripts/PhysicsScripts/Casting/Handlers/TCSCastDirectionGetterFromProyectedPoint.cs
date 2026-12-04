using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Casting.Handlers
{
	public sealed class TCSCastDirectionGetterFromProyectedPoint : CustomUpdatedMonobehaviourBase, IToColliderSurfaceCastDirectionGetter, ITCSInicializable
	{
		[SerializeField]
		private Transform m_from;

		[SerializeField]
		private Vector3 m_fromLocalNormal;

		public void TCSInicializar()
		{
			if (m_from == null)
			{
				throw new ArgumentNullException("m_from", "m_from null reference.");
			}
			if (m_fromLocalNormal == Vector3.zero)
			{
				throw new InvalidOperationException();
			}
		}

		public Vector3 ObtenerCastDirection(Vector3 castPosition)
		{
			Vector3 vector = Math3d.ProjectPointOnPlane(m_from.TransformDirection(m_fromLocalNormal), m_from.position, castPosition);
			return m_from.position - vector;
		}
	}
}
