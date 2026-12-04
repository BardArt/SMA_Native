using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class ColliderChecker<TCollider> : EmulatedHitSkin.ColliderCheckerBase where TCollider : Collider
	{
		private IStepVelocitySaverEmulated m_saver;

		[SerializeField]
		protected TCollider m_collider;

		public sealed override Collider ownCollider => m_collider;

		public sealed override IStepVelocitySaverEmulated saver => m_saver;

		public ColliderChecker(TCollider collider)
		{
			if (collider == null)
			{
				throw new ArgumentNullException("collider", "collider null reference.");
			}
			m_collider = collider;
			m_saver = ((collider.attachedRigidbody != null) ? collider.attachedRigidbody.transform : collider.transform).GetComponentNotNull<EmulatedStepVelocitySaver>();
		}
	}
}
