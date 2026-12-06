using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class ConvexDynamicSkin : DynamicHitSkin
	{
		private Vector3 m_velocityBeforeCollisions;

		public Vector3 velocityBeforeCollisions => m_velocityBeforeCollisions;

		protected abstract BodyPartEnum? requiereBodyPartEnumCalculoConvex { get; }

		public sealed override BodyPartEnum? requiereBodyPartEnumCalculo => requiereBodyPartEnumCalculoConvex;

		public sealed override int updateEvent4Index => 30;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			try
			{
				m_dynamicCollider.convex = true;
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Exception ahead, " + base.name, base.gameObject);
				throw ex;
			}
		}

		[Obsolete("", true)]
		public override void UpdateCollider()
		{
			if (!m_dynamicCollider.convex)
			{
				m_dynamicCollider.convex = true;
			}
			base.UpdateCollider();
		}

		protected override void Scheduling()
		{
			base.Scheduling();
			if (!m_dynamicCollider.convex)
			{
				m_dynamicCollider.convex = true;
			}
		}

		public override void OnUpdateEvent4()
		{
			m_velocityBeforeCollisions = rigid.linearVelocity;
		}
	}
}
