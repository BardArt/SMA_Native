using System;
using System.Collections.Generic;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class SingleProxyHitSkin : EmulatedHitSkin
	{
		[ReadOnlyUI]
		[SerializeField]
		private Side m_side;

		[ReadOnlyUI]
		[SerializeField]
		private List<Collider> m_skinColliders = new List<Collider>();

		private HashSet<Collider> m_skinCollidersSet = new HashSet<Collider>();

		[SerializeField]
		private LayerMask m_layerMask;

		[SerializeField]
		private QueryTriggerInteraction m_queryTriggerInteraction;

		private List<ColliderCheckerBase> m_checks = new List<ColliderCheckerBase>();

		public override Side side => m_side;

		public override List<Collider> skinColliders => m_skinColliders;

		public override HashSet<Collider> skinCollidersSet => m_skinCollidersSet;

		public override Rigidbody rigid => m_skinColliders[0].attachedRigidbody;

		public void InitSingle(Collider mainCollider, Side side, BodyPartEnum parte, Transform BoneTarget, Skin VisualSkin, LayerMask layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			if (mainCollider == null)
			{
				throw new ArgumentNullException("mainCollider", "mainCollider null reference.");
			}
			m_layerMask = layerMask;
			m_queryTriggerInteraction = queryTriggerInteraction;
			m_side = side;
			m_skinColliders.Add(mainCollider);
			m_skinCollidersSet.Add(mainCollider);
			ColliderCheckerBase colliderCheckerBase = ObtenerCheck();
			if (colliderCheckerBase == null)
			{
				throw new ArgumentNullException("check", "check null reference.");
			}
			if (colliderCheckerBase.ownCollider == null)
			{
				throw new ArgumentNullException("check.ownCollider", "check.ownCollider null reference.");
			}
			m_checks.Add(colliderCheckerBase);
			InitEmulated(parte, BoneTarget, VisualSkin);
		}

		protected sealed override int ObtenerLayersDeCasteo()
		{
			if (!base.isHitSkinInit)
			{
				throw new NotSupportedException();
			}
			return m_layerMask;
		}

		protected sealed override QueryTriggerInteraction ObtenerQueryTriggerInteraction()
		{
			if (!base.isHitSkinInit)
			{
				throw new NotSupportedException();
			}
			return m_queryTriggerInteraction;
		}

		protected sealed override IReadOnlyList<ColliderCheckerBase> ObtenerChecks()
		{
			return m_checks;
		}

		protected abstract ColliderCheckerBase ObtenerCheck();

		protected sealed override bool UsaPhysicsRelativeVelocity(IColisionEmuladaData data, ColliderCheckerBase checker, RaycastHit hit, Vector3 emulatedRelativeVelocity, out Vector3 physicsRelativeVelocity)
		{
			physicsRelativeVelocity = default(Vector3);
			return false;
		}
	}
}
