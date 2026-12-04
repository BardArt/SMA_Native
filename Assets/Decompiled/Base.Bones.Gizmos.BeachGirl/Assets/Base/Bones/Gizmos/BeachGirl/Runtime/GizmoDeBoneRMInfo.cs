using System;
using Assets.Base.Bones.Gizmos.Runtime;
using RootMotion.Dynamics;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.Bones.Gizmos.BeachGirl.Runtime
{
	[RequireComponent(typeof(GizmoDeBone))]
	public class GizmoDeBoneRMInfo : CustomMonobehaviour
	{
		[SerializeField]
		private bool isMuscle;

		[SerializeField]
		private bool m_isHumanBone;

		[SerializeField]
		private HumanBodyBones m_humanBone;

		public Side side;

		public Muscle.GroupCompleto muscle;

		[Space]
		public bool isEffector;

		public FullBodyBipedEffector effector;

		private GizmoDeBone m_GizmoDeBone;

		private PuppetMaster m_PuppetMaster;

		private Muscle m_muscle;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_characterBone;

		public GizmoDeBone gizmoDeBone => m_GizmoDeBone;

		public Transform characterBone => m_characterBone;

		public bool esMusculo => isMuscle;

		public bool isHumanBone => m_isHumanBone;

		public HumanBodyBones humanBone => m_humanBone;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_GizmoDeBone = GetComponent<GizmoDeBone>();
			m_PuppetMaster = this.GetComponentEnRoot<PuppetMaster>();
			if (m_PuppetMaster == null)
			{
				throw new ArgumentNullException("m_PuppetMaster", "m_PuppetMaster null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			ICharacter componentEnRoot = this.GetComponentEnRoot<ICharacter>();
			if (m_isHumanBone)
			{
				m_characterBone = componentEnRoot.bodyAnimator.GetBoneTransform(m_humanBone);
			}
			else
			{
				m_characterBone = componentEnRoot.rootBoneTransform;
			}
			if (m_characterBone == null)
			{
				throw new ArgumentNullException("m_characterBone", "m_characterBone null reference.");
			}
			if (isMuscle)
			{
				if (m_PuppetMaster.initiated)
				{
					OnPuppetInit();
					return;
				}
				PuppetMaster puppetMaster = m_PuppetMaster;
				puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Combine(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPuppetInit));
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_GizmoDeBone.boneMuscleConfig.esMusculo = isMuscle;
			m_GizmoDeBone.boneMuscleConfig.esEffector = isEffector;
		}

		private void OnPuppetInit()
		{
			PuppetMaster puppetMaster = m_PuppetMaster;
			puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Remove(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPuppetInit));
			if (isMuscle)
			{
				m_muscle = m_PuppetMaster.GetMuscle(side, muscle);
				if (isMuscle && m_muscle == null)
				{
					throw new InvalidOperationException();
				}
				if (m_characterBone != m_muscle.target)
				{
					throw new InvalidOperationException();
				}
			}
		}
	}
}
