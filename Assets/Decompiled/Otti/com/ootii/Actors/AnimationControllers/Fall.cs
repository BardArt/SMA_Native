using UnityEngine;
using com.ootii.Messages;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Fall")]
	[MotionDescription("Motion the avatar moves into when they are no longer grounded and are falling. Once they land, the avatar can move into the idle pose or a run.")]
	public class Fall : Jump
	{
		public new const int PHASE_UNKNOWN = 0;

		public new const int PHASE_START_FALL = 250;

		public float _MinFallHeight = 0.3f;

		public float MinFallHeight
		{
			get
			{
				return _MinFallHeight;
			}
			set
			{
				_MinFallHeight = value;
			}
		}

		public Fall()
		{
			_Priority = 20f;
			_IsControlEnabled = false;
			_ConvertToHipBase = false;
			_Impulse = 0f;
			mIsStartable = true;
		}

		public Fall(MotionController rController)
			: base(rController)
		{
			_Priority = 20f;
			_IsControlEnabled = false;
			_ConvertToHipBase = false;
			_Impulse = 0f;
			mIsStartable = true;
		}

		public override bool TestActivate()
		{
			if (!mIsStartable)
			{
				return false;
			}
			if (base.IsInMidJumpState)
			{
				return false;
			}
			if (mActorController.UseTransformPosition)
			{
				if (!mActorController.IsGrounded && !IsInMotionState && (mMotionLayer.ActiveMotion == null || mMotionLayer.ActiveMotion.Category != 9))
				{
					return true;
				}
				return false;
			}
			if (mActorController.State.IsGrounded)
			{
				return false;
			}
			if (mActorController.State.GroundSurfaceDistance < _MinFallHeight)
			{
				return false;
			}
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			mIsActive = true;
			mIsAnimatorActive = false;
			mIsActivatedFrame = true;
			mIsStartable = false;
			if (rPrevMotion is IWalkRunMotion)
			{
				mWalkRunMotion = rPrevMotion as IWalkRunMotion;
			}
			_ = mMotionController.CameraRig;
			if (_ConvertToHipBase && mHipBone == null)
			{
				if (_HipBoneName.Length > 0)
				{
					mHipBone = mMotionController._Transform.Find(_HipBoneName);
				}
				if (mHipBone == null)
				{
					mHipBone = mMotionController.Animator.GetBoneTransform(HumanBodyBones.Hips);
					if (mHipBone != null)
					{
						_HipBoneName = mHipBone.name;
					}
				}
			}
			mLastHipDistance = 0f;
			mIsImpulseApplied = false;
			mLaunchForward = mActorController._Transform.forward;
			mLaunchVelocity = mActorController.State.Velocity;
			Vector3 vector = Vector3.Project(mLaunchVelocity, mActorController._Transform.up);
			mLaunchVelocity -= vector;
			mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 250, rAutoClear: true);
			if (mMotionController.MotionActivated != null)
			{
				mMotionController.MotionActivated(mMotionLayer._AnimatorLayerIndex, this, rPrevMotion);
			}
			return true;
		}

		public override void OnMessageReceived(IMessage rMessage)
		{
		}
	}
}
