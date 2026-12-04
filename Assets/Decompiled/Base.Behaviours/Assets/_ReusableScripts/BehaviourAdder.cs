using System;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public abstract class BehaviourAdder : CustomUpdatedMonobehaviourBase
	{
		public enum AddType
		{
			afterAwake,
			afterStart,
			afterInit,
			custom
		}

		[ReadOnlyUI]
		[SerializeField]
		private bool m_wasAdded;

		public bool wasAdded => m_wasAdded;

		public abstract object addedResult { get; }

		public virtual bool removerDespuesDeAñadir => true;

		protected abstract AddType addType { get; }

		public event Action<BehaviourAdder> added;

		public event Action<BehaviourAdder> afterAdded;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (base.enabled && addType == AddType.afterAwake)
			{
				OnAddBehaviour();
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (addType == AddType.afterStart)
			{
				OnAddBehaviour();
			}
		}

		protected override void OnAfterInit()
		{
			base.OnAfterInit();
			if (addType == AddType.afterInit)
			{
				OnAddBehaviour();
			}
		}

		protected void OnAddBehaviour()
		{
			AddBehaviour();
			m_wasAdded = true;
			this.added?.Invoke(this);
			this.added = null;
			this.afterAdded?.Invoke(this);
			this.afterAdded = null;
			if (removerDespuesDeAñadir)
			{
				UnityEngine.Object.Destroy(this);
			}
		}

		protected abstract void AddBehaviour();
	}
}
