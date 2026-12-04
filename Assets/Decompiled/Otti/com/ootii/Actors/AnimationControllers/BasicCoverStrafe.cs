using System.Collections;
using UnityEngine;
using com.ootii.Cameras;
using com.ootii.Geometry;
using com.ootii.Helpers;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Basic Cover Strafe")]
	[MotionDescription("Shooter game style movement when the character is behind cover. Uses no transitions.")]
	public class BasicCoverStrafe : MotionControllerMotion, IWalkRunMotion, ICoverMotion, IMotionControllerMotion
	{
		protected const float EPSILON = 0.001f;

		public int PHASE_UNKNOWN;

		public int PHASE_START_WALK = 3600;

		public int PHASE_START_SNEAK = 3605;

		public int PHASE_STOP = 3610;

		public float _WalkSpeed;

		public int _CoverLayers = 1;

		public float _CoverDistance = 0.91f;

		public float _CoverRayLowHeight = 0.95f;

		public float _CoverRayHighHeight = 1.7f;

		public float _CornerViewDistance = 0.35f;

		public float _CameraOffsetX = 0.3f;

		public float _RightCornerCameraOffsetX = 0.35f;

		public float _LeftCornerCameraOffsetX = 0.75f;

		public float _ExitSpeed = 0.4f;

		public int _SmoothingSamples = 10;

		protected IBaseCameraAnchor mCameraAnchor;

		protected bool mIsExiting;

		protected FloatValue mInputX = new FloatValue(0f, 10);

		protected FloatValue mInputY = new FloatValue(0f, 10);

		protected FloatValue mInputMagnitude = new FloatValue(0f, 15);

		protected int mActiveForm;

		protected bool mIsInCoverState;

		protected bool mIsLeftFacing = true;

		protected bool mLastIsLeftFacing = true;

		protected bool mIsHighCover;

		protected bool mLastIsHighCover;

		protected float mCornerDistance;

		protected Vector3 mCornerAnchorPosition = Vector3Ext.Null;

		protected Quaternion mStartRotation = Quaternion.identity;

		protected Quaternion mEndRotation = Quaternion.identity;

		protected RaycastHit mLastHitInfo;

		protected FloatValue mCoverAngle = new FloatValue(0f, 5);

		protected int mLastCurrentForm;

		protected BasicIdleArms mArmsMotion;

		public int STATE_Start = -1;

		public int STATE_IdleToCoverWalkIdle = -1;

		public int STATE_CoverWalkLeftIdle = -1;

		public int STATE_CoverWalkRightIdle = -1;

		public int STATE_IdleToCoverSneakIdle = -1;

		public int STATE_CoverSneakLeftIdle = -1;

		public int STATE_CoverSneakRightIdle = -1;

		public int STATE_CoverWalkLeft = -1;

		public int STATE_CoverWalkRight = -1;

		public int STATE_CoverSneakLeft = -1;

		public int STATE_CoverSneakRight = -1;

		public int STATE_CoverWalkToIdleLeft = -1;

		public int STATE_CoverWalkToIdleRight = -1;

		public int STATE_CoverSneakToIdleLeft = -1;

		public int STATE_CoverSneakToIdleRight = -1;

		public int STATE_IdlePoseExit = -1;

		public int TRANS_AnyState_IdleToCoverWalkIdle = -1;

		public int TRANS_EntryState_IdleToCoverWalkIdle = -1;

		public int TRANS_AnyState_IdleToCoverSneakIdle = -1;

		public int TRANS_EntryState_IdleToCoverSneakIdle = -1;

		public int TRANS_AnyState_CoverWalkLeft = -1;

		public int TRANS_EntryState_CoverWalkLeft = -1;

		public int TRANS_AnyState_CoverWalkRight = -1;

		public int TRANS_EntryState_CoverWalkRight = -1;

		public int TRANS_AnyState_CoverSneakLeft = -1;

		public int TRANS_EntryState_CoverSneakLeft = -1;

		public int TRANS_AnyState_CoverSneakRight = -1;

		public int TRANS_EntryState_CoverSneakRight = -1;

		public int TRANS_IdleToCoverWalkIdle_CoverWalkLeftIdle = -1;

		public int TRANS_IdleToCoverWalkIdle_CoverWalkLeft = -1;

		public int TRANS_IdleToCoverWalkIdle_CoverWalkRight = -1;

		public int TRANS_IdleToCoverWalkIdle_CoverWalkRightIdle = -1;

		public int TRANS_CoverWalkLeftIdle_CoverWalkRightIdle = -1;

		public int TRANS_CoverWalkLeftIdle_CoverWalkLeft = -1;

		public int TRANS_CoverWalkLeftIdle_CoverWalkToIdleLeft = -1;

		public int TRANS_CoverWalkRightIdle_CoverWalkLeftIdle = -1;

		public int TRANS_CoverWalkRightIdle_CoverWalkRight = -1;

		public int TRANS_CoverWalkRightIdle_CoverWalkToIdleRight = -1;

		public int TRANS_IdleToCoverSneakIdle_CoverSneakLeftIdle = -1;

		public int TRANS_IdleToCoverSneakIdle_CoverSneakLeft = -1;

		public int TRANS_IdleToCoverSneakIdle_CoverSneakRight = -1;

		public int TRANS_IdleToCoverSneakIdle_CoverSneakRightIdle = -1;

		public int TRANS_CoverSneakLeftIdle_CoverSneakRightIdle = -1;

		public int TRANS_CoverSneakLeftIdle_CoverSneakLeft = -1;

		public int TRANS_CoverSneakLeftIdle_CoverSneakToIdleLeft = -1;

		public int TRANS_CoverSneakRightIdle_CoverSneakLeftIdle = -1;

		public int TRANS_CoverSneakRightIdle_CoverSneakRight = -1;

		public int TRANS_CoverSneakRightIdle_CoverSneakToIdleRight = -1;

		public int TRANS_CoverWalkLeft_CoverWalkRight = -1;

		public int TRANS_CoverWalkLeft_CoverWalkLeftIdle = -1;

		public int TRANS_CoverWalkRight_CoverWalkLeft = -1;

		public int TRANS_CoverWalkRight_CoverWalkRightIdle = -1;

		public int TRANS_CoverSneakLeft_CoverSneakRight = -1;

		public int TRANS_CoverSneakLeft_CoverSneakLeftIdle = -1;

		public int TRANS_CoverSneakRight_CoverSneakLeft = -1;

		public int TRANS_CoverSneakRight_CoverSneakRightIdle = -1;

		public int TRANS_CoverWalkToIdleLeft_IdlePoseExit = -1;

		public int TRANS_CoverWalkToIdleRight_IdlePoseExit = -1;

		public int TRANS_CoverSneakToIdleLeft_IdlePoseExit = -1;

		public int TRANS_CoverSneakToIdleRight_IdlePoseExit = -1;

		public override bool VerifyTransition => false;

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

		public int CoverLayers
		{
			get
			{
				return _CoverLayers;
			}
			set
			{
				_CoverLayers = value;
			}
		}

		public virtual float CoverDistance
		{
			get
			{
				return _CoverDistance;
			}
			set
			{
				_CoverDistance = value;
			}
		}

		public float CoverRayLowHeight
		{
			get
			{
				return _CoverRayLowHeight;
			}
			set
			{
				_CoverRayLowHeight = value;
			}
		}

		public float CoverRayHighHeight
		{
			get
			{
				return _CoverRayHighHeight;
			}
			set
			{
				_CoverRayHighHeight = value;
			}
		}

		public virtual float CornerViewDistance
		{
			get
			{
				return _CornerViewDistance;
			}
			set
			{
				_CornerViewDistance = value;
			}
		}

		public float CameraOffsetX
		{
			get
			{
				return _CameraOffsetX;
			}
			set
			{
				_CameraOffsetX = value;
			}
		}

		public float RightCornerCameraOffsetX
		{
			get
			{
				return _RightCornerCameraOffsetX;
			}
			set
			{
				_RightCornerCameraOffsetX = value;
			}
		}

		public float LeftCornerCameraOffsetX
		{
			get
			{
				return _LeftCornerCameraOffsetX;
			}
			set
			{
				_LeftCornerCameraOffsetX = value;
			}
		}

		public float ExitSpeed
		{
			get
			{
				return _ExitSpeed;
			}
			set
			{
				_ExitSpeed = value;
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

		public IBaseCameraAnchor CameraAnchor => mCameraAnchor;

		public bool IsExiting => mIsExiting;

		public bool IsRunActive => false;

		public bool StartInMove
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool StartInWalk
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool StartInRun
		{
			get
			{
				return false;
			}
			set
			{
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
					if (animatorStateID == STATE_IdleToCoverWalkIdle)
					{
						return true;
					}
					if (animatorStateID == STATE_CoverWalkLeftIdle)
					{
						return true;
					}
					if (animatorStateID == STATE_CoverWalkRightIdle)
					{
						return true;
					}
					if (animatorStateID == STATE_IdleToCoverSneakIdle)
					{
						return true;
					}
					if (animatorStateID == STATE_CoverSneakLeftIdle)
					{
						return true;
					}
					if (animatorStateID == STATE_CoverSneakRightIdle)
					{
						return true;
					}
					if (animatorStateID == STATE_CoverWalkLeft)
					{
						return true;
					}
					if (animatorStateID == STATE_CoverWalkRight)
					{
						return true;
					}
					if (animatorStateID == STATE_CoverSneakLeft)
					{
						return true;
					}
					if (animatorStateID == STATE_CoverSneakRight)
					{
						return true;
					}
					if (animatorStateID == STATE_CoverWalkToIdleLeft)
					{
						return true;
					}
					if (animatorStateID == STATE_CoverWalkToIdleRight)
					{
						return true;
					}
					if (animatorStateID == STATE_CoverSneakToIdleLeft)
					{
						return true;
					}
					if (animatorStateID == STATE_CoverSneakToIdleRight)
					{
						return true;
					}
					if (animatorStateID == STATE_IdlePoseExit)
					{
						return true;
					}
				}
				if (animatorTransitionID == TRANS_AnyState_IdleToCoverWalkIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleToCoverWalkIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_IdleToCoverSneakIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_IdleToCoverSneakIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_CoverWalkLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_CoverWalkLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_CoverWalkRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_CoverWalkRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_CoverSneakLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_CoverSneakLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_CoverSneakRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_CoverSneakRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToCoverWalkIdle_CoverWalkLeftIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToCoverWalkIdle_CoverWalkLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToCoverWalkIdle_CoverWalkRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToCoverWalkIdle_CoverWalkRightIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverWalkLeftIdle_CoverWalkRightIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverWalkLeftIdle_CoverWalkLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverWalkLeftIdle_CoverWalkToIdleLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverWalkRightIdle_CoverWalkLeftIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverWalkRightIdle_CoverWalkRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverWalkRightIdle_CoverWalkToIdleRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToCoverSneakIdle_CoverSneakLeftIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToCoverSneakIdle_CoverSneakLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToCoverSneakIdle_CoverSneakRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_IdleToCoverSneakIdle_CoverSneakRightIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverSneakLeftIdle_CoverSneakRightIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverSneakLeftIdle_CoverSneakLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverSneakLeftIdle_CoverSneakToIdleLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverSneakRightIdle_CoverSneakLeftIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverSneakRightIdle_CoverSneakRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverSneakRightIdle_CoverSneakToIdleRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverWalkLeft_CoverWalkRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverWalkLeft_CoverWalkLeftIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverWalkRight_CoverWalkLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverWalkRight_CoverWalkRightIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverSneakLeft_CoverSneakRight)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverSneakLeft_CoverSneakLeftIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverSneakRight_CoverSneakLeft)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverSneakRight_CoverSneakRightIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverWalkToIdleLeft_IdlePoseExit)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverWalkToIdleRight_IdlePoseExit)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverSneakToIdleLeft_IdlePoseExit)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_CoverSneakToIdleRight_IdlePoseExit)
				{
					return true;
				}
				return false;
			}
		}

		public BasicCoverStrafe()
		{
			_Category = 800;
			_Priority = 15f;
			_ActionAlias = "Cover Toggle";
			_Form = -1;
		}

		public BasicCoverStrafe(MotionController rController)
			: base(rController)
		{
			_Category = 800;
			_Priority = 15f;
			_ActionAlias = "Cover Toggle";
			_Form = -1;
		}

		public override void Awake()
		{
			base.Awake();
			if (mMotionController.CameraRig != null)
			{
				Transform anchor = mMotionController.CameraRig.Anchor;
				mCameraAnchor = anchor.GetComponent<IBaseCameraAnchor>();
			}
			SmoothingSamples = _SmoothingSamples;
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
			bool flag = _ActionAlias.Length > 0 && mMotionController._InputSource != null && mMotionController._InputSource.IsJustPressed(_ActionAlias);
			if (mParameter == 1)
			{
				mParameter = 0;
				flag = true;
			}
			if (!flag)
			{
				return false;
			}
			if (!RaycastCover(Vector3.zero, mMotionController._Transform.forward, rUseCircularCast: true))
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
			if (mMotionController.State.AnimatorStates[mMotionLayer._AnimatorLayerIndex].StateInfo.IsTag("Exit"))
			{
				return false;
			}
			if (_ActionAlias.Length > 0 && mMotionController._InputSource != null && mMotionController._InputSource.IsJustPressed(_ActionAlias))
			{
				ExitCover();
			}
			if (mLastHitInfo.collider != null && mMotionController.State.InputMagnitudeTrend.Value > 0.1f)
			{
				Vector3 vector = mMotionController.State.InputForward;
				if (mMotionController._CameraTransform != null)
				{
					vector = mMotionController._CameraTransform.rotation * vector;
				}
				if (Mathf.Abs(mLastHitInfo.normal.HorizontalAngleTo(vector, mMotionController._Transform.up)) <= 45f)
				{
					return false;
				}
			}
			if (mLastHitInfo.collider == null)
			{
				mMotionController.ForcedInput.x = mInputX.Average;
				mMotionController.ForcedInput.y = mInputY.Average;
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
			mIsExiting = false;
			mIsLeftFacing = true;
			mLastIsLeftFacing = !mIsLeftFacing;
			mIsInCoverState = false;
			mLastIsHighCover = mIsHighCover;
			mCornerAnchorPosition = Vector3Ext.Null;
			mInputX.Clear();
			mInputY.Clear();
			mInputMagnitude.Clear();
			mCoverAngle.Clear();
			mMotionController.MaxSpeed = 5.668f;
			int num = (mIsHighCover ? PHASE_START_WALK : PHASE_START_SNEAK);
			mStartRotation = mMotionController._Transform.rotation;
			mEndRotation = Quaternion.LookRotation(mLastHitInfo.normal, mMotionController._Transform.up);
			mMotionController.StartCoroutine(mMotionController.MoveAndRotateTo(Vector3.zero, mEndRotation, 0.7f, rSmooth: true, rMove: false));
			num = ((Mathf.Abs(mMotionController._Transform.forward.HorizontalAngleTo(mLastHitInfo.normal, mMotionController._Transform.up)) < 30f) ? (num + 1) : num);
			if (mInputX.Value < -0.001f)
			{
				mIsLeftFacing = false;
			}
			else if (mInputX.Value > 0.001f)
			{
				mIsLeftFacing = true;
			}
			mActiveForm = ((_Form >= 0) ? _Form : mMotionController.CurrentForm);
			mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, num, mActiveForm, (!mIsLeftFacing) ? 1 : 0, rAutoClear: true);
			mLastCurrentForm = mMotionController.CurrentForm;
			mArmsMotion = mMotionController.GetMotion<BasicIdleArms>(2);
			if (mArmsMotion != null && mArmsMotion.TestActivate(mMotionController.CurrentForm))
			{
				mMotionController.ActivateMotion(mArmsMotion);
			}
			return base.Activate(rPrevMotion);
		}

		public override void Deactivate()
		{
			if (mCameraAnchor != null)
			{
				mCameraAnchor.ClearTarget(3f, 0.8f);
			}
			if (mArmsMotion != null && mArmsMotion.IsActive)
			{
				mArmsMotion.Deactivate();
			}
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rMovement, ref Quaternion rRotation)
		{
			rRotation = Quaternion.identity;
			mIsInCoverState = mMotionController.State.AnimatorStates[mMotionLayer._AnimatorLayerIndex].StateInfo.IsTag("Cover");
			if (mMotionController.State.AnimatorStates[mMotionLayer._AnimatorLayerIndex].StateInfo.IsTag("PivotToWall"))
			{
				rMovement.x = 0f;
				rMovement.y = 0f;
				return;
			}
			if (mMotionController.State.AnimatorStates[mMotionLayer._AnimatorLayerIndex].StateInfo.IsTag("Pivot180"))
			{
				rMovement.x = 0f;
				rMovement.y = 0f;
				rMovement.z = 0f;
				return;
			}
			rMovement.y = 0f;
			rMovement.z = 0f;
			if (_WalkSpeed > 0f && rMovement.x != 0f)
			{
				rMovement.x = Mathf.Sign(rMovement.x) * _WalkSpeed * rDeltaTime;
			}
			if (mInputMagnitude.Average == 0f && mInputMagnitude.Value == 0f)
			{
				rMovement.x = 0f;
			}
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			if (mIsExiting)
			{
				return;
			}
			mMovement = Vector3.zero;
			mRotation = Quaternion.identity;
			SmoothInput();
			if (mInputX.Value < -0.001f)
			{
				mIsLeftFacing = true;
			}
			else if (mInputX.Value > 0.001f)
			{
				mIsLeftFacing = false;
			}
			mMotionController.SetAnimatorMotionParameter(mMotionLayer._AnimatorLayerIndex, (!mIsLeftFacing) ? 1 : 0);
			if (!mIsInCoverState)
			{
				return;
			}
			RaycastCover(Vector3.zero, -mMotionController._Transform.forward);
			if (mLastHitInfo.collider != null)
			{
				if (mIsHighCover != mLastIsHighCover)
				{
					int rPhase = (mIsHighCover ? (PHASE_START_WALK + 1) : (PHASE_START_SNEAK + 1));
					mActiveForm = ((_Form >= 0) ? _Form : mMotionController.CurrentForm);
					mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, rPhase, mActiveForm, (!mIsLeftFacing) ? 1 : 0, rAutoClear: true);
				}
				if (mInputX.Value != 0f)
				{
					float f = mMotionController._Transform.forward.HorizontalAngleTo(mLastHitInfo.normal, mMotionController._Transform.up);
					mCoverAngle.Value = Mathf.Sign(f) * Mathf.Min(90f * Time.deltaTime, Mathf.Abs(f));
					if (Mathf.Abs(mCoverAngle.Average) > 1f)
					{
						mRotation = Quaternion.AngleAxis(mCoverAngle.Average, Vector3.up);
					}
				}
			}
			float cameraOffsetX = CameraOffsetX;
			RaycastCorner(mIsLeftFacing, CornerViewDistance);
			if (mCornerDistance != 0f)
			{
				if (mCornerAnchorPosition == Vector3Ext.Null && mActorController.State.Velocity.sqrMagnitude < 0.001f)
				{
					float num = 0f;
					CameraController cameraController = mMotionController.CameraRig as CameraController;
					if (cameraController != null && cameraController.ActiveMotor is YawPitchMotor yawPitchMotor)
					{
						num = yawPitchMotor.Offset.x;
					}
					cameraOffsetX = mCornerDistance + (mIsLeftFacing ? (0f - LeftCornerCameraOffsetX) : RightCornerCameraOffsetX);
					mCornerAnchorPosition = mMotionController._Transform.position + mMotionController._Transform.rotation * new Vector3(cameraOffsetX + num, 0f, 0f);
					if (mCameraAnchor != null)
					{
						mCameraAnchor.SetTargetPosition(null, mCornerAnchorPosition, 5f, 0.8f, rClear: false);
					}
				}
			}
			else if (mIsLeftFacing != mLastIsLeftFacing || mCornerAnchorPosition != Vector3Ext.Null)
			{
				float num2 = 0f;
				CameraController cameraController2 = mMotionController.CameraRig as CameraController;
				if (cameraController2 != null && cameraController2.ActiveMotor is YawPitchMotor yawPitchMotor2)
				{
					num2 = yawPitchMotor2.Offset.x;
				}
				if (mCameraAnchor != null)
				{
					num2 = (mIsLeftFacing ? (0f - _CameraOffsetX) : _CameraOffsetX) + num2;
					mCameraAnchor.SetTargetPosition(mMotionController._Transform, new Vector3(num2, 0f, 0f), 5f, 0.8f, rClear: false);
				}
				mLastIsLeftFacing = mIsLeftFacing;
				mCornerAnchorPosition = Vector3Ext.Null;
			}
			if (mArmsMotion != null && !mArmsMotion.IsActive && mLastCurrentForm != mMotionController.CurrentForm)
			{
				mLastCurrentForm = mMotionController.CurrentForm;
				if (mArmsMotion.TestActivate(mMotionController.CurrentForm))
				{
					mMotionController.ActivateMotion(mArmsMotion);
				}
			}
		}

		public virtual void ExitCover(bool rExtrapolatePosition = false, bool rUseCameraRotation = false)
		{
			if (rExtrapolatePosition && mMotionController.CameraRig != null)
			{
				if (mCameraAnchor != null)
				{
					Vector3 position = mCameraAnchor.Transform.position;
					mCameraAnchor.SetTargetPosition(null, position, 3f, 0.8f, rClear: false);
				}
				mMotionController.CameraRig.ExtrapolateAnchorPosition(out var rPosition, out var rRotation);
				if (rUseCameraRotation)
				{
					float angle = mMotionController._Transform.forward.HorizontalAngleTo(mMotionController._CameraTransform.forward, mMotionController._Transform.up);
					rRotation *= Quaternion.AngleAxis(angle, Vector3.up);
				}
				rRotation = Quaternion.AngleAxis(mIsLeftFacing ? 0.5f : (-0.5f), Vector3.up) * rRotation;
				ExitCover(rPosition, rRotation);
			}
			else
			{
				if (mArmsMotion != null && mArmsMotion.IsActive)
				{
					mArmsMotion.Deactivate();
				}
				if (mCameraAnchor != null)
				{
					mCameraAnchor.ClearTarget(3f, 0.8f);
				}
				mStartRotation = mMotionController._Transform.rotation;
				mEndRotation = mStartRotation * Quaternion.AngleAxis(180f + (mIsLeftFacing ? 1f : (-1f)), Vector3.up);
				mMotionController.StartCoroutine(ExitCoverInternal(Vector3.zero, mEndRotation, ExitSpeed, rSmooth: true, rMove: false, rRotate: true));
				mActiveForm = ((_Form >= 0) ? _Form : mMotionController.CurrentForm);
				mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, PHASE_STOP, mActiveForm, (!mIsLeftFacing) ? 1 : 0, rAutoClear: true);
			}
		}

		public virtual void ExitCover(Vector3 rPosition, Quaternion rRotation)
		{
			if (mArmsMotion != null && mArmsMotion.IsActive)
			{
				mArmsMotion.Deactivate();
			}
			mMotionController.StartCoroutine(ExitCoverInternal(rPosition, rRotation, ExitSpeed, rSmooth: true, rMove: true, rRotate: true));
			mActiveForm = ((_Form >= 0) ? _Form : mMotionController.CurrentForm);
			mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, PHASE_STOP, mActiveForm, 0, rAutoClear: true);
		}

		protected IEnumerator ExitCoverInternal(Vector3 rPosition, Quaternion rRotation, float rTime, bool rSmooth, bool rMove, bool rRotate)
		{
			mIsExiting = true;
			if (rTime == 0f)
			{
				if (rMove)
				{
					mMotionController._ActorController.SetPosition(rPosition);
				}
				if (rRotate)
				{
					mMotionController._ActorController.SetRotation(rRotation);
				}
			}
			else
			{
				float lPercent = 0f;
				float lStartTime = Time.time;
				Vector3 lOldPosition = mMotionController._ActorController._Transform.position;
				Quaternion lOldRotation = mMotionController._ActorController._Transform.rotation;
				float lRotationAngle = mMotionController._Transform.forward.HorizontalAngleTo(rRotation.Forward(), mMotionController._Transform.up);
				if (mIsLeftFacing)
				{
					if (lRotationAngle > 0f)
					{
						lRotationAngle = -360f + lRotationAngle;
					}
				}
				else if (lRotationAngle < 0f)
				{
					lRotationAngle = 360f + lRotationAngle;
				}
				while (lPercent < 1f && (rMove || rRotate))
				{
					lPercent = Mathf.Clamp01((Time.time - lStartTime) / rTime);
					if (rSmooth)
					{
						lPercent = NumberHelper.EaseInOutCubic(lPercent);
					}
					if (rMove)
					{
						Vector3 position = Vector3.Lerp(lOldPosition, rPosition, lPercent);
						mMotionController._ActorController.SetPosition(position);
					}
					if (rRotate)
					{
						float angle = Mathf.Lerp(0f, lRotationAngle, lPercent);
						Quaternion rotation = lOldRotation * Quaternion.AngleAxis(angle, Vector3.up);
						mMotionController._ActorController.SetRotation(rotation);
					}
					yield return null;
				}
			}
			if (mCameraAnchor != null)
			{
				mCameraAnchor.Transform.rotation = mMotionController._Transform.rotation;
				mCameraAnchor.ClearTarget(rFollowRoot: true);
			}
			mIsExiting = false;
		}

		protected void SmoothInput()
		{
			MotionState state = mMotionController.State;
			float num = (IsRunActive ? 1f : 0.5f);
			Vector3 vector = state.InputForward;
			if (mMotionController._CameraTransform != null)
			{
				vector = mMotionController._CameraTransform.rotation * vector;
			}
			vector = Quaternion.Inverse(mMotionController._Transform.rotation) * vector;
			float rInputX = Mathf.Clamp(vector.x, 0f - num, num);
			float rInputY = Mathf.Clamp(vector.z, 0f - num, num);
			float rMagnitude = Mathf.Clamp(state.InputMagnitudeTrend.Value, 0f, num);
			InputManagerHelper.ConvertToRadialInput(ref rInputX, ref rInputY, ref rMagnitude);
			mInputX.Add(rInputX);
			mInputY.Add(rInputY);
			mInputMagnitude.Add(rMagnitude);
			mMotionController.State.InputX = mInputX.Average;
			mMotionController.State.InputY = mInputY.Average;
			mMotionController.State.InputMagnitudeTrend.Replace(mInputMagnitude.Average);
		}

		protected void RotateToDirection(Vector3 rForward, float rSpeed, float rDeltaTime, ref Quaternion rRotation)
		{
			Quaternion quaternion = QuaternionExt.FromToRotation(mMotionController._Transform.up, Vector3.up);
			Vector3 rFrom = quaternion * mMotionController._Transform.forward;
			Vector3 rTo = quaternion * rForward;
			float num = NumberHelper.GetHorizontalAngle(rFrom, rTo);
			if (rSpeed > 0f && Mathf.Abs(num) > rSpeed * rDeltaTime)
			{
				num = Mathf.Sign(num) * rSpeed * rDeltaTime;
			}
			rRotation = Quaternion.AngleAxis(num, Vector3.up);
		}

		protected bool RaycastCover(Vector3 rOffset, Vector3 rDirection, bool rUseCircularCast = false)
		{
			bool flag = false;
			mLastIsHighCover = mIsHighCover;
			Vector3 rRayStart = mMotionController._Transform.position + mMotionController._Transform.up * CoverRayHighHeight;
			if (rUseCircularCast)
			{
				flag = RaycastExt.SafeCircularCast(rRayStart, rDirection, mMotionController._Transform.up, out mLastHitInfo, CoverDistance, 30f, CoverLayers, null, mMotionController._Transform);
			}
			else
			{
				flag = RaycastExt.SafeRaycast(rRayStart, rDirection, out mLastHitInfo, CoverDistance, CoverLayers, mMotionController._Transform);
			}
			mIsHighCover = true;
			rRayStart = mMotionController._Transform.position + mMotionController._Transform.up * CoverRayLowHeight;
			flag = ((!rUseCircularCast) ? RaycastExt.SafeRaycast(rRayStart, rDirection, out var rHitInfo, CoverDistance, CoverLayers, mMotionController._Transform) : RaycastExt.SafeCircularCast(rRayStart, rDirection, mMotionController._Transform.up, out rHitInfo, CoverDistance, 30f, CoverLayers, null, mMotionController._Transform));
			if (flag && (mLastHitInfo.distance == 0f || rHitInfo.distance < mLastHitInfo.distance))
			{
				mIsHighCover = false;
				mLastHitInfo = rHitInfo;
			}
			if (mLastHitInfo.distance > 0f)
			{
				return true;
			}
			mLastHitInfo = RaycastExt.EmptyHitInfo;
			return false;
		}

		protected float RaycastCorner(bool mIsFacingLeft, float rViewDistance)
		{
			mCornerDistance = 0f;
			Vector3 rRayStart = mMotionController._Transform.position + mMotionController._Transform.up * CoverRayLowHeight;
			Vector3 rRayDirection = (mIsFacingLeft ? (-mMotionController._Transform.right) : mMotionController._Transform.right);
			if (RaycastExt.SafeRaycast(rRayStart, rRayDirection, CoverDistance * 1f, CoverLayers, mMotionController._Transform))
			{
				return 0f;
			}
			Vector3 rRayStart2 = mMotionController._Transform.position + mMotionController._Transform.up * CoverRayLowHeight + mMotionController._Transform.right * (mIsFacingLeft ? (0f - rViewDistance) : rViewDistance);
			rRayDirection = -mMotionController._Transform.forward;
			if (RaycastExt.SafeRaycast(rRayStart2, rRayDirection, CoverDistance * 1f, CoverLayers, mMotionController._Transform))
			{
				return 0f;
			}
			float num = 0.05f;
			for (float num2 = 0f; num2 <= CoverDistance * 1f; num2 += num)
			{
				if (!RaycastExt.SafeRaycast(mMotionController._Transform.position + mMotionController._Transform.up * CoverRayLowHeight + mMotionController._Transform.right * (mIsFacingLeft ? (0f - num2) : num2), rRayDirection, CoverDistance * 1f, CoverLayers, mMotionController._Transform))
				{
					mCornerDistance = (mIsFacingLeft ? (-1f) : 1f) * Mathf.Max(num2 - num * 0.5f, 0f);
					_ = mMotionController._Transform.position + mMotionController._Transform.up * CoverRayLowHeight + mMotionController._Transform.right * mCornerDistance;
					return Mathf.Max(num2 - num, 0f);
				}
			}
			return 0f;
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_Start)
			{
				return true;
			}
			if (rStateID == STATE_IdleToCoverWalkIdle)
			{
				return true;
			}
			if (rStateID == STATE_CoverWalkLeftIdle)
			{
				return true;
			}
			if (rStateID == STATE_CoverWalkRightIdle)
			{
				return true;
			}
			if (rStateID == STATE_IdleToCoverSneakIdle)
			{
				return true;
			}
			if (rStateID == STATE_CoverSneakLeftIdle)
			{
				return true;
			}
			if (rStateID == STATE_CoverSneakRightIdle)
			{
				return true;
			}
			if (rStateID == STATE_CoverWalkLeft)
			{
				return true;
			}
			if (rStateID == STATE_CoverWalkRight)
			{
				return true;
			}
			if (rStateID == STATE_CoverSneakLeft)
			{
				return true;
			}
			if (rStateID == STATE_CoverSneakRight)
			{
				return true;
			}
			if (rStateID == STATE_CoverWalkToIdleLeft)
			{
				return true;
			}
			if (rStateID == STATE_CoverWalkToIdleRight)
			{
				return true;
			}
			if (rStateID == STATE_CoverSneakToIdleLeft)
			{
				return true;
			}
			if (rStateID == STATE_CoverSneakToIdleRight)
			{
				return true;
			}
			if (rStateID == STATE_IdlePoseExit)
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
				if (rStateID == STATE_IdleToCoverWalkIdle)
				{
					return true;
				}
				if (rStateID == STATE_CoverWalkLeftIdle)
				{
					return true;
				}
				if (rStateID == STATE_CoverWalkRightIdle)
				{
					return true;
				}
				if (rStateID == STATE_IdleToCoverSneakIdle)
				{
					return true;
				}
				if (rStateID == STATE_CoverSneakLeftIdle)
				{
					return true;
				}
				if (rStateID == STATE_CoverSneakRightIdle)
				{
					return true;
				}
				if (rStateID == STATE_CoverWalkLeft)
				{
					return true;
				}
				if (rStateID == STATE_CoverWalkRight)
				{
					return true;
				}
				if (rStateID == STATE_CoverSneakLeft)
				{
					return true;
				}
				if (rStateID == STATE_CoverSneakRight)
				{
					return true;
				}
				if (rStateID == STATE_CoverWalkToIdleLeft)
				{
					return true;
				}
				if (rStateID == STATE_CoverWalkToIdleRight)
				{
					return true;
				}
				if (rStateID == STATE_CoverSneakToIdleLeft)
				{
					return true;
				}
				if (rStateID == STATE_CoverSneakToIdleRight)
				{
					return true;
				}
				if (rStateID == STATE_IdlePoseExit)
				{
					return true;
				}
			}
			if (rTransitionID == TRANS_AnyState_IdleToCoverWalkIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleToCoverWalkIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_IdleToCoverSneakIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_IdleToCoverSneakIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_CoverWalkLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_CoverWalkLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_CoverWalkRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_CoverWalkRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_CoverSneakLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_CoverSneakLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_CoverSneakRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_CoverSneakRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToCoverWalkIdle_CoverWalkLeftIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToCoverWalkIdle_CoverWalkLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToCoverWalkIdle_CoverWalkRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToCoverWalkIdle_CoverWalkRightIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverWalkLeftIdle_CoverWalkRightIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverWalkLeftIdle_CoverWalkLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverWalkLeftIdle_CoverWalkToIdleLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverWalkRightIdle_CoverWalkLeftIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverWalkRightIdle_CoverWalkRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverWalkRightIdle_CoverWalkToIdleRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToCoverSneakIdle_CoverSneakLeftIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToCoverSneakIdle_CoverSneakLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToCoverSneakIdle_CoverSneakRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_IdleToCoverSneakIdle_CoverSneakRightIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverSneakLeftIdle_CoverSneakRightIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverSneakLeftIdle_CoverSneakLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverSneakLeftIdle_CoverSneakToIdleLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverSneakRightIdle_CoverSneakLeftIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverSneakRightIdle_CoverSneakRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverSneakRightIdle_CoverSneakToIdleRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverWalkLeft_CoverWalkRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverWalkLeft_CoverWalkLeftIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverWalkRight_CoverWalkLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverWalkRight_CoverWalkRightIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverSneakLeft_CoverSneakRight)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverSneakLeft_CoverSneakLeftIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverSneakRight_CoverSneakLeft)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverSneakRight_CoverSneakRightIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverWalkToIdleLeft_IdlePoseExit)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverWalkToIdleRight_IdlePoseExit)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverSneakToIdleLeft_IdlePoseExit)
			{
				return true;
			}
			if (rTransitionID == TRANS_CoverSneakToIdleRight_IdlePoseExit)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			string layerName = mMotionController.Animator.GetLayerName(mMotionLayer._AnimatorLayerIndex);
			TRANS_AnyState_IdleToCoverWalkIdle = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".BasicCoverStrafe-SM.IdleToCoverWalkIdle");
			TRANS_EntryState_IdleToCoverWalkIdle = mMotionController.AddAnimatorName("Entry -> " + layerName + ".BasicCoverStrafe-SM.IdleToCoverWalkIdle");
			TRANS_AnyState_IdleToCoverSneakIdle = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".BasicCoverStrafe-SM.IdleToCoverSneakIdle");
			TRANS_EntryState_IdleToCoverSneakIdle = mMotionController.AddAnimatorName("Entry -> " + layerName + ".BasicCoverStrafe-SM.IdleToCoverSneakIdle");
			TRANS_AnyState_CoverWalkLeft = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkLeft");
			TRANS_EntryState_CoverWalkLeft = mMotionController.AddAnimatorName("Entry -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkLeft");
			TRANS_AnyState_CoverWalkRight = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkRight");
			TRANS_EntryState_CoverWalkRight = mMotionController.AddAnimatorName("Entry -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkRight");
			TRANS_AnyState_CoverSneakLeft = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakLeft");
			TRANS_EntryState_CoverSneakLeft = mMotionController.AddAnimatorName("Entry -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakLeft");
			TRANS_AnyState_CoverSneakRight = mMotionController.AddAnimatorName("AnyState -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakRight");
			TRANS_EntryState_CoverSneakRight = mMotionController.AddAnimatorName("Entry -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakRight");
			STATE_Start = mMotionController.AddAnimatorName(layerName + ".Start");
			STATE_IdleToCoverWalkIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.IdleToCoverWalkIdle");
			TRANS_IdleToCoverWalkIdle_CoverWalkLeftIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.IdleToCoverWalkIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkLeftIdle");
			TRANS_IdleToCoverWalkIdle_CoverWalkLeft = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.IdleToCoverWalkIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkLeft");
			TRANS_IdleToCoverWalkIdle_CoverWalkRight = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.IdleToCoverWalkIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkRight");
			TRANS_IdleToCoverWalkIdle_CoverWalkRightIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.IdleToCoverWalkIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkRightIdle");
			STATE_CoverWalkLeftIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkLeftIdle");
			TRANS_CoverWalkLeftIdle_CoverWalkRightIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkLeftIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkRightIdle");
			TRANS_CoverWalkLeftIdle_CoverWalkLeft = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkLeftIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkLeft");
			TRANS_CoverWalkLeftIdle_CoverWalkToIdleLeft = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkLeftIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkToIdleLeft");
			STATE_CoverWalkRightIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkRightIdle");
			TRANS_CoverWalkRightIdle_CoverWalkLeftIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkRightIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkLeftIdle");
			TRANS_CoverWalkRightIdle_CoverWalkRight = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkRightIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkRight");
			TRANS_CoverWalkRightIdle_CoverWalkToIdleRight = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkRightIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkToIdleRight");
			STATE_IdleToCoverSneakIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.IdleToCoverSneakIdle");
			TRANS_IdleToCoverSneakIdle_CoverSneakLeftIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.IdleToCoverSneakIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakLeftIdle");
			TRANS_IdleToCoverSneakIdle_CoverSneakLeft = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.IdleToCoverSneakIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakLeft");
			TRANS_IdleToCoverSneakIdle_CoverSneakRight = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.IdleToCoverSneakIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakRight");
			TRANS_IdleToCoverSneakIdle_CoverSneakRightIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.IdleToCoverSneakIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakRightIdle");
			STATE_CoverSneakLeftIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakLeftIdle");
			TRANS_CoverSneakLeftIdle_CoverSneakRightIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakLeftIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakRightIdle");
			TRANS_CoverSneakLeftIdle_CoverSneakLeft = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakLeftIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakLeft");
			TRANS_CoverSneakLeftIdle_CoverSneakToIdleLeft = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakLeftIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakToIdleLeft");
			STATE_CoverSneakRightIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakRightIdle");
			TRANS_CoverSneakRightIdle_CoverSneakLeftIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakRightIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakLeftIdle");
			TRANS_CoverSneakRightIdle_CoverSneakRight = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakRightIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakRight");
			TRANS_CoverSneakRightIdle_CoverSneakToIdleRight = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakRightIdle -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakToIdleRight");
			STATE_CoverWalkLeft = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkLeft");
			TRANS_CoverWalkLeft_CoverWalkRight = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkLeft -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkRight");
			TRANS_CoverWalkLeft_CoverWalkLeftIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkLeft -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkLeftIdle");
			STATE_CoverWalkRight = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkRight");
			TRANS_CoverWalkRight_CoverWalkLeft = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkRight -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkLeft");
			TRANS_CoverWalkRight_CoverWalkRightIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkRight -> " + layerName + ".BasicCoverStrafe-SM.CoverWalkRightIdle");
			STATE_CoverSneakLeft = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakLeft");
			TRANS_CoverSneakLeft_CoverSneakRight = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakLeft -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakRight");
			TRANS_CoverSneakLeft_CoverSneakLeftIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakLeft -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakLeftIdle");
			STATE_CoverSneakRight = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakRight");
			TRANS_CoverSneakRight_CoverSneakLeft = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakRight -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakLeft");
			TRANS_CoverSneakRight_CoverSneakRightIdle = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakRight -> " + layerName + ".BasicCoverStrafe-SM.CoverSneakRightIdle");
			STATE_CoverWalkToIdleLeft = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkToIdleLeft");
			TRANS_CoverWalkToIdleLeft_IdlePoseExit = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkToIdleLeft -> " + layerName + ".BasicCoverStrafe-SM.IdlePoseExit");
			STATE_CoverWalkToIdleRight = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkToIdleRight");
			TRANS_CoverWalkToIdleRight_IdlePoseExit = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverWalkToIdleRight -> " + layerName + ".BasicCoverStrafe-SM.IdlePoseExit");
			STATE_CoverSneakToIdleLeft = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakToIdleLeft");
			TRANS_CoverSneakToIdleLeft_IdlePoseExit = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakToIdleLeft -> " + layerName + ".BasicCoverStrafe-SM.IdlePoseExit");
			STATE_CoverSneakToIdleRight = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakToIdleRight");
			TRANS_CoverSneakToIdleRight_IdlePoseExit = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.CoverSneakToIdleRight -> " + layerName + ".BasicCoverStrafe-SM.IdlePoseExit");
			STATE_IdlePoseExit = mMotionController.AddAnimatorName(layerName + ".BasicCoverStrafe-SM.IdlePoseExit");
		}
	}
}
