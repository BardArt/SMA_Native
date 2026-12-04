using System;
using UnityEngine;

namespace RootMotion.Dynamics.TavoRootMotion
{
	[RequireComponent(typeof(PuppetMaster))]
	public class DefaultPuppetUpdater : MonoBehaviour, IPuppetUpdater
	{
		private PuppetMaster m_PuppetMaster;

		public event Action beforeFixedUpdate;

		public event Action afterFixedUpdate;

		public event Action beforeUpdate;

		public event Action afterUpdate;

		public event Action beforeLateUpdate;

		public event Action afterLateUpdate;

		private void Awake()
		{
			m_PuppetMaster = GetComponent<PuppetMaster>();
		}

		public void Update()
		{
			if (m_PuppetMaster.enabled)
			{
				this.beforeUpdate?.Invoke();
				m_PuppetMaster.UpdatePuppet();
				this.afterUpdate?.Invoke();
			}
		}

		public void FixedUpdate()
		{
			if (m_PuppetMaster.enabled)
			{
				this.beforeFixedUpdate?.Invoke();
				m_PuppetMaster.FixedUpdatePuppet();
				this.afterFixedUpdate?.Invoke();
			}
		}

		public void LateUpdate()
		{
			if (m_PuppetMaster.enabled)
			{
				this.beforeLateUpdate?.Invoke();
				m_PuppetMaster.LateUpdatePuppet();
				this.afterLateUpdate?.Invoke();
			}
		}
	}
}
