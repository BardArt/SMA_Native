using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.HandPoses
{
	public abstract class SimpleObjectToHandBase<TPose> : CustomUpdatedMonobehaviourBase where TPose : Poser
	{
		public Transform handPose;

		public GameObject Prefab;

		[SerializeField]
		private Vector3 m_RotationOffset;

		[SerializeField]
		private Vector3 m_PositionOffset;

		[SerializeField]
		private Side m_side;

		[ReadOnlyUI]
		[SerializeField]
		private TPose m_HandPoser;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (handPose == null)
			{
				throw new ArgumentNullException("handPose", "handPose null reference.");
			}
			if (Prefab == null)
			{
				throw new ArgumentNullException("Prefab", "Prefab null reference.");
			}
			Animator componentInChildren = GetComponentInParent<ICharacter>().GetComponentInChildren<Animator>();
			Transform transform = m_side switch
			{
				Side.L => componentInChildren.GetBoneTransform(HumanBodyBones.LeftHand), 
				Side.R => componentInChildren.GetBoneTransform(HumanBodyBones.RightHand), 
				_ => throw new ArgumentOutOfRangeException(m_side.ToString()), 
			};
			m_HandPoser = transform.GetComponentNotNull<TPose>();
			m_HandPoser.weight = 1f;
			m_HandPoser.poseRoot = handPose;
			m_HandPoser.SetAnimator(componentInChildren);
			m_HandPoser.AutoMapping();
			m_HandPoser.InitiateComponent();
			GameObject gameObject = UnityEngine.Object.Instantiate(Prefab);
			gameObject.transform.parent = transform;
			gameObject.transform.localPosition = m_PositionOffset;
			gameObject.transform.localRotation = Quaternion.identity;
			if (m_RotationOffset != Vector3.zero)
			{
				gameObject.transform.localRotation = Quaternion.Euler(m_RotationOffset);
			}
		}
	}
}
