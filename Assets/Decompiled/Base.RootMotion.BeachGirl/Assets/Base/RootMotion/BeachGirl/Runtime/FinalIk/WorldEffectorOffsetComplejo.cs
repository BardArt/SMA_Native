using RootMotion.FinalIK;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk
{
	public class WorldEffectorOffsetComplejo : TValleEffectorForcedOffset
	{
		protected sealed override void ModifyOffset(FullBodyBipedIK ik)
		{
			TValleEffectorForcer tValleEffectorForcer = ObtenerForcer(ik);
			if (usaBodyOffset)
			{
				SetOffset(tValleEffectorForcer, ref tValleEffectorForcer.bodyOffset, ref tValleEffectorForcer.bodyOffsetWeight, ik.solver.bodyEffector, FullBodyBipedEffector.Body, m_bodyOffset, bodyOverridenWeight);
			}
			if (usaLeftShoulderOffset)
			{
				SetOffset(tValleEffectorForcer, ref tValleEffectorForcer.leftShoulderOffset, ref tValleEffectorForcer.leftShoulderOffsetWeight, ik.solver.leftShoulderEffector, FullBodyBipedEffector.LeftShoulder, m_leftShoulderOffset, leftShoulderOverridenWeight);
			}
			if (usaRightShoulderOffset)
			{
				SetOffset(tValleEffectorForcer, ref tValleEffectorForcer.rightShoulderOffset, ref tValleEffectorForcer.rightShoulderOffsetWeight, ik.solver.rightShoulderEffector, FullBodyBipedEffector.RightShoulder, m_rightShoulderOffset, rightShoulderOverridenWeight);
			}
			if (usaLeftThighOffset)
			{
				SetOffset(tValleEffectorForcer, ref tValleEffectorForcer.leftThighOffset, ref tValleEffectorForcer.leftThighOffsetWeight, ik.solver.leftThighEffector, FullBodyBipedEffector.LeftThigh, m_leftThighOffset, leftThighOverridenWeight);
			}
			if (usaRightThighOffset)
			{
				SetOffset(tValleEffectorForcer, ref tValleEffectorForcer.rightThighOffset, ref tValleEffectorForcer.rightThighOffsetWeight, ik.solver.rightThighEffector, FullBodyBipedEffector.RightThigh, m_rightThighOffset, rightThighOverridenWeight);
			}
			if (usaLeftHandOffset)
			{
				SetOffset(tValleEffectorForcer, ref tValleEffectorForcer.leftHandOffset, ref tValleEffectorForcer.leftHandOffsetWeight, ik.solver.leftHandEffector, FullBodyBipedEffector.LeftHand, m_leftHandOffset, leftHandOverridenWeight);
			}
			if (usaRightHandOffset)
			{
				SetOffset(tValleEffectorForcer, ref tValleEffectorForcer.rightHandOffset, ref tValleEffectorForcer.rightHandOffsetWeight, ik.solver.rightHandEffector, FullBodyBipedEffector.RightHand, m_rightHandOffset, rightHandOverridenWeight);
			}
			if (usaLeftFootOffset)
			{
				SetOffset(tValleEffectorForcer, ref tValleEffectorForcer.leftFootOffset, ref tValleEffectorForcer.leftFootOffsetWeight, ik.solver.leftFootEffector, FullBodyBipedEffector.LeftFoot, m_leftFootOffset, leftFootOverridenWeight);
			}
			if (usaRightFootOffset)
			{
				SetOffset(tValleEffectorForcer, ref tValleEffectorForcer.rightFootOffset, ref tValleEffectorForcer.rightFootOffsetWeight, ik.solver.rightFootEffector, FullBodyBipedEffector.RightFoot, m_rightFootOffset, rightFootOverridenWeight);
			}
		}
	}
}
