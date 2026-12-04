using System;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Physcis
{
	public class CollisionBroadcasterTValle : MonoBehaviour
	{
		[SerializeField]
		[ReadOnlyUI]
		private Rigidbody m_Rigidbody;

		[SerializeField]
		[ReadOnlyUI]
		private Collider m_collider;

		public event Action<Collision, Rigidbody, Collider> onCollision;

		private void Start()
		{
			m_collider = GetComponent<Collider>();
			if (m_collider != null && m_collider.attachedRigidbody != null)
			{
				m_Rigidbody = m_collider.attachedRigidbody;
			}
			else
			{
				m_Rigidbody = GetComponent<Rigidbody>();
			}
		}

		private void OnCollisionEnter(Collision collision)
		{
			this.onCollision?.Invoke(collision, m_Rigidbody, m_collider);
		}

		private void OnCollisionStay(Collision collision)
		{
			this.onCollision?.Invoke(collision, m_Rigidbody, m_collider);
		}
	}
}
