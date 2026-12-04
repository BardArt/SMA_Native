using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Animators
{
	[RequireComponent(typeof(Animator))]
	public class AnimUpdater : CustomUpdatedMonobehaviourBase
	{
		public AnimatorUpdateMode forceMode;

		public bool SysnBefore;

		public bool SysnAfter;

		private Animator m_Animator;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.fixedUpdate1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Animator = GetComponent<Animator>();
		}

		public override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			if (m_Animator.enabled)
			{
				m_Animator.enabled = false;
			}
			if (m_Animator.updateMode != forceMode)
			{
				m_Animator.updateMode = forceMode;
			}
			if (SysnBefore)
			{
				Physics.SyncTransforms();
			}
			m_Animator.Update(Time.fixedDeltaTime);
			if (SysnAfter)
			{
				Physics.SyncTransforms();
			}
		}
	}
}
