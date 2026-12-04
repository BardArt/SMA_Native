using UnityEngine;
using com.ootii.Cameras;
using com.ootii.Helpers;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Walk Run Rotate (old)")]
	[MotionDescription("Simple walking motion that keeps the character facing forward, but rotates with the 'a' and 'd' keys.")]
	public class WalkRunRotate : MotionControllerMotion, IWalkRunMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 1700;

		public const int PHASE_START_RUN = 1710;

		public const int PHASE_START_SHORTCUT_WALK = 1714;

		public const int PHASE_START_SHORTCUT_RUN = 1715;

		public const int PHASE_STOP_RIGHT_DOWN = 1720;

		public const int PHASE_STOP_LEFT_DOWN = 1721;

		public bool _DefaultToRun;

		public string _RotateActionAlias = "ActivateRotation";

		public string _StrafeLeftActionAlias = "StrafeLeft";

		public string _StrafeRightActionAlias = "StrafeRight";

		public bool _RotateWithViewInputX = true;

		public bool _RotateWithMovementInputX;

		public bool _ForceViewOnInput;

		public float _RotationSpeed = 120f;

		public float _RotationSmoothing = 0.1f;

		public float _RotationToViewSpeed = 360f;

		public bool _RemoveLateralMovement = true;

		private bool mStartInMove;

		private bool mStartInWalk;

		private bool mStartInRun;

		protected bool mForceRotationToView;

		protected float mDegreesPer60FPSTick = 1f;

		protected float mYaw;

		protected float mYawTarget;

		protected float mYawVelocity;

		public static int TRANS_EntryState_RunFwdLoop = -1;

		public static int TRANS_AnyState_RunFwdLoop = -1;

		public static int TRANS_EntryState_WalkFwdLoop = -1;

		public static int TRANS_AnyState_WalkFwdLoop = -1;

		public static int TRANS_EntryState_IdlePose = -1;

		public static int TRANS_AnyState_IdlePose = -1;

		public static int TRANS_EntryState_IdleToRun = -1;

		public static int TRANS_AnyState_IdleToRun = -1;

		public static int STATE_IdleToWalk = -1;

		public static int TRANS_IdleToWalk_WalkToIdle = -1;

		public static int TRANS_IdleToWalk_WalkFwdLoop = -1;

		public static int STATE_IdleToRun = -1;

		public static int TRANS_IdleToRun_RunFwdLoop = -1;

		public static int TRANS_IdleToRun_RunStop_LDown = -1;

		public static int TRANS_IdleToRun_WalkFwdLoop = -1;

		public static int STATE_RunFwdLoop = -1;

		public static int TRANS_RunFwdLoop_RunStop_RDown = -1;

		public static int TRANS_RunFwdLoop_RunStop_LDown = -1;

		public static int TRANS_RunFwdLoop_WalkFwdLoop = -1;

		public static int STATE_WalkToIdle_RDown = -1;

		public static int TRANS_WalkToIdle_RDown_IdlePose = -1;

		public static int TRANS_WalkToIdle_RDown_WalkFwdLoop = -1;

		public static int STATE_WalkToIdle_LDown = -1;

		public static int TRANS_WalkToIdle_LDown_IdlePose = -1;

		public static int TRANS_WalkToIdle_LDown_WalkFwdLoop = -1;

		public static int STATE_RunStop_RDown = -1;

		public static int TRANS_RunStop_RDown_RunFwdLoop = -1;

		public static int TRANS_RunStop_RDown_IdlePose = -1;

		public static int STATE_RunStop_LDown = -1;

		public static int TRANS_RunStop_LDown_RunFwdLoop = -1;

		public static int TRANS_RunStop_LDown_IdlePose = -1;

		public static int STATE_WalkToIdle = -1;

		public static int TRANS_WalkToIdle_IdlePose = -1;

		public static int STATE_WalkFwdLoop = -1;

		public static int TRANS_WalkFwdLoop_WalkBackward = -1;

		public static int TRANS_WalkFwdLoop_WalkLeft = -1;

		public static int TRANS_WalkFwdLoop_WalkRight = -1;

		public static int TRANS_WalkFwdLoop_RunFwdLoop = -1;

		public static int TRANS_WalkFwdLoop_WalkToIdle_LDown = -1;

		public static int TRANS_WalkFwdLoop_WalkToIdle_RDown = -1;

		public static int STATE_WalkBackward = -1;

		public static int TRANS_WalkBackward_WalkFwdLoop = -1;

		public static int TRANS_WalkBackward_IdlePose = -1;

		public static int TRANS_WalkBackward_WalkLeft = -1;

		public static int TRANS_WalkBackward_WalkRight = -1;

		public static int STATE_IdlePose = -1;

		public static int TRANS_IdlePose_WalkBackward = -1;

		public static int TRANS_IdlePose_WalkLeft = -1;

		public static int TRANS_IdlePose_WalkRight = -1;

		public static int TRANS_IdlePose_IdleToWalk = -1;

		public static int TRANS_IdlePose_IdleToRun = -1;

		public static int STATE_WalkLeft = -1;

		public static int TRANS_WalkLeft_WalkBackward = -1;

		public static int TRANS_WalkLeft_WalkFwdLoop = -1;

		public static int TRANS_WalkLeft_WalkRight = -1;

		public static int TRANS_WalkLeft_IdlePose = -1;

		public static int STATE_WalkRight = -1;

		public static int TRANS_WalkRight_WalkFwdLoop = -1;

		public static int TRANS_WalkRight_WalkBackward = -1;

		public static int TRANS_WalkRight_WalkLeft = -1;

		public static int TRANS_WalkRight_IdlePose = -1;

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

		public string StrafeLeftActionAlias
		{
			get
			{
				return _StrafeLeftActionAlias;
			}
			set
			{
				_StrafeLeftActionAlias = value;
			}
		}

		public string StrafeRightActionAlias
		{
			get
			{
				return _StrafeRightActionAlias;
			}
			set
			{
				_StrafeRightActionAlias = value;
			}
		}

		public bool RotateWithViewInputX
		{
			get
			{
				return _RotateWithViewInputX;
			}
			set
			{
				_RotateWithViewInputX = value;
			}
		}

		public bool RotateWithMovementInputX
		{
			get
			{
				return _RotateWithMovementInputX;
			}
			set
			{
				_RotateWithMovementInputX = value;
			}
		}

		public bool ForceViewOnInput
		{
			get
			{
				return _ForceViewOnInput;
			}
			set
			{
				_ForceViewOnInput = value;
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
				mDegreesPer60FPSTick = _RotationSpeed / 60f;
			}
		}

		public virtual float RotationSmoothing
		{
			get
			{
				return _RotationSmoothing;
			}
			set
			{
				_RotationSmoothing = value;
			}
		}

		public float RotationToViewSpeed
		{
			get
			{
				return _RotationToViewSpeed;
			}
			set
			{
				_RotationToViewSpeed = value;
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
				if (animatorStateID == STATE_RunFwdLoop)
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
				if (animatorStateID == STATE_WalkToIdle)
				{
					return true;
				}
				if (animatorStateID == STATE_WalkFwdLoop)
				{
					return true;
				}
				if (animatorStateID == STATE_WalkBackward)
				{
					return true;
				}
				if (animatorStateID == STATE_IdlePose)
				{
					return true;
				}
				if (animatorStateID == STATE_WalkLeft)
				{
					return true;
				}
				if (animatorStateID == STATE_WalkRight)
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
				if (animatorTransitionID == TRANS_EntryState_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdlePose)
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
				if (animatorTransitionID == TRANS_IdleToWalk_WalkToIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToWalk_WalkFwdLoop)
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
				if (animatorTransitionID == TRANS_IdleToRun_WalkFwdLoop)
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
				if (animatorTransitionID == TRANS_RunFwdLoop_WalkFwdLoop)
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
				if (animatorTransitionID == TRANS_WalkToIdle_LDown_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkToIdle_LDown_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunStop_RDown_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunStop_RDown_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunStop_LDown_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_RunStop_LDown_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkToIdle_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkFwdLoop_WalkBackward)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkFwdLoop_WalkLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkFwdLoop_WalkRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkFwdLoop_RunFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkFwdLoop_WalkToIdle_LDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkFwdLoop_WalkToIdle_RDown)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkBackward_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkBackward_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkBackward_WalkLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkBackward_WalkRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_WalkBackward)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_WalkLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdlePose_WalkRight)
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
				if (animatorTransitionID == TRANS_WalkLeft_WalkBackward)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkLeft_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkLeft_WalkRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkLeft_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkRight_WalkFwdLoop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkRight_WalkBackward)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkRight_WalkLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_WalkRight_IdlePose)
				{
					return true;
				}
				return false;
			}
		}

		public WalkRunRotate()
		{
			_Priority = 5f;
			_ActionAlias = "Run";
			mIsStartable = true;
		}

		public WalkRunRotate(MotionController rController)
			: base(rController)
		{
			_Priority = 5f;
			_ActionAlias = "Run";
			mIsStartable = true;
		}

		public override void Awake()
		{
			base.Awake();
			mDegreesPer60FPSTick = _RotationSpeed / 60f;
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
			if (mMotionController._InputSource == null)
			{
				return false;
			}
			if (mMotionController._InputSource.MovementY == 0f && !mMotionController._InputSource.IsPressed(_StrafeLeftActionAlias) && !mMotionController._InputSource.IsPressed(_StrafeRightActionAlias))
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
			int animatorStateID = mMotionLayer._AnimatorStateID;
			int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
			if (animatorStateID == STATE_IdlePose && animatorTransitionID == 0 && mMotionController._InputSource.MovementY == 0f && !mMotionController._InputSource.IsPressed(_StrafeLeftActionAlias) && !mMotionController._InputSource.IsPressed(_StrafeRightActionAlias))
			{
				return false;
			}
			if (mAge > 0.2f && mMotionController.ActiveMotion.Category == 1)
			{
				_ = TRANS_AnyState_IdlePose;
			}
			if (!IsInMotionState)
			{
				return false;
			}
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			mYaw = 0f;
			mYawTarget = 0f;
			mYawVelocity = 0f;
			if (mMotionController._InputSource.IsPressed(_RotateActionAlias) && mMotionController._CameraTransform != null)
			{
				float horizontalAngle = NumberHelper.GetHorizontalAngle(mActorController._Transform.forward, mMotionController._CameraTransform.forward, mActorController._Transform.up);
				mForceRotationToView = Mathf.Abs(horizontalAngle) > 1f;
			}
			if (mStartInRun)
			{
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 1715, rAutoClear: true);
			}
			else if (mStartInWalk)
			{
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 1714, rAutoClear: true);
			}
			else if (mMotionController._InputSource == null)
			{
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 1700, rAutoClear: true);
			}
			else
			{
				if ((!_DefaultToRun || mMotionController._InputSource.IsPressed(_ActionAlias)) && (_DefaultToRun || !mMotionController._InputSource.IsPressed(_ActionAlias)))
				{
					MotionState state = mMotionController.State;
					state.InputY *= 0.5f;
					if (state.InputMagnitudeTrend.Value > 0.5f)
					{
						state.InputMagnitudeTrend.Replace(0.5f);
					}
					mMotionController.State = state;
				}
				else
				{
					MotionState state2 = mMotionController.State;
					float num = ((!(state2.InputFromAvatarAngle < -90f) && !(state2.InputFromAvatarAngle > 90f)) ? 1 : (-1));
					state2.InputMagnitudeTrend.Value = num * 1f;
					state2.InputY = num * 1f;
					mMotionController.State = state2;
				}
				mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 1700, rAutoClear: true);
			}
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
			if (_RemoveLateralMovement)
			{
				AnimatorStateInfo stateInfo = mMotionController.State.AnimatorStates[mMotionLayer._AnimatorLayerIndex].StateInfo;
				int fullPathHash = stateInfo.fullPathHash;
				if (fullPathHash == STATE_WalkFwdLoop || fullPathHash == STATE_WalkToIdle || fullPathHash == STATE_WalkToIdle_LDown || fullPathHash == STATE_WalkToIdle_RDown || fullPathHash == STATE_RunFwdLoop || fullPathHash == STATE_WalkBackward)
				{
					rMovement.x = 0f;
				}
			}
			rRotation = Quaternion.identity;
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			mAngularVelocity = Vector3.zero;
			mRotation = Quaternion.identity;
			if (rUpdateIndex < 1)
			{
				return;
			}
			bool flag = false;
			MotionState state = mMotionController.State;
			int motionPhase = state.AnimatorStates[mMotionLayer._AnimatorLayerIndex].MotionPhase;
			int motionParameter = state.AnimatorStates[mMotionLayer._AnimatorLayerIndex].MotionParameter;
			AnimatorStateInfo stateInfo = state.AnimatorStates[mMotionLayer._AnimatorLayerIndex].StateInfo;
			int fullPathHash = stateInfo.fullPathHash;
			if ((motionPhase == 1700 || motionPhase == 1710) && (fullPathHash == STATE_IdlePose || fullPathHash == STATE_IdleToRun))
			{
				flag = true;
				state.AnimatorStates[mMotionLayer._AnimatorLayerIndex].MotionPhase = 0;
			}
			bool defaultToRun = _DefaultToRun;
			defaultToRun = ((mMotionController._InputSource != null) ? ((_DefaultToRun && !mMotionController._InputSource.IsPressed(_ActionAlias)) || (!_DefaultToRun && mMotionController._InputSource.IsPressed(_ActionAlias))) : (mMotionController.State.InputMagnitudeTrend.Value > 0.9f));
			if (!defaultToRun)
			{
				flag = true;
				state.InputY *= 0.5f;
				if (state.InputMagnitudeTrend.Value > 0.5f)
				{
					state.InputMagnitudeTrend.Replace(0.5f);
				}
			}
			int num = (defaultToRun ? 1 : 0);
			if (mMotionController._InputSource.IsPressed(_StrafeLeftActionAlias))
			{
				motionParameter = 2;
				flag = true;
				state.AnimatorStates[mMotionLayer._AnimatorLayerIndex].MotionParameter = motionParameter;
			}
			else if (mMotionController._InputSource.IsPressed(_StrafeRightActionAlias))
			{
				motionParameter = 3;
				flag = true;
				state.AnimatorStates[mMotionLayer._AnimatorLayerIndex].MotionParameter = motionParameter;
			}
			else
			{
				motionParameter = num;
				flag = true;
				state.AnimatorStates[mMotionLayer._AnimatorLayerIndex].MotionParameter = motionParameter;
			}
			if (fullPathHash == STATE_WalkFwdLoop)
			{
				mStartInWalk = false;
				if (state.InputMagnitudeTrend.Value < 0.1f && (state.AnimatorStates[mMotionLayer.AnimatorLayerIndex].MotionPhase == 0 || state.AnimatorStates[mMotionLayer.AnimatorLayerIndex].MotionPhase == 1721 || state.AnimatorStates[mMotionLayer.AnimatorLayerIndex].MotionPhase == 1720))
				{
					float num2 = stateInfo.normalizedTime % 1f;
					if (num2 > 0.25f && num2 < 0.75f)
					{
						mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 1721, rAutoClear: true);
					}
					else
					{
						mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 1720, rAutoClear: true);
					}
				}
			}
			else if (fullPathHash == STATE_RunFwdLoop)
			{
				mStartInRun = false;
			}
			if (flag)
			{
				mMotionController.State = state;
			}
			if (mMotionController._InputSource.IsPressed(_RotateActionAlias) && mMotionController._CameraTransform != null)
			{
				float horizontalAngle = NumberHelper.GetHorizontalAngle(mActorController._Transform.forward, mMotionController._CameraTransform.forward, mActorController._Transform.up);
				mForceRotationToView = Mathf.Abs(horizontalAngle) > 1f;
			}
			if (mForceRotationToView)
			{
				GetRotationVelocityWithView(rDeltaTime, ref mAngularVelocity);
			}
			else if (_RotateWithViewInputX || _RotateWithMovementInputX)
			{
				GetRotationVelocityWithInput(rDeltaTime, ref mRotation);
			}
			else
			{
				GetRotationVelocityWithView(rDeltaTime, ref mAngularVelocity);
			}
		}

		private void GetRotationVelocityWithInput(float rDeltaTime, ref Quaternion rRotation)
		{
			if (mMotionController._InputSource == null)
			{
				return;
			}
			float num = 0f;
			if (num == 0f && _RotateWithMovementInputX)
			{
				num = mMotionController._InputSource.MovementX;
			}
			if (num == 0f && _RotateWithViewInputX && mMotionController._InputSource.IsPressed(_RotateActionAlias))
			{
				num = mMotionController._InputSource.ViewX;
			}
			if (num == 0f && !mMotionController._InputSource.IsPressed(_RotateActionAlias))
			{
				num = 0f;
				mYawVelocity = 0f;
				mYawTarget = mYaw;
			}
			mYawTarget += num;
			num = ((_RotationSmoothing <= 0f) ? mYawTarget : Mathf.SmoothDampAngle(mYaw, mYawTarget, ref mYawVelocity, _RotationSmoothing)) - mYaw;
			mYaw += num;
			if (num != 0f)
			{
				rRotation = Quaternion.Euler(0f, num, 0f);
				if (_ForceViewOnInput && mMotionController.CameraRig is BaseCameraRig)
				{
					((BaseCameraRig)mMotionController.CameraRig).FrameForceToFollowAnchor = true;
				}
			}
		}

		private void GetRotationVelocityWithView(float rDeltaTime, ref Vector3 rRotationalVelocity)
		{
			if (mMotionController._CameraTransform == null)
			{
				return;
			}
			float num = 0f;
			float horizontalAngle = NumberHelper.GetHorizontalAngle(mActorController._Transform.forward, mMotionController._CameraTransform.forward, mActorController._Transform.up);
			float rotationToViewSpeed = _RotationToViewSpeed;
			if (horizontalAngle > 0f)
			{
				if (rotationToViewSpeed == 0f)
				{
					num = horizontalAngle / rDeltaTime;
				}
				else
				{
					num = rotationToViewSpeed;
					if (num * rDeltaTime > horizontalAngle)
					{
						num = horizontalAngle / rDeltaTime;
					}
				}
			}
			else if (horizontalAngle < 0f)
			{
				if (rotationToViewSpeed == 0f)
				{
					num = horizontalAngle / rDeltaTime;
				}
				else
				{
					num = 0f - rotationToViewSpeed;
					if (num * rDeltaTime < horizontalAngle)
					{
						num = horizontalAngle / rDeltaTime;
					}
				}
			}
			else
			{
				mForceRotationToView = false;
			}
			rRotationalVelocity = Vector3.up * num;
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
			if (rStateID == STATE_RunFwdLoop)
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
			if (rStateID == STATE_WalkToIdle)
			{
				return true;
			}
			if (rStateID == STATE_WalkFwdLoop)
			{
				return true;
			}
			if (rStateID == STATE_WalkBackward)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_WalkLeft)
			{
				return true;
			}
			if (rStateID == STATE_WalkRight)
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
			if (rStateID == STATE_RunFwdLoop)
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
			if (rStateID == STATE_WalkToIdle)
			{
				return true;
			}
			if (rStateID == STATE_WalkFwdLoop)
			{
				return true;
			}
			if (rStateID == STATE_WalkBackward)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_WalkLeft)
			{
				return true;
			}
			if (rStateID == STATE_WalkRight)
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
			if (rTransitionID == TRANS_EntryState_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdlePose)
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
			if (rTransitionID == TRANS_IdleToWalk_WalkToIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToWalk_WalkFwdLoop)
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
			if (rTransitionID == TRANS_IdleToRun_WalkFwdLoop)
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
			if (rTransitionID == TRANS_RunFwdLoop_WalkFwdLoop)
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
			if (rTransitionID == TRANS_WalkToIdle_LDown_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkToIdle_LDown_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunStop_RDown_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunStop_RDown_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunStop_LDown_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_RunStop_LDown_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkToIdle_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkFwdLoop_WalkBackward)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkFwdLoop_WalkLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkFwdLoop_WalkRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkFwdLoop_RunFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkFwdLoop_WalkToIdle_LDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkFwdLoop_WalkToIdle_RDown)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkBackward_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkBackward_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkBackward_WalkLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkBackward_WalkRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_WalkBackward)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_WalkLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdlePose_WalkRight)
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
			if (rTransitionID == TRANS_WalkLeft_WalkBackward)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkLeft_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkLeft_WalkRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkLeft_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkRight_WalkFwdLoop)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkRight_WalkBackward)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkRight_WalkLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_WalkRight_IdlePose)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_RunFwdLoop = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunRotate-SM.RunFwdLoop");
			TRANS_AnyState_RunFwdLoop = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunRotate-SM.RunFwdLoop");
			TRANS_EntryState_WalkFwdLoop = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunRotate-SM.WalkFwdLoop");
			TRANS_AnyState_WalkFwdLoop = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunRotate-SM.WalkFwdLoop");
			TRANS_EntryState_IdlePose = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunRotate-SM.IdlePose");
			TRANS_AnyState_IdlePose = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunRotate-SM.IdlePose");
			TRANS_EntryState_IdleToRun = mMotionController.AddAnimatorName("Entry -> Base Layer.WalkRunRotate-SM.IdleToRun");
			TRANS_AnyState_IdleToRun = mMotionController.AddAnimatorName("AnyState -> Base Layer.WalkRunRotate-SM.IdleToRun");
			STATE_IdleToWalk = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.IdleToWalk");
			TRANS_IdleToWalk_WalkToIdle = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.IdleToWalk -> Base Layer.WalkRunRotate-SM.WalkToIdle");
			TRANS_IdleToWalk_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.IdleToWalk -> Base Layer.WalkRunRotate-SM.WalkFwdLoop");
			STATE_IdleToRun = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.IdleToRun");
			TRANS_IdleToRun_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.IdleToRun -> Base Layer.WalkRunRotate-SM.RunFwdLoop");
			TRANS_IdleToRun_RunStop_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.IdleToRun -> Base Layer.WalkRunRotate-SM.RunStop_LDown");
			TRANS_IdleToRun_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.IdleToRun -> Base Layer.WalkRunRotate-SM.WalkFwdLoop");
			STATE_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.RunFwdLoop");
			TRANS_RunFwdLoop_RunStop_RDown = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.RunFwdLoop -> Base Layer.WalkRunRotate-SM.RunStop_RDown");
			TRANS_RunFwdLoop_RunStop_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.RunFwdLoop -> Base Layer.WalkRunRotate-SM.RunStop_LDown");
			TRANS_RunFwdLoop_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.RunFwdLoop -> Base Layer.WalkRunRotate-SM.WalkFwdLoop");
			STATE_WalkToIdle_RDown = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkToIdle_RDown");
			TRANS_WalkToIdle_RDown_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkToIdle_RDown -> Base Layer.WalkRunRotate-SM.IdlePose");
			TRANS_WalkToIdle_RDown_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkToIdle_RDown -> Base Layer.WalkRunRotate-SM.WalkFwdLoop");
			STATE_WalkToIdle_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkToIdle_LDown");
			TRANS_WalkToIdle_LDown_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkToIdle_LDown -> Base Layer.WalkRunRotate-SM.IdlePose");
			TRANS_WalkToIdle_LDown_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkToIdle_LDown -> Base Layer.WalkRunRotate-SM.WalkFwdLoop");
			STATE_RunStop_RDown = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.RunStop_RDown");
			TRANS_RunStop_RDown_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.RunStop_RDown -> Base Layer.WalkRunRotate-SM.RunFwdLoop");
			TRANS_RunStop_RDown_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.RunStop_RDown -> Base Layer.WalkRunRotate-SM.IdlePose");
			STATE_RunStop_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.RunStop_LDown");
			TRANS_RunStop_LDown_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.RunStop_LDown -> Base Layer.WalkRunRotate-SM.RunFwdLoop");
			TRANS_RunStop_LDown_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.RunStop_LDown -> Base Layer.WalkRunRotate-SM.IdlePose");
			STATE_WalkToIdle = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkToIdle");
			TRANS_WalkToIdle_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkToIdle -> Base Layer.WalkRunRotate-SM.IdlePose");
			STATE_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkFwdLoop");
			TRANS_WalkFwdLoop_WalkBackward = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkFwdLoop -> Base Layer.WalkRunRotate-SM.WalkBackward");
			TRANS_WalkFwdLoop_WalkLeft = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkFwdLoop -> Base Layer.WalkRunRotate-SM.WalkLeft");
			TRANS_WalkFwdLoop_WalkRight = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkFwdLoop -> Base Layer.WalkRunRotate-SM.WalkRight");
			TRANS_WalkFwdLoop_RunFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkFwdLoop -> Base Layer.WalkRunRotate-SM.RunFwdLoop");
			TRANS_WalkFwdLoop_WalkToIdle_LDown = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkFwdLoop -> Base Layer.WalkRunRotate-SM.WalkToIdle_LDown");
			TRANS_WalkFwdLoop_WalkToIdle_RDown = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkFwdLoop -> Base Layer.WalkRunRotate-SM.WalkToIdle_RDown");
			STATE_WalkBackward = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkBackward");
			TRANS_WalkBackward_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkBackward -> Base Layer.WalkRunRotate-SM.WalkFwdLoop");
			TRANS_WalkBackward_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkBackward -> Base Layer.WalkRunRotate-SM.IdlePose");
			TRANS_WalkBackward_WalkLeft = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkBackward -> Base Layer.WalkRunRotate-SM.WalkLeft");
			TRANS_WalkBackward_WalkRight = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkBackward -> Base Layer.WalkRunRotate-SM.WalkRight");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.IdlePose");
			TRANS_IdlePose_WalkBackward = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.IdlePose -> Base Layer.WalkRunRotate-SM.WalkBackward");
			TRANS_IdlePose_WalkLeft = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.IdlePose -> Base Layer.WalkRunRotate-SM.WalkLeft");
			TRANS_IdlePose_WalkRight = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.IdlePose -> Base Layer.WalkRunRotate-SM.WalkRight");
			TRANS_IdlePose_IdleToWalk = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.IdlePose -> Base Layer.WalkRunRotate-SM.IdleToWalk");
			TRANS_IdlePose_IdleToRun = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.IdlePose -> Base Layer.WalkRunRotate-SM.IdleToRun");
			STATE_WalkLeft = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkLeft");
			TRANS_WalkLeft_WalkBackward = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkLeft -> Base Layer.WalkRunRotate-SM.WalkBackward");
			TRANS_WalkLeft_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkLeft -> Base Layer.WalkRunRotate-SM.WalkFwdLoop");
			TRANS_WalkLeft_WalkRight = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkLeft -> Base Layer.WalkRunRotate-SM.WalkRight");
			TRANS_WalkLeft_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkLeft -> Base Layer.WalkRunRotate-SM.IdlePose");
			STATE_WalkRight = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkRight");
			TRANS_WalkRight_WalkFwdLoop = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkRight -> Base Layer.WalkRunRotate-SM.WalkFwdLoop");
			TRANS_WalkRight_WalkBackward = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkRight -> Base Layer.WalkRunRotate-SM.WalkBackward");
			TRANS_WalkRight_WalkLeft = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkRight -> Base Layer.WalkRunRotate-SM.WalkLeft");
			TRANS_WalkRight_IdlePose = mMotionController.AddAnimatorName("Base Layer.WalkRunRotate-SM.WalkRight -> Base Layer.WalkRunRotate-SM.IdlePose");
		}
	}
}
