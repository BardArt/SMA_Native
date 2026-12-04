using System;
using Assets.SystemasConstraints._Abstract;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals
{
	public abstract class HoleExternal : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		protected BoneStretchedChain m_hole;

		[SerializeField]
		protected Transform m_root;

		[SerializeField]
		protected SkinnedMeshRenderer m_SkinnedMeshRenderer;

		[SerializeField]
		protected ConstrainedSkeleton m_ConstrainedSkeleton;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_hole == null)
			{
				throw new ArgumentNullException("m_hole", "m_hole null reference.");
			}
			if (m_SkinnedMeshRenderer == null)
			{
				throw new ArgumentNullException("m_SkinnedMeshRenderer", "m_SkinnedMeshRenderer null reference.");
			}
			if (m_ConstrainedSkeleton == null)
			{
				throw new ArgumentNullException("m_ConstrainedSkeleton", "m_ConstrainedSkeleton null reference.");
			}
			m_ConstrainedSkeleton.Init(m_SkinnedMeshRenderer);
		}
	}
}
