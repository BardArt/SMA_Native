using UnityEngine;
using com.ootii.Helpers;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionDescription("This motion is a simple pose used when the avatar starts to slide down a ramp.")]
	public class Slide : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 700;

		public const int PHASE_END = 705;

		public float _RotationSpeed = 180f;

		public static int TRANS_EntryState_Slide = -1;

		public static int TRANS_AnyState_Slide = -1;

		public static int STATE_Slide = -1;

		public static int TRANS_Slide_IdlePose = -1;

		public static int STATE_IdlePose = -1;

		public float RotationSpeed
		{
			get
			{
				return _RotationSpeed;
			}
			set
			{
				_RotationSpeed = value;
			}
		}

		public override bool IsInMotionState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				if (animatorStateID == STATE_Slide)
				{
					return true;
				}
				if (animatorStateID == STATE_IdlePose)
				{
					return true;
				}
				return false;
			}
		}

		public Slide()
		{
			_Priority = 6f;
			mIsStartable = true;
		}

		public Slide(MotionController rController)
			: base(rController)
		{
			_Priority = 6f;
			mIsStartable = true;
		}

		public override bool TestActivate()
		{
			if (!mIsStartable)
			{
				return false;
			}
			if (!mMotionController.IsGrounded)
			{
				return false;
			}
			if (mMotionController.State.InputMagnitudeTrend.Value > 0f)
			{
				return false;
			}
			if (mActorController.State.GroundSurfaceAngle < mActorController.MinSlopeAngle)
			{
				return false;
			}
			return true;
		}

		public override bool TestUpdate()
		{
			if (mIsActivatedFrame)
			{
				return true;
			}
			if (!mMotionController.IsGrounded)
			{
				return false;
			}
			if (mMotionController.State.InputMagnitudeTrend.Value > 0f)
			{
				return false;
			}
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 700, rAutoClear: true);
			return base.Activate(rPrevMotion);
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rVelocityDelta, ref Quaternion rRotationDelta)
		{
			rVelocityDelta = Vector3.zero;
			rRotationDelta = Quaternion.identity;
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			bool flag = true;
			if (mActorController.State.GroundSurfaceAngle < mActorController.MinSlopeAngle)
			{
				flag = false;
				mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 705, rAutoClear: true);
			}
			if (mMotionLayer._AnimatorStateID == STATE_IdlePose)
			{
				flag = false;
				Deactivate();
			}
			if (flag && _RotationSpeed > 0f)
			{
				Vector3 tangent = Vector3.down;
				Vector3 normal = mActorController.State.GroundSurfaceNormal;
				Vector3.OrthoNormalize(ref normal, ref tangent);
				Vector3 up = mActorController._Transform.up;
				tangent -= up;
				tangent.Normalize();
				float horizontalAngle = NumberHelper.GetHorizontalAngle(mMotionController._Transform.forward, tangent);
				if (Mathf.Abs(horizontalAngle) > 0.01f)
				{
					float y = horizontalAngle * _RotationSpeed * Time.deltaTime;
					mAngularVelocity.y = y;
				}
			}
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_Slide)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_Slide = mMotionController.AddAnimatorName("Entry -> Base Layer.Slide-SM.Slide");
			TRANS_AnyState_Slide = mMotionController.AddAnimatorName("AnyState -> Base Layer.Slide-SM.Slide");
			STATE_Slide = mMotionController.AddAnimatorName("Base Layer.Slide-SM.Slide");
			TRANS_Slide_IdlePose = mMotionController.AddAnimatorName("Base Layer.Slide-SM.Slide -> Base Layer.Slide-SM.IdlePose");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.Slide-SM.IdlePose");
		}
	}
}
