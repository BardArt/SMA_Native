using System;
using UnityEngine;
using com.ootii.Actors.Navigation;
using com.ootii.Cameras;
using com.ootii.Geometry;
using com.ootii.Messages;

namespace com.ootii.Actors.AnimationControllers
{
	[MotionName("Jump")]
	[MotionDescription("A physics based multi-part jump that allows the player to launch into the air and recover into the idle pose or a run. The jump is created so the avatar can jump as high as mass, gravity, and impulse allow.")]
	public class Jump : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 251;

		public const int PHASE_START_FALL = 250;

		public const int PHASE_LAUNCH = 201;

		public const int PHASE_RISE = 202;

		public const int PHASE_RISE_TO_TOP = 203;

		public const int PHASE_TOP = 204;

		public const int PHASE_TOP_TO_FALL = 205;

		public const int PHASE_FALL = 206;

		public const int PHASE_LAND = 207;

		public const int PHASE_RECOVER_TO_IDLE = 208;

		public const int PHASE_RECOVER_TO_MOVE = 209;

		public const int PHASE_RUN = 210;

		public const int PHASE_WALK = 211;

		protected float _Impulse = 10f;

		public bool _ConvertToHipBase;

		public string _HipBoneName = "";

		public bool _IsMomentumEnabled = true;

		public bool _IsControlEnabled = true;

		public float _ControlSpeed = 2f;

		public float _RequiredOverheadDistance;

		public float _MaxJumpTime = 5f;

		protected Vector3 mLaunchVelocityOverride = Vector3.zero;

		public bool _RotateWithCamera;

		public string _RotateWithCameraAlias = "ActivateRotation";

		public float _RotationToCameraSpeed = 360f;

		protected Vector3 mLaunchForward = Vector3.zero;

		protected Vector3 mLaunchVelocity = Vector3.zero;

		protected Transform mHipBone;

		protected float mLastHipDistance;

		protected bool mIsImpulseApplied;

		protected IWalkRunMotion mWalkRunMotion;

		protected bool mRotateWithCamera;

		protected bool mLinkRotation;

		public static int TRANS_EntryState_JumpRise = -1;

		public static int TRANS_AnyState_JumpRise = -1;

		public static int TRANS_EntryState_JumpFallPose = -1;

		public static int TRANS_AnyState_JumpFallPose = -1;

		public static int STATE_JumpRise = -1;

		public static int TRANS_JumpRise_JumpRiseToTop = -1;

		public static int TRANS_JumpRise_JumpRisePose = -1;

		public static int STATE_JumpLand = -1;

		public static int TRANS_JumpLand_JumpRecoverRun = -1;

		public static int TRANS_JumpLand_JumpRecoverIdle = -1;

		public static int STATE_JumpRisePose = -1;

		public static int TRANS_JumpRisePose_JumpRiseToTop = -1;

		public static int STATE_JumpFallPose = -1;

		public static int TRANS_JumpFallPose_JumpLand = -1;

		public static int STATE_JumpTopToFall = -1;

		public static int TRANS_JumpTopToFall_JumpLand = -1;

		public static int TRANS_JumpTopToFall_JumpFallPose = -1;

		public static int TRANS_JumpTopToFall_JumpRecoverIdle = -1;

		public static int TRANS_JumpTopToFall_JumpRecoverRun = -1;

		public static int STATE_JumpRiseToTop = -1;

		public static int TRANS_JumpRiseToTop_JumpTopToFall = -1;

		public static int TRANS_JumpRiseToTop_JumpTopPose = -1;

		public static int TRANS_JumpRiseToTop_JumpRecoverIdle = -1;

		public static int TRANS_JumpRiseToTop_JumpRecoverRun = -1;

		public static int STATE_JumpTopPose = -1;

		public static int TRANS_JumpTopPose_JumpTopToFall = -1;

		public static int TRANS_JumpTopPose_JumpRecoverIdle = -1;

		public static int STATE_JumpRecoverIdle = -1;

		public static int TRANS_JumpRecoverIdle_IdlePose = -1;

		public static int STATE_JumpRecoverRun = -1;

		public static int STATE_IdlePose = -1;

		public float Impulse
		{
			get
			{
				return _Impulse;
			}
			set
			{
				_Impulse = value;
			}
		}

		public bool ConvertToHipBase
		{
			get
			{
				return _ConvertToHipBase;
			}
			set
			{
				_ConvertToHipBase = value;
			}
		}

		public string HipBoneName
		{
			get
			{
				return _HipBoneName;
			}
			set
			{
				_HipBoneName = value;
				if (mMotionController != null)
				{
					mHipBone = mMotionController.gameObject.transform.Find(_HipBoneName);
				}
			}
		}

		public bool IsMomentumEnabled
		{
			get
			{
				return _IsMomentumEnabled;
			}
			set
			{
				_IsMomentumEnabled = value;
			}
		}

		public bool IsControlEnabled
		{
			get
			{
				return _IsControlEnabled;
			}
			set
			{
				_IsControlEnabled = value;
			}
		}

		public float ControlSpeed
		{
			get
			{
				return _ControlSpeed;
			}
			set
			{
				_ControlSpeed = value;
			}
		}

		public float RequiredOverheadDistance
		{
			get
			{
				return _RequiredOverheadDistance;
			}
			set
			{
				_RequiredOverheadDistance = value;
			}
		}

		public float MaxJumpTime
		{
			get
			{
				return _MaxJumpTime;
			}
			set
			{
				_MaxJumpTime = value;
			}
		}

		public Vector3 LaunchVelocityOverride
		{
			get
			{
				return mLaunchVelocityOverride;
			}
			set
			{
				mLaunchVelocityOverride = value;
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
				if (mMotionController != null && mMotionController.CameraRig is BaseCameraRig)
				{
					BaseCameraRig obj = (BaseCameraRig)mMotionController.CameraRig;
					obj.OnPostLateUpdate = (CameraUpdateEvent)Delegate.Remove(obj.OnPostLateUpdate, new CameraUpdateEvent(OnCameraUpdated));
					if (_RotateWithCamera)
					{
						BaseCameraRig obj2 = (BaseCameraRig)mMotionController.CameraRig;
						obj2.OnPostLateUpdate = (CameraUpdateEvent)Delegate.Combine(obj2.OnPostLateUpdate, new CameraUpdateEvent(OnCameraUpdated));
					}
				}
			}
		}

		public string RotateWithCameraAlias
		{
			get
			{
				return _RotateWithCameraAlias;
			}
			set
			{
				_RotateWithCameraAlias = value;
			}
		}

		public float RotationToCameraSpeed
		{
			get
			{
				return _RotationToCameraSpeed;
			}
			set
			{
				_RotationToCameraSpeed = value;
			}
		}

		protected bool IsInMidJumpState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				if (animatorStateID == STATE_JumpRise)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpRisePose)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpRiseToTop)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpTopPose)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpTopToFall)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpFallPose)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpLand)
				{
					return true;
				}
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				if (animatorTransitionID == TRANS_EntryState_JumpRise)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_JumpRise)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_JumpFallPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_JumpFallPose)
				{
					return true;
				}
				return false;
			}
		}

		protected bool IsInLandedState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				if (animatorStateID == STATE_JumpRecoverRun)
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

		public override bool IsInMotionState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				if (animatorStateID == STATE_JumpRise)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpLand)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpRisePose)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpFallPose)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpTopToFall)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpRiseToTop)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpTopPose)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpRecoverIdle)
				{
					return true;
				}
				if (animatorStateID == STATE_JumpRecoverRun)
				{
					return true;
				}
				if (animatorStateID == STATE_IdlePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_JumpRise)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_JumpRise)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_EntryState_JumpFallPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_AnyState_JumpFallPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpRise_JumpRiseToTop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpRise_JumpRisePose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpLand_JumpRecoverRun)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpLand_JumpRecoverIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpRisePose_JumpRiseToTop)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpFallPose_JumpLand)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpTopToFall_JumpLand)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpTopToFall_JumpFallPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpTopToFall_JumpRecoverIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpTopToFall_JumpRecoverRun)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpRiseToTop_JumpTopToFall)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpRiseToTop_JumpTopPose)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpRiseToTop_JumpRecoverIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpRiseToTop_JumpRecoverRun)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpTopPose_JumpTopToFall)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpTopPose_JumpRecoverIdle)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_JumpRecoverIdle_IdlePose)
				{
					return true;
				}
				return false;
			}
		}

		public Jump()
		{
			_Form = -1;
			_Priority = 15f;
			_ActionAlias = "Jump";
			mIsStartable = true;
		}

		public Jump(MotionController rController)
			: base(rController)
		{
			_Form = -1;
			_Priority = 15f;
			_ActionAlias = "Jump";
			mIsStartable = true;
		}

		public override void Initialize()
		{
			if (mMotionController != null && mWalkRunMotion == null)
			{
				mWalkRunMotion = mMotionController.GetMotionInterface<IWalkRunMotion>();
			}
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
			if (_Form >= 0 && mMotionController.CurrentForm != _Form)
			{
				return false;
			}
			if (mActorController.UseTransformPosition)
			{
				if (!mActorController.IsGrounded && Vector3.Dot(Vector3.Project(mActorController.State.Velocity, mActorController._Transform.up), mActorController._Transform.up) > 0f && (mMotionLayer.ActiveMotion == null || mMotionLayer.ActiveMotion.Category != 5))
				{
					return true;
				}
				return false;
			}
			if (!mActorController.IsGrounded)
			{
				return false;
			}
			if (mMotionController._InputSource == null)
			{
				return false;
			}
			if (mMotionController._InputSource.IsJustPressed(_ActionAlias))
			{
				if (_RequiredOverheadDistance > 0f && RaycastExt.SafeRaycast(mActorController._Transform.position, mActorController._Transform.up, _RequiredOverheadDistance, mActorController._CollisionLayers, mActorController._Transform))
				{
					return false;
				}
				if (IsInLandedState || !IsInMotionState)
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
			if (_MaxJumpTime > 0f && mMotionLayer.ActiveMotionDuration > _MaxJumpTime)
			{
				return false;
			}
			if (mIsAnimatorActive && !IsInMotionState && mMotionLayer._AnimatorTransitionID == 0)
			{
				return false;
			}
			if (_RequiredOverheadDistance > 0f && RaycastExt.SafeRaycast(mMotionController.transform.position, Vector3.up, _RequiredOverheadDistance))
			{
				return false;
			}
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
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
					mHipBone = mActorController._Transform.Find(_HipBoneName);
				}
				if (mHipBone == null)
				{
					Animator animator = mMotionController.Animator;
					if (animator != null)
					{
						mHipBone = animator.GetBoneTransform(HumanBodyBones.Hips);
						if (mHipBone != null)
						{
							_HipBoneName = mHipBone.name;
						}
					}
				}
			}
			mLastHipDistance = 0f;
			mIsImpulseApplied = false;
			mLaunchForward = mActorController._Transform.forward;
			mLaunchVelocity = ((mLaunchVelocityOverride.sqrMagnitude > 0f) ? mLaunchVelocityOverride : mActorController.State.Velocity);
			mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 251, rAutoClear: true);
			if (_RotateWithCamera && mMotionController.CameraRig is BaseCameraRig)
			{
				BaseCameraRig obj = (BaseCameraRig)mMotionController.CameraRig;
				obj.OnPostLateUpdate = (CameraUpdateEvent)Delegate.Remove(obj.OnPostLateUpdate, new CameraUpdateEvent(OnCameraUpdated));
				BaseCameraRig obj2 = (BaseCameraRig)mMotionController.CameraRig;
				obj2.OnPostLateUpdate = (CameraUpdateEvent)Delegate.Combine(obj2.OnPostLateUpdate, new CameraUpdateEvent(OnCameraUpdated));
			}
			return base.Activate(rPrevMotion);
		}

		public override void Deactivate()
		{
			mLaunchVelocityOverride = Vector3.zero;
			if (mMotionController.CameraRig is BaseCameraRig)
			{
				BaseCameraRig obj = (BaseCameraRig)mMotionController.CameraRig;
				obj.OnPostLateUpdate = (CameraUpdateEvent)Delegate.Remove(obj.OnPostLateUpdate, new CameraUpdateEvent(OnCameraUpdated));
			}
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rVelocityDelta, ref Quaternion rRotationDelta)
		{
			rRotationDelta = Quaternion.identity;
			if (!IsInLandedState)
			{
				rVelocityDelta = Vector3.zero;
			}
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			mMovement = Vector3.zero;
			bool rAllowSlide = false;
			float num = 0f;
			if (rUpdateIndex != 1)
			{
				return;
			}
			MotionState state = mMotionController.State;
			int animatorStateID = mMotionLayer._AnimatorStateID;
			float animatorStateNormalizedTime = mMotionLayer._AnimatorStateNormalizedTime;
			int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
			float animatorTransitionNormalizedTime = mMotionLayer._AnimatorTransitionNormalizedTime;
			Quaternion quaternion = QuaternionExt.FromToRotation(mActorController._Transform.up, Vector3.up);
			Vector3 vector = mActorController.State.Velocity;
			if (Time.deltaTime > Time.fixedDeltaTime)
			{
				vector = mActorController.State.Velocity * Time.deltaTime / Time.fixedDeltaTime;
			}
			vector = quaternion * vector;
			if (_ConvertToHipBase && mHipBone != null)
			{
				float y = (-mHipBone.InverseTransformPoint(mActorController._Transform.position)).y;
				num = 0f - (y - mLastHipDistance);
				mLastHipDistance = y;
			}
			if (animatorTransitionID == TRANS_EntryState_JumpRise)
			{
				if (!mIsImpulseApplied && animatorTransitionNormalizedTime > 0.5f)
				{
					mIsImpulseApplied = true;
					mActorController.AddImpulse(mActorController._Transform.up * _Impulse);
				}
			}
			else if (animatorStateID == STATE_JumpRise)
			{
				if (!mIsImpulseApplied)
				{
					mIsImpulseApplied = true;
					mActorController.AddImpulse(mActorController._Transform.up * _Impulse);
				}
				else if (vector.y < 1.5f)
				{
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 203);
				}
			}
			else if (animatorStateID == STATE_JumpRisePose)
			{
				if (vector.y < 2.5f)
				{
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 203);
				}
				mMovement = mActorController._Transform.up * num;
			}
			else if (animatorStateID == STATE_JumpRiseToTop)
			{
				if (vector.y < -1.5f)
				{
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 205);
				}
				mMovement = mActorController._Transform.up * num;
			}
			else if (animatorStateID == STATE_JumpTopPose)
			{
				if (mActorController.State.GroundSurfaceDistance < 0.5f)
				{
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 208);
				}
				else if (vector.y < -0.25f)
				{
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 205);
				}
				else
				{
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 204);
				}
				mMovement = mActorController._Transform.up * num;
			}
			else if (animatorStateID == STATE_JumpTopToFall)
			{
				if (mActorController.State.GroundSurfaceDistance < 0.15f)
				{
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 208);
				}
				else if (mActorController.State.GroundSurfaceDistance < 0.35f)
				{
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 207);
				}
				mMovement = mActorController._Transform.up * num;
			}
			else if (animatorStateID == STATE_JumpFallPose)
			{
				if (mActorController.State.GroundSurfaceDistance < 0.35f)
				{
					mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 207);
				}
				mMovement = mActorController._Transform.up * num;
			}
			else if (animatorStateID == STATE_JumpLand)
			{
				if (mActorController.State.IsGrounded)
				{
					if (state.InputMagnitudeTrend.Value < 0.03f)
					{
						mLaunchVelocity = Vector3.zero;
						mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 208);
					}
					else if (mWalkRunMotion != null && mWalkRunMotion.IsEnabled && mWalkRunMotion.IsRunActive)
					{
						if (Mathf.Abs(state.InputFromAvatarAngle) > 140f)
						{
							mLaunchVelocity = Vector3.zero;
						}
						mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 209);
					}
					else
					{
						mMotionController.SetAnimatorMotionPhase(mMotionLayer._AnimatorLayerIndex, 208);
					}
				}
				else
				{
					mMovement = mActorController._Transform.up * num;
				}
			}
			else if (animatorStateID == STATE_JumpRecoverIdle)
			{
				mIsStartable = true;
				if (state.InputMagnitudeTrend.Value >= 0.1f && Mathf.Abs(state.InputFromAvatarAngle) < 20f)
				{
					rAllowSlide = true;
					if (animatorStateNormalizedTime > 0.3f && mWalkRunMotion != null && mWalkRunMotion.IsEnabled)
					{
						mWalkRunMotion.StartInRun = mWalkRunMotion.IsRunActive;
						mWalkRunMotion.StartInWalk = !mWalkRunMotion.StartInRun;
						mMotionController.ActivateMotion(mWalkRunMotion as MotionControllerMotion);
					}
				}
			}
			else if (animatorStateID == STATE_JumpRecoverRun)
			{
				mLaunchVelocity = Vector3.zero;
				if (mWalkRunMotion != null && mWalkRunMotion.IsEnabled)
				{
					rAllowSlide = true;
					if (animatorStateNormalizedTime > 0.2f)
					{
						mWalkRunMotion.StartInRun = mWalkRunMotion.IsRunActive;
						mWalkRunMotion.StartInWalk = !mWalkRunMotion.StartInRun;
						mMotionController.ActivateMotion(mWalkRunMotion as MotionControllerMotion);
					}
				}
				else
				{
					Deactivate();
				}
			}
			else if (animatorStateID == STATE_IdlePose && mAge > 0.05f)
			{
				Deactivate();
			}
			mRotateWithCamera = false;
			if (_RotateWithCamera && mMotionController._CameraTransform != null && (_RotateWithCameraAlias.Length == 0 || mMotionController._InputSource.IsPressed(_RotateWithCameraAlias)))
			{
				mRotateWithCamera = true;
			}
			if (mRotateWithCamera && !(mMotionController.CameraRig is BaseCameraRig))
			{
				OnCameraUpdated(rDeltaTime, rUpdateIndex, null);
			}
			mMotionController.State = state;
			mVelocity = DetermineVelocity(rAllowSlide);
		}

		public override void OnMessageReceived(IMessage rMessage)
		{
			if (rMessage != null && rMessage is NavigationMessage && rMessage.ID == NavigationMessage.MSG_NAVIGATE_JUMP && !mIsActive && mMotionController.IsGrounded && mActorController.State.Velocity.magnitude < 5f)
			{
				rMessage.Recipient = this;
				rMessage.IsHandled = true;
				mMotionController.ActivateMotion(this);
			}
		}

		protected Vector3 DetermineVelocity(bool rAllowSlide)
		{
			Vector3 result = Vector3.zero;
			int animatorStateID = mMotionLayer._AnimatorStateID;
			if (mActorController.State.IsColliding)
			{
				return result;
			}
			if ((animatorStateID != STATE_JumpRecoverIdle || rAllowSlide) && (animatorStateID != STATE_JumpRecoverRun || rAllowSlide) && IsInMotionState)
			{
				MotionState state = mMotionController.State;
				Vector3 vector = mLaunchVelocity;
				float a = (_IsMomentumEnabled ? vector.magnitude : 0f);
				float b = (_IsControlEnabled ? (_ControlSpeed * state.InputMagnitudeTrend.Value) : 0f);
				float num = Mathf.Max(a, b);
				if (_IsControlEnabled)
				{
					Vector3 forward = mActorController._Transform.forward;
					if (mMotionController._InputSource != null && mMotionController._InputSource.IsEnabled && mMotionController._CameraTransform != null)
					{
						forward = mMotionController._CameraTransform.forward;
					}
					Vector3 vector2 = Quaternion.LookRotation(forward, mActorController._Transform.up) * state.InputForward;
					result += vector2 * num;
				}
				if (_IsMomentumEnabled)
				{
					result += vector;
				}
				if (result.magnitude > num)
				{
					result = result.normalized * num;
				}
			}
			return result;
		}

		private void OnCameraUpdated(float rDeltaTime, int rUpdateIndex, BaseCameraRig rCamera)
		{
			if (mRotateWithCamera && !(mMotionController._CameraTransform == null))
			{
				float num = mMotionController._Transform.forward.HorizontalAngleTo(mMotionController._CameraTransform.forward, mMotionController._Transform.up);
				if (!mLinkRotation && Mathf.Abs(num) <= _RotationToCameraSpeed * rDeltaTime)
				{
					mLinkRotation = true;
				}
				if (!mLinkRotation)
				{
					float b = Mathf.Abs(num);
					num = Mathf.Sign(num) * Mathf.Min(_RotationToCameraSpeed * rDeltaTime, b);
				}
				Quaternion quaternion = Quaternion.AngleAxis(num, Vector3.up);
				mActorController.Yaw *= quaternion;
				mActorController._Transform.rotation = mActorController.Tilt * mActorController.Yaw;
			}
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_JumpRise)
			{
				return true;
			}
			if (rStateID == STATE_JumpLand)
			{
				return true;
			}
			if (rStateID == STATE_JumpRisePose)
			{
				return true;
			}
			if (rStateID == STATE_JumpFallPose)
			{
				return true;
			}
			if (rStateID == STATE_JumpTopToFall)
			{
				return true;
			}
			if (rStateID == STATE_JumpRiseToTop)
			{
				return true;
			}
			if (rStateID == STATE_JumpTopPose)
			{
				return true;
			}
			if (rStateID == STATE_JumpRecoverIdle)
			{
				return true;
			}
			if (rStateID == STATE_JumpRecoverRun)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			return false;
		}

		public override bool IsMotionState(int rStateID, int rTransitionID)
		{
			if (rStateID == STATE_JumpRise)
			{
				return true;
			}
			if (rStateID == STATE_JumpLand)
			{
				return true;
			}
			if (rStateID == STATE_JumpRisePose)
			{
				return true;
			}
			if (rStateID == STATE_JumpFallPose)
			{
				return true;
			}
			if (rStateID == STATE_JumpTopToFall)
			{
				return true;
			}
			if (rStateID == STATE_JumpRiseToTop)
			{
				return true;
			}
			if (rStateID == STATE_JumpTopPose)
			{
				return true;
			}
			if (rStateID == STATE_JumpRecoverIdle)
			{
				return true;
			}
			if (rStateID == STATE_JumpRecoverRun)
			{
				return true;
			}
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_JumpRise)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_JumpRise)
			{
				return true;
			}
			if (rTransitionID == TRANS_EntryState_JumpFallPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_AnyState_JumpFallPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpRise_JumpRiseToTop)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpRise_JumpRisePose)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpLand_JumpRecoverRun)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpLand_JumpRecoverIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpRisePose_JumpRiseToTop)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpFallPose_JumpLand)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpTopToFall_JumpLand)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpTopToFall_JumpFallPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpTopToFall_JumpRecoverIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpTopToFall_JumpRecoverRun)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpRiseToTop_JumpTopToFall)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpRiseToTop_JumpTopPose)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpRiseToTop_JumpRecoverIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpRiseToTop_JumpRecoverRun)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpTopPose_JumpTopToFall)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpTopPose_JumpRecoverIdle)
			{
				return true;
			}
			if (rTransitionID == TRANS_JumpRecoverIdle_IdlePose)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_JumpRise = mMotionController.AddAnimatorName("Entry -> Base Layer.Jump-SM.JumpRise");
			TRANS_AnyState_JumpRise = mMotionController.AddAnimatorName("AnyState -> Base Layer.Jump-SM.JumpRise");
			TRANS_EntryState_JumpFallPose = mMotionController.AddAnimatorName("Entry -> Base Layer.Jump-SM.JumpFallPose");
			TRANS_AnyState_JumpFallPose = mMotionController.AddAnimatorName("AnyState -> Base Layer.Jump-SM.JumpFallPose");
			STATE_JumpRise = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpRise");
			TRANS_JumpRise_JumpRiseToTop = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpRise -> Base Layer.Jump-SM.JumpRiseToTop");
			TRANS_JumpRise_JumpRisePose = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpRise -> Base Layer.Jump-SM.JumpRisePose");
			STATE_JumpLand = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpLand");
			TRANS_JumpLand_JumpRecoverRun = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpLand -> Base Layer.Jump-SM.JumpRecoverRun");
			TRANS_JumpLand_JumpRecoverIdle = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpLand -> Base Layer.Jump-SM.JumpRecoverIdle");
			STATE_JumpRisePose = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpRisePose");
			TRANS_JumpRisePose_JumpRiseToTop = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpRisePose -> Base Layer.Jump-SM.JumpRiseToTop");
			STATE_JumpFallPose = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpFallPose");
			TRANS_JumpFallPose_JumpLand = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpFallPose -> Base Layer.Jump-SM.JumpLand");
			STATE_JumpTopToFall = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpTopToFall");
			TRANS_JumpTopToFall_JumpLand = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpTopToFall -> Base Layer.Jump-SM.JumpLand");
			TRANS_JumpTopToFall_JumpFallPose = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpTopToFall -> Base Layer.Jump-SM.JumpFallPose");
			TRANS_JumpTopToFall_JumpRecoverIdle = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpTopToFall -> Base Layer.Jump-SM.JumpRecoverIdle");
			TRANS_JumpTopToFall_JumpRecoverRun = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpTopToFall -> Base Layer.Jump-SM.JumpRecoverRun");
			STATE_JumpRiseToTop = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpRiseToTop");
			TRANS_JumpRiseToTop_JumpTopToFall = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpRiseToTop -> Base Layer.Jump-SM.JumpTopToFall");
			TRANS_JumpRiseToTop_JumpTopPose = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpRiseToTop -> Base Layer.Jump-SM.JumpTopPose");
			TRANS_JumpRiseToTop_JumpRecoverIdle = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpRiseToTop -> Base Layer.Jump-SM.JumpRecoverIdle");
			TRANS_JumpRiseToTop_JumpRecoverRun = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpRiseToTop -> Base Layer.Jump-SM.JumpRecoverRun");
			STATE_JumpTopPose = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpTopPose");
			TRANS_JumpTopPose_JumpTopToFall = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpTopPose -> Base Layer.Jump-SM.JumpTopToFall");
			TRANS_JumpTopPose_JumpRecoverIdle = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpTopPose -> Base Layer.Jump-SM.JumpRecoverIdle");
			STATE_JumpRecoverIdle = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpRecoverIdle");
			TRANS_JumpRecoverIdle_IdlePose = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpRecoverIdle -> Base Layer.Jump-SM.IdlePose");
			STATE_JumpRecoverRun = mMotionController.AddAnimatorName("Base Layer.Jump-SM.JumpRecoverRun");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.Jump-SM.IdlePose");
		}
	}
}
