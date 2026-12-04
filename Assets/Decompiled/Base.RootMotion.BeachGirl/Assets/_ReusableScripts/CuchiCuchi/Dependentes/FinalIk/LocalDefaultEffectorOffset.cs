using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public class LocalDefaultEffectorOffset : TValleEffectorOffsetInteremedio
	{
		private Quaternion defLocalRotation;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			defLocalRotation = base.transform.localRotation;
		}

		protected sealed override void ModifyOffset(FullBodyBipedIK ik)
		{
			Quaternion quaternion = base.transform.parent.rotation * defLocalRotation;
			if (usaBodyOffset)
			{
				SetOffset(ik.solver.bodyEffector, FullBodyBipedEffector.Body, quaternion * m_bodyOffset);
			}
			if (usaLeftShoulderOffset)
			{
				SetOffset(ik.solver.leftShoulderEffector, FullBodyBipedEffector.LeftShoulder, quaternion * m_leftShoulderOffset);
			}
			if (usaRightShoulderOffset)
			{
				SetOffset(ik.solver.rightShoulderEffector, FullBodyBipedEffector.RightShoulder, quaternion * m_rightShoulderOffset);
			}
			if (usaLeftThighOffset)
			{
				SetOffset(ik.solver.leftThighEffector, FullBodyBipedEffector.LeftThigh, quaternion * m_leftThighOffset);
			}
			if (usaRightThighOffset)
			{
				SetOffset(ik.solver.rightThighEffector, FullBodyBipedEffector.RightThigh, quaternion * m_rightThighOffset);
			}
			if (usaLeftHandOffset)
			{
				SetOffset(ik.solver.leftHandEffector, FullBodyBipedEffector.LeftHand, quaternion * m_leftHandOffset);
			}
			if (usaRightHandOffset)
			{
				SetOffset(ik.solver.rightHandEffector, FullBodyBipedEffector.RightHand, quaternion * m_rightHandOffset);
			}
			if (usaLeftFootOffset)
			{
				SetOffset(ik.solver.leftFootEffector, FullBodyBipedEffector.LeftFoot, quaternion * m_leftFootOffset);
			}
			if (usaRightFootOffset)
			{
				SetOffset(ik.solver.rightFootEffector, FullBodyBipedEffector.RightFoot, quaternion * m_rightFootOffset);
			}
		}
	}
}
