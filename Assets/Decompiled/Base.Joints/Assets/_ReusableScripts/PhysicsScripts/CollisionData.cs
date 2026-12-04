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

		public GameObject gameObject;

		public Vector3 impulse;

		public Vector3 relativeVelocity;

		public Rigidbody rigidbody;

		public Transform transform;

		private List<ContactPoint> m_contactos = new List<ContactPoint>(10);

		public IList<ContactPoint> contactos => m_contactos;

		public void Poblar(Collision col)
		{
			collider = col.collider;
			contactCount = Mathf.Min(col.contactCount, 10);
			for (int i = 0; i < contactCount; i++)
			{
				m_contactos.Add(col.GetContact(i));
			}
			gameObject = col.gameObject;
			impulse = col.impulse;
			relativeVelocity = col.relativeVelocity;
			rigidbody = col.rigidbody;
			transform = col.transform;
		}

		public void Clear()
		{
			collider = null;
			contactCount = 0;
			gameObject = null;
			impulse = Vector3.zero;
			relativeVelocity = Vector3.zero;
			rigidbody = null;
			transform = null;
			m_contactos.Clear();
		}
	}
}
