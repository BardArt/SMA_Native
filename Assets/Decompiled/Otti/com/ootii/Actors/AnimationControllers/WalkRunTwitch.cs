using UnityEngine;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Walk Run Twitch")]
	[MotionDescription("Basic Super Mario style movement for arcade or 'twitch' games.")]
	public class WalkRunTwitch : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 27150;

		public bool _DefaultToRun;

		public float _WalkSpeed;

		public float _RunSpeed;

		public static int TRANS_EntryState_WalkFwdLoop = -1;

		public static int TRANS_AnyState_WalkFwdLoop = -1;

		public static int TRANS_EntryState_RunFwdLoop = -1;

		public static int TRANS_AnyState_RunFwdLoop = -1;

		public static int STATE_WalkFwdLoop = -1;

		public static int TRANS_WalkFwdLoop_IdlePose = -1;

		public static int TRANS_WalkFwdLoop_RunFwdLoop = -1;

		public static int STATE_IdlePose = -1;

		public static int TRANS_IdlePose_WalkFwdLoop = -1;

		public static int TRANS_IdlePose_RunFwdLoop = -1;

		public static int STATE_RunFwdLoop = -1;

		public static int TRANS_RunFwdLoop_IdlePose = -1;

		public static int TRANS_RunFwdLoop_WalkFwdLoop = -1;

		public bool DefaultToRun
		{
			get
			{
				return _DefaultToRun;
			}
			set
			{
				_DefaultToRun = value;
			}
		}

		public float WalkSpeed
		{
			get
			{
				return _WalkSpeed;
			}
			set
			{
				_WalkSpeed = value;
			}
		}

		public float RunSpeed
		{
			get
			{
				return _RunSpeed;
			}
			set
			{
				_RunSpeed = value;
			}
		}

		public virtual bool IsRunActive
		{
			get
			{
				if (mMotionController.TargetNormalizedSpeed > 0f && mMotionController.TargetNormalizedSpeed <= 0.5f)
				{
					return false;
				}
				if (mMotionController._InputSource == null)
				{
					return _DefaultToRun;
				}
				if (!_DefaultToRun || mMotionController._InputSource.IsPressed(_ActionAlias))
				{
					if (!_DefaultToRun)
					{
						return mMotionController._InputSource.IsPressed(_ActionAlias);
					}
					return false;
				}
				return true;
			}
		}

		public override bool IsInMotionState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				if (animatorStateID == STATE_WalkFwdLoop)
				{
					return true;
				}
				if (animatorStateID == STATE_IdlePose)
				{
					return true;
				}
				if (animatorStateID == STATE_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkFwdLoop_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkFwdLoop_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunFwdLoop_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunFwdLoop_WalkFwdLoop)
				{
					return true;
				}
				return false;
			}
		}

		public WalkRunTwitch()
		{
			_Priority = 5f;
			_ActionAlias = "Run";
			mUseTrendData = false;
		}

		public WalkRunTwitch(MotionController rController)
			: base(rController)
		{
			_Priority = 5f;
			_ActionAlias = "Run";
			mUseTrendData = false;
		}

		public override void Awake()
		{
			base.Awake();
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
			if (!mMotionController.IsGrounded)
			{
				return false;
			}
			if (mMotionLayer._AnimatorStateID == STATE_IdlePose)
			{
				return false;
			}
			if (mIsAnimatorActive && !IsInMotionState)
			{
				return false;
			}
			return true;
		}

		public override bool TestInterruption(MotionControllerMotion rMotion)
		{
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 27150, IsRunActive ? 1 : 0, rAutoClear: true);
			return base.Activate(rPrevMotion);
		}

		public override void Deactivate()
		{
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rMovement, ref Quaternion rRotation)
		{
			rMovement.x = 0f;
			if (rMovement.z < 0f)
			{
				rMovement.z = 0f;
			}
			if (_WalkSpeed > 0f || _RunSpeed > 0f)
			{
				rMovement.z = 0f;
				if ((mMotionLayer._AnimatorStateID == STATE_WalkFwdLoop || mMotionLayer._AnimatorStateID == STATE_RunFwdLoop) && mMotionLayer._AnimatorTransitionID != TRANS_WalkFwdLoop_IdlePose)
				{
					float num = ((_WalkSpeed > 0f) ? _WalkSpeed : _RunSpeed);
					num = ((_RunSpeed == 0f || !IsRunActive) ? _WalkSpeed : _RunSpeed);
					rMovement.z = num * rDeltaTime;
				}
			}
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			mMotionController.SetAnimatorMotionParameter(mMotionLayer._AnimatorLayerIndex, IsRunActive ? 1 : 0);
			if (mMotionLayer._AnimatorStateID == STATE_WalkFwdLoop || mMotionLayer._AnimatorStateID == STATE_RunFwdLoop)
			{
				mRotation = Quaternion.AngleAxis(mMotionController.State.InputFromAvatarAngle, mMotionController._Transform.up);
			}
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_WalkFwdLoop)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_RunFwdLoop)
			{
				return true;
			}
			return false;
		}

		public override bool IsMotionState(int rStateID, int rTransitionID)
		{
			if (rStateID == STATE_WalkFwdLoop)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkFwdLoop_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkFwdLoop_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunFwdLoop_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunFwdLoop_WalkFwdLoop)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_WalkFwdLoop = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunTwitch-SM.WalkFwdLoop");
			TRANS_AnyState_WalkFwdLoop = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunTwitch-SM.WalkFwdLoop");
			TRANS_EntryState_RunFwdLoop = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunTwitch-SM.RunFwdLoop");
			TRANS_AnyState_RunFwdLoop = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunTwitch-SM.RunFwdLoop");
			STATE_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunTwitch-SM.WalkFwdLoop");
			TRANS_WalkFwdLoop_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunTwitch-SM.WalkFwdLoop -> Base Layer.WalkRunTwitch-SM.IdlePose");
			TRANS_WalkFwdLoop_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunTwitch-SM.WalkFwdLoop -> Base Layer.WalkRunTwitch-SM.RunFwdLoop");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunTwitch-SM.IdlePose");
			TRANS_IdlePose_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunTwitch-SM.IdlePose -> Base Layer.WalkRunTwitch-SM.WalkFwdLoop");
			TRANS_IdlePose_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunTwitch-SM.IdlePose -> Base Layer.WalkRunTwitch-SM.RunFwdLoop");
			STATE_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunTwitch-SM.RunFwdLoop");
			TRANS_RunFwdLoop_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunTwitch-SM.RunFwdLoop -> Base Layer.WalkRunTwitch-SM.IdlePose");
			TRANS_RunFwdLoop_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunTwitch-SM.RunFwdLoop -> Base Layer.WalkRunTwitch-SM.WalkFwdLoop");
		}
	}
}
