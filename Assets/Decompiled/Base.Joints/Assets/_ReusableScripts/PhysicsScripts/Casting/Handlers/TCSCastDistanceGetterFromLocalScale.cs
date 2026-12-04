using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Casting.Handlers
{
	public sealed class TCSCastDistanceGetterFromLocalScale : CustomUpdatedMonobehaviourBase, IToColliderSurfaceCastDistanceGetter, ITCSInicializable
	{
		[SerializeField]
		private float m_localScale;

		[SerializeField]
		private float m_negativeLocalScale;

		public void TCSInicializar()
		{
			if (m_localScale <= 0f)
			{
				throw new InvalidOperationException();
			}
			if (m_negativeLocalScale < 0f)
			{
				throw new InvalidOperationException();
			}
		}

		public float ObtenerCastDistance(Vector3 castPosition, Vector3 castDirection, out float negativeCastDirectionOffset)
		{
			float num = base.transform.lossyScale.Escala();
			negativeCastDirectionOffset = Mathf.Abs(m_negativeLocalScale) * num;
			return Mathf.Abs(m_localScale) * num + negativeCastDirectionOffset;
		}
	}
}
