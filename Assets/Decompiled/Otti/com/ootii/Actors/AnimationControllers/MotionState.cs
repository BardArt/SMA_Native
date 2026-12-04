using UnityEngine;
using com.ootii.Geometry;

namespace com.ootii.Actors.AnimationControllers
{
	public struct MotionState
	{
		public AnimatorLayerState[] AnimatorStates;

		public bool IsForwardPathBlocked;

		public Vector3 ForwardPathBlockNormal;

		public bool IsGrounded;

		public Vector3 GroundLaunchVelocity;

		public float InputX;

		public float InputY;

		public FloatValue InputMagnitudeTrend;

		public Vector3 InputForward;

		public float InputFromAvatarAngle;

		public float InputFromCameraAngle;

		public static void Shift(ref MotionState rCurrent, ref MotionState rPrev)
		{
			AnimatorLayerState[] animatorStates = rPrev.AnimatorStates;
			rPrev = rCurrent;
			rPrev.AnimatorStates = animatorStates;
			if (rPrev.AnimatorStates != null)
			{
				int num = animatorStates.Length;
				for (int i = 0; i < num; i++)
				{
					rPrev.AnimatorStates[i].SetTime = rCurrent.AnimatorStates[i].SetTime;
					rPrev.AnimatorStates[i].MotionPhase = rCurrent.AnimatorStates[i].MotionPhase;
					rPrev.AnimatorStates[i].MotionForm = rCurrent.AnimatorStates[i].MotionForm;
					rPrev.AnimatorStates[i].MotionParameter = rCurrent.AnimatorStates[i].MotionParameter;
					rPrev.AnimatorStates[i].AutoClearMotionPhase = rCurrent.AnimatorStates[i].AutoClearMotionPhase;
					rPrev.AnimatorStates[i].AutoClearMotionPhaseReady = rCurrent.AnimatorStates[i].AutoClearMotionPhaseReady;
					rPrev.AnimatorStates[i].AutoClearActiveTransitionID = rCurrent.AnimatorStates[i].AutoClearActiveTransitionID;
					rPrev.AnimatorStates[i].StateInfo = rCurrent.AnimatorStates[i].StateInfo;
					rPrev.AnimatorStates[i].TransitionInfo = rCurrent.AnimatorStates[i].TransitionInfo;
				}
			}
		}
	}
}
