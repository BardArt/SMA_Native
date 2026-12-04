using UnityEngine;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Motion Template")]
	[MotionDescription("Starting point for your own custom motions.")]
	public abstract class MotionTemplate : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 0;

		public MotionTemplate()
		{
			_Priority = 10f;
		}

		public MotionTemplate(MotionController rController)
			: base(rController)
		{
			_Priority = 10f;
		}

		public override void Initialize()
		{
		}

		public override bool TestActivate()
		{
			_ = mIsStartable;
			return false;
		}

		public override bool TestUpdate()
		{
			_ = mIsAnimatorActive;
			return true;
		}

		public override bool TestInterruption(MotionControllerMotion rMotion)
		{
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 0, rAutoClear: true);
			return base.Activate(rPrevMotion);
		}

		public override void Deactivate()
		{
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rVelocityDelta, ref Quaternion rRotationDelta)
		{
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
		}
	}
}
