using System;
using Assets._ReusableScripts.CuchiCuchi.TransFollowers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Followers
{
	public abstract class FollowInterObjAnimatorBoneBase : InterObjIKPassMatrixFollower
	{
		public HumanBodyBones bone;

		[ReadOnlyUI]
		[SerializeField]
		protected Transform m_boneTarget;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			pass = Pass.ultimo;
			postPhysicsIKWeight = 1f;
		}

		protected override void LoadTarget()
		{
			Animator componentEnRoot = this.GetComponentEnRoot<Animator>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			m_boneTarget = componentEnRoot.GetBoneTransform(bone);
			if (m_boneTarget == null)
			{
				throw new ArgumentNullException("m_boneTarget", "m_boneTarget null reference.");
			}
		}

		protected override bool Following()
		{
			return m_boneTarget != null;
		}

		protected override Matrix4x4 GetLocalToWorldMatrix()
		{
			return m_boneTarget.localToWorldMatrix;
		}

		protected override void FollowingValidarMatrix(ref Matrix4x4 matrix)
		{
		}

		protected override void Followed()
		{
		}
	}
}
