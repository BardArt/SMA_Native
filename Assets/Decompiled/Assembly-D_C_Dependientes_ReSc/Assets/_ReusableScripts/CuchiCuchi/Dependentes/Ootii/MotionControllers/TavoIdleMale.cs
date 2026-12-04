using System;
using UnityEngine;
using com.ootii.Actors.AnimationControllers;
using com.ootii.Cameras;
using com.ootii.Geometry;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii.MotionControllers
{
	[MotionName("TavoIdleMale")]
	[MotionDescription("Simple idle motion to be used as a default motion. It can also rotate the actor with the camera view.")]
	public class TavoIdleMale : MotionControllerMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 100;

		public int _FormCondition;

		public bool _RotateWithCamera = true;

		public float _RotationToCameraSpeed = 360f;

		public bool _RotateWithInput;

		public bool _RotateWithMovementInputX;

		public float _RotationSpeed = 120f;

		public float _RotationSmoothing = 0.1f;

		public bool _ForceViewOnInput;

		protected bool mRotateWithCamera;

		protected bool mLinkRotation;

		protected float mYaw;

		protected float mYawTarget;

		protected float mYawVelocity;

		public static int TRANS_EntryState_IdlePose = -1;

		public static int TRANS_AnyState_IdlePose = -1;

		public static int STATE_IdlePose = -1;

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

		public bool RotateWithInput
		{
			get
			{
				return _RotateWithInput;
			}
			set
			{
				_RotateWithInput = value;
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

		public override bool IsInMotionState
		{
			get
			{
				int animatorStateID = mMotionLayer._AnimatorStateID;
				int animatorTransitionID = mMotionLayer._AnimatorTransitionID;
				if (animatorStateID == STATE_IdlePose)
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
				return false;
			}
		}

		public TavoIdleMale()
		{
			_Category = 1;
			_Priority = 0f;
			_ActionAlias = "ActivateRotation";
		}

		public TavoIdleMale(MotionController rController)
			: base(rController)
		{
			_Category = 1;
			_Priority = 0f;
			_ActionAlias = "ActivateRotation";
		}

		public override void Awake()
		{
			base.Awake();
		}

		public override bool TestActivate()
		{
			if (_FormCondition >= 0 && mMotionController.CurrentForm != _FormCondition)
			{
				return false;
			}
			if (mMotionLayer.ActiveMotion == null)
			{
				if (mMotionController.IsGrounded)
				{
					return true;
				}
				if (mMotionLayer.ActiveMotionDuration > 1f)
				{
					return true;
				}
			}
			if (!mIsStartable)
			{
				return false;
			}
			if (!mMotionController.IsGrounded)
			{
				return false;
			}
			if (mMotionController.State.InputMagnitudeTrend.Average != 0f)
			{
				return false;
			}
			return true;
		}

		public override bool TestUpdate()
		{
			if (mIsAnimatorActive && !IsInMotionState)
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
			mLinkRotation = false;
			mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 100, rAutoClear: true);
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
			_ = mActorController.State.Stance;
			_ = 2;
			if (mMotionController.CameraRig is BaseCameraRig)
			{
				BaseCameraRig obj = (BaseCameraRig)mMotionController.CameraRig;
				obj.OnPostLateUpdate = (CameraUpdateEvent)Delegate.Remove(obj.OnPostLateUpdate, new CameraUpdateEvent(OnCameraUpdated));
			}
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rMovement, ref Quaternion rRotation)
		{
			rMovement = Vector3.zero;
			rRotation = Quaternion.identity;
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			mMotionController.State.InputMagnitudeTrend.Value = 0f;
			mVelocity = Vector3.zero;
			mMovement = Vector3.zero;
			mAngularVelocity = Vector3.zero;
			mRotation = Quaternion.identity;
			mRotateWithCamera = false;
			if (_RotateWithCamera && mMotionController._CameraTransform != null && (_ActionAlias.Length == 0 || mMotionController._InputSource.IsPressed(_ActionAlias)))
			{
				mRotateWithCamera = true;
			}
			if (mRotateWithCamera && !(mMotionController.CameraRig is BaseCameraRig))
			{
				OnCameraUpdated(rDeltaTime, rUpdateIndex, null);
			}
			if (!mRotateWithCamera)
			{
				mLinkRotation = false;
				RotateUsingInput(rDeltaTime, ref mRotation);
			}
		}

		private void RotateUsingInput(float rDeltaTime, ref Quaternion rRotation)
		{
			if (mMotionController._InputSource == null)
			{
				return;
			}
			float num = 0f;
			if (_RotateWithMovementInputX)
			{
				num = mMotionController._InputSource.MovementX * _RotationSpeed * rDeltaTime;
				if (num != 0f)
				{
					mYaw += num;
					mYawTarget = mYaw;
					rRotation = Quaternion.Euler(0f, num, 0f);
					if (_ForceViewOnInput && mMotionController.CameraRig is BaseCameraRig)
					{
						((BaseCameraRig)mMotionController.CameraRig).FrameForceToFollowAnchor = true;
					}
					return;
				}
			}
			if (num == 0f && _RotateWithInput && mMotionController._InputSource.IsViewingActivated)
			{
				num = mMotionController._InputSource.ViewX * _RotationSpeed * rDeltaTime;
			}
			mYawTarget += num;
			num = ((_RotationSmoothing <= 0f) ? mYawTarget : Mathf.SmoothDampAngle(mYaw, mYawTarget, ref mYawVelocity, _RotationSmoothing)) - mYaw;
			mYaw += num;
			if (num != 0f)
			{
				rRotation = Quaternion.Euler(0f, num, 0f);
			}
			if (_ForceViewOnInput && mMotionController._InputSource.MovementX != 0f && mMotionController.CameraRig is BaseCameraRig)
			{
				((BaseCameraRig)mMotionController.CameraRig).FrameForceToFollowAnchor = true;
			}
		}

		private void OnCameraUpdated(float rDeltaTime, int rUpdateIndex, BaseCameraRig rCamera)
		{
			if (mMotionController.enabled && mRotateWithCamera && !(mMotionController._CameraTransform == null))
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

		public static string GroupName()
		{
			return "Basic";
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			return false;
		}

		public override bool IsMotionState(int rStateID, int rTransitionID)
		{
			if (rStateID == STATE_IdlePose)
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
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_EntryState_IdlePose = mMotionController.AddAnimatorName("Entry -> Base Layer.Idle-SM.IdlePose");
			TRANS_AnyState_IdlePose = mMotionController.AddAnimatorName("AnyState -> Base Layer.Idle-SM.IdlePose");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.Idle-SM.IdlePose");
		}
	}
}
