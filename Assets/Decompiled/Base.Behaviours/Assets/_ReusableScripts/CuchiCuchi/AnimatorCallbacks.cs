using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[RequireComponent(typeof(Animator))]
	public class AnimatorCallbacks : CustomUpdatedMonobehaviourBase
	{
		public bool applyRootMotion = true;

		private Animator m_Animator;

		private bool m_primerMoveEvent = true;

		private bool m_onAnimatorIKWasCalled = true;

		private ICharacter m_character;

		public event Action onAnimatorMove;

		public event Action<int> onAnimatorIK;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Animator = GetComponent<Animator>();
			m_character = this.GetComponentEnRoot<ICharacter>();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_primerMoveEvent = true;
		}

		private void OnAnimatorMove()
		{
			if (applyRootMotion)
			{
				float escala = m_character.escala;
				base.transform.position += m_Animator.deltaPosition * escala;
				base.transform.rotation *= m_Animator.deltaRotation;
			}
			this.onAnimatorMove?.Invoke();
		}

		protected virtual void OnAnimatorIK(int layerIndex)
		{
			this.onAnimatorIK?.Invoke(layerIndex);
		}
	}
}
