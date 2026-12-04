using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Males
{
	public sealed class FingerPenisDedosParentFix : CustomUpdatedMonobehaviourBase
	{
		private Transform m_hand;

		private Transform m_prox;

		private Transform m_middle;

		private Transform m_distal;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.beforePhyscisConstraints;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.afterPhyscisConstraints;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Animator bodyAnimator = this.GetComponentEnRoot<ICharacter>().bodyAnimator;
			m_hand = bodyAnimator.GetBoneTransform(HumanBodyBones.RightHand);
			m_prox = bodyAnimator.GetBoneTransform(HumanBodyBones.RightIndexProximal);
			m_middle = bodyAnimator.GetBoneTransform(HumanBodyBones.RightIndexIntermediate);
			m_distal = bodyAnimator.GetBoneTransform(HumanBodyBones.RightIndexDistal);
		}

		public override void OnUpdateEvent1()
		{
			m_prox.parent = m_hand;
			m_middle.parent = m_hand;
			m_distal.parent = m_hand;
		}

		public override void OnUpdateEvent2()
		{
			m_distal.parent = m_middle;
			m_middle.parent = m_prox;
			m_prox.parent = m_hand;
		}
	}
}
