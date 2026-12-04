using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public class LocalEffectorOffset : TValleEffectorOffsetInteremedio
	{
		protected sealed override void ModifyOffset(FullBodyBipedIK ik)
		{
			Quaternion rotation = base.transform.rotation;
			if (usaBodyOffset)
			{
				SetOffset(ik.solver.bodyEffector, FullBodyBipedEffector.Body, rotation * m_bodyOffset);
			}
			if (usaLeftShoulderOffset)
			{
				SetOffset(ik.solver.leftShoulderEffector, FullBodyBipedEffector.LeftShoulder, rotation * m_leftShoulderOffset);
			}
			if (usaRightShoulderOffset)
			{
				SetOffset(ik.solver.rightShoulderEffector, FullBodyBipedEffector.RightShoulder, rotation * m_rightShoulderOffset);
			}
			if (usaLeftThighOffset)
			{
				SetOffset(ik.solver.leftThighEffector, FullBodyBipedEffector.LeftThigh, rotation * m_leftThighOffset);
			}
			if (usaRightThighOffset)
			{
				SetOffset(ik.solver.rightThighEffector, FullBodyBipedEffector.RightThigh, rotation * m_rightThighOffset);
			}
			if (usaLeftHandOffset)
			{
				SetOffset(ik.solver.leftHandEffector, FullBodyBipedEffector.LeftHand, rotation * m_leftHandOffset);
			}
			if (usaRightHandOffset)
			{
				SetOffset(ik.solver.rightHandEffector, FullBodyBipedEffector.RightHand, rotation * m_rightHandOffset);
			}
			if (usaLeftFootOffset)
			{
				SetOffset(ik.solver.leftFootEffector, FullBodyBipedEffector.LeftFoot, rotation * m_leftFootOffset);
			}
			if (usaRightFootOffset)
			{
				SetOffset(ik.solver.rightFootEffector, FullBodyBipedEffector.RightFoot, rotation * m_rightFootOffset);
			}
		}
	}
}
