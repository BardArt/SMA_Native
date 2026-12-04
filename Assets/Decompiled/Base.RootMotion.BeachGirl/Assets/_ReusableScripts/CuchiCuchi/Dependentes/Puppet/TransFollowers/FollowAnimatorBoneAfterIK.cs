using System;
using Assets._ReusableScripts.Miscellaneous;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.TransFollowers
{
	public class FollowAnimatorBoneAfterIK : BaseFolowTransform
	{
		[SerializeField]
		private HumanBodyBones m_boneToFollow;

		private IIKUpdater m_ikUpdater;

		protected sealed override void EditorAdded()
		{
			base.EditorAdded();
			m_CustomUpdate = true;
			m_InitType = InitType.awake;
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ikUpdater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_ikUpdater == null)
			{
				throw new ArgumentNullException("m_ikUpdater", "m_ikUpdater null reference.");
			}
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_ikUpdater.onAllIKsUpdated += M_ikUpdater_iKsUpdated_AntesDePupppet;
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_ikUpdater.onAllIKsUpdated -= M_ikUpdater_iKsUpdated_AntesDePupppet;
		}

		private void M_ikUpdater_iKsUpdated_AntesDePupppet(IIKUpdater obj)
		{
			Follow();
		}

		protected sealed override Transform GetTransformTarget()
		{
			return GetComponentInParent<ICharacter>().GetComponentInChildren<Animator>().GetBoneTransform(m_boneToFollow);
		}

		protected sealed override void Followed()
		{
		}

		protected sealed override void Following()
		{
		}
	}
}
