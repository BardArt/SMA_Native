using System;
using System.Collections.Generic;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class MultipleProxyHitSkin<TCollider> : EmulatedHitSkin where TCollider : Collider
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

		public override Rigidbody rigid => null;

		public void Init(IReadOnlyList<TCollider> colliderss, Side side, BodyPartEnum parte, Transform boneTarget, Skin VisualSkin, LayerMask layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			if (colliderss == null || colliderss.Count == 0)
			{
				throw new ArgumentNullException("collider", "collider null reference.");
			}
			m_layerMask = layerMask;
			m_queryTriggerInteraction = queryTriggerInteraction;
			m_side = side;
			foreach (TCollider item in colliderss)
			{
				if (m_skinCollidersSet.Add(item))
				{
					m_skinColliders.Add(item);
					ColliderCheckerBase colliderCheckerBase = ObtenerCheckDeCollider(item);
					if (colliderCheckerBase == null)
					{
						throw new ArgumentNullException("check", "check null reference.");
					}
					if (colliderCheckerBase.ownCollider == null)
					{
						throw new ArgumentNullException("check.ownCollider", "check.ownCollider null reference.");
					}
					m_checks.Add(colliderCheckerBase);
				}
			}
			InitEmulated(parte, boneTarget, VisualSkin);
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

		protected abstract ColliderCheckerBase ObtenerCheckDeCollider(TCollider col);

		protected sealed override bool UsaPhysicsRelativeVelocity(IColisionEmuladaData data, ColliderCheckerBase checker, RaycastHit hit, Vector3 emulatedRelativeVelocity, out Vector3 physicsRelativeVelocity)
		{
			physicsRelativeVelocity = default(Vector3);
			return false;
		}
	}
}
