using System;
using System.Collections.Generic;
using Assets._ReusableScripts.PhysicsScripts.Historiales;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[RequireComponent(typeof(Rigidbody))]
	public class GenericUnityColisionable : CustomUpdatedMonobehaviourBase, IUnityColisionable
	{
		private struct RoutedAccum
		{
			public Collider thisCollider;

			public List<HistorialDePhysicsCollisonesDeCollider> listeners;

			public Vector3 sumPoint;

			public Vector3 sumNormal;

			public int count;
		}

		private static ContactPoint[] s_contactBuffer = new ContactPoint[64];

		private static RoutedAccum[] s_accum = new RoutedAccum[16];

		private Dictionary<Collider, List<HistorialDePhysicsCollisonesDeCollider>> m_routedByCollider;

		public event Action<Collision> onCollisionEnter;

		public event Action<Collision> onCollisionExit;

		public event Action<Collision> onCollisionStay;

		internal void RegisterColliderListener(Collider col, HistorialDePhysicsCollisonesDeCollider listener)
		{
			if (col == null || listener == null)
			{
				return;
			}
			if (m_routedByCollider == null)
			{
				m_routedByCollider = new Dictionary<Collider, List<HistorialDePhysicsCollisonesDeCollider>>(16);
			}
			if (!m_routedByCollider.TryGetValue(col, out var list))
			{
				list = new List<HistorialDePhysicsCollisonesDeCollider>(1);
				m_routedByCollider.Add(col, list);
			}
			if (!list.Contains(listener))
			{
				list.Add(listener);
			}
		}

		internal void UnregisterColliderListener(Collider col, HistorialDePhysicsCollisonesDeCollider listener)
		{
			if (m_routedByCollider == null || col == null || listener == null)
			{
				return;
			}
			if (m_routedByCollider.TryGetValue(col, out var list))
			{
				list.Remove(listener);
				if (list.Count == 0)
				{
					m_routedByCollider.Remove(col);
				}
			}
		}

		private void DispatchRouted(Collision collision)
		{
			if (m_routedByCollider == null || m_routedByCollider.Count == 0)
			{
				return;
			}
			int contactCount = collision.contactCount;
			if (contactCount <= 0 || collision.collider == null || collision.rigidbody == null)
			{
				return;
			}
			if (contactCount > s_contactBuffer.Length)
			{
				s_contactBuffer = new ContactPoint[Mathf.NextPowerOfTwo(contactCount)];
			}
			int count = collision.GetContacts(s_contactBuffer);
			int accumCount = 0;
			try
			{
				for (int i = 0; i < count; i++)
				{
					ContactPoint cp = s_contactBuffer[i];
					Collider tc = cp.thisCollider;
					if ((object)tc == null)
					{
						continue;
					}
					int idx = -1;
					for (int j = 0; j < accumCount; j++)
					{
						if (ReferenceEquals(s_accum[j].thisCollider, tc))
						{
							idx = j;
							break;
						}
					}
					if (idx < 0)
					{
						if (accumCount >= s_accum.Length)
						{
							Array.Resize(ref s_accum, s_accum.Length * 2);
						}
						m_routedByCollider.TryGetValue(tc, out var listeners);
						idx = accumCount++;
						s_accum[idx].thisCollider = tc;
						s_accum[idx].listeners = listeners;
						s_accum[idx].sumPoint = cp.point;
						s_accum[idx].sumNormal = cp.normal;
						s_accum[idx].count = 1;
					}
					else if (s_accum[idx].listeners != null)
					{
						s_accum[idx].sumPoint += cp.point;
						s_accum[idx].sumNormal += cp.normal;
						s_accum[idx].count++;
					}
				}
				for (int k = 0; k < accumCount; k++)
				{
					List<HistorialDePhysicsCollisonesDeCollider> listeners = s_accum[k].listeners;
					if (listeners == null)
					{
						continue;
					}
					int c = s_accum[k].count;
					Vector3 avgPoint = (c > 1) ? (s_accum[k].sumPoint / (float)c) : s_accum[k].sumPoint;
					Vector3 avgNormal = s_accum[k].sumNormal.normalized;
					for (int m = 0; m < listeners.Count; m++)
					{
						listeners[m].OnRoutedPhysicsCollision(collision, avgPoint, avgNormal);
					}
				}
			}
			finally
			{
				for (int n = 0; n < accumCount; n++)
				{
					s_accum[n].thisCollider = null;
					s_accum[n].listeners = null;
				}
			}
		}

		private void OnCollisionEnter(Collision collision)
		{
			this.onCollisionEnter?.Invoke(collision);
			DispatchRouted(collision);
		}

		private void OnCollisionStay(Collision collision)
		{
			this.onCollisionStay?.Invoke(collision);
			DispatchRouted(collision);
		}

		private void OnCollisionExit(Collision collision)
		{
			this.onCollisionExit?.Invoke(collision);
		}
	}
}
