using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public class EmulatedSphereTrigger : CustomUpdatedMonobehaviourBase, HistorialDeTriggers.IUser
	{
		public float radius = 1f;

		public Vector3 center = Vector3.zero;

		public LayerMask layerMask = -1;

		private HistorialDeTriggers m_historial;

		private Action<Collider> m_onCollider;

		private Action m_afterUpdate;

		private Collider[] m_results_Temp = new Collider[100];

		public Vector3 worldCenterPosition => base.transform.TransformPoint(center);

		event Action<Collider> HistorialDeTriggers.IUser.onTriggerEnter
		{
			add
			{
				m_onCollider = (Action<Collider>)Delegate.Combine(m_onCollider, value);
			}
			remove
			{
				m_onCollider = (Action<Collider>)Delegate.Remove(m_onCollider, value);
			}
		}

		event Action<Collider> HistorialDeTriggers.IUser.onTriggerStay
		{
			add
			{
				m_onCollider = (Action<Collider>)Delegate.Combine(m_onCollider, value);
			}
			remove
			{
				m_onCollider = (Action<Collider>)Delegate.Remove(m_onCollider, value);
			}
		}

		event Action HistorialDeTriggers.IUser.afterFixedUpdate
		{
			add
			{
				m_afterUpdate = (Action)Delegate.Combine(m_afterUpdate, value);
			}
			remove
			{
				m_afterUpdate = (Action)Delegate.Remove(m_afterUpdate, value);
			}
		}

		public event Action<Collider> onEnter;

		public event Action<Collider> onExit;

		public event Action<Collider> onStay;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_historial = new HistorialDeTriggers(this);
		}

		public void DoUpdate()
		{
			try
			{
				Vector3 position = base.transform.TransformPoint(center);
				float num = base.transform.lossyScale.Escala() * radius;
				int num2 = Physics.OverlapSphereNonAlloc(position, num, m_results_Temp, layerMask, QueryTriggerInteraction.Collide);
				if (m_onCollider != null)
				{
					for (int i = 0; i < num2; i++)
					{
						m_onCollider(m_results_Temp[i]);
					}
				}
			}
			finally
			{
				m_afterUpdate?.Invoke();
			}
		}

		private void OnDrawGizmosSelected()
		{
			Vector3 vector = base.transform.TransformPoint(center);
			float num = base.transform.lossyScale.Escala() * radius;
			Color magenta = Color.magenta;
			magenta.a = 0.3333f;
			Gizmos.color = magenta;
			Gizmos.DrawSphere(vector, num);
		}

		bool HistorialDeTriggers.IUser.IsColliderValid(Collider other)
		{
			return other != null;
		}

		void HistorialDeTriggers.IUser.OnEnter(Collider other)
		{
			this.onEnter?.Invoke(other);
		}

		void HistorialDeTriggers.IUser.OnExit(Collider other)
		{
			this.onExit?.Invoke(other);
		}

		void HistorialDeTriggers.IUser.OnStay(Collider other)
		{
			this.onStay?.Invoke(other);
		}
	}
}
