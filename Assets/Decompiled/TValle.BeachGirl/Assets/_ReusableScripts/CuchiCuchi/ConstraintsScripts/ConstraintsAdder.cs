using System;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts
{
	public abstract class ConstraintsAdder : CustomUpdatedMonobehaviourBase
	{
		public ConstrainedSkeleton constrainedSkeleton;

		private bool m_areConstraintsAdded;

		public bool areConstraintsAdded => m_areConstraintsAdded;

		public event Action<ConstraintsAdder> constraintsAdded;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Character componentInParent = GetComponentInParent<Character>();
			if (componentInParent.isStared)
			{
				Init(componentInParent);
			}
			else
			{
				componentInParent.stared += C_stared;
			}
		}

		private void C_stared(object sender)
		{
			Init(sender as Character);
		}

		private void Init(Character character)
		{
			Animator bodyAnimator = character.bodyAnimator;
			if (constrainedSkeleton == null)
			{
				constrainedSkeleton = bodyAnimator.GetComponentInChildren<ConstrainedSkeleton>();
			}
			if (constrainedSkeleton == null)
			{
				throw new ArgumentNullException("m_ConstrainedSkeleton", "m_ConstrainedSkeleton null reference.");
			}
			if (!constrainedSkeleton.initiated)
			{
				throw new InvalidOperationException("constrainedSkeleton no esta inicializado");
			}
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
