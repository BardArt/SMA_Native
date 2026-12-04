using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class MultipleProxyMaleHitSkin<TCollider> : EmulatedMaleHitSkin where TCollider : Collider
	{
		[ReadOnlyUI]
		[SerializeField]
		private Side m_side;

		[ReadOnlyUI]
		[SerializeField]
		private Rigidbody m_rigid;

		[ReadOnlyUI]
		[SerializeField]
		private List<Collider> m_skinColliders = new List<Collider>();

		private HashSet<Collider> m_skinCollidersSet = new HashSet<Collider>();

		public override Side side => m_side;

		public override List<Collider> skinColliders => m_skinColliders;

		public override HashSet<Collider> skinCollidersSet => m_skinCollidersSet;

		public override Rigidbody rigid => m_rigid;

		public void Init(IReadOnlyList<TCollider> colliderss, Side side, ParteQuePuedeEstimular parte, Transform boneTarget, Skin VisualSkin, Rigidbody Rigid)
		{
			if (colliderss == null || colliderss.Count == 0)
			{
				throw new ArgumentNullException("collider", "collider null reference.");
			}
			if (Rigid == null)
			{
				throw new ArgumentNullException("Rigid", "Rigid null reference.");
			}
			m_rigid = Rigid;
			m_side = side;
			foreach (TCollider item in colliderss)
			{
				if (m_skinCollidersSet.Add(item))
				{
					m_skinColliders.Add(item);
				}
			}
			InitEmulated(parte, boneTarget, VisualSkin);
		}
	}
}
