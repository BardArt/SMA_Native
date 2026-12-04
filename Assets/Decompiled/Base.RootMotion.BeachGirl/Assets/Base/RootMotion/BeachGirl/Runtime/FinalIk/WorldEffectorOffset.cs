using RootMotion.FinalIK;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk
{
	public class WorldEffectorOffset : TValleEffectorOffsetInteremedio
	{
		protected sealed override void ModifyOffset(FullBodyBipedIK ik)
		{
			if (usaBodyOffset)
			{
				SetOffset(ik.solver.bodyEffector, FullBodyBipedEffector.Body, m_bodyOffset);
			}
			if (usaLeftShoulderOffset)
			{
				SetOffset(ik.solver.leftShoulderEffector, FullBodyBipedEffector.LeftShoulder, m_leftShoulderOffset);
			}
			if (usaRightShoulderOffset)
			{
				SetOffset(ik.solver.rightShoulderEffector, FullBodyBipedEffector.RightShoulder, m_rightShoulderOffset);
			}
			if (usaLeftThighOffset)
			{
				SetOffset(ik.solver.leftThighEffector, FullBodyBipedEffector.LeftThigh, m_leftThighOffset);
			}
			if (usaRightThighOffset)
			{
				SetOffset(ik.solver.rightThighEffector, FullBodyBipedEffector.RightThigh, m_rightThighOffset);
			}
			if (usaLeftHandOffset)
			{
				SetOffset(ik.solver.leftHandEffector, FullBodyBipedEffector.LeftHand, m_leftHandOffset);
			}
			if (usaRightHandOffset)
			{
				SetOffset(ik.solver.rightHandEffector, FullBodyBipedEffector.RightHand, m_rightHandOffset);
			}
			if (usaLeftFootOffset)
			{
				SetOffset(ik.solver.leftFootEffector, FullBodyBipedEffector.LeftFoot, m_leftFootOffset);
			}
			if (usaRightFootOffset)
			{
				SetOffset(ik.solver.rightFootEffector, FullBodyBipedEffector.RightFoot, m_rightFootOffset);
			}
		}
	}
}
