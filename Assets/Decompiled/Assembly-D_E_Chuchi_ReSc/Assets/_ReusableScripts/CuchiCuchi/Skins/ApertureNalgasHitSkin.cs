using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class ApertureNalgasHitSkin : SingleSphereProxyHitSkin
	{
		private IHole m_vagHole;

		public void Init(IHole vagHole, Skin VisualSkin, SphereCollider mainCollider, Side side, BodyPartEnum parte, Transform boneTarget, LayerMask layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			if (vagHole == null)
			{
				throw new ArgumentNullException("vagHole", "vagHole null reference.");
			}
			m_vagHole = vagHole;
			Init(mainCollider, side, parte, boneTarget, VisualSkin, layerMask, queryTriggerInteraction);
		}

		protected override bool DetectedColliderIsValid(Collider other)
		{
			if (!base.DetectedColliderIsValid(other))
			{
				return false;
			}
			if (m_vagHole.isPenetrated && m_vagHole.IsPenetratedBy(other))
			{
				return false;
			}
			return true;
		}
	}
}
