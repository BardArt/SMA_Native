using UnityEngine;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Walk Run Pivot (old)")]
	[MotionDescription("Standard movement (walk/run) for an adventure game.")]
	public class WalkRunPivot : MotionControllerMotion, IWalkRunMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 27100;

		public const int PHASE_START_SHORTCUT_WALK = 27114;

		public const int PHASE_START_SHORTCUT_RUN = 27115;

		public const int PHASE_STOP_RIGHT_DOWN = 27120;

		public const int PHASE_STOP_LEFT_DOWN = 27121;

		public bool _DefaultToRun;

		public float _RotationSpeed = 180f;

		public float _MinPivotAngle = 40f;

		public float _PivotSpeed = 180f;

		public float _StopDelay = 0.15f;

		public bool _RemoveLateralMovement = true;

		private bool mStartInMove;

		private bool mStartInWalk;

		private bool mStartInRun;

		private float mInputInactiveStartTime;

		private float mInputMagnitude;

		private float mInputFromAvatarAngleStart;

		private float mInputFromAvatarAngleUsed;

		public static int TRANS_EntryState_IdleTurn20R = -1;

		public static int TRANS_AnyState_IdleTurn20R = -1;

		public static int TRANS_EntryState_IdleTurn90R = -1;

		public static int TRANS_AnyState_IdleTurn90R = -1;

		public static int TRANS_EntryState_IdleTurn180R = -1;

		public static int TRANS_AnyState_IdleTurn180R = -1;

		public static int TRANS_EntryState_IdleTurn20L = -1;

		public static int TRANS_AnyState_IdleTurn20L = -1;

		public static int TRANS_EntryState_IdleTurn90L = -1;

		public static int TRANS_AnyState_IdleTurn90L = -1;

		public static int TRANS_EntryState_IdleTurn180L = -1;

		public static int TRANS_AnyState_IdleTurn180L = -1;

		public static int TRANS_EntryState_IdlePose = -1;

		public static int TRANS_AnyState_IdlePose = -1;

		public static int TRANS_EntryState_RunFwdLoop = -1;

		public static int TRANS_AnyState_RunFwdLoop = -1;

		public static int TRANS_EntryState_WalkFwdLoop = -1;

		public static int TRANS_AnyState_WalkFwdLoop = -1;

		public static int TRANS_EntryState_IdleToWalk = -1;

		public static int TRANS_AnyState_IdleToWalk = -1;

		public static int TRANS_EntryState_IdleToRun = -1;

		public static int TRANS_AnyState_IdleToRun = -1;

		public static int STATE_IdleToWalk = -1;

		public static int TRANS_IdleToWalk_WalkFwdLoop = -1;

		public static int TRANS_IdleToWalk_WalkToIdle = -1;

		public static int STATE_IdleToRun = -1;

		public static int TRANS_IdleToRun_RunFwdLoop = -1;

		public static int TRANS_IdleToRun_RunStop_LDown = -1;

		public static int STATE_IdleTurn90L = -1;

		public static int TRANS_IdleTurn90L_WalkFwdLoop = -1;

		public static int TRANS_IdleTurn90L_IdlePose = -1;

		public static int TRANS_IdleTurn90L_RunFwdLoop = -1;

		public static int STATE_IdleTurn180L = -1;

		public static int TRANS_IdleTurn180L_WalkFwdLoop = -1;

		public static int TRANS_IdleTurn180L_IdlePose = -1;

		public static int TRANS_IdleTurn180L_RunFwdLoop = -1;

		public static int STATE_IdleToWalk90L = -1;

		public static int TRANS_IdleToWalk90L_WalkFwdLoop = -1;

		public static int TRANS_IdleToWalk90L_IdlePose = -1;

		public static int STATE_IdleToWalk180L = -1;

		public static int TRANS_IdleToWalk180L_WalkFwdLoop = -1;

		public static int TRANS_IdleToWalk180L_IdlePose = -1;

		public static int STATE_IdleToRun90L = -1;

		public static int TRANS_IdleToRun90L_RunFwdLoop = -1;

		public static int TRANS_IdleToRun90L_RunStop_LDown = -1;

		public static int STATE_IdleToRun180L = -1;

		public static int TRANS_IdleToRun180L_RunFwdLoop = -1;

		public static int TRANS_IdleToRun180L_RunStop_LDown = -1;

		public static int STATE_IdleTurn90R = -1;

		public static int TRANS_IdleTurn90R_WalkFwdLoop = -1;

		public static int TRANS_IdleTurn90R_IdlePose = -1;

		public static int TRANS_IdleTurn90R_RunFwdLoop = -1;

		public static int STATE_IdleTurn180R = -1;

		public static int TRANS_IdleTurn180R_IdlePose = -1;

		public static int TRANS_IdleTurn180R_WalkFwdLoop = -1;

		public static int TRANS_IdleTurn180R_RunFwdLoop = -1;

		public static int STATE_IdleToWalk90R = -1;

		public static int TRANS_IdleToWalk90R_WalkFwdLoop = -1;

		public static int TRANS_IdleToWalk90R_IdlePose = -1;

		public static int STATE_IdleToWalk180R = -1;

		public static int TRANS_IdleToWalk180R_WalkFwdLoop = -1;

		public static int TRANS_IdleToWalk180R_IdlePose = -1;

		public static int STATE_IdleToRun90R = -1;

		public static int TRANS_IdleToRun90R_RunStop_LDown = -1;

		public static int TRANS_IdleToRun90R_RunFwdLoop = -1;

		public static int STATE_IdleToRun180R = -1;

		public static int TRANS_IdleToRun180R_RunFwdLoop = -1;

		public static int TRANS_IdleToRun180R_RunStop_LDown = -1;

		public static int STATE_IdlePose = -1;

		public static int TRANS_IdlePose_IdleToWalk180R = -1;

		public static int TRANS_IdlePose_IdleToWalk90R = -1;

		public static int TRANS_IdlePose_IdleToWalk180L = -1;

		public static int TRANS_IdlePose_IdleToWalk90L = -1;

		public static int TRANS_IdlePose_IdleToWalk = -1;

		public static int TRANS_IdlePose_IdleToRun = -1;

		public static int TRANS_IdlePose_IdleToRun90L = -1;

		public static int TRANS_IdlePose_IdleToRun180L = -1;

		public static int TRANS_IdlePose_IdleToRun90R = -1;

		public static int TRANS_IdlePose_IdleToRun180R = -1;

		public static int STATE_WalkFwdLoop = -1;

		public static int TRANS_WalkFwdLoop_RunFwdLoop = -1;

		public static int TRANS_WalkFwdLoop_WalkToIdle_RDown = -1;

		public static int TRANS_WalkFwdLoop_WalkToIdle_LDown = -1;

		public static int TRANS_WalkFwdLoop_WalkPivot180L = -1;

		public static int TRANS_WalkFwdLoop_WalkPivot180R = -1;

		public static int STATE_RunFwdLoop = -1;

		public static int TRANS_RunFwdLoop_WalkFwdLoop = -1;

		public static int TRANS_RunFwdLoop_RunStop_RDown = -1;

		public static int TRANS_RunFwdLoop_RunStop_LDown = -1;

		public static int TRANS_RunFwdLoop_RunPivot180L_RDown = -1;

		public static int TRANS_RunFwdLoop_RunPivot180R_LDown = -1;

		public static int TRANS_RunFwdLoop_RunPivot180L_LDown = -1;

		public static int TRANS_RunFwdLoop_RunPivot180R_RDown = -1;

		public static int STATE_RunPivot180L_RDown = -1;

		public static int TRANS_RunPivot180L_RDown_RunFwdLoop = -1;

		public static int STATE_RunPivot180R_LDown = -1;

		public static int TRANS_RunPivot180R_LDown_RunFwdLoop = -1;

		public static int STATE_WalkToIdle_RDown = -1;

		public static int TRANS_WalkToIdle_RDown_IdlePose = -1;

		public static int TRANS_WalkToIdle_RDown_WalkFwdLoop = -1;

		public static int TRANS_WalkToIdle_RDown_WalkPivot180R = -1;

		public static int STATE_WalkToIdle_LDown = -1;

		public static int TRANS_WalkToIdle_LDown_IdlePose = -1;

		public static int TRANS_WalkToIdle_LDown_WalkFwdLoop = -1;

		public static int TRANS_WalkToIdle_LDown_WalkPivot180L = -1;

		public static int STATE_RunStop_RDown = -1;

		public static int TRANS_RunStop_RDown_IdlePose = -1;

		public static int TRANS_RunStop_RDown_RunFwdLoop = -1;

		public static int TRANS_RunStop_RDown_RunPivot180R_LDown = -1;

		public static int STATE_RunStop_LDown = -1;

		public static int TRANS_RunStop_LDown_IdlePose = -1;

		public static int TRANS_RunStop_LDown_RunFwdLoop = -1;

		public static int TRANS_RunStop_LDown_RunPivot180R_RDown = -1;

		public static int STATE_RunPivot180L_LDown = -1;

		public static int TRANS_RunPivot180L_LDown_RunFwdLoop = -1;

		public static int STATE_RunPivot180R_RDown = -1;

		public static int TRANS_RunPivot180R_RDown_RunFwdLoop = -1;

		public static int STATE_IdleTurn20R = -1;

		public static int TRANS_IdleTurn20R_IdlePose = -1;

		public static int STATE_IdleTurn20L = -1;

		public static int TRANS_IdleTurn20L_IdlePose = -1;

		public static int STATE_WalkToIdle = -1;

		public static int TRANS_WalkToIdle_IdlePose = -1;

		public static int STATE_WalkPivot180L = -1;

		public static int TRANS_WalkPivot180L_WalkFwdLoop = -1;

		public static int STATE_WalkPivot180R = -1;

		public static int TRANS_WalkPivot180R_WalkFwdLoop = -1;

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

		public float PivotSpeed
		{
			get
			{
				return _PivotSpeed;
			}
			set
			{
				_PivotSpeed = value;
			}
		}

		public float StopDelay
		{
			get
			{
				return _StopDelay;
			}
			set
			{
				_StopDelay = value;
			}
		}

		public bool RemoveLateralMovement
		{
			get
			{
				return _RemoveLateralMovement;
			}
			set
			{
				_RemoveLateralMovement = value;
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
				if (animatorStateID == STATE_IdleToWalk)
				{
					return true;
				}
				if (animatorStateID == STATE_IdleToRun)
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
				if (animatorStateID == STATE_IdleToWalk90L)
				{
					return true;
				}
				if (animatorStateID == STATE_IdleToWalk180L)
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
				if (animatorStateID == STATE_IdleTurn90R)
				{
					return true;
				}
				if (animatorStateID == STATE_IdleTurn180R)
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
				if (animatorStateID == STATE_IdleToRun90R)
				{
					return true;
				}
				if (animatorStateID == STATE_IdleToRun180R)
				{
					return true;
				}
				if (animatorStateID == STATE_IdlePose)
				{
					return true;
				}
				if (animatorStateID == STATE_WalkFwdLoop)
				{
					return true;
				}
				if (animatorStateID == STATE_RunFwdLoop)
				{
					return true;
				}
				if (animatorStateID == STATE_RunPivot180L_RDown)
				{
					return true;
				}
				if (animatorStateID == STATE_RunPivot180R_LDown)
				{
					return true;
				}
				if (animatorStateID == STATE_WalkToIdle_RDown)
				{
					return true;
				}
				if (animatorStateID == STATE_WalkToIdle_LDown)
				{
					return true;
				}
				if (animatorStateID == STATE_RunStop_RDown)
				{
					return true;
				}
				if (animatorStateID == STATE_RunStop_LDown)
				{
					return true;
				}
				if (animatorStateID == STATE_RunPivot180L_LDown)
				{
					return true;
				}
				if (animatorStateID == STATE_RunPivot180R_RDown)
				{
					return true;
				}
				if (animatorStateID == STATE_IdleTurn20R)
				{
					return true;
				}
				if (animatorStateID == STATE_IdleTurn20L)
				{
					return true;
				}
				if (animatorStateID == STATE_WalkToIdle)
				{
					return true;
				}
				if (animatorStateID == STATE_WalkPivot180L)
				{
					return true;
				}
				if (animatorStateID == STATE_WalkPivot180R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleTurn20R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleTurn20R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleTurn90R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleTurn90R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleTurn180R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleTurn180R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleTurn20L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleTurn20L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleTurn90L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleTurn90L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleTurn180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleTurn180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdlePose)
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
				if (animatorTransitionID == TRANS_EntryState_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleToWalk)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleToWalk)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleToRun)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleToRun)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk_WalkToIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun_RunStop_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn90L_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn90L_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn90L_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn180L_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn180L_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn180L_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk90L_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk90L_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk180L_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk180L_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun90L_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun90L_RunStop_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun180L_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun180L_RunStop_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn90R_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn90R_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn90R_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn180R_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn180R_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn180R_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk90R_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk90R_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk180R_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk180R_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun90R_RunStop_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun90R_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun180R_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToRun180R_RunStop_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_IdleToWalk180R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_IdleToWalk90R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_IdleToWalk180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_IdleToWalk90L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_IdleToWalk)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_IdleToRun)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_IdleToRun90L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_IdleToRun180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_IdleToRun90R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_IdleToRun180R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkFwdLoop_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkFwdLoop_WalkToIdle_RDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkFwdLoop_WalkToIdle_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkFwdLoop_WalkPivot180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkFwdLoop_WalkPivot180R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunFwdLoop_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunFwdLoop_RunStop_RDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunFwdLoop_RunStop_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunFwdLoop_RunPivot180L_RDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunFwdLoop_RunPivot180R_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunFwdLoop_RunPivot180L_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunFwdLoop_RunPivot180R_RDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunPivot180L_RDown_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunPivot180R_LDown_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkToIdle_RDown_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkToIdle_RDown_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkToIdle_RDown_WalkPivot180R)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkToIdle_LDown_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkToIdle_LDown_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkToIdle_LDown_WalkPivot180L)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunStop_RDown_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunStop_RDown_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunStop_RDown_RunPivot180R_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunStop_LDown_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunStop_LDown_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunStop_LDown_RunPivot180R_RDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunPivot180L_LDown_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunPivot180R_RDown_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn20R_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleTurn20L_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkToIdle_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkPivot180L_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkPivot180R_WalkFwdLoop)
				{
					return true;
				}
				return false;
			}
		}

		public WalkRunPivot()
		{
			_Priority = 5f;
			_ActionAlias = "Run";
			mIsStartable = true;
		}

		public WalkRunPivot(MotionController rController)
			: base(rController)
		{
			_Priority = 5f;
			_ActionAlias = "Run";
			mIsStartable = true;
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
			if (mMotionController.Stance != 0)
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
			MotionState state = mMotionController.State;
			int animatorStateID = mMotionLayer._AnimatorStateID;
			int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
			if (mAge > 0.2f && animatorStateID == STATE_IdlePose && state.InputMagnitudeTrend.Value == 0f)
			{
				return false;
			}
			if (mAge > 0.2f && mMotionController.ActiveMotion.Category == 1 && animatorTransitionID != TRANS_AnyState_IdlePose)
			{
				return false;
			}
			if (mIsAnimatorActive && !IsMotionState(animatorStateID) && !mStartInRun && !mStartInWalk && animatorTransitionID != TRANS_EntryState_IdlePose && animatorTransitionID != TRANS_EntryState_IdleToWalk && animatorTransitionID != TRANS_EntryState_IdleToRun && animatorTransitionID != TRANS_EntryState_IdleTurn20R && animatorTransitionID != TRANS_EntryState_IdleTurn90R && animatorTransitionID != TRANS_EntryState_IdleTurn180R && animatorTransitionID != TRANS_EntryState_IdleTurn20L && animatorTransitionID != TRANS_EntryState_IdleTurn90L && animatorTransitionID != TRANS_EntryState_IdleTurn180L && animatorTransitionID != TRANS_EntryState_RunFwdLoop && animatorTransitionID != TRANS_EntryState_WalkFwdLoop)
			{
				return false;
			}
			return true;
		}

		public override bool TestInterruption(MotionControllerMotion rMotion)
		{
			if (rMotion is Idle)
			{
				return false;
			}
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			if (mStartInRun)
			{
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 27115, rAutoClear: true);
			}
			else if (mStartInWalk)
			{
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 27114, rAutoClear: true);
			}
			else if (mMotionController._InputSource == null)
			{
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 27100, rAutoClear: true);
			}
			else
			{
				if ((_DefaultToRun && !mMotionController._InputSource.IsPressed(_ActionAlias)) || (!_DefaultToRun && mMotionController._InputSource.IsPressed(_ActionAlias)))
				{
					MotionState state = mMotionController.State;
					state.InputMagnitudeTrend.Value = 1f;
					mMotionController.State = state;
				}
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 27100, rAutoClear: true);
			}
			mInputInactiveStartTime = 0f;
			mInputFromAvatarAngleStart = mMotionController.State.InputFromAvatarAngle;
			mInputFromAvatarAngleUsed = 0f;
			return base.Activate(rPrevMotion);
		}

		public override void Deactivate()
		{
			mStartInRun = false;
			mStartInWalk = false;
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rMovement, ref Quaternion rRotation)
		{
			int animatorStateID = mMotionLayer._AnimatorStateID;
			int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
			if (animatorTransitionID == TRANS_EntryState_RunFwdLoop || animatorTransitionID == TRANS_EntryState_WalkFwdLoop)
			{
				rRotation = Quaternion.identity;
				if (_RemoveLateralMovement)
				{
					rMovement.x = 0f;
				}
			}
			else if (animatorStateID == STATE_WalkToIdle_RDown || animatorStateID == STATE_WalkToIdle_LDown)
			{
				rRotation = Quaternion.identity;
			}
			else if (animatorStateID == STATE_IdleTurn20L || animatorStateID == STATE_IdleTurn20R)
			{
				rRotation = Quaternion.identity;
			}
			if (_RemoveLateralMovement && (animatorStateID == STATE_WalkFwdLoop || animatorStateID == STATE_IdleToWalk))
			{
				rMovement.x = 0f;
			}
			if (rMovement.z < 0f)
			{
				rMovement.z = 0f;
			}
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			if (rUpdateIndex < 1)
			{
				return;
			}
			bool flag = true;
			bool flag2 = false;
			MotionState state = mMotionController.State;
			int motionPhase = state.AnimatorStates[mMotionLayer._AnimatorLayerIndex].MotionPhase;
			AnimatorStateInfo stateInfo = state.AnimatorStates[mMotionLayer._AnimatorLayerIndex].StateInfo;
			int fullPathHash = stateInfo.fullPathHash;
			if (motionPhase == 27100 && (fullPathHash == STATE_IdlePose || fullPathHash == STATE_IdleTurn20L || fullPathHash == STATE_IdleTurn90L || fullPathHash == STATE_IdleTurn180L || fullPathHash == STATE_IdleTurn20R || fullPathHash == STATE_IdleTurn90R || fullPathHash == STATE_IdleTurn180R))
			{
				flag2 = true;
				state.AnimatorStates[mMotionLayer._AnimatorLayerIndex].MotionPhase = 0;
			}
			bool defaultToRun = _DefaultToRun;
			defaultToRun = ((mMotionController._InputSource != null) ? ((_DefaultToRun && !mMotionController._InputSource.IsPressed(_ActionAlias)) || (!_DefaultToRun && mMotionController._InputSource.IsPressed(_ActionAlias))) : (mMotionController.State.InputMagnitudeTrend.Value > 0.9f));
			if (!defaultToRun)
			{
				flag2 = true;
				state.InputY *= 0.5f;
				if (state.InputMagnitudeTrend.Value > 0.5f)
				{
					state.InputMagnitudeTrend.Replace(0.5f);
				}
			}
			int motionParameter = ((defaultToRun && state.InputMagnitudeTrend.Value > 0.9f) ? 1 : 0);
			flag2 = true;
			state.AnimatorStates[mMotionLayer._AnimatorLayerIndex].MotionParameter = motionParameter;
			if (state.InputMagnitudeTrend.Value >= 0.5f || _StopDelay == 0f || (fullPathHash != STATE_WalkFwdLoop && fullPathHash != STATE_RunFwdLoop))
			{
				if (mInputInactiveStartTime == 0f)
				{
					mInputMagnitude = state.InputMagnitudeTrend.Value;
				}
				else if (state.InputMagnitudeTrend.Value < 0.6f && mInputInactiveStartTime + _StopDelay > Time.time)
				{
					flag = false;
					flag2 = true;
					state.InputMagnitudeTrend.Replace(mInputMagnitude);
				}
				else
				{
					mInputInactiveStartTime = 0f;
				}
			}
			else
			{
				if (mInputInactiveStartTime == 0f)
				{
					mInputInactiveStartTime = Time.time;
				}
				if (mInputInactiveStartTime + _StopDelay > Time.time)
				{
					flag = false;
					flag2 = true;
					state.InputMagnitudeTrend.Replace(mInputMagnitude);
				}
			}
			if (flag)
			{
				mAngularVelocity = Vector3.zero;
				if (fullPathHash == STATE_IdleToWalk || fullPathHash == STATE_IdleToRun)
				{
					float num = Mathf.Clamp01(stateInfo.normalizedTime);
					mAngularVelocity.y = GetRotationSpeed(mMotionController.State.InputFromAvatarAngle, rDeltaTime) * num;
				}
				else if (fullPathHash == STATE_WalkFwdLoop)
				{
					if (Mathf.Abs(state.InputFromAvatarAngle) < 140f)
					{
						mAngularVelocity.y = GetRotationSpeed(mMotionController.State.InputFromAvatarAngle, rDeltaTime);
					}
					if (state.InputMagnitudeTrend.Value < 0.1f && (state.AnimatorStates[mMotionLayer.AnimatorLayerIndex].MotionPhase == 0 || state.AnimatorStates[mMotionLayer.AnimatorLayerIndex].MotionPhase == 27121 || state.AnimatorStates[mMotionLayer.AnimatorLayerIndex].MotionPhase == 27120))
					{
						float num2 = stateInfo.normalizedTime % 1f;
						if (num2 > 0.25f && num2 < 0.75f)
						{
							mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 27121, rAutoClear: true);
						}
						else
						{
							mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 27120, rAutoClear: true);
						}
					}
				}
				else if (fullPathHash == STATE_RunFwdLoop || fullPathHash == STATE_RunStop_RDown || fullPathHash == STATE_RunStop_LDown)
				{
					if (Mathf.Abs(state.InputFromAvatarAngle) < 140f)
					{
						mAngularVelocity.y = GetRotationSpeed(mMotionController.State.InputFromAvatarAngle, rDeltaTime);
					}
				}
				else if (fullPathHash == STATE_IdleToWalk90L || fullPathHash == STATE_IdleToWalk90R)
				{
					if (stateInfo.normalizedTime > 0.7f)
					{
						float num3 = Mathf.Clamp01((stateInfo.normalizedTime - 0.7f) / 0.3f);
						mAngularVelocity.y = GetRotationSpeed(mMotionController.State.InputFromAvatarAngle, rDeltaTime) * num3;
					}
				}
				else if (fullPathHash == STATE_WalkPivot180L)
				{
					if (stateInfo.normalizedTime > 0.95f)
					{
						float num4 = Mathf.Clamp01((stateInfo.normalizedTime - 0.95f) / 0.05f);
						mAngularVelocity.y = GetRotationSpeed(mMotionController.State.InputFromAvatarAngle, rDeltaTime) * num4;
					}
				}
				else if (fullPathHash == STATE_WalkPivot180R && stateInfo.normalizedTime > 0.7f)
				{
					float num5 = Mathf.Clamp01((stateInfo.normalizedTime - 0.7f) / 0.3f);
					mAngularVelocity.y = GetRotationSpeed(mMotionController.State.InputFromAvatarAngle, rDeltaTime) * num5;
				}
			}
			if (fullPathHash == STATE_WalkFwdLoop || fullPathHash == STATE_RunFwdLoop)
			{
				mStartInRun = false;
				mStartInWalk = false;
			}
			mRotation = Quaternion.identity;
			if (fullPathHash == STATE_IdleTurn20L || fullPathHash == STATE_IdleTurn20R)
			{
				float num6 = Mathf.Clamp01((stateInfo.normalizedTime - 0.55f) / 0.45f);
				float num7 = mInputFromAvatarAngleStart * num6;
				float y = num7 - mInputFromAvatarAngleUsed;
				mRotation = Quaternion.Euler(0f, y, 0f);
				mInputFromAvatarAngleUsed = num7;
			}
			if (flag2)
			{
				mMotionController.State = state;
			}
		}

		private float GetRotationSpeed(float rAngle, float rDeltaTime)
		{
			int num = 0;
			float num2 = Mathf.Abs(rAngle);
			if (_RotationSpeed == 0f && num2 > 10f)
			{
				num = 1;
			}
			else if (_MinPivotAngle != 0f && num2 >= _MinPivotAngle)
			{
				num = 1;
			}
			float num3 = Mathf.Sign(rAngle) * ((num == 0) ? _RotationSpeed : _PivotSpeed);
			if (num3 == 0f || Mathf.Abs(num3 * rDeltaTime) > num2)
			{
				num3 = rAngle / rDeltaTime;
			}
			return num3;
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_IdleToWalk)
			{
				return true;
			}
			if (rStateID == STATE_IdleToRun)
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
			if (rStateID == STATE_IdleToWalk90L)
			{
				return true;
			}
			if (rStateID == STATE_IdleToWalk180L)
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
			if (rStateID == STATE_IdleTurn90R)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurn180R)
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
			if (rStateID == STATE_IdleToRun90R)
			{
				return true;
			}
			if (rStateID == STATE_IdleToRun180R)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_WalkFwdLoop)
			{
				return true;
			}
			if (rStateID == STATE_RunFwdLoop)
			{
				return true;
			}
			if (rStateID == STATE_RunPivot180L_RDown)
			{
				return true;
			}
			if (rStateID == STATE_RunPivot180R_LDown)
			{
				return true;
			}
			if (rStateID == STATE_WalkToIdle_RDown)
			{
				return true;
			}
			if (rStateID == STATE_WalkToIdle_LDown)
			{
				return true;
			}
			if (rStateID == STATE_RunStop_RDown)
			{
				return true;
			}
			if (rStateID == STATE_RunStop_LDown)
			{
				return true;
			}
			if (rStateID == STATE_RunPivot180L_LDown)
			{
				return true;
			}
			if (rStateID == STATE_RunPivot180R_RDown)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurn20R)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurn20L)
			{
				return true;
			}
			if (rStateID == STATE_WalkToIdle)
			{
				return true;
			}
			if (rStateID == STATE_WalkPivot180L)
			{
				return true;
			}
			if (rStateID == STATE_WalkPivot180R)
			{
				return true;
			}
			return false;
		}

		public override bool IsMotionState(int rStateID, int rTransitionID)
		{
			if (rStateID == STATE_IdleToWalk)
			{
				return true;
			}
			if (rStateID == STATE_IdleToRun)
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
			if (rStateID == STATE_IdleToWalk90L)
			{
				return true;
			}
			if (rStateID == STATE_IdleToWalk180L)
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
			if (rStateID == STATE_IdleTurn90R)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurn180R)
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
			if (rStateID == STATE_IdleToRun90R)
			{
				return true;
			}
			if (rStateID == STATE_IdleToRun180R)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_WalkFwdLoop)
			{
				return true;
			}
			if (rStateID == STATE_RunFwdLoop)
			{
				return true;
			}
			if (rStateID == STATE_RunPivot180L_RDown)
			{
				return true;
			}
			if (rStateID == STATE_RunPivot180R_LDown)
			{
				return true;
			}
			if (rStateID == STATE_WalkToIdle_RDown)
			{
				return true;
			}
			if (rStateID == STATE_WalkToIdle_LDown)
			{
				return true;
			}
			if (rStateID == STATE_RunStop_RDown)
			{
				return true;
			}
			if (rStateID == STATE_RunStop_LDown)
			{
				return true;
			}
			if (rStateID == STATE_RunPivot180L_LDown)
			{
				return true;
			}
			if (rStateID == STATE_RunPivot180R_RDown)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurn20R)
			{
				return true;
			}
			if (rStateID == STATE_IdleTurn20L)
			{
				return true;
			}
			if (rStateID == STATE_WalkToIdle)
			{
				return true;
			}
			if (rStateID == STATE_WalkPivot180L)
			{
				return true;
			}
			if (rStateID == STATE_WalkPivot180R)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleTurn20R)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleTurn20R)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleTurn90R)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleTurn90R)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleTurn180R)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleTurn180R)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleTurn20L)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleTurn20L)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleTurn90L)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleTurn90L)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleTurn180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleTurn180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdlePose)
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
			if (rTransitionID == TRANS_EntryState_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleToWalk)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleToWalk)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleToRun)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleToRun)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk_WalkToIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun_RunStop_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn90L_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn90L_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn90L_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn180L_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn180L_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn180L_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk90L_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk90L_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk180L_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk180L_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun90L_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun90L_RunStop_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun180L_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun180L_RunStop_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn90R_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn90R_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn90R_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn180R_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn180R_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn180R_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk90R_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk90R_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk180R_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk180R_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun90R_RunStop_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun90R_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun180R_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToRun180R_RunStop_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_IdleToWalk180R)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_IdleToWalk90R)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_IdleToWalk180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_IdleToWalk90L)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_IdleToWalk)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_IdleToRun)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_IdleToRun90L)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_IdleToRun180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_IdleToRun90R)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_IdleToRun180R)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkFwdLoop_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkFwdLoop_WalkToIdle_RDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkFwdLoop_WalkToIdle_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkFwdLoop_WalkPivot180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkFwdLoop_WalkPivot180R)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunFwdLoop_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunFwdLoop_RunStop_RDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunFwdLoop_RunStop_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunFwdLoop_RunPivot180L_RDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunFwdLoop_RunPivot180R_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunFwdLoop_RunPivot180L_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunFwdLoop_RunPivot180R_RDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunPivot180L_RDown_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunPivot180R_LDown_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkToIdle_RDown_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkToIdle_RDown_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkToIdle_RDown_WalkPivot180R)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkToIdle_LDown_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkToIdle_LDown_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkToIdle_LDown_WalkPivot180L)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunStop_RDown_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunStop_RDown_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunStop_RDown_RunPivot180R_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunStop_LDown_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunStop_LDown_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunStop_LDown_RunPivot180R_RDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunPivot180L_LDown_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunPivot180R_RDown_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn20R_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleTurn20L_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkToIdle_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkPivot180L_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkPivot180R_WalkFwdLoop)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_IdleTurn20R = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunPivot-SM.IdleTurn20R");
			TRANS_AnyState_IdleTurn20R = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunPivot-SM.IdleTurn20R");
			TRANS_EntryState_IdleTurn90R = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunPivot-SM.IdleTurn90R");
			TRANS_AnyState_IdleTurn90R = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunPivot-SM.IdleTurn90R");
			TRANS_EntryState_IdleTurn180R = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunPivot-SM.IdleTurn180R");
			TRANS_AnyState_IdleTurn180R = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunPivot-SM.IdleTurn180R");
			TRANS_EntryState_IdleTurn20L = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunPivot-SM.IdleTurn20L");
			TRANS_AnyState_IdleTurn20L = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunPivot-SM.IdleTurn20L");
			TRANS_EntryState_IdleTurn90L = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunPivot-SM.IdleTurn90L");
			TRANS_AnyState_IdleTurn90L = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunPivot-SM.IdleTurn90L");
			TRANS_EntryState_IdleTurn180L = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunPivot-SM.IdleTurn180L");
			TRANS_AnyState_IdleTurn180L = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunPivot-SM.IdleTurn180L");
			TRANS_EntryState_IdlePose = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunPivot-SM.IdlePose");
			TRANS_AnyState_IdlePose = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunPivot-SM.IdlePose");
			TRANS_EntryState_RunFwdLoop = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			TRANS_AnyState_RunFwdLoop = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			TRANS_EntryState_WalkFwdLoop = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_AnyState_WalkFwdLoop = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_EntryState_IdleToWalk = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunPivot-SM.IdleToWalk");
			TRANS_AnyState_IdleToWalk = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunPivot-SM.IdleToWalk");
			TRANS_EntryState_IdleToRun = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunPivot-SM.IdleToRun");
			TRANS_AnyState_IdleToRun = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunPivot-SM.IdleToRun");
			STATE_IdleToWalk = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk");
			TRANS_IdleToWalk_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_IdleToWalk_WalkToIdle = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk -> Base Layer.WalkRunPivot-SM.WalkToIdle");
			STATE_IdleToRun = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun");
			TRANS_IdleToRun_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			TRANS_IdleToRun_RunStop_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun -> Base Layer.WalkRunPivot-SM.RunStop_LDown");
			STATE_IdleTurn90L = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn90L");
			TRANS_IdleTurn90L_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn90L -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_IdleTurn90L_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn90L -> Base Layer.WalkRunPivot-SM.IdlePose");
			TRANS_IdleTurn90L_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn90L -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			STATE_IdleTurn180L = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn180L");
			TRANS_IdleTurn180L_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn180L -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_IdleTurn180L_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn180L -> Base Layer.WalkRunPivot-SM.IdlePose");
			TRANS_IdleTurn180L_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn180L -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			STATE_IdleToWalk90L = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk90L");
			TRANS_IdleToWalk90L_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk90L -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_IdleToWalk90L_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk90L -> Base Layer.WalkRunPivot-SM.IdlePose");
			STATE_IdleToWalk180L = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk180L");
			TRANS_IdleToWalk180L_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk180L -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_IdleToWalk180L_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk180L -> Base Layer.WalkRunPivot-SM.IdlePose");
			STATE_IdleToRun90L = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun90L");
			TRANS_IdleToRun90L_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun90L -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			TRANS_IdleToRun90L_RunStop_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun90L -> Base Layer.WalkRunPivot-SM.RunStop_LDown");
			STATE_IdleToRun180L = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun180L");
			TRANS_IdleToRun180L_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun180L -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			TRANS_IdleToRun180L_RunStop_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun180L -> Base Layer.WalkRunPivot-SM.RunStop_LDown");
			STATE_IdleTurn90R = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn90R");
			TRANS_IdleTurn90R_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn90R -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_IdleTurn90R_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn90R -> Base Layer.WalkRunPivot-SM.IdlePose");
			TRANS_IdleTurn90R_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn90R -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			STATE_IdleTurn180R = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn180R");
			TRANS_IdleTurn180R_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn180R -> Base Layer.WalkRunPivot-SM.IdlePose");
			TRANS_IdleTurn180R_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn180R -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_IdleTurn180R_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn180R -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			STATE_IdleToWalk90R = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk90R");
			TRANS_IdleToWalk90R_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk90R -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_IdleToWalk90R_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk90R -> Base Layer.WalkRunPivot-SM.IdlePose");
			STATE_IdleToWalk180R = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk180R");
			TRANS_IdleToWalk180R_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk180R -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_IdleToWalk180R_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToWalk180R -> Base Layer.WalkRunPivot-SM.IdlePose");
			STATE_IdleToRun90R = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun90R");
			TRANS_IdleToRun90R_RunStop_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun90R -> Base Layer.WalkRunPivot-SM.RunStop_LDown");
			TRANS_IdleToRun90R_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun90R -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			STATE_IdleToRun180R = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun180R");
			TRANS_IdleToRun180R_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun180R -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			TRANS_IdleToRun180R_RunStop_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleToRun180R -> Base Layer.WalkRunPivot-SM.RunStop_LDown");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdlePose");
			TRANS_IdlePose_IdleToWalk180R = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdlePose -> Base Layer.WalkRunPivot-SM.IdleToWalk180R");
			TRANS_IdlePose_IdleToWalk90R = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdlePose -> Base Layer.WalkRunPivot-SM.IdleToWalk90R");
			TRANS_IdlePose_IdleToWalk180L = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdlePose -> Base Layer.WalkRunPivot-SM.IdleToWalk180L");
			TRANS_IdlePose_IdleToWalk90L = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdlePose -> Base Layer.WalkRunPivot-SM.IdleToWalk90L");
			TRANS_IdlePose_IdleToWalk = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdlePose -> Base Layer.WalkRunPivot-SM.IdleToWalk");
			TRANS_IdlePose_IdleToRun = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdlePose -> Base Layer.WalkRunPivot-SM.IdleToRun");
			TRANS_IdlePose_IdleToRun90L = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdlePose -> Base Layer.WalkRunPivot-SM.IdleToRun90L");
			TRANS_IdlePose_IdleToRun180L = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdlePose -> Base Layer.WalkRunPivot-SM.IdleToRun180L");
			TRANS_IdlePose_IdleToRun90R = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdlePose -> Base Layer.WalkRunPivot-SM.IdleToRun90R");
			TRANS_IdlePose_IdleToRun180R = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdlePose -> Base Layer.WalkRunPivot-SM.IdleToRun180R");
			STATE_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_WalkFwdLoop_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkFwdLoop -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			TRANS_WalkFwdLoop_WalkToIdle_RDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkFwdLoop -> Base Layer.WalkRunPivot-SM.WalkToIdle_RDown");
			TRANS_WalkFwdLoop_WalkToIdle_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkFwdLoop -> Base Layer.WalkRunPivot-SM.WalkToIdle_LDown");
			TRANS_WalkFwdLoop_WalkPivot180L = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkFwdLoop -> Base Layer.WalkRunPivot-SM.WalkPivot180L");
			TRANS_WalkFwdLoop_WalkPivot180R = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkFwdLoop -> Base Layer.WalkRunPivot-SM.WalkPivot180R");
			STATE_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunFwdLoop");
			TRANS_RunFwdLoop_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunFwdLoop -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_RunFwdLoop_RunStop_RDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunFwdLoop -> Base Layer.WalkRunPivot-SM.RunStop_RDown");
			TRANS_RunFwdLoop_RunStop_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunFwdLoop -> Base Layer.WalkRunPivot-SM.RunStop_LDown");
			TRANS_RunFwdLoop_RunPivot180L_RDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunFwdLoop -> Base Layer.WalkRunPivot-SM.RunPivot180L_RDown");
			TRANS_RunFwdLoop_RunPivot180R_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunFwdLoop -> Base Layer.WalkRunPivot-SM.RunPivot180R_LDown");
			TRANS_RunFwdLoop_RunPivot180L_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunFwdLoop -> Base Layer.WalkRunPivot-SM.RunPivot180L_LDown");
			TRANS_RunFwdLoop_RunPivot180R_RDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunFwdLoop -> Base Layer.WalkRunPivot-SM.RunPivot180R_RDown");
			STATE_RunPivot180L_RDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunPivot180L_RDown");
			TRANS_RunPivot180L_RDown_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunPivot180L_RDown -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			STATE_RunPivot180R_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunPivot180R_LDown");
			TRANS_RunPivot180R_LDown_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunPivot180R_LDown -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			STATE_WalkToIdle_RDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkToIdle_RDown");
			TRANS_WalkToIdle_RDown_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkToIdle_RDown -> Base Layer.WalkRunPivot-SM.IdlePose");
			TRANS_WalkToIdle_RDown_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkToIdle_RDown -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_WalkToIdle_RDown_WalkPivot180R = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkToIdle_RDown -> Base Layer.WalkRunPivot-SM.WalkPivot180R");
			STATE_WalkToIdle_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkToIdle_LDown");
			TRANS_WalkToIdle_LDown_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkToIdle_LDown -> Base Layer.WalkRunPivot-SM.IdlePose");
			TRANS_WalkToIdle_LDown_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkToIdle_LDown -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			TRANS_WalkToIdle_LDown_WalkPivot180L = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkToIdle_LDown -> Base Layer.WalkRunPivot-SM.WalkPivot180L");
			STATE_RunStop_RDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunStop_RDown");
			TRANS_RunStop_RDown_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunStop_RDown -> Base Layer.WalkRunPivot-SM.IdlePose");
			TRANS_RunStop_RDown_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunStop_RDown -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			TRANS_RunStop_RDown_RunPivot180R_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunStop_RDown -> Base Layer.WalkRunPivot-SM.RunPivot180R_LDown");
			STATE_RunStop_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunStop_LDown");
			TRANS_RunStop_LDown_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunStop_LDown -> Base Layer.WalkRunPivot-SM.IdlePose");
			TRANS_RunStop_LDown_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunStop_LDown -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			TRANS_RunStop_LDown_RunPivot180R_RDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunStop_LDown -> Base Layer.WalkRunPivot-SM.RunPivot180R_RDown");
			STATE_RunPivot180L_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunPivot180L_LDown");
			TRANS_RunPivot180L_LDown_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunPivot180L_LDown -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			STATE_RunPivot180R_RDown = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunPivot180R_RDown");
			TRANS_RunPivot180R_RDown_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.RunPivot180R_RDown -> Base Layer.WalkRunPivot-SM.RunFwdLoop");
			STATE_IdleTurn20R = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn20R");
			TRANS_IdleTurn20R_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn20R -> Base Layer.WalkRunPivot-SM.IdlePose");
			STATE_IdleTurn20L = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn20L");
			TRANS_IdleTurn20L_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.IdleTurn20L -> Base Layer.WalkRunPivot-SM.IdlePose");
			STATE_WalkToIdle = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkToIdle");
			TRANS_WalkToIdle_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkToIdle -> Base Layer.WalkRunPivot-SM.IdlePose");
			STATE_WalkPivot180L = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkPivot180L");
			TRANS_WalkPivot180L_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkPivot180L -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
			STATE_WalkPivot180R = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkPivot180R");
			TRANS_WalkPivot180R_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunPivot-SM.WalkPivot180R -> Base Layer.WalkRunPivot-SM.WalkFwdLoop");
		}
	}
}
