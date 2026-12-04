using UnityEngine;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Adventure Forward")]
	[MotionDescription("A forward walk/run blend that allows the avatar to rotate towards the camera. Best when used with the Adventure Camera.")]
	[MotionTypeTags("old")]
	public class AdventureForward : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 400;

		public bool IsInRunState
		{
			get
			{
				string animatorStateName = mMotionController.GetAnimatorStateName(mMotionLayer.AnimatorLayerIndex);
				string animatorStateTransitionName = mMotionController.GetAnimatorStateTransitionName(mMotionLayer.AnimatorLayerIndex);
				if (animatorStateName.Length == 0)
				{
					return false;
				}
				if (animatorStateName.IndexOf("AdventureForward-SM") >= 0 || animatorStateTransitionName.IndexOf("AdventureForward-SM") >= 0)
				{
					return true;
				}
				return false;
			}
		}

		public bool IsInPivotState
		{
			get
			{
				string text = "Base Layer.";
				string animatorStateName = mMotionController.GetAnimatorStateName(mMotionLayer.AnimatorLayerIndex);
				string animatorStateTransitionName = mMotionController.GetAnimatorStateTransitionName(mMotionLayer.AnimatorLayerIndex);
				if (animatorStateTransitionName == text + "AdventureForward-SM.Run -> " + text + "AdventureForward-SM.RunLeft135" || animatorStateName == text + "AdventureForward-SM.RunLeft135" || animatorStateTransitionName == text + "AdventureForward-SM.RunLeft135 -> " + text + "AdventureForward-SM.Run" || animatorStateTransitionName == text + "AdventureForward-SM.Run -> " + text + "AdventureForward-SM.RunLeft180" || animatorStateName == text + "AdventureForward-SM.RunLeft180" || animatorStateTransitionName == text + "AdventureForward-SM.RunLeft180 -> " + text + "AdventureForward-SM.Run" || animatorStateTransitionName == text + "AdventureForward-SM.Run -> " + text + "AdventureForward-SM.RunRight135" || animatorStateName == text + "AdventureForward-SM.RunRight135" || animatorStateTransitionName == text + "AdventureForward-SM.RunRight135 -> " + text + "AdventureForward-SM.Run" || animatorStateTransitionName == text + "AdventureForward-SM.Run -> " + text + "AdventureForward-SM.RunRight180" || animatorStateName == text + "AdventureForward-SM.RunRight180" || animatorStateTransitionName == text + "AdventureForward-SM.RunRight180 -> " + text + "AdventureForward-SM.Run" || animatorStateTransitionName == "Entry -> " + text + "AdventureForward-SM.IdleToLeft90" || animatorStateTransitionName == "Entry -> " + text + "AdventureForward-SM.IdleToLeft135" || animatorStateTransitionName == "Entry -> " + text + "AdventureForward-SM.IdleToLeft180" || animatorStateTransitionName == "Entry -> " + text + "AdventureForward-SM.IdleToRight90" || animatorStateTransitionName == "Entry -> " + text + "AdventureForward-SM.IdleToRight135" || animatorStateTransitionName == "Entry -> " + text + "AdventureForward-SM.IdleToRight180" || animatorStateTransitionName == "AnyState -> " + text + "AdventureForward-SM.IdleToLeft90" || animatorStateTransitionName == "AnyState -> " + text + "AdventureForward-SM.IdleToLeft135" || animatorStateTransitionName == "AnyState -> " + text + "AdventureForward-SM.IdleToLeft180" || animatorStateTransitionName == "AnyState -> " + text + "AdventureForward-SM.IdleToRight90" || animatorStateTransitionName == "AnyState -> " + text + "AdventureForward-SM.IdleToRight135" || animatorStateTransitionName == "AnyState -> " + text + "AdventureForward-SM.IdleToRight180" || animatorStateName == text + "AdventureForward-SM.IdleToRight90" || animatorStateName == text + "AdventureForward-SM.IdleToRight135" || animatorStateName == text + "AdventureForward-SM.IdleToRight180" || animatorStateName == text + "AdventureForward-SM.IdleToLeft90" || animatorStateName == text + "AdventureForward-SM.IdleToLeft135" || animatorStateName == text + "AdventureForward-SM.IdleToLeft180" || animatorStateName == text + "AdventureForward-SM.IdleRotateRight90" || animatorStateName == text + "AdventureForward-SM.IdleRotateRight135" || animatorStateName == text + "AdventureForward-SM.IdleRotateLeft90" || animatorStateName == text + "AdventureForward-SM.IdleRotateLeft135" || animatorStateName == text + "AdventureForward-SM.IdleRotate180" || animatorStateTransitionName == "Entry -> " + text + "AdventureForward-SM.IdleRotateLeft90" || animatorStateTransitionName == "Entry -> " + text + "AdventureForward-SM.IdleRotateLeft135" || animatorStateTransitionName == "Entry -> " + text + "AdventureForward-SM.IdleRotateRight90" || animatorStateTransitionName == "Entry -> " + text + "AdventureForward-SM.IdleRotateRight135" || animatorStateTransitionName == "Entry -> " + text + "AdventureForward-SM.IdleRotate180" || animatorStateTransitionName == "AnyState -> " + text + "AdventureForward-SM.IdleRotateLeft90" || animatorStateTransitionName == "AnyState -> " + text + "AdventureForward-SM.IdleRotateLeft135" || animatorStateTransitionName == "AnyState -> " + text + "AdventureForward-SM.IdleRotateRight90" || animatorStateTransitionName == "AnyState -> " + text + "AdventureForward-SM.IdleRotateRight135" || animatorStateTransitionName == "AnyState -> " + text + "AdventureForward-SM.IdleRotate180")
				{
					return true;
				}
				return false;
			}
		}

		public AdventureForward()
		{
			_Priority = 1f;
			mIsStartable = true;
		}

		public AdventureForward(MotionController rController)
			: base(rController)
		{
			_Priority = 1f;
			mIsStartable = true;
		}

		public override void LoadAnimatorData()
		{
			string text = "Base Layer.";
			mMotionController.AddAnimatorName("Entry -> " + text + "AdventureForward-SM.Forward");
			mMotionController.AddAnimatorName("Entry -> " + text + "AdventureForward-SM.IdleToLeft90");
			mMotionController.AddAnimatorName("Entry -> " + text + "AdventureForward-SM.IdleToLeft135");
			mMotionController.AddAnimatorName("Entry -> " + text + "AdventureForward-SM.IdleToLeft180");
			mMotionController.AddAnimatorName("Entry -> " + text + "AdventureForward-SM.IdleToRight90");
			mMotionController.AddAnimatorName("Entry -> " + text + "AdventureForward-SM.IdleToRight135");
			mMotionController.AddAnimatorName("Entry -> " + text + "AdventureForward-SM.IdleToRight180");
			mMotionController.AddAnimatorName("Entry -> " + text + "AdventureForward-SM.IdleRotateLeft90");
			mMotionController.AddAnimatorName("Entry -> " + text + "AdventureForward-SM.IdleRotateLeft135");
			mMotionController.AddAnimatorName("Entry -> " + text + "AdventureForward-SM.IdleRotateRight90");
			mMotionController.AddAnimatorName("Entry -> " + text + "AdventureForward-SM.IdleRotateRight135");
			mMotionController.AddAnimatorName("Entry -> " + text + "AdventureForward-SM.IdleRotate180");
			mMotionController.AddAnimatorName("AnyState -> " + text + "AdventureForward-SM.Forward");
			mMotionController.AddAnimatorName("AnyState -> " + text + "AdventureForward-SM.IdleToLeft90");
			mMotionController.AddAnimatorName("AnyState -> " + text + "AdventureForward-SM.IdleToLeft135");
			mMotionController.AddAnimatorName("AnyState -> " + text + "AdventureForward-SM.IdleToLeft180");
			mMotionController.AddAnimatorName("AnyState -> " + text + "AdventureForward-SM.IdleToRight90");
			mMotionController.AddAnimatorName("AnyState -> " + text + "AdventureForward-SM.IdleToRight135");
			mMotionController.AddAnimatorName("AnyState -> " + text + "AdventureForward-SM.IdleToRight180");
			mMotionController.AddAnimatorName("AnyState -> " + text + "AdventureForward-SM.IdleRotateLeft90");
			mMotionController.AddAnimatorName("AnyState -> " + text + "AdventureForward-SM.IdleRotateLeft135");
			mMotionController.AddAnimatorName("AnyState -> " + text + "AdventureForward-SM.IdleRotateRight90");
			mMotionController.AddAnimatorName("AnyState -> " + text + "AdventureForward-SM.IdleRotateRight135");
			mMotionController.AddAnimatorName("AnyState -> " + text + "AdventureForward-SM.IdleRotate180");
			mMotionController.AddAnimatorName(text + "Idle-SM.Idle_Casual -> " + text + "AdventureForward-SM.Forward");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.IdleToLeft90");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.IdleToLeft135");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.IdleToLeft180");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.IdleToRight90");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.IdleToRight135");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.IdleToRight180");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.IdleRotateLeft90");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.IdleRotateLeft135");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.IdleRotateRight90");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.IdleRotateRight135");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.IdleRotate180");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.Forward");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.Run");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.Run -> " + text + "Idle-SM.Idle_Casual");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.Forward -> " + text + "Idle-SM.Idle_Casual");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.Run -> " + text + "AdventureForward-SM.RunLeft135");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.RunLeft135");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.RunLeft135 -> " + text + "AdventureForward-SM.Run");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.Run -> " + text + "AdventureForward-SM.RunLeft180");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.RunLeft180");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.RunLeft180 -> " + text + "AdventureForward-SM.Run");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.Run -> " + text + "AdventureForward-SM.RunRight135");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.RunRight135");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.RunRight135 -> " + text + "AdventureForward-SM.Run");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.Run -> " + text + "AdventureForward-SM.RunRight180");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.RunRight180");
			mMotionController.AddAnimatorName(text + "AdventureForward-SM.RunRight180 -> " + text + "AdventureForward-SM.Run");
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
			MotionState state = mMotionController.State;
			if (state.InputMagnitudeTrend.Value < 0.03f)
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
			if (!IsInRunState && mMotionController.GetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex) != 400)
			{
				return false;
			}
			if (!mMotionController.IsGrounded)
			{
				return false;
			}
			MotionState state = mMotionController.State;
			if (state.InputMagnitudeTrend.Average == 0f)
			{
				return false;
			}
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			if (!IsInRunState)
			{
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 400, rAutoClear: true);
			}
			return base.Activate(rPrevMotion);
		}

		public override void Deactivate()
		{
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rVelocityDelta, ref Quaternion rRotationDelta)
		{
			rVelocityDelta.x = 0f;
			if (rVelocityDelta.z < 0f)
			{
				rVelocityDelta.z = 0f;
			}
			if (!IsInPivotState)
			{
				rRotationDelta = Quaternion.identity;
			}
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			if (!TestUpdate())
			{
				Deactivate();
				return;
			}
			if (IsInRunState)
			{
				float num = mMotionController.State.InputFromAvatarAngle * mMotionController.RotationSpeed;
				if (Mathf.Abs(mMotionController.State.InputFromAvatarAngle) > 10f)
				{
					num /= 90f;
				}
				else if (Mathf.Abs(num * Time.deltaTime) > Mathf.Abs(mMotionController.State.InputFromAvatarAngle))
				{
					num = mMotionController.State.InputFromAvatarAngle / Time.deltaTime;
				}
				mAngularVelocity.y = num;
			}
			string text = "Base Layer.";
			string animatorStateName = mMotionController.GetAnimatorStateName(mMotionLayer.AnimatorLayerIndex);
			if (animatorStateName == text + "AdventureForward-SM.Run" || animatorStateName == text + "AdventureForward-SM.RunLeft135" || animatorStateName == text + "AdventureForward-SM.RunLeft180" || animatorStateName == text + "AdventureForward-SM.RunRight135" || animatorStateName == text + "AdventureForward-SM.RunRight180")
			{
				mUseTrendData = true;
			}
			else
			{
				mUseTrendData = false;
			}
		}
	}
}
