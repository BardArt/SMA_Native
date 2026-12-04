using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public abstract class BodyPartCollider : CustomUpdatedMonobehaviourBase
	{
		private List<Collider> m_colliders;

		public IList<Collider> colliders => m_colliders;

		public IReadOnlyList<Collider> collidersV2 => m_colliders;

		public IReadOnlyCollection<Collider> collidersSet => misColliders;

		protected abstract HashSet<Collider> misColliders { get; }

		public abstract float contactOffset { get; }

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		protected void initColliders()
		{
			List<Collider> list = new List<Collider>(misColliders.Count);
			foreach (Collider misCollider in misColliders)
			{
				misCollider.contactOffset = contactOffset;
				list.Add(misCollider);
			}
			m_colliders = list;
		}
	}
}
