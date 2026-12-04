using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class VagLabioSingleHitSkin : SingleSphereProxyHitSkin
	{
		private IHole m_anusHole;

		public void Init(IHole anusHole, Skin VisualSkin, SphereCollider mainCollider, Side side, BodyPartEnum parte, Transform boneTarget, LayerMask layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			if (anusHole == null)
			{
				throw new ArgumentNullException("anusHole", "anusHole null reference.");
			}
			m_anusHole = anusHole;
			Init(mainCollider, side, parte, boneTarget, VisualSkin, layerMask, queryTriggerInteraction);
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
