using System;
using UnityEngine;
using com.ootii.Cameras;
using com.ootii.Geometry;
using com.ootii.Helpers;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Walk Run Pivot")]
	[MotionDescription("Standard movement (walk/run) for an adventure game.")]
	public class WalkRunPivot_v2 : MotionControllerMotion, IWalkRunMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 27130;

		public const int PHASE_END_RUN = 27131;

		public const int PHASE_END_WALK = 27132;

		public const int PHASE_RESUME = 27133;

		public const int PHASE_START_IDLE_PIVOT = 27135;

		public int _FormCondition;

		public bool _DefaultToRun;

		public float _WalkSpeed;

		public float _RunSpeed;

		public bool _RotateWithCamera = true;

		public string _RotateActionAlias = "ActivateRotation";

		public float _RotationSpeed = 180f;

		private bool mStartInMove;

		private bool mStartInWalk;

		private bool mStartInRun;

		public bool _UseStartTransitions = true;

		public bool _UseStopTransitions = true;

		public bool _UseTapToPivot;

		public float _TapToPivotDelay = 0.2f;

		public float _MinPivotAngle = 20f;

		public int _SmoothingSamples = 10;

		protected bool mStartInPivot;

		protected Vector3 mSavedInputForward = Vector3.zero;

		protected float mNoInputElapsed;

		protected int mExitPhaseID;

		protected bool mRotateWithCamera;

		protected bool mLinkRotation;

		protected FloatValue mInputX = new FloatValue(0f, 10);

		protected FloatValue mInputY = new FloatValue(0f, 10);

		protected FloatValue mInputMagnitude = new FloatValue(0f, 15);

		protected float mLastTapStartTime;

		protected float mLastTapInputFromAvatarAngle;

		protected Vector3 mLastTapInputForward = Vector3.zero;

		public int STATE_Start = -1;

		public int STATE_MoveTree = -1;

		public int STATE_IdleToWalk90L = -1;

		public int STATE_IdleToWalk90R = -1;

		public int STATE_IdleToWalk180R = -1;

		public int STATE_IdleToWalk180L = -1;

		public int STATE_IdlePose = -1;

		public int STATE_IdleToRun90L = -1;

		public int STATE_IdleToRun180L = -1;

		public int STATE_IdleToRun90R = -1;

		public int STATE_IdleToRun180R = -1;

		public int STATE_IdleToRun = -1;

		public int STATE_RunPivot180R_LDown = -1;

		public int STATE_WalkPivot180L = -1;

		public int STATE_RunToIdle_LDown = -1;

		public int STATE_WalkToIdle_LDown = -1;

		public int STATE_WalkToIdle_RDown = -1;

		public int STATE_RunToIdle_RDown = -1;

		public int STATE_IdleTurn20R = -1;

		public int STATE_IdleTurn90R = -1;

		public int STATE_IdleTurn180R = -1;

		public int STATE_IdleTurn20L = -1;

		public int STATE_IdleTurn90L = -1;

		public int STATE_IdleTurn180L = -1;

		public int STATE_IdleTurnEndPose = -1;

		public int TRANS_AnyState_IdleToWalk90L = -1;

		public int TRANS_EntryState_IdleToWalk90L = -1;

		public int TRANS_AnyState_IdleToWalk90R = -1;

		public int TRANS_EntryState_IdleToWalk90R = -1;

		public int TRANS_AnyState_IdleToWalk180R = -1;

		public int TRANS_EntryState_IdleToWalk180R = -1;

		public int TRANS_AnyState_MoveTree = -1;

		public int TRANS_EntryState_MoveTree = -1;

		public int TRANS_AnyState_IdleToWalk180L = -1;

		public int TRANS_EntryState_IdleToWalk180L = -1;

		public int TRANS_AnyState_IdleToRun180L = -1;

		public int TRANS_EntryState_IdleToRun180L = -1;

		public int TRANS_AnyState_IdleToRun90L = -1;

		public int TRANS_EntryState_IdleToRun90L = -1;

		public int TRANS_AnyState_IdleToRun90R = -1;

		public int TRANS_EntryState_IdleToRun90R = -1;

		public int TRANS_AnyState_IdleToRun180R = -1;

		public int TRANS_EntryState_IdleToRun180R = -1;

		public int TRANS_AnyState_IdleToRun = -1;

		public int TRANS_EntryState_IdleToRun = -1;

		public int TRANS_AnyState_IdleTurn180L = -1;

		public int TRANS_EntryState_IdleTurn180L = -1;

		public int TRANS_AnyState_IdleTurn90L = -1;

		public int TRANS_EntryState_IdleTurn90L = -1;

		public int TRANS_AnyState_IdleTurn20L = -1;

		public int TRANS_EntryState_IdleTurn20L = -1;

		public int TRANS_AnyState_IdleTurn20R = -1;

		public int TRANS_EntryState_IdleTurn20R = -1;

		public int TRANS_AnyState_IdleTurn90R = -1;

		public int TRANS_EntryState_IdleTurn90R = -1;

		public int TRANS_AnyState_IdleTurn180R = -1;

		public int TRANS_EntryState_IdleTurn180R = -1;

		public int TRANS_MoveTree_RunPivot180R_LDown = -1;

		public int TRANS_MoveTree_WalkPivot180L = -1;

		public int TRANS_MoveTree_RunToIdle_LDown = -1;

		public int TRANS_MoveTree_WalkToIdle_LDown = -1;

		public int TRANS_MoveTree_RunToIdle_RDown = -1;

		public int TRANS_MoveTree_WalkToIdle_RDown = -1;

		public int TRANS_IdleToWalk90L_MoveTree = -1;

		public int TRANS_IdleToWalk90L_IdlePose = -1;

		public int TRANS_IdleToWalk90R_MoveTree = -1;

		public int TRANS_IdleToWalk90R_IdlePose = -1;

		public int TRANS_IdleToWalk180R_MoveTree = -1;

		public int TRANS_IdleToWalk180R_IdlePose = -1;

		public int TRANS_IdleToWalk180L_MoveTree = -1;

		public int TRANS_IdleToWalk180L_IdlePose = -1;

		public int TRANS_IdleToRun90L_MoveTree = -1;

		public int TRANS_IdleToRun90L_IdlePose = -1;

		public int TRANS_IdleToRun180L_MoveTree = -1;

		public int TRANS_IdleToRun180L_IdlePose = -1;

		public int TRANS_IdleToRun90R_MoveTree = -1;

		public int TRANS_IdleToRun90R_IdlePose = -1;

		public int TRANS_IdleToRun180R_MoveTree = -1;

		public int TRANS_IdleToRun180R_IdlePose = -1;

		public int TRANS_IdleToRun_MoveTree = -1;

		public int TRANS_IdleToRun_IdlePose = -1;

		public int TRANS_RunPivot180R_LDown_MoveTree = -1;

		public int TRANS_WalkPivot180L_MoveTree = -1;

		public int TRANS_RunToIdle_LDown_IdlePose = -1;

		public int TRANS_RunToIdle_LDown_MoveTree = -1;

		public int TRANS_RunToIdle_LDown_RunPivot180R_LDown = -1;

		public int TRANS_WalkToIdle_LDown_MoveTree = -1;

		public int TRANS_WalkToIdle_LDown_IdlePose = -1;

		public int TRANS_WalkToIdle_RDown_MoveTree = -1;

		public int TRANS_WalkToIdle_RDown_IdlePose = -1;

		public int TRANS_RunToIdle_RDown_MoveTree = -1;

		public int TRANS_RunToIdle_RDown_IdlePose = -1;

		public int TRANS_RunToIdle_RDown_RunPivot180R_LDown = -1;

		public int TRANS_IdleTurn20R_IdleTurnEndPose = -1;

		public int TRANS_IdleTurn90R_IdleTurnEndPose = -1;

		public int TRANS_IdleTurn180R_IdleTurnEndPose = -1;

		public int TRANS_IdleTurn20L_IdleTurnEndPose = -1;

		public int TRANS_IdleTurn90L_IdleTurnEndPose = -1;

		public int TRANS_IdleTurn180L_IdleTurnEndPose = -1;

		public int TRANS_IdleTurnEndPose_MoveTree = -1;

		public int FormCondition
		{
			get
			{
				return _FormCondition;
			}
			set
			{
				_FormCondition = value;
			}
		}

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

		public virtual float WalkSpeed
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

		public virtual float RunSpeed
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

		public bool RotateWithCamera
		{
			get
			{
				return _RotateWithCamera;
			}
			set
			{
				_RotateWithCamera = value;
			}
		}

		public string RotateActionAlias
		{
			get
			{
				return _RotateActionAlias;
			}
			set
			{
				_RotateActionAlias = value;
			}
		}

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

		public bool StartInMove
		{
			get
			{
				return mStartInMove;
			}
			set
			{
				mStartInMove = value;
			}
		}

		public bool StartInWalk
		{
			get
			{
				return mStartInWalk;
			}
			set
			{
				mStartInWalk = value;
				if (value)
				{
					mStartInMove = value;
				}
			}
		}

		public bool StartInRun
		{
			get
			{
				return mStartInRun;
			}
			set
			{
				mStartInRun = value;
				if (value)
				{
					mStartInMove = value;
				}
			}
		}

		public bool UseStartTransitions
		{
			get
			{
				return _UseStartTransitions;
			}
			set
			{
				_UseStartTransitions = value;
			}
		}

		public bool UseStopTransitions
		{
			get
			{
				return _UseStopTransitions;
			}
			set
			{
				_UseStopTransitions = value;
			}
		}

		public bool UseTapToPivot
		{
			get
			{
				return _UseTapToPivot;
			}
			set
			{
				_UseTapToPivot = value;
			}
		}

		public float TapToPivotDelay
		{
			get
			{
				return _TapToPivotDelay;
			}
			set
			{
				_TapToPivotDelay = value;
			}
		}

		public float MinPivotAngle
		{
			get
			{
				return _MinPivotAngle;
			}
			set
			{
				_MinPivotAngle = value;
			}
		}

		public int SmoothingSamples
		{
			get
			{
				return _SmoothingSamples;
			}
			set
			{
				_SmoothingSamples = value;
				mInputX.SampleCount = _SmoothingSamples;
				mInputY.SampleCount = _SmoothingSamples;
				mInputMagnitude.SampleCount = _SmoothingSamples;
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

		public override bool HasAutoGeneratedCode => true;

		public override bool IsInMotionState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				if (animatorTransitionID == 0)
				{
					if (animatorStateID == STATE_Start)
					{
						return true;
					}
					if (animatorStateID == STATE_MoveTree)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleToWalk90L)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleToWalk90R)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleToWalk180R)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleToWalk180L)
					{
						return true;
					}
					if (animatorStateID == STATE_IdlePose)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleToRun90L)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleToRun180L)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleToRun90R)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleToRun180R)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleToRun)
					{
						return true;
					}
					if (animatorStateID == STATE_RunPivot180R_LDown)
					{
						return true;
					}
					if (animatorStateID == STATE_WalkPivot180L)
					{
						return true;
					}
					if (animatorStateID == STATE_RunToIdle_LDown)
					{
						return true;
					}
					if (animatorStateID == STATE_WalkToIdle_LDown)
					{
						return true;
					}
					if (animatorStateID == STATE_WalkToIdle_RDown)
					{
						return true;
					}
					if (animatorStateID == STATE_RunToIdle_RDown)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleTurn20R)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleTurn90R)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleTurn180R)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleTurn20L)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleTurn90L)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleTurn180L)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleTurnEndPose)
					{
						return true;
					}
				}
				if (animatorTransitionID == TRANS_AnyState_IdleToWalk90L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleToWalk90L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleToWalk90R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleToWalk90R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleToWalk180R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleToWalk180R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleToWalk180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleToWalk180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleToRun180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleToRun180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleToRun90L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleToRun90L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleToRun90R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleToRun90R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleToRun180R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleToRun180R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleToRun)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleToRun)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleTurn180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleTurn180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleTurn90L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleTurn90L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleTurn20L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleTurn20L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleTurn20R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleTurn20R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleTurn90R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleTurn90R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleTurn180R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleTurn180R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_MoveTree_RunPivot180R_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_MoveTree_RunPivot180R_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_MoveTree_WalkPivot180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_MoveTree_WalkPivot180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_MoveTree_RunToIdle_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_MoveTree_WalkToIdle_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_MoveTree_RunToIdle_RDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_MoveTree_WalkToIdle_RDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_MoveTree_RunToIdle_RDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_MoveTree_RunToIdle_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_MoveTree_WalkToIdle_RDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_MoveTree_WalkToIdle_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk90L_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk90L_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk90R_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk90R_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk180R_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk180R_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk180L_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk180L_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun90L_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun90L_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun180L_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun180L_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun90R_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun90R_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun180R_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun180R_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunPivot180R_LDown_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkPivot180L_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunToIdle_LDown_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunToIdle_LDown_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunToIdle_LDown_RunPivot180R_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunToIdle_LDown_RunPivot180R_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkToIdle_LDown_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkToIdle_LDown_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkToIdle_RDown_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkToIdle_RDown_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunToIdle_RDown_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunToIdle_RDown_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunToIdle_RDown_RunPivot180R_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunToIdle_RDown_RunPivot180R_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn20R_IdleTurnEndPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn90R_IdleTurnEndPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn180R_IdleTurnEndPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn20L_IdleTurnEndPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn90L_IdleTurnEndPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn180L_IdleTurnEndPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurnEndPose_MoveTree)
				{
					return true;
				}
				return false;
			}
		}

		public WalkRunPivot_v2()
		{
			_Category = 2;
			_Priority = 5f;
			_ActionAlias = "Run";
		}

		public WalkRunPivot_v2(MotionController rController)
			: base(rController)
		{
			_Category = 2;
			_Priority = 5f;
			_ActionAlias = "Run";
		}

		public override void Awake()
		{
			base.Awake();
			SmoothingSamples = _SmoothingSamples;
		}

		public override bool TestActivate()
		{
			if (!mIsStartable || !mMotionController.IsGrounded || mMotionController.Stance != 0)
			{
				mStartInPivot = false;
				mLastTapStartTime = 0f;
				return false;
			}
			if (_FormCondition >= 0 && mMotionController.CurrentForm != _FormCondition)
			{
				return false;
			}
			bool flag = _UseTapToPivot && (mLastTapStartTime > 0f || Mathf.Abs(mMotionController.State.InputFromAvatarAngle) > _MinPivotAngle);
			bool flag2 = _UseTapToPivot && mMotionLayer.ActiveMotion != null && mMotionLayer.ActiveMotion.Category == 1;
			if (_UseTapToPivot && flag && flag2)
			{
				if (mMotionController.State.InputMagnitudeTrend.Value > 0.1f)
				{
					if (mLastTapStartTime == 0f)
					{
						mLastTapStartTime = Time.time;
						mLastTapInputForward = mMotionController.State.InputForward;
						mLastTapInputFromAvatarAngle = mMotionController.State.InputFromAvatarAngle;
						return true;
					}
					if (mLastTapStartTime + _TapToPivotDelay <= Time.time)
					{
						mStartInPivot = false;
						mLastTapStartTime = 0f;
						return true;
					}
					return false;
				}
				if (mLastTapStartTime > 0f)
				{
					mStartInPivot = true;
					mLastTapStartTime = 0f;
					return true;
				}
			}
			else
			{
				mStartInPivot = false;
				mLastTapStartTime = 0f;
				if (mMotionController.State.InputMagnitudeTrend.Value > 0.49f)
				{
					return true;
				}
			}
			return false;
		}

		public override bool TestUpdate()
		{
			if (mIsActivatedFrame)
			{
				return true;
			}
			if (mLastTapStartTime > 0f)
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
			if (mMotionLayer._AnimatorStateID == STATE_IdleTurnEndPose && mMotionController.State.InputMagnitudeTrend.Value < 0.1f)
			{
				return false;
			}
			if (mIsAnimatorActive && !IsInMotionState)
			{
				return false;
			}
			if (mMotionController.State.InputMagnitudeTrend.Average < 0.1f && mMotionLayer._AnimatorStateID == STATE_MoveTree && mMotionLayer._AnimatorTransitionID == 0)
			{
				return false;
			}
			return true;
		}

		public override bool TestInterruption(MotionControllerMotion rMotion)
		{
			mMotionController.ForcedInput.x = mInputX.Average;
			mMotionController.ForcedInput.y = mInputY.Average;
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			if (mLastTapStartTime == 0f)
			{
				DelayedActivate();
			}
			return base.Activate(rPrevMotion);
		}

		public void DelayedActivate()
		{
			mExitPhaseID = 0;
			mSavedInputForward = mMotionController.State.InputForward;
			mMotionController.MaxSpeed = 5.668f;
			if (mStartInPivot)
			{
				mMotionController.State.InputFromAvatarAngle = mLastTapInputFromAvatarAngle;
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 27135, 0, rAutoClear: true);
			}
			else if (mStartInMove)
			{
				mStartInMove = false;
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 27130, 1, rAutoClear: true);
			}
			else if (mMotionController._InputSource == null)
			{
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 27130, (!_UseStartTransitions) ? 1 : 0, rAutoClear: true);
			}
			else
			{
				MotionState state = mMotionController.State;
				float rInputX = state.InputX;
				float rInputY = state.InputY;
				float rMagnitude = state.InputMagnitudeTrend.Value;
				InputManagerHelper.ConvertToRadialInput(ref rInputX, ref rInputY, ref rMagnitude, IsRunActive ? 1f : 0.5f);
				if (rInputX != 0f || rInputY < 0f)
				{
					mInputX.Clear(rInputX);
					mInputY.Clear(rInputY);
					mInputMagnitude.Clear(rMagnitude);
				}
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 27130, (!_UseStartTransitions) ? 1 : 0, rAutoClear: true);
			}
			if (_RotateWithCamera && mMotionController.CameraRig is BaseCameraRig)
			{
				BaseCameraRig obj = (BaseCameraRig)mMotionController.CameraRig;
				obj.OnPostLateUpdate = (CameraUpdateEvent)Delegate.Remove(obj.OnPostLateUpdate, new CameraUpdateEvent(OnCameraUpdated));
				BaseCameraRig obj2 = (BaseCameraRig)mMotionController.CameraRig;
				obj2.OnPostLateUpdate = (CameraUpdateEvent)Delegate.Combine(obj2.OnPostLateUpdate, new CameraUpdateEvent(OnCameraUpdated));
			}
		}

		public override void Deactivate()
		{
			mLastTapStartTime = 0f;
			mLastTapInputFromAvatarAngle = 0f;
			mStartInPivot = false;
			mStartInRun = false;
			mStartInWalk = false;
			if (mMotionController.CameraRig is BaseCameraRig)
			{
				BaseCameraRig obj = (BaseCameraRig)mMotionController.CameraRig;
				obj.OnPostLateUpdate = (CameraUpdateEvent)Delegate.Remove(obj.OnPostLateUpdate, new CameraUpdateEvent(OnCameraUpdated));
			}
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rMovement, ref Quaternion rRotation)
		{
			if (mLastTapStartTime > 0f)
			{
				return;
			}
			if (mMotionLayer._AnimatorTransitionID == TRANS_EntryState_MoveTree)
			{
				rRotation = Quaternion.identity;
				rMovement = rMovement.normalized * (mActorController.PrevState.Velocity.magnitude * Time.deltaTime);
				rMovement.x = 0f;
				rMovement.y = 0f;
				if (rMovement.z < 0f)
				{
					rMovement.z = 0f;
				}
			}
			else if (mMotionLayer._AnimatorStateID == STATE_MoveTree && mMotionLayer._AnimatorTransitionID == 0)
			{
				rRotation = Quaternion.identity;
				float num = (IsRunActive ? _RunSpeed : _WalkSpeed);
				if (num > 0f)
				{
					if (rMovement.sqrMagnitude > 0f)
					{
						rMovement = rMovement.normalized * (num * rDeltaTime);
					}
					else
					{
						rMovement = new Vector3(0f, 0f, 1f).normalized * (num * rDeltaTime);
					}
				}
				rMovement.x = 0f;
				rMovement.y = 0f;
				if (rMovement.z < 0f)
				{
					rMovement.z = 0f;
				}
			}
			else if (_UseTapToPivot && IsIdlePivoting())
			{
				rMovement = Vector3.zero;
			}
			else if (IsStopping())
			{
				rMovement *= 0.5f;
			}
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			mMovement = Vector3.zero;
			mRotation = Quaternion.identity;
			if (mLastTapStartTime > 0f)
			{
				UpdateDelayedActivation(rDeltaTime, rUpdateIndex);
			}
			else if (_UseTapToPivot && IsIdlePivoting())
			{
				UpdateIdlePivot(rDeltaTime, rUpdateIndex);
			}
			else
			{
				UpdateMovement(rDeltaTime, rUpdateIndex);
			}
		}

		private void UpdateDelayedActivation(float rDeltaTime, int rUpdateIndex)
		{
			if (mMotionController.State.InputMagnitudeTrend.Value < 0.1f)
			{
				mStartInPivot = true;
				mLastTapStartTime = 0f;
				DelayedActivate();
			}
			else if (mLastTapStartTime + _TapToPivotDelay < Time.time)
			{
				mStartInPivot = false;
				mLastTapStartTime = 0f;
				DelayedActivate();
			}
			MotionState state = mMotionController.State;
			float num = (IsRunActive ? 1f : 0.5f);
			float rInputX = Mathf.Clamp(state.InputX, 0f - num, num);
			float rInputY = Mathf.Clamp(state.InputY, 0f - num, num);
			float rMagnitude = Mathf.Clamp(state.InputMagnitudeTrend.Value, 0f, num);
			InputManagerHelper.ConvertToRadialInput(ref rInputX, ref rInputY, ref rMagnitude);
			mInputX.Add(rInputX);
			mInputY.Add(rInputY);
			mInputMagnitude.Add(rMagnitude);
			mMotionController.State.InputX = mInputX.Average;
			mMotionController.State.InputY = mInputY.Average;
			mMotionController.State.InputMagnitudeTrend.Replace(mInputMagnitude.Average);
		}

		private void UpdateIdlePivot(float rDeltaTime, int rUpdateIndex)
		{
			int animatorStateID = mMotionLayer._AnimatorStateID;
			if ((animatorStateID == STATE_IdleTurn180L || animatorStateID == STATE_IdleTurn90L || animatorStateID == STATE_IdleTurn20L || animatorStateID == STATE_IdleTurn20R || animatorStateID == STATE_IdleTurn90R || animatorStateID == STATE_IdleTurn180R) && mMotionLayer._AnimatorTransitionID != 0 && mLastTapInputForward.sqrMagnitude > 0f && mMotionController._CameraTransform != null)
			{
				Vector3 rTo = mMotionController._CameraTransform.rotation * mLastTapInputForward;
				float num = mMotionController._Transform.forward.HorizontalAngleTo(rTo, mMotionController._Transform.up);
				mRotation = Quaternion.Euler(0f, num * mMotionLayer._AnimatorTransitionNormalizedTime, 0f);
			}
		}

		private void UpdateMovement(float rDeltaTime, int rUpdateIndex)
		{
			bool flag = true;
			if (mMotionController.State.InputMagnitudeTrend.Value > 0.4f)
			{
				mExitPhaseID = 0;
				mNoInputElapsed = 0f;
				mSavedInputForward = mMotionController.State.InputForward;
				if (IsStopping())
				{
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 27133, 0, rAutoClear: true);
				}
			}
			else
			{
				mNoInputElapsed += rDeltaTime;
				if (_UseStopTransitions)
				{
					flag = false;
					if (mNoInputElapsed > 0.2f)
					{
						if (mExitPhaseID == 0)
						{
							mExitPhaseID = ((mInputMagnitude.Average < 0.6f) ? 27132 : 27131);
						}
						if (mExitPhaseID != 0 && mMotionLayer._AnimatorStateID == STATE_MoveTree && mMotionLayer._AnimatorTransitionID == 0)
						{
							mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, mExitPhaseID, 0, rAutoClear: true);
						}
					}
				}
			}
			if (flag)
			{
				MotionState state = mMotionController.State;
				float num = (IsRunActive ? 1f : 0.5f);
				float rInputX = Mathf.Clamp(state.InputX, 0f - num, num);
				float rInputY = Mathf.Clamp(state.InputY, 0f - num, num);
				float rMagnitude = Mathf.Clamp(state.InputMagnitudeTrend.Value, 0f, num);
				InputManagerHelper.ConvertToRadialInput(ref rInputX, ref rInputY, ref rMagnitude);
				mInputX.Add(rInputX);
				mInputY.Add(rInputY);
				mInputMagnitude.Add(rMagnitude);
			}
			mMotionController.State.InputX = mInputX.Average;
			mMotionController.State.InputY = mInputY.Average;
			mMotionController.State.InputMagnitudeTrend.Replace(mInputMagnitude.Average);
			mRotateWithCamera = false;
			if (_RotateWithCamera && mMotionController._CameraTransform != null)
			{
				float f = mMotionController._Transform.forward.HorizontalAngleTo(mMotionController._CameraTransform.forward, mMotionController._Transform.up);
				mRotateWithCamera = Mathf.Abs(f) < _RotationSpeed * rDeltaTime;
				if (mRotateWithCamera && mMotionLayer._AnimatorStateID != STATE_MoveTree)
				{
					mRotateWithCamera = false;
				}
				if (mRotateWithCamera && mMotionLayer._AnimatorTransitionID != 0)
				{
					mRotateWithCamera = false;
				}
				if (mRotateWithCamera && (Mathf.Abs(mMotionController.State.InputX) > 0.05f || mMotionController.State.InputY <= 0f))
				{
					mRotateWithCamera = false;
				}
				if (mRotateWithCamera && _RotateActionAlias.Length > 0 && !mMotionController._InputSource.IsPressed(_RotateActionAlias))
				{
					mRotateWithCamera = false;
				}
			}
			if (_RotateWithCamera && !(mMotionController.CameraRig is BaseCameraRig))
			{
				OnCameraUpdated(rDeltaTime, rUpdateIndex, null);
			}
			if ((mMotionLayer._AnimatorTransitionID == TRANS_EntryState_MoveTree || (mMotionLayer._AnimatorStateID == STATE_MoveTree && mMotionLayer._AnimatorTransitionID == 0) || (mMotionLayer._AnimatorStateID == STATE_IdleToWalk180L && mMotionLayer._AnimatorStateNormalizedTime > 0.7f) || (mMotionLayer._AnimatorStateID == STATE_IdleToWalk90L && mMotionLayer._AnimatorStateNormalizedTime > 0.6f) || (mMotionLayer._AnimatorStateID == STATE_IdleToWalk90R && mMotionLayer._AnimatorStateNormalizedTime > 0.6f) || (mMotionLayer._AnimatorStateID == STATE_IdleToWalk180R && mMotionLayer._AnimatorStateNormalizedTime > 0.7f) || (mMotionLayer._AnimatorStateID == STATE_IdleToRun180L && mMotionLayer._AnimatorStateNormalizedTime > 0.6f) || (mMotionLayer._AnimatorStateID == STATE_IdleToRun90L && mMotionLayer._AnimatorStateNormalizedTime > 0.6f) || mMotionLayer._AnimatorStateID == STATE_IdleToRun || (mMotionLayer._AnimatorStateID == STATE_IdleToRun90R && mMotionLayer._AnimatorStateNormalizedTime > 0.6f) || (mMotionLayer._AnimatorStateID == STATE_IdleToRun180R && mMotionLayer._AnimatorStateNormalizedTime > 0.6f)) && !mRotateWithCamera)
			{
				if (mMotionController._CameraTransform != null && mMotionController.State.InputForward.sqrMagnitude == 0f)
				{
					RotateToInput(mMotionController._CameraTransform.rotation * mSavedInputForward, rDeltaTime, ref mRotation);
				}
				else
				{
					RotateToInput(mMotionController.State.InputFromAvatarAngle, rDeltaTime, ref mRotation);
				}
			}
		}

		private void RotateToInput(Vector3 rInputForward, float rDeltaTime, ref Quaternion rRotation)
		{
			float num = mMotionController._Transform.forward.HorizontalAngleTo(rInputForward, mMotionController._Transform.up);
			if (num != 0f)
			{
				if (_RotationSpeed > 0f && Mathf.Abs(num) > _RotationSpeed * rDeltaTime)
				{
					num = Mathf.Sign(num) * _RotationSpeed * rDeltaTime;
				}
				rRotation = Quaternion.Euler(0f, num, 0f);
			}
		}

		private void RotateToInput(float rInputFromAvatarAngle, float rDeltaTime, ref Quaternion rRotation)
		{
			if (rInputFromAvatarAngle != 0f)
			{
				if (_RotationSpeed > 0f && Mathf.Abs(rInputFromAvatarAngle) > _RotationSpeed * rDeltaTime)
				{
					rInputFromAvatarAngle = Mathf.Sign(rInputFromAvatarAngle) * _RotationSpeed * rDeltaTime;
				}
				rRotation = Quaternion.Euler(0f, rInputFromAvatarAngle, 0f);
			}
		}

		private void OnCameraUpdated(float rDeltaTime, int rUpdateIndex, BaseCameraRig rCamera)
		{
			if (!mRotateWithCamera)
			{
				mLinkRotation = false;
				return;
			}
			float num = mMotionController._Transform.forward.HorizontalAngleTo(mMotionController._CameraTransform.forward, mMotionController._Transform.up);
			if (!mLinkRotation && Mathf.Abs(num) <= _RotationSpeed * rDeltaTime)
			{
				mLinkRotation = true;
			}
			if (!mLinkRotation)
			{
				float b = Mathf.Abs(num);
				num = Mathf.Sign(num) * Mathf.Min(_RotationSpeed * rDeltaTime, b);
			}
			Quaternion quaternion = Quaternion.AngleAxis(num, Vector3.up);
			mActorController.Yaw *= quaternion;
			mActorController._Transform.rotation = mActorController.Tilt * mActorController.Yaw;
		}

		private bool IsStopping()
		{
			if (!_UseStopTransitions)
			{
				return false;
			}
			int animatorStateID = mMotionLayer._AnimatorStateID;
			if (animatorStateID == STATE_RunToIdle_LDown)
			{
				return true;
			}
			if (animatorStateID == STATE_RunToIdle_RDown)
			{
				return true;
			}
			if (animatorStateID == STATE_WalkToIdle_LDown)
			{
				return true;
			}
			if (animatorStateID == STATE_WalkToIdle_RDown)
			{
				return true;
			}
			int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
			if (animatorTransitionID == TRANS_MoveTree_RunToIdle_LDown)
			{
				return true;
			}
			if (animatorTransitionID == TRANS_MoveTree_RunToIdle_RDown)
			{
				return true;
			}
			if (animatorTransitionID == TRANS_MoveTree_WalkToIdle_LDown)
			{
				return true;
			}
			if (animatorTransitionID == TRANS_MoveTree_WalkToIdle_RDown)
			{
				return true;
			}
			return false;
		}

		private bool IsIdlePivoting()
		{
			if (!_UseTapToPivot)
			{
				return false;
			}
			int animatorStateID = mMotionLayer._AnimatorStateID;
			if (animatorStateID == STATE_IdleTurn180L)
			{
				return true;
			}
			if (animatorStateID == STATE_IdleTurn90L)
			{
				return true;
			}
			if (animatorStateID == STATE_IdleTurn20L)
			{
				return true;
			}
			if (animatorStateID == STATE_IdleTurn20R)
			{
				return true;
			}
			if (animatorStateID == STATE_IdleTurn90R)
			{
				return true;
			}
			if (animatorStateID == STATE_IdleTurn180R)
			{
				return true;
			}
			int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
			if (animatorTransitionID == TRANS_EntryState_IdleTurn180L)
			{
				return true;
			}
			if (animatorTransitionID == TRANS_EntryState_IdleTurn90L)
			{
				return true;
			}
			if (animatorTransitionID == TRANS_EntryState_IdleTurn20L)
			{
				return true;
			}
			if (animatorTransitionID == TRANS_EntryState_IdleTurn20R)
			{
				return true;
			}
			if (animatorTransitionID == TRANS_EntryState_IdleTurn90R)
			{
				return true;
			}
			if (animatorTransitionID == TRANS_EntryState_IdleTurn180R)
			{
				return true;
			}
			return false;
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_Start)
			{
				return true;
			}
			if (rStateID == STATE_MoveTree)
			{
				return true;
			}
			if (rStateID == STATE_IdleToWalk90L)
			{
				return true;
			}
			if (rStateID == STATE_IdleToWalk90R)
			{
				return true;
			}
			if (rStateID == STATE_IdleToWalk180R)
			{
				return true;
			}
			if (rStateID == STATE_IdleToWalk180L)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_IdleToRun90L)
			{
				return true;
			}
			if (rStateID == STATE_IdleToRun180L)
			{
				return true;
			}
			if (rStateID == STATE_IdleToRun90R)
			{
				return true;
			}
			if (rStateID == STATE_IdleToRun180R)
			{
				return true;
			}
			if (rStateID == STATE_IdleToRun)
			{
				return true;
			}
			if (rStateID == STATE_RunPivot180R_LDown)
			{
				return true;
			}
			if (rStateID == STATE_WalkPivot180L)
			{
				return true;
			}
			if (rStateID == STATE_RunToIdle_LDown)
			{
				return true;
			}
			if (rStateID == STATE_WalkToIdle_LDown)
			{
				return true;
			}
			if (rStateID == STATE_WalkToIdle_RDown)
			{
				return true;
			}
			if (rStateID == STATE_RunToIdle_RDown)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurn20R)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurn90R)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurn180R)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurn20L)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurn90L)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurn180L)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurnEndPose)
			{
				return true;
			}
			return false;
		}

		public override bool IsMotionState(int rStateID, int rTransitionID)
		{
			if (rTransitionID == 0)
			{
				if (rStateID == STATE_Start)
				{
					return true;
				}
				if (rStateID == STATE_MoveTree)
				{
					return true;
				}
				if (rStateID == STATE_IdleToWalk90L)
				{
					return true;
				}
				if (rStateID == STATE_IdleToWalk90R)
				{
					return true;
				}
				if (rStateID == STATE_IdleToWalk180R)
				{
					return true;
				}
				if (rStateID == STATE_IdleToWalk180L)
				{
					return true;
				}
				if (rStateID == STATE_IdlePose)
				{
					return true;
				}
				if (rStateID == STATE_IdleToRun90L)
				{
					return true;
				}
				if (rStateID == STATE_IdleToRun180L)
				{
					return true;
				}
				if (rStateID == STATE_IdleToRun90R)
				{
					return true;
				}
				if (rStateID == STATE_IdleToRun180R)
				{
					return true;
				}
				if (rStateID == STATE_IdleToRun)
				{
					return true;
				}
				if (rStateID == STATE_RunPivot180R_LDown)
				{
					return true;
				}
				if (rStateID == STATE_WalkPivot180L)
				{
					return true;
				}
				if (rStateID == STATE_RunToIdle_LDown)
				{
					return true;
				}
				if (rStateID == STATE_WalkToIdle_LDown)
				{
					return true;
				}
				if (rStateID == STATE_WalkToIdle_RDown)
				{
					return true;
				}
				if (rStateID == STATE_RunToIdle_RDown)
				{
					return true;
				}
				if (rStateID == STATE_IdleTurn20R)
				{
					return true;
				}
				if (rStateID == STATE_IdleTurn90R)
				{
					return true;
				}
				if (rStateID == STATE_IdleTurn180R)
				{
					return true;
				}
				if (rStateID == STATE_IdleTurn20L)
				{
					return true;
				}
				if (rStateID == STATE_IdleTurn90L)
				{
					return true;
				}
				if (rStateID == STATE_IdleTurn180L)
				{
					return true;
				}
				if (rStateID == STATE_IdleTurnEndPose)
				{
					return true;
				}
			}
			if (rTransitionID == TRANS_AnyState_IdleToWalk90L)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleToWalk90L)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleToWalk90R)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleToWalk90R)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleToWalk180R)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleToWalk180R)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleToWalk180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleToWalk180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleToRun180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleToRun180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleToRun90L)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleToRun90L)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleToRun90R)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleToRun90R)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleToRun180R)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleToRun180R)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleToRun)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleToRun)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleTurn180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleTurn180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleTurn90L)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleTurn90L)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleTurn20L)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleTurn20L)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleTurn20R)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleTurn20R)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleTurn90R)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleTurn90R)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleTurn180R)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleTurn180R)
			{
				return true;
			}
			if (rTransitionID == TRANS_MoveTree_RunPivot180R_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_MoveTree_RunPivot180R_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_MoveTree_WalkPivot180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_MoveTree_WalkPivot180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_MoveTree_RunToIdle_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_MoveTree_WalkToIdle_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_MoveTree_RunToIdle_RDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_MoveTree_WalkToIdle_RDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_MoveTree_RunToIdle_RDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_MoveTree_RunToIdle_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_MoveTree_WalkToIdle_RDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_MoveTree_WalkToIdle_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk90L_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk90L_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk90R_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk90R_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk180R_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk180R_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk180L_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk180L_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun90L_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun90L_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun180L_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun180L_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun90R_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun90R_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun180R_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun180R_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunPivot180R_LDown_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkPivot180L_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunToIdle_LDown_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunToIdle_LDown_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunToIdle_LDown_RunPivot180R_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunToIdle_LDown_RunPivot180R_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkToIdle_LDown_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkToIdle_LDown_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkToIdle_RDown_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkToIdle_RDown_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunToIdle_RDown_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunToIdle_RDown_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunToIdle_RDown_RunPivot180R_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunToIdle_RDown_RunPivot180R_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn20R_IdleTurnEndPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn90R_IdleTurnEndPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn180R_IdleTurnEndPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn20L_IdleTurnEndPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn90L_IdleTurnEndPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn180L_IdleTurnEndPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurnEndPose_MoveTree)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			string layerName = mMotionController.Animator.GetLayerName(mMotionLayer._AnimatorLayerIndex);
			TRANS_AnyState_IdleToWalk90L = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleToWalk90L");
			TRANS_EntryState_IdleToWalk90L = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleToWalk90L");
			TRANS_AnyState_IdleToWalk90R = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleToWalk90R");
			TRANS_EntryState_IdleToWalk90R = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleToWalk90R");
			TRANS_AnyState_IdleToWalk180R = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleToWalk180R");
			TRANS_EntryState_IdleToWalk180R = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleToWalk180R");
			TRANS_AnyState_MoveTree = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_EntryState_MoveTree = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_AnyState_IdleToWalk180L = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleToWalk180L");
			TRANS_EntryState_IdleToWalk180L = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleToWalk180L");
			TRANS_AnyState_IdleToRun180L = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleToRun180L");
			TRANS_EntryState_IdleToRun180L = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleToRun180L");
			TRANS_AnyState_IdleToRun90L = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleToRun90L");
			TRANS_EntryState_IdleToRun90L = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleToRun90L");
			TRANS_AnyState_IdleToRun90R = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleToRun90R");
			TRANS_EntryState_IdleToRun90R = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleToRun90R");
			TRANS_AnyState_IdleToRun180R = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleToRun180R");
			TRANS_EntryState_IdleToRun180R = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleToRun180R");
			TRANS_AnyState_IdleToRun = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleToRun");
			TRANS_EntryState_IdleToRun = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleToRun");
			TRANS_AnyState_MoveTree = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_EntryState_MoveTree = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_AnyState_MoveTree = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_EntryState_MoveTree = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_AnyState_IdleTurn180L = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleTurn180L");
			TRANS_EntryState_IdleTurn180L = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleTurn180L");
			TRANS_AnyState_IdleTurn90L = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleTurn90L");
			TRANS_EntryState_IdleTurn90L = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleTurn90L");
			TRANS_AnyState_IdleTurn20L = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleTurn20L");
			TRANS_EntryState_IdleTurn20L = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleTurn20L");
			TRANS_AnyState_IdleTurn20R = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleTurn20R");
			TRANS_EntryState_IdleTurn20R = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleTurn20R");
			TRANS_AnyState_IdleTurn90R = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleTurn90R");
			TRANS_EntryState_IdleTurn90R = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleTurn90R");
			TRANS_AnyState_IdleTurn180R = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".WalkRunPivot v2-SM.IdleTurn180R");
			TRANS_EntryState_IdleTurn180R = mMotionController.AddAnimatorName("Entry -> " + layerName + ".WalkRunPivot v2-SM.IdleTurn180R");
			STATE_Start = mMotionController.AddAnimatorName(layerName + ".Start");
			STATE_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_MoveTree_RunPivot180R_LDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.Move Tree -> " + layerName + ".WalkRunPivot v2-SM.RunPivot180R_LDown");
			TRANS_MoveTree_RunPivot180R_LDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.Move Tree -> " + layerName + ".WalkRunPivot v2-SM.RunPivot180R_LDown");
			TRANS_MoveTree_WalkPivot180L = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.Move Tree -> " + layerName + ".WalkRunPivot v2-SM.WalkPivot180L");
			TRANS_MoveTree_WalkPivot180L = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.Move Tree -> " + layerName + ".WalkRunPivot v2-SM.WalkPivot180L");
			TRANS_MoveTree_RunToIdle_LDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.Move Tree -> " + layerName + ".WalkRunPivot v2-SM.RunToIdle_LDown");
			TRANS_MoveTree_WalkToIdle_LDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.Move Tree -> " + layerName + ".WalkRunPivot v2-SM.WalkToIdle_LDown");
			TRANS_MoveTree_RunToIdle_RDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.Move Tree -> " + layerName + ".WalkRunPivot v2-SM.RunToIdle_RDown");
			TRANS_MoveTree_WalkToIdle_RDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.Move Tree -> " + layerName + ".WalkRunPivot v2-SM.WalkToIdle_RDown");
			TRANS_MoveTree_RunToIdle_RDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.Move Tree -> " + layerName + ".WalkRunPivot v2-SM.RunToIdle_RDown");
			TRANS_MoveTree_RunToIdle_LDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.Move Tree -> " + layerName + ".WalkRunPivot v2-SM.RunToIdle_LDown");
			TRANS_MoveTree_WalkToIdle_RDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.Move Tree -> " + layerName + ".WalkRunPivot v2-SM.WalkToIdle_RDown");
			TRANS_MoveTree_WalkToIdle_LDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.Move Tree -> " + layerName + ".WalkRunPivot v2-SM.WalkToIdle_LDown");
			STATE_IdleToWalk90L = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToWalk90L");
			TRANS_IdleToWalk90L_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToWalk90L -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_IdleToWalk90L_IdlePose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToWalk90L -> " + layerName + ".WalkRunPivot v2-SM.IdlePose");
			STATE_IdleToWalk90R = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToWalk90R");
			TRANS_IdleToWalk90R_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToWalk90R -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_IdleToWalk90R_IdlePose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToWalk90R -> " + layerName + ".WalkRunPivot v2-SM.IdlePose");
			STATE_IdleToWalk180R = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToWalk180R");
			TRANS_IdleToWalk180R_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToWalk180R -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_IdleToWalk180R_IdlePose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToWalk180R -> " + layerName + ".WalkRunPivot v2-SM.IdlePose");
			STATE_IdleToWalk180L = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToWalk180L");
			TRANS_IdleToWalk180L_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToWalk180L -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_IdleToWalk180L_IdlePose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToWalk180L -> " + layerName + ".WalkRunPivot v2-SM.IdlePose");
			STATE_IdlePose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdlePose");
			STATE_IdleToRun90L = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun90L");
			TRANS_IdleToRun90L_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun90L -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_IdleToRun90L_IdlePose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun90L -> " + layerName + ".WalkRunPivot v2-SM.IdlePose");
			STATE_IdleToRun180L = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun180L");
			TRANS_IdleToRun180L_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun180L -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_IdleToRun180L_IdlePose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun180L -> " + layerName + ".WalkRunPivot v2-SM.IdlePose");
			STATE_IdleToRun90R = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun90R");
			TRANS_IdleToRun90R_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun90R -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_IdleToRun90R_IdlePose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun90R -> " + layerName + ".WalkRunPivot v2-SM.IdlePose");
			STATE_IdleToRun180R = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun180R");
			TRANS_IdleToRun180R_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun180R -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_IdleToRun180R_IdlePose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun180R -> " + layerName + ".WalkRunPivot v2-SM.IdlePose");
			STATE_IdleToRun = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun");
			TRANS_IdleToRun_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_IdleToRun_IdlePose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleToRun -> " + layerName + ".WalkRunPivot v2-SM.IdlePose");
			STATE_RunPivot180R_LDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.RunPivot180R_LDown");
			TRANS_RunPivot180R_LDown_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.RunPivot180R_LDown -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			STATE_WalkPivot180L = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.WalkPivot180L");
			TRANS_WalkPivot180L_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.WalkPivot180L -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			STATE_RunToIdle_LDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.RunToIdle_LDown");
			TRANS_RunToIdle_LDown_IdlePose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.RunToIdle_LDown -> " + layerName + ".WalkRunPivot v2-SM.IdlePose");
			TRANS_RunToIdle_LDown_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.RunToIdle_LDown -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_RunToIdle_LDown_RunPivot180R_LDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.RunToIdle_LDown -> " + layerName + ".WalkRunPivot v2-SM.RunPivot180R_LDown");
			TRANS_RunToIdle_LDown_RunPivot180R_LDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.RunToIdle_LDown -> " + layerName + ".WalkRunPivot v2-SM.RunPivot180R_LDown");
			STATE_WalkToIdle_LDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.WalkToIdle_LDown");
			TRANS_WalkToIdle_LDown_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.WalkToIdle_LDown -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_WalkToIdle_LDown_IdlePose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.WalkToIdle_LDown -> " + layerName + ".WalkRunPivot v2-SM.IdlePose");
			STATE_WalkToIdle_RDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.WalkToIdle_RDown");
			TRANS_WalkToIdle_RDown_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.WalkToIdle_RDown -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_WalkToIdle_RDown_IdlePose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.WalkToIdle_RDown -> " + layerName + ".WalkRunPivot v2-SM.IdlePose");
			STATE_RunToIdle_RDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.RunToIdle_RDown");
			TRANS_RunToIdle_RDown_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.RunToIdle_RDown -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
			TRANS_RunToIdle_RDown_IdlePose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.RunToIdle_RDown -> " + layerName + ".WalkRunPivot v2-SM.IdlePose");
			TRANS_RunToIdle_RDown_RunPivot180R_LDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.RunToIdle_RDown -> " + layerName + ".WalkRunPivot v2-SM.RunPivot180R_LDown");
			TRANS_RunToIdle_RDown_RunPivot180R_LDown = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.RunToIdle_RDown -> " + layerName + ".WalkRunPivot v2-SM.RunPivot180R_LDown");
			STATE_IdleTurn20R = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleTurn20R");
			TRANS_IdleTurn20R_IdleTurnEndPose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleTurn20R -> " + layerName + ".WalkRunPivot v2-SM.IdleTurnEndPose");
			STATE_IdleTurn90R = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleTurn90R");
			TRANS_IdleTurn90R_IdleTurnEndPose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleTurn90R -> " + layerName + ".WalkRunPivot v2-SM.IdleTurnEndPose");
			STATE_IdleTurn180R = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleTurn180R");
			TRANS_IdleTurn180R_IdleTurnEndPose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleTurn180R -> " + layerName + ".WalkRunPivot v2-SM.IdleTurnEndPose");
			STATE_IdleTurn20L = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleTurn20L");
			TRANS_IdleTurn20L_IdleTurnEndPose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleTurn20L -> " + layerName + ".WalkRunPivot v2-SM.IdleTurnEndPose");
			STATE_IdleTurn90L = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleTurn90L");
			TRANS_IdleTurn90L_IdleTurnEndPose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleTurn90L -> " + layerName + ".WalkRunPivot v2-SM.IdleTurnEndPose");
			STATE_IdleTurn180L = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleTurn180L");
			TRANS_IdleTurn180L_IdleTurnEndPose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleTurn180L -> " + layerName + ".WalkRunPivot v2-SM.IdleTurnEndPose");
			STATE_IdleTurnEndPose = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleTurnEndPose");
			TRANS_IdleTurnEndPose_MoveTree = mMotionController.AddAnimatorName(layerName + ".WalkRunPivot v2-SM.IdleTurnEndPose -> " + layerName + ".WalkRunPivot v2-SM.Move Tree");
		}
	}
}
