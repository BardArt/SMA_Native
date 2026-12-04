using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts
{
	public abstract class StandaloneConstraintsAdder : CustomUpdatedMonobehaviourBase
	{
		private bool m_areConstraintsAdded;

		public bool areConstraintsAdded => m_areConstraintsAdded;

		public event Action<StandaloneConstraintsAdder> constraintsAdded;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Init();
		}

		private void Init()
		{
			OnInit();
			m_areConstraintsAdded = true;
			this.constraintsAdded?.Invoke(this);
			this.constraintsAdded = null;
		}

		protected abstract void OnInit();

		protected T Create<T>(string constrained) where T : Component
		{
			T constraint = null;
			Create(ref constraint, constrained);
			return constraint;
		}

		protected void Create<T>(ref T constraint, string constrained) where T : Component
		{
			try
			{
				constraint = base.transform.GetChildNotNull(constrained).gameObject.AddComponent<T>();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
