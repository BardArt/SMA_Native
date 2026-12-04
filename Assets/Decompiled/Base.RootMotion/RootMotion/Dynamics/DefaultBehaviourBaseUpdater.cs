using System;
using UnityEngine;

namespace RootMotion.Dynamics
{
	[RequireComponent(typeof(BehaviourBase))]
	public class DefaultBehaviourBaseUpdater : MonoBehaviour, IPuppetBehaviourUpdater
	{
		private BehaviourBase m_BehaviourBase;

		public event Action<IPuppetBehaviourUpdater, BehaviourBase> fixedUpdating;

		public event Action<IPuppetBehaviourUpdater, BehaviourBase> updating;

		public event Action<IPuppetBehaviourUpdater, BehaviourBase> lateUpdating;

		private void Awake()
		{
			m_BehaviourBase = GetComponent<BehaviourBase>();
		}

		public void FixedUpdate()
		{
			if (m_BehaviourBase.enabled)
			{
				this.fixedUpdating?.Invoke(this, m_BehaviourBase);
				m_BehaviourBase.FixedUpdateBehaviour();
			}
		}

		public void Update()
		{
			if (m_BehaviourBase.enabled)
			{
				this.updating?.Invoke(this, m_BehaviourBase);
				m_BehaviourBase.UpdateBehaviour();
			}
		}

		public void LateUpdate()
		{
			if (m_BehaviourBase.enabled)
			{
				this.lateUpdating?.Invoke(this, m_BehaviourBase);
				m_BehaviourBase.LateUpdateBehaviour();
			}
		}
	}
}
