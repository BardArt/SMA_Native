using UnityEngine;

namespace com.ootii.Actors.AnimationControllers
{
	public struct AnimatorLayerState
	{
		public AnimatorStateInfo StateInfo;

		public AnimatorTransitionInfo TransitionInfo;

		public int MotionPhase;

		public int MotionForm;

		public int MotionParameter;

		public bool AutoClearMotionPhase;

		public bool AutoClearMotionPhaseReady;

		public int AutoClearActiveTransitionID;

		public float SetTime;
	}
}
