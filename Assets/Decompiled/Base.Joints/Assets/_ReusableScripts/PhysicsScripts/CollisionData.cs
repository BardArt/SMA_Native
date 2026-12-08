using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[Serializable]
	public class CollisionData
	{
		public const int maxContactCount = 10;

		public Collider collider;

		public int contactCount;

		public Vector3 impulse;

		public Vector3 relativeVelocity;

		public Rigidbody rigidbody;

		public GameObject gameObject => (rigidbody != null) ? rigidbody.gameObject : ((collider != null) ? collider.gameObject : null);

		public Transform transform => (rigidbody != null) ? rigidbody.transform : ((collider != null) ? collider.transform : null);

		private List<ContactPoint> m_contactos = new List<ContactPoint>(10);

		public IList<ContactPoint> contactos => m_contactos;

		public void Poblar(Collision col)
		{
			collider = col.collider;
			contactCount = Mathf.Min(col.contactCount, 10);
			impulse = col.impulse;
			relativeVelocity = col.relativeVelocity;
			rigidbody = col.rigidbody;
		}

		public void Clear()
		{
			collider = null;
			contactCount = 0;
			impulse = Vector3.zero;
			relativeVelocity = Vector3.zero;
			rigidbody = null;
			m_contactos.Clear();
		}
	}
}
