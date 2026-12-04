using System;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Miscellaneous;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.TransFollowers
{
	public sealed class FollowAnimatorBone : BaseFolowTransform
	{
		[SerializeField]
		private HumanBodyBones m_boneToFollow;

		[Tooltip("Solo para establecer animtor manualmente, NO es necesario")]
		[SerializeField]
		private Animator m_customAnimator;

		public HumanBodyBones boneToFollow
		{
			get
			{
				return m_boneToFollow;
			}
			set
			{
				m_boneToFollow = value;
			}
		}

		public GlobalUpdater.UpdateType followEvent
		{
			get
			{
				return m_Update;
			}
			set
			{
				m_Update = value;
			}
		}

		public bool customUpdate
		{
			get
			{
				return m_CustomUpdate;
			}
			set
			{
				m_CustomUpdate = value;
			}
		}

		protected override void EditorAdded()
		{
			base.EditorAdded();
			m_Update = GlobalUpdater.UpdateType.lateUpdate1;
			m_InitType = InitType.awake;
		}

		public void Init()
		{
			m_InitType = InitType.custom;
			InitTransformTarget();
		}

		public Transform GetBoneTarget()
		{
			Animator animator;
			if (m_customAnimator == null)
			{
				ICharacterRoot root = this.GetRoot();
				animator = ((root == null) ? GetComponentInParent<Animator>() : root.bodyAnimator);
				if (animator == null)
				{
					throw new ArgumentNullException("anim", "anim null reference.");
				}
			}
			else
			{
				animator = m_customAnimator;
			}
			return animator.GetBoneTransform(m_boneToFollow);
		}

		protected override Transform GetTransformTarget()
		{
			return GetBoneTarget();
		}

		protected override void Following()
		{
		}

		protected override void Followed()
		{
		}
	}
}
