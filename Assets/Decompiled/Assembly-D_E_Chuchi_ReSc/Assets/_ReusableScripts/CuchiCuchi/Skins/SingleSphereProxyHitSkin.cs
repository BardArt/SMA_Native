using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class SingleSphereProxyHitSkin : SingleProxyHitSkin
	{
		[Serializable]
		public class SphereCheck : ColliderChecker<SphereCollider>
		{
			[SerializeField]
			protected float m_offsetEnMetros;

			public SphereCheck(SphereCollider collider, float offsetEnMetros)
				: base(collider)
			{
				m_offsetEnMetros = offsetEnMetros;
			}

			public sealed override int DoCheck(Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction, float offsetMod)
			{
				Transform transform = m_collider.transform;
				Vector3 center = m_collider.center;
				return PhysicsCast.OverlapSphereNonAlloc(transform.TransformPoint(center), currentColliderEscala * (m_collider.radius + m_offsetEnMetros * offsetMod), results, layerMask, queryTriggerInteraction);
			}
		}

		[ReadOnlyUI]
		[SerializeField]
		private SphereCheck m_SphereCheck;

		public void Init(SphereCollider mainCollider, Side side, BodyPartEnum parte, Transform boneTarget, Skin VisualSkin, LayerMask layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			m_SphereCheck = new SphereCheck(mainCollider, 0.003f);
			InitSingle(mainCollider, side, parte, boneTarget, VisualSkin, layerMask, queryTriggerInteraction);
		}

		protected override ColliderCheckerBase ObtenerCheck()
		{
			return m_SphereCheck;
		}

		protected override bool DetectedColliderIsValid(Collider other)
		{
			return true;
		}
	}
}
