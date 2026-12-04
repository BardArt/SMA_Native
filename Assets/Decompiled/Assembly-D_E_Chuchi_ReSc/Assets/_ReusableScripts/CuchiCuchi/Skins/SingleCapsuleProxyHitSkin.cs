using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class SingleCapsuleProxyHitSkin : SingleProxyHitSkin
	{
		[Serializable]
		public class CapsuleCheck : ColliderChecker<CapsuleCollider>
		{
			[SerializeField]
			protected float m_offsetEnMetros;

			public CapsuleCheck(CapsuleCollider collider, float offsetEnMetros)
				: base(collider)
			{
				m_offsetEnMetros = offsetEnMetros;
			}

			public sealed override int DoCheck(Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction, float offsetMod)
			{
				Vector3 vector = m_collider.direction switch
				{
					0 => Vector3.right, 
					1 => Vector3.up, 
					2 => Vector3.forward, 
					_ => throw new ArgumentOutOfRangeException(m_collider.direction.ToString()), 
				};
				float num = m_collider.height / 2f - m_collider.radius;
				Vector3 position = m_collider.center + vector * num;
				Vector3 position2 = m_collider.center - vector * num;
				return PhysicsCast.OverlapCapsuleNonAlloc(m_collider.transform.TransformPoint(position), m_collider.transform.TransformPoint(position2), currentColliderEscala * (m_collider.radius + m_offsetEnMetros * offsetMod), results, layerMask, queryTriggerInteraction);
			}
		}

		[ReadOnlyUI]
		[SerializeField]
		private CapsuleCheck m_Check;

		public void Init(CapsuleCollider mainCollider, Side side, BodyPartEnum parte, Transform boneTarget, Skin VisualSkin, LayerMask layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			m_Check = new CapsuleCheck(mainCollider, 0.003f);
			InitSingle(mainCollider, side, parte, boneTarget, VisualSkin, layerMask, queryTriggerInteraction);
		}

		protected override ColliderCheckerBase ObtenerCheck()
		{
			return m_Check;
		}

		protected sealed override bool DetectedColliderIsValid(Collider other)
		{
			return true;
		}
	}
}
