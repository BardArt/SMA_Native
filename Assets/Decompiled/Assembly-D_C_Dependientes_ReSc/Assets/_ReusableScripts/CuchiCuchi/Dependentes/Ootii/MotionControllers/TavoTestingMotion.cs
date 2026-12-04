using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using com.ootii.Actors.AnimationControllers;
using com.ootii.Cameras;
using com.ootii.Geometry;
using com.ootii.Input;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii.MotionControllers
{
	[MotionName("Tavo Testing Motion")]
	[MotionDescription("WoW style movement. When Rotate Action Alias is held, character rotates to the camera's forward. When not held, camera rotates to the character's forward.\r\n\r\nLeft/Right Action Alias = Strafe\r\nHorizontal movement keys = Rotate")]
	public class TavoTestingMotion : MotionControllerMotion, IWalkRunMotion
	{
		public const int PHASE_UNKNOWN = 0;

		public const int PHASE_START = 17301;

		public const int PHASE_STOP = 17351;

		public float _minInputToWalk = 0.49f;

		public int _FormCondition = -1;

		public bool _DefaultToRun;

		[Obsolete("siempre va a estar activado")]
		public string _StrafeLeftActionAlias = "StrafeLeft";

		[Obsolete("siempre va a estar activado")]
		public string _StrafeRightActionAlias = "StrafeRight";

		public float _WalkSpeed;

		public float _RunSpeed;

		private bool mStartInMove;

		private bool mStartInWalk;

		private bool mStartInRun;

		[Obsolete("siempre va a estar activado")]
		public string _RotateActionAlias = "ActivateRotation";

		[Obsolete("Solo RotaraConCamara")]
		public bool _RotateWithInput = true;

		public bool _RotateWithCamera = true;

		public float _RotationSpeed = 180f;

		public float _RotationSmoothing = 0.1f;

		public int _SmoothingSamples = 20;

		protected bool mLinkRotation;

		protected bool mForceRotationToCamera;

		protected float mYaw;

		protected float mYawTarget;

		protected float mYawVelocity;

		protected FloatValue mInputX = new FloatValue(0f, 5);

		protected FloatValue mInputY = new FloatValue(0f, 5);

		protected SmoothFloats mInputMagnitude_V2 = new SmoothFloats(5, 0.11f);

		private float m_CurrentRotationSpeed;

		private TvalleUnityInputSource m_UnityInputSource;

		public static int STATE_IdlePose = -1;

		public static int STATE_MoveTree = -1;

		public static int TRANS_AnyState_MoveTree = -1;

		public static int TRANS_EntryState_MoveTree = -1;

		public static int TRANS_IdlePose_MoveTree = -1;

		public static int TRANS_MoveTree_IdlePose = -1;

		public float minInputToWalk
		{
			get
			{
				return _minInputToWalk;
			}
			set
			{
				_minInputToWalk = value;
			}
		}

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

		public bool IsRunActive
		{
			get
			{
				if (mMotionController.TargetNormalizedSpeed > 0f && mMotionController.TargetNormalizedSpeed <= 0.5f)
				{
					return false;
				}
				if (m_UnityInputSource == null)
				{
					return _DefaultToRun;
				}
				if (!_DefaultToRun || m_UnityInputSource.IsGoingFaster)
				{
					if (!_DefaultToRun)
					{
						return m_UnityInputSource.IsGoingFaster;
					}
					return false;
				}
				return true;
			}
		}

		[Obsolete("siempre va a estar activado")]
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

		[Obsolete("siempre va a estar activado")]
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

		[Obsolete("siempre va a estar activado")]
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

		[Obsolete("Solo RotaraConCamara")]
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
				mInputMagnitude_V2.ChangeCapacity(_SmoothingSamples / 2);
			}
		}

		public override bool HasAutoGeneratedCode => true;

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
				if (animatorStateID == STATE_MoveTree)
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
				if (animatorTransitionID == TRANS_IdlePose_MoveTree)
				{
					return true;
				}
				if (animatorTransitionID == TRANS_MoveTree_IdlePose)
				{
					return true;
				}
				return false;
			}
		}

		public TavoTestingMotion()
		{
			_Category = 2;
			_Priority = 2f;
			_ActionAlias = "GoFaster";
		}

		public TavoTestingMotion(MotionController rController)
			: base(rController)
		{
			_Category = 2;
			_Priority = 2f;
			_ActionAlias = "GoFaster";
		}

		public override void Awake()
		{
			base.Awake();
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
			if (mMotionController.Stance != 0)
			{
				return false;
			}
			if (!Singleton<ConfiguracionGeneralUsuario>.IsInScene)
			{
				Debug.LogWarning("No existe configuracion de usuario", mMotionController);
				return false;
			}
			if (Singleton<ConfiguracionGeneralUsuario>.instance.heroConfig.movementSpeed != HeroConfig.MovementSpeed.slow)
			{
				return false;
			}
			if (_FormCondition >= 0 && mMotionController.CurrentForm != _FormCondition)
			{
				return false;
			}
			if (mMotionController._InputSource == null)
			{
				return false;
			}
			m_UnityInputSource = mMotionController._InputSource as TvalleUnityInputSource;
			if (m_UnityInputSource == null)
			{
				Debug.Log(GetType().Name + " necesita un " + typeof(TvalleUnityInputSource).Name, mMotionController);
				return false;
			}
			if (Mathf.Abs(mMotionController.State.InputX) > minInputToWalk)
			{
				return true;
			}
			if (Mathf.Abs(mMotionController.State.InputY) > minInputToWalk)
			{
				return true;
			}
			return false;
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
			if (mMotionController.Stance != 0)
			{
				return false;
			}
			if (mInputMagnitude_V2.suavizado == 0f && mMotionController.State.InputX == 0f)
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
			mMotionController.ForcedInput.x = mInputX.Average;
			mMotionController.ForcedInput.y = mInputY.Average;
			return true;
		}

		public override bool Activate(MotionControllerMotion rPrevMotion)
		{
			_ActionAlias = "GoFaster";
			mYaw = 0f;
			mYawTarget = 0f;
			mYawVelocity = 0f;
			mLinkRotation = false;
			mInputX.Clear();
			mInputY.Clear();
			mInputMagnitude_V2.Clear();
			m_CurrentRotationSpeed = 0f;
			mMotionController.MaxSpeed = 5.668f;
			mMotionController.SetAnimatorMotionPhase(mMotionLayer.AnimatorLayerIndex, 17301, rAutoClear: true);
			if (m_UnityInputSource == null)
			{
				Debug.Log(GetType().Name + " necesita un " + typeof(TvalleUnityInputSource).Name, mMotionController);
			}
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
			if (mMotionController.CameraRig is BaseCameraRig)
			{
				BaseCameraRig obj = (BaseCameraRig)mMotionController.CameraRig;
				obj.OnPostLateUpdate = (CameraUpdateEvent)Delegate.Remove(obj.OnPostLateUpdate, new CameraUpdateEvent(OnCameraUpdated));
			}
			base.Deactivate();
		}

		public override void UpdateRootMotion(float rDeltaTime, int rUpdateIndex, ref Vector3 rMovement, ref Quaternion rRotation)
		{
			rRotation = Quaternion.identity;
			float num = (IsRunActive ? _RunSpeed : _WalkSpeed);
			if (num > 0f)
			{
				if (rMovement.sqrMagnitude > 0f)
				{
					rMovement = rMovement.normalized * (num * rDeltaTime);
					return;
				}
				float x = 0f;
				float inputY = mMotionController.State.InputY;
				rMovement = new Vector3(x, 0f, inputY).normalized * (num * rDeltaTime);
			}
			else if (mMotionController.State.InputX == 0f && rMovement.x > -0.01f && rMovement.x < 0.01f)
			{
				rMovement.x = 0f;
			}
		}

		public override void Update(float rDeltaTime, int rUpdateIndex)
		{
			m_CurrentRotationSpeed = Mathf.MoveTowards(m_CurrentRotationSpeed, _RotationSpeed, rDeltaTime * 3f * 160f);
			mMovement = Vector3.zero;
			mRotation = Quaternion.identity;
			mForceRotationToCamera = true;
			float num = (IsRunActive ? 0.75f : 0.15f);
			MotionState state = mMotionController.State;
			float num2 = 0f;
			if (mForceRotationToCamera && num2 == 0f)
			{
				num2 = state.InputX;
			}
			float value = Mathf.Sqrt(num2 * num2 + state.InputY * state.InputY);
			num2 = Mathf.Clamp(num2, 0f - num, num);
			float rValue = Mathf.Clamp(state.InputY, 0f - num, num);
			value = Mathf.Clamp(value, 0f, num);
			mInputX.Add(num2);
			mInputY.Add(rValue);
			mInputMagnitude_V2.Add(value);
			mMotionController.State.InputX = mInputX.Average;
			mMotionController.State.InputY = mInputY.Average;
			mMotionController.State.InputMagnitudeTrend.Replace(mInputMagnitude_V2.suavizado);
			if (_RotateWithCamera && !(mMotionController.CameraRig is BaseCameraRig))
			{
				OnCameraUpdated(rDeltaTime, rUpdateIndex, null);
			}
		}

		private void RotateUsingInput(float rDeltaTime, ref Quaternion rRotation)
		{
			if (mMotionController._InputSource != null)
			{
				float num = 0f;
				num = mMotionController._InputSource.MovementX * m_CurrentRotationSpeed * rDeltaTime;
				if (num == 0f && mMotionController._InputSource.IsViewingActivated)
				{
					num = mMotionController._InputSource.ViewX * m_CurrentRotationSpeed * rDeltaTime;
				}
				mYawTarget += num;
				num = ((_RotationSmoothing <= 0f) ? mYawTarget : Mathf.SmoothDampAngle(mYaw, mYawTarget, ref mYawVelocity, _RotationSmoothing)) - mYaw;
				mYaw += num;
				if (num != 0f)
				{
					rRotation = Quaternion.Euler(0f, num, 0f);
				}
				if ((num != 0f || mMotionController.State.InputMagnitudeTrend.Value > 0f) && mMotionController.CameraRig is BaseCameraRig)
				{
					((BaseCameraRig)mMotionController.CameraRig).FrameForceToFollowAnchor = true;
				}
			}
		}

		private void OnCameraUpdated(float rDeltaTime, int rUpdateIndex, BaseCameraRig rCamera)
		{
			if (mMotionController.enabled && mForceRotationToCamera && !(mMotionController._CameraTransform == null))
			{
				float num = 0f;
				Vector3 vector = Quaternion.Inverse(rCamera.Anchor.rotation) * mMotionController._CameraTransform.rotation * Vector3.forward;
				Vector3 vector2 = Math3d.ProjectVectorOnPlane(Vector3.up, vector);
				if (vector2 != Vector3.zero)
				{
					num = Mathf.Atan2(vector2.x, vector2.z) * 57.29578f;
				}
				if (!mLinkRotation && Mathf.Abs(num) <= m_CurrentRotationSpeed * rDeltaTime)
				{
					mLinkRotation = true;
				}
				if (!mLinkRotation)
				{
					float b = Mathf.Abs(num);
					num = Mathf.Sign(num) * Mathf.Min(m_CurrentRotationSpeed * rDeltaTime, b);
				}
				Quaternion quaternion = Quaternion.AngleAxis(num, Vector3.up);
				mActorController.Yaw *= quaternion;
				mActorController._Transform.rotation = mActorController.Tilt * mActorController.Yaw;
			}
		}

		public override bool IsMotionState(int rStateID)
		{
			if (rStateID == STATE_IdlePose)
			{
				return true;
			}
			if (rStateID == STATE_MoveTree)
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
			if (rStateID == STATE_MoveTree)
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
			if (rTransitionID == TRANS_IdlePose_MoveTree)
			{
				return true;
			}
			if (rTransitionID == TRANS_MoveTree_IdlePose)
			{
				return true;
			}
			return false;
		}

		public override void LoadAnimatorData()
		{
			TRANS_AnyState_MoveTree = mMotionController.AddAnimatorName("AnyState -> Base Layer.TavoTestingMotion.Move Tree");
			TRANS_EntryState_MoveTree = mMotionController.AddAnimatorName("Entry -> Base Layer.TavoTestingMotion.Move Tree");
			STATE_IdlePose = mMotionController.AddAnimatorName("Base Layer.TavoTestingMotion.IdlePose");
			TRANS_IdlePose_MoveTree = mMotionController.AddAnimatorName("Base Layer.TavoTestingMotion.IdlePose -> Base Layer.TavoTestingMotion.Move Tree");
			STATE_MoveTree = mMotionController.AddAnimatorName("Base Layer.TavoTestingMotion.Move Tree");
			TRANS_MoveTree_IdlePose = mMotionController.AddAnimatorName("Base Layer.TavoTestingMotion.Move Tree -> Base Layer.TavoTestingMotion.IdlePose");
		}
	}
}
