using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class VagLabioMultipleHitSkin : MultipleSphereProxyHitSkin
	{
		private IHole m_anusHole;

		public void Init(IHole anusHole, Skin VisualSkin, IReadOnlyList<SphereCollider> colliderss, Side side, BodyPartEnum parte, Transform boneTarget, LayerMask layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			if (anusHole == null)
			{
				throw new ArgumentNullException("anusHole", "anusHole null reference.");
			}
			m_anusHole = anusHole;
			Init(colliderss, side, parte, boneTarget, VisualSkin, layerMask, queryTriggerInteraction);
		}

		protected override bool DetectedColliderIsValid(Collider other)
		{
			if (!base.DetectedColliderIsValid(other))
			{
				return false;
			}
			if (m_anusHole.isPenetrated && m_anusHole.IsPenetratedBy(other))
			{
				return false;
			}
			return true;
		}
	}
}
