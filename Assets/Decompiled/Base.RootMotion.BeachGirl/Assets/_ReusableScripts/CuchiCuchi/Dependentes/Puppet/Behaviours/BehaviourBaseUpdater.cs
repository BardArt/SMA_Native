using System;
using RootMotion.Dynamics;
using RootMotion.Dynamics.TavoRootMotion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Behaviours
{
	[RequireComponent(typeof(BehaviourBase))]
	public class BehaviourBaseUpdater : CustomMonobehaviour, IPuppetBehaviourUpdater
	{
		private BehaviourBase m_Behaviour;

		public event Action<IPuppetBehaviourUpdater, BehaviourBase> fixedUpdating;

		public event Action<IPuppetBehaviourUpdater, BehaviourBase> updating;

		public event Action<IPuppetBehaviourUpdater, BehaviourBase> lateUpdating;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Behaviour = GetComponent<BehaviourBase>();
			if (m_Behaviour.puppetMaster != null)
			{
				OnPostInitiate();
				return;
			}
			BehaviourBase behaviour = m_Behaviour;
			behaviour.OnPostInitiate = (BehaviourBase.BehaviourDelegate)Delegate.Combine(behaviour.OnPostInitiate, new BehaviourBase.BehaviourDelegate(OnPostInitiate));
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			IPuppetUpdater component = m_Behaviour.puppetMaster.GetComponent<IPuppetUpdater>();
			if (component != null)
			{
				BehaviourBase behaviour = m_Behaviour;
				behaviour.OnPostInitiate = (BehaviourBase.BehaviourDelegate)Delegate.Remove(behaviour.OnPostInitiate, new BehaviourBase.BehaviourDelegate(OnPostInitiate));
				component.beforeFixedUpdate -= FixedUpdatePuppet;
				component.beforeUpdate -= UpdatePuppet;
				component.beforeLateUpdate -= LateUpdatePuppet;
			}
		}

		private void OnPostInitiate()
		{
			BehaviourBase behaviour = m_Behaviour;
			behaviour.OnPostInitiate = (BehaviourBase.BehaviourDelegate)Delegate.Remove(behaviour.OnPostInitiate, new BehaviourBase.BehaviourDelegate(OnPostInitiate));
			IPuppetUpdater component = m_Behaviour.puppetMaster.GetComponent<IPuppetUpdater>();
			component.beforeFixedUpdate -= FixedUpdatePuppet;
			component.beforeUpdate -= UpdatePuppet;
			component.beforeLateUpdate -= LateUpdatePuppet;
			component.beforeFixedUpdate += FixedUpdatePuppet;
			component.beforeUpdate += UpdatePuppet;
			component.beforeLateUpdate += LateUpdatePuppet;
		}

		private void FixedUpdatePuppet()
		{
			if (m_Behaviour.enabled)
			{
				this.fixedUpdating?.Invoke(this, m_Behaviour);
				m_Behaviour.FixedUpdateBehaviour();
			}
		}

		private void UpdatePuppet()
		{
			if (m_Behaviour.enabled)
			{
				this.updating?.Invoke(this, m_Behaviour);
				m_Behaviour.UpdateBehaviour();
			}
		}

		private void LateUpdatePuppet()
		{
			if (m_Behaviour.enabled)
			{
				this.lateUpdating?.Invoke(this, m_Behaviour);
				m_Behaviour.LateUpdateBehaviour();
			}
		}
	}
}
