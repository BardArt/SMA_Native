using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair
{
	public class HairDatosV2Hands : CustomUpdatedMonobehaviourBase
	{
		public Transform hand_l;

		public Transform hand_r;

		public Transform index_l;

		public Transform index_r;

		private Animator m_Animator;

		private Character m_char;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_char = GetComponentInParent<Character>();
			if (m_char == null)
			{
				throw new ArgumentNullException("m_char", "m_char null reference.");
			}
			if (m_char.isStared)
			{
				throw new NotSupportedException();
			}
			Character componentInParent = GetComponentInParent<Character>();
			m_Animator = componentInParent.GetComponentInChildren<Animator>();
			if (m_Animator == null)
			{
				throw new ArgumentNullException("m_Animator", "m_Animator null reference.");
			}
			HairDatosV2.CookColiders(hand_l);
			HairDatosV2.CookColiders(hand_r);
			HairDatosV2.CookColiders(index_l);
			HairDatosV2.CookColiders(index_r);
			HairDatosV2.AddFollwoer(m_Animator.GetBoneTransform(HumanBodyBones.LeftHand), hand_l, 1f);
			HairDatosV2.AddFollwoer(m_Animator.GetBoneTransform(HumanBodyBones.RightHand), hand_r, 1f);
			HairDatosV2.AddFollwoer(m_Animator.GetBoneTransform(HumanBodyBones.LeftIndexDistal), index_l, 1f);
			HairDatosV2.AddFollwoer(m_Animator.GetBoneTransform(HumanBodyBones.RightIndexDistal), index_r, 1f);
		}
	}
}
