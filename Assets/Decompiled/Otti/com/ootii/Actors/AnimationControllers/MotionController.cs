using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using com.ootii.Actors.LifeCores;
using com.ootii.Cameras;
using com.ootii.Geometry;
using com.ootii.Helpers;
using com.ootii.Input;
using com.ootii.Messages;
using com.ootii.Physics;
using com.ootii.Timing;
using com.ootii.Utilities;

namespace com.ootii.Actors.AnimationControllers
{
	[RequireComponent(typeof(ActorController))]
	[AddComponentMenu("ootii/Motion Controller")]
	public class MotionController : MonoBehaviour
	{
		public const float GROUND_DISTANCE_TEST = 0.075f;

		public static string[] MOTION_PHASE_NAMES = new string[10] { "L0MotionPhase", "L1MotionPhase", "L2MotionPhase", "L3MotionPhase", "L4MotionPhase", "L5MotionPhase", "L6MotionPhase", "L7MotionPhase", "L8MotionPhase", "L9MotionPhase" };

		public static string[] MOTION_STYLE_NAMES = new string[10] { "L0MotionForm", "L1MotionForm", "L2MotionForm", "L3MotionForm", "L4MotionForm", "L5MotionForm", "L6MotionForm", "L7MotionForm", "L8MotionForm", "L9MotionForm" };

		public static string[] MOTION_PARAMETER_NAMES = new string[10] { "L0MotionParameter", "L1MotionParameter", "L2MotionParameter", "L3MotionParameter", "L4MotionParameter", "L5MotionParameter", "L6MotionParameter", "L7MotionParameter", "L8MotionParameter", "L9MotionParameter" };

		public static string[] MOTION_STATE_TIME = new string[10] { "L0MotionStateTime", "L1MotionStateTime", "L2MotionStateTime", "L3MotionStateTime", "L4MotionStateTime", "L5MotionStateTime", "L6MotionStateTime", "L7MotionStateTime", "L8MotionStateTime", "L9MotionStateTime" };

		public bool _IsEnabled = true;

		[NonSerialized]
		public Transform _Transform;

		public IActorStateSource _StateSource;

		protected int mDefaultForm;

		protected int mCurrentForm;

		[NonSerialized]
		public IActorCore _ActorCore;

		public float rootMotionScale = 1f;

		[NonSerialized]
		public ActorController _ActorController;

		public Animator _Animator;

		public GameObject _InputSourceOwner;

		[NonSerialized]
		public IInputSource _InputSource;

		public bool _AutoFindInputSource = true;

		public MessageEvent AnimatorChangedEvent;

		public MessageEvent MotionTestActivateEvent;

		public MessageEvent MotionActivatedEvent;

		public MessageEvent MotionDeactivatedEvent;

		public MessageEvent ActionTriggeredEvent;

		[NonSerialized]
		public MotionActivationDelegate MotionActivated;

		[NonSerialized]
		public MotionUpdateDelegate MotionUpdated;

		[NonSerialized]
		public MotionDelegate MotionDeactivated;

		public bool _UseSimulatedInput;

		public Transform _CameraTransform;

		protected IBaseCameraRig mCameraRig;

		public bool _AutoFindCameraTransform = true;

		public bool _IsTimeSmoothingEnabled;

		public float _MaxSpeed = 5.668f;

		public float _RotationSpeed = 360f;

		protected Vector3 mTargetVelocity = Vector3.zero;

		protected Vector3 mTargetPosition = Vector3.zero;

		protected float mTargetStopDistance = 0.1f;

		protected bool mIsTargetMovementSet;

		protected float mTargetNormalizedSpeed = 1f;

		protected Quaternion mTargetRotation = Quaternion.identity;

		protected bool mIsTargetRotationSet;

		protected bool mForceStrafing;

		public MotionState State;

		public MotionState PrevState;

		protected List<Force> mAppliedForces = new List<Force>();

		public List<MotionControllerLayer> MotionLayers = new List<MotionControllerLayer>();

		public bool _ShowDebug;

		public bool _ShowDebugForAllMotions;

		public int _AnimatorClearType;

		public float _AnimatorClearDelay = 0.2f;

		[NonSerialized]
		public Vector2 ForcedInput = Vector2.zero;

		private int mSpeedTrendDirection;

		private float mMecanimUpdateDelay;

		private Vector3 mAccumulatedAcceleration = Vector3.zero;

		private Vector3 mAccumulatedVelocity = Vector3.zero;

		private Vector3 mRootMotionMovement = Vector3.zero;

		private Quaternion mRootMotionRotation = Quaternion.identity;

		protected bool mUseMotionStateTimes;

		protected bool mUseMotionForms;

		public Dictionary<int, string> AnimatorStateNames = new Dictionary<int, string>();

		public Dictionary<string, int> AnimatorStateIDs = new Dictionary<string, int>();

		public List<GameObject> _StoredGameObjects = new List<GameObject>();

		private bool m_stared;

		public static Profiler UpdateProfiler => null;

		public bool IsEnabled
		{
			get
			{
				return _IsEnabled;
			}
			set
			{
				_IsEnabled = value;
			}
		}

		public Transform Transform => _Transform;

		public IActorStateSource StateSource
		{
			get
			{
				return _StateSource;
			}
			set
			{
				_StateSource = value;
			}
		}

		public int Stance
		{
			get
			{
				if (_StateSource != null)
				{
					return _StateSource.GetStateValue("Stance");
				}
				return _ActorController.State.Stance;
			}
			set
			{
				if (_StateSource != null)
				{
					_StateSource.SetStateValue("Stance", value);
				}
				_ActorController.State.Stance = value;
			}
		}

		public int DefaultForm
		{
			get
			{
				if (_StateSource != null)
				{
					return _StateSource.GetStateValue("Default Form");
				}
				return mDefaultForm;
			}
			set
			{
				if (_StateSource != null)
				{
					_StateSource.SetStateValue("Default Form", value);
				}
				mDefaultForm = value;
			}
		}

		public int CurrentForm
		{
			get
			{
				if (_StateSource != null)
				{
					return _StateSource.GetStateValue("Current Form");
				}
				return mCurrentForm;
			}
			set
			{
				if (_StateSource != null)
				{
					_StateSource.SetStateValue("Current Form", value);
				}
				mCurrentForm = value;
			}
		}

		public IActorCore ActorCore
		{
			get
			{
				return _ActorCore;
			}
			set
			{
				_ActorCore = value;
			}
		}

		public ActorController ActorController
		{
			get
			{
				return _ActorController;
			}
			set
			{
				_ActorController = value;
			}
		}

		public Animator Animator
		{
			get
			{
				return _Animator;
			}
			set
			{
				Animator animator = _Animator;
				_Animator = value;
				if (Application.isPlaying && _Animator != null)
				{
					State.AnimatorStates = new AnimatorLayerState[_Animator.layerCount];
					PrevState.AnimatorStates = new AnimatorLayerState[_Animator.layerCount];
					for (int i = 0; i < State.AnimatorStates.Length; i++)
					{
						State.AnimatorStates[i] = default(AnimatorLayerState);
						PrevState.AnimatorStates[i] = default(AnimatorLayerState);
					}
					if (AnimatorChangedEvent != null && _Animator != animator)
					{
						Message message = Message.Allocate();
						message.Data = this;
						AnimatorChangedEvent.Invoke(message);
						Message.Release(message);
					}
				}
			}
		}

		public GameObject InputSourceOwner
		{
			get
			{
				return _InputSourceOwner;
			}
			set
			{
				_InputSourceOwner = value;
			}
		}

		public IInputSource InputSource
		{
			get
			{
				return _InputSource;
			}
			set
			{
				_InputSource = value;
			}
		}

		public bool AutoFindInputSource
		{
			get
			{
				return _AutoFindInputSource;
			}
			set
			{
				_AutoFindInputSource = value;
			}
		}

		public bool UseSimulatedInput
		{
			get
			{
				return _UseSimulatedInput;
			}
			set
			{
				_UseSimulatedInput = value;
			}
		}

		public Transform CameraTransform
		{
			get
			{
				return _CameraTransform;
			}
			set
			{
				_CameraTransform = value;
			}
		}

		public IBaseCameraRig CameraRig
		{
			get
			{
				return mCameraRig;
			}
			set
			{
				mCameraRig = value;
				if (mCameraRig != null)
				{
					_CameraTransform = mCameraRig.Transform;
				}
			}
		}

		public bool AutoFindCameraTransform
		{
			get
			{
				return _AutoFindCameraTransform;
			}
			set
			{
				_AutoFindCameraTransform = value;
			}
		}

		public MotionControllerMotion ActiveMotion
		{
			get
			{
				if (MotionLayers.Count > 0)
				{
					return MotionLayers[0].ActiveMotion;
				}
				return null;
			}
		}

		public bool IsTimeSmoothingEnabled
		{
			get
			{
				return _IsTimeSmoothingEnabled;
			}
			set
			{
				_IsTimeSmoothingEnabled = value;
			}
		}

		public float MaxSpeed
		{
			get
			{
				return _MaxSpeed;
			}
			set
			{
				_MaxSpeed = value;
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

		public Vector3 TargetVelocity => mTargetVelocity;

		public Vector3 TargetPosition => mTargetPosition;

		public float TargetStopDistance
		{
			get
			{
				return mTargetStopDistance;
			}
			set
			{
				mTargetStopDistance = value;
			}
		}

		public bool IsTargetMovementSet => mIsTargetMovementSet;

		public float TargetNormalizedSpeed
		{
			get
			{
				return mTargetNormalizedSpeed;
			}
			set
			{
				mTargetNormalizedSpeed = value;
			}
		}

		public Quaternion TargetRotation => mTargetRotation;

		public bool IsTargetRotationSet => mIsTargetRotationSet;

		public bool ForceStrafing
		{
			get
			{
				return mForceStrafing;
			}
			set
			{
				mForceStrafing = value;
			}
		}

		public bool IsGrounded => _ActorController.State.IsGrounded;

		public List<Force> AppliedForces
		{
			get
			{
				return mAppliedForces;
			}
			set
			{
				mAppliedForces = value;
			}
		}

		public bool ShowDebug
		{
			get
			{
				return _ShowDebug;
			}
			set
			{
				_ShowDebug = value;
			}
		}

		public bool ShowDebugForAllMotions
		{
			get
			{
				return _ShowDebugForAllMotions;
			}
			set
			{
				_ShowDebugForAllMotions = value;
			}
		}

		public int AnimatorClearType
		{
			get
			{
				return _AnimatorClearType;
			}
			set
			{
				_AnimatorClearType = value;
			}
		}

		public float AnimatorClearDelay
		{
			get
			{
				return _AnimatorClearDelay;
			}
			set
			{
				_AnimatorClearDelay = value;
			}
		}

		public bool AnimatorClearForced
		{
			set
			{
				if (value)
				{
					for (int i = 0; i < State.AnimatorStates.Length; i++)
					{
						State.AnimatorStates[i].SetTime = 0f;
					}
				}
			}
		}

		public Vector3 AccumulatedAcceleration => mAccumulatedAcceleration;

		public Vector3 AccumulatedVelocity
		{
			get
			{
				return mAccumulatedVelocity;
			}
			set
			{
				mAccumulatedVelocity = value;
			}
		}

		public Vector3 RootMotionMovement
		{
			get
			{
				return mRootMotionMovement;
			}
			set
			{
				mRootMotionMovement = value;
			}
		}

		public Quaternion RootMotionRotation
		{
			get
			{
				return mRootMotionRotation;
			}
			set
			{
				mRootMotionRotation = value;
			}
		}

		public bool UseMotionStateTimes => mUseMotionStateTimes;

		public bool UseMotionForms => mUseMotionForms;

		protected void Awake_()
		{
			_Transform = base.transform;
			try
			{
				_ = (bool)_CameraTransform.gameObject;
			}
			catch
			{
				_CameraTransform = null;
			}
			try
			{
				_ = (bool)_InputSourceOwner.transform;
			}
			catch
			{
				_InputSourceOwner = null;
			}
			_ActorCore = base.gameObject.GetComponent<IActorCore>();
			_ActorController = base.gameObject.GetComponent<ActorController>();
			if (base.enabled)
			{
				ActorController actorController = _ActorController;
				actorController.OnControllerPreLateUpdate = (ControllerLateUpdateDelegate)Delegate.Combine(actorController.OnControllerPreLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
			}
			if (_AutoFindCameraTransform && _CameraTransform == null)
			{
				Camera camera = Camera.main;
				if (camera == null)
				{
					camera = UnityEngine.Object.FindObjectOfType<Camera>();
				}
				if (camera != null)
				{
					mCameraRig = ExtractCameraRig(camera.transform);
					if (mCameraRig != null)
					{
						_CameraTransform = ((MonoBehaviour)mCameraRig).gameObject.transform;
					}
					if (_CameraTransform == null)
					{
						_CameraTransform = camera.transform;
					}
				}
			}
			if (_CameraTransform != null)
			{
				mCameraRig = ExtractCameraRig(_CameraTransform);
				if (mCameraRig != null && mCameraRig.Anchor == null)
				{
					mCameraRig.Anchor = _Transform;
				}
			}
			if (_InputSourceOwner != null)
			{
				_InputSource = InterfaceHelper.GetComponent<IInputSource>(_InputSourceOwner);
			}
			if (_AutoFindInputSource && _InputSource == null)
			{
				_InputSource = InterfaceHelper.GetComponent<IInputSource>(base.gameObject);
				if (_InputSource != null)
				{
					_InputSourceOwner = base.gameObject;
				}
			}
			if (_AutoFindInputSource && _InputSource == null)
			{
				IInputSource[] components = InterfaceHelper.GetComponents<IInputSource>();
				for (int i = 0; i < components.Length; i++)
				{
					GameObject gameObject = ((MonoBehaviour)components[i]).gameObject;
					if (gameObject.activeSelf && components[i].IsEnabled)
					{
						_InputSource = components[i];
						_InputSourceOwner = gameObject;
					}
				}
			}
			_StateSource = base.gameObject.GetComponent<IActorStateSource>();
			if (_Animator == null)
			{
				_Animator = base.gameObject.GetComponent<Animator>();
			}
			if (_Animator == null)
			{
				_Animator = base.gameObject.GetComponentInChildren<Animator>();
			}
			for (int j = 0; j < _Animator.parameters.Length; j++)
			{
				if (_Animator.parameters[j].name == MOTION_STYLE_NAMES[0])
				{
					mUseMotionForms = true;
				}
				if (_Animator.parameters[j].name == MOTION_STATE_TIME[0])
				{
					mUseMotionStateTimes = true;
				}
			}
			if (_Animator != null)
			{
				State.AnimatorStates = new AnimatorLayerState[_Animator.layerCount];
				PrevState.AnimatorStates = new AnimatorLayerState[_Animator.layerCount];
				for (int k = 0; k < State.AnimatorStates.Length; k++)
				{
					State.AnimatorStates[k] = default(AnimatorLayerState);
					PrevState.AnimatorStates[k] = default(AnimatorLayerState);
				}
			}
			for (int l = 0; l < MotionLayers.Count; l++)
			{
				MotionLayers[l].MotionController = this;
				MotionLayers[l].Awake();
			}
			LoadAnimatorData();
		}

		protected void Start()
		{
			if (AnimatorChangedEvent != null)
			{
				Message message = Message.Allocate();
				message.Data = this;
				AnimatorChangedEvent.Invoke(message);
				Message.Release(message);
			}
			m_stared = true;
		}

		protected void OnEnable()
		{
			if (_ActorController != null)
			{
				if (_ActorController.OnControllerPreLateUpdate != null)
				{
					ActorController actorController = _ActorController;
					actorController.OnControllerPreLateUpdate = (ControllerLateUpdateDelegate)Delegate.Remove(actorController.OnControllerPreLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
				}
				ActorController actorController2 = _ActorController;
				actorController2.OnControllerPreLateUpdate = (ControllerLateUpdateDelegate)Delegate.Combine(actorController2.OnControllerPreLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
			}
		}

		protected void OnDisable()
		{
			if (_ActorController != null && _ActorController.OnControllerPreLateUpdate != null)
			{
				ActorController actorController = _ActorController;
				actorController.OnControllerPreLateUpdate = (ControllerLateUpdateDelegate)Delegate.Remove(actorController.OnControllerPreLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
			}
		}

		protected void FixedUpdate_()
		{
			int count = MotionLayers.Count;
			for (int i = 0; i < count; i++)
			{
				MotionLayers[i].FixedUpdateMotions(Time.fixedDeltaTime);
			}
		}

		public void OnControllerLateUpdate(ICharacterController rController, float rDeltaTime, int rUpdateIndex)
		{
			if (!_IsEnabled)
			{
				return;
			}
			if (_Animator == null)
			{
				Animator = base.gameObject.GetComponent<Animator>();
				if (_Animator == null)
				{
					Animator = base.gameObject.GetComponentInChildren<Animator>();
				}
				if (_Animator == null)
				{
					return;
				}
			}
			float num = (_IsTimeSmoothingEnabled ? TimeManager.SmoothedDeltaTime : rDeltaTime);
			bool rUseTrendData = false;
			MotionState.Shift(ref State, ref PrevState);
			int num2 = 0;
			if (_Animator != null)
			{
				num2 = State.AnimatorStates.Length;
				for (int i = 0; i < num2; i++)
				{
					MotionControllerMotion motionControllerMotion = null;
					if (i < MotionLayers.Count && MotionLayers[i] != null)
					{
						motionControllerMotion = MotionLayers[i].ActiveMotion;
					}
					State.AnimatorStates[i].StateInfo = _Animator.GetCurrentAnimatorStateInfo(i);
					State.AnimatorStates[i].TransitionInfo = _Animator.GetAnimatorTransitionInfo(i);
					if (motionControllerMotion != null && State.AnimatorStates[i].AutoClearMotionPhase)
					{
						if (motionControllerMotion.VerifyTransition)
						{
							if (motionControllerMotion.IsMotionState(State.AnimatorStates[i].StateInfo.fullPathHash, State.AnimatorStates[i].TransitionInfo.fullPathHash))
							{
								motionControllerMotion.IsAnimatorActive = true;
								State.AnimatorStates[i].MotionPhase = 0;
								State.AnimatorStates[i].AutoClearMotionPhase = false;
								State.AnimatorStates[i].AutoClearActiveTransitionID = 0;
							}
						}
						else if (State.AnimatorStates[i].TransitionInfo.fullPathHash != 0 && State.AnimatorStates[i].TransitionInfo.anyState && State.AnimatorStates[i].TransitionInfo.fullPathHash != State.AnimatorStates[i].AutoClearActiveTransitionID)
						{
							motionControllerMotion.IsAnimatorActive = true;
							State.AnimatorStates[i].MotionPhase = 0;
							State.AnimatorStates[i].AutoClearMotionPhase = false;
							State.AnimatorStates[i].AutoClearActiveTransitionID = 0;
						}
					}
					if (motionControllerMotion != null && !motionControllerMotion.HasAutoGeneratedCode && !motionControllerMotion.VerifyTransition)
					{
						if (State.AnimatorStates[i].AutoClearMotionPhase && State.AnimatorStates[i].TransitionInfo.fullPathHash != 0 && State.AnimatorStates[i].TransitionInfo.fullPathHash != State.AnimatorStates[i].AutoClearActiveTransitionID)
						{
							motionControllerMotion.IsAnimatorActive = true;
							State.AnimatorStates[i].AutoClearMotionPhaseReady = true;
						}
						if (State.AnimatorStates[i].StateInfo.fullPathHash != PrevState.AnimatorStates[i].StateInfo.fullPathHash && motionControllerMotion.IsMotionState(State.AnimatorStates[i].StateInfo.fullPathHash))
						{
							motionControllerMotion.IsAnimatorActive = true;
							State.AnimatorStates[i].AutoClearMotionPhaseReady = true;
						}
					}
					if (State.AnimatorStates[i].StateInfo.fullPathHash != PrevState.AnimatorStates[i].StateInfo.fullPathHash)
					{
						OnAnimatorStateChange(i);
					}
				}
			}
			if (mTargetStopDistance > 0f && mTargetPosition.sqrMagnitude > 0f && Vector3.Distance(mTargetPosition, _Transform.position) < mTargetStopDistance)
			{
				if (mTargetRotation.IsIdentity())
				{
					ClearTarget();
				}
				else
				{
					ClearTargetPosition();
				}
			}
			if (!mTargetRotation.IsIdentity() && _Transform.rotation.RotationTo(mTargetRotation).IsIdentity())
			{
				if (mTargetPosition.sqrMagnitude == 0f && mTargetVelocity.sqrMagnitude == 0f)
				{
					ClearTarget();
				}
				else
				{
					ClearTargetRotation();
				}
			}
			if (_ActorController._UseTransformPosition)
			{
				ProcessMovementInput();
			}
			else if (_UseSimulatedInput || _InputSource == null || !_InputSource.IsEnabled)
			{
				ProcessSimulatedInput();
			}
			else
			{
				ProcessUserInput();
			}
			if (MotionLayers.Count > 0)
			{
				MotionLayers[0].UpdateRootMotion(num, rUpdateIndex, ref mRootMotionMovement, ref mRootMotionRotation);
			}
			num2 = MotionLayers.Count;
			for (int j = 0; j < num2; j++)
			{
				if (MotionLayers[j].ActiveMotion != null && MotionLayers[j].ActiveMotion.OverrideLayers)
				{
					for (int k = j + 1; k < num2; k++)
					{
						if (!MotionLayers[k].IgnoreMotionOverride)
						{
							Empty motion = GetMotion<Empty>(k);
							if (motion != null)
							{
								motion.QueueActivation = true;
							}
						}
					}
				}
				MotionLayers[j].UpdateMotions(num, rUpdateIndex);
			}
			if (MotionLayers.Count > 0 && MotionLayers[0].UseTrendData)
			{
				rUseTrendData = true;
			}
			DetermineTrendData();
			if (mIsTargetRotationSet)
			{
				_ActorController.SetRotation(mTargetRotation);
			}
			else
			{
				Vector3 zero = Vector3.zero;
				Quaternion identity = Quaternion.identity;
				Quaternion identity2 = Quaternion.identity;
				for (int l = 0; l < MotionLayers.Count; l++)
				{
					zero += MotionLayers[l].AngularVelocity;
					identity *= MotionLayers[l].Rotation;
					identity2 *= MotionLayers[l].Tilt;
				}
				_ActorController.Rotate(mRootMotionRotation * identity * Quaternion.Euler(zero * num), identity2);
			}
			Vector3 zero2 = Vector3.zero;
			Vector3 zero3 = Vector3.zero;
			int count = MotionLayers.Count;
			if (count > 0)
			{
				for (int m = 0; m < count; m++)
				{
					zero2 += MotionLayers[m].Velocity;
					zero3 += MotionLayers[m].Movement;
				}
			}
			Vector3 rMovement = _Transform.rotation * mRootMotionMovement + zero2 * num + zero3;
			_ActorController.Move(rMovement);
			if (rUpdateIndex >= 1)
			{
				SetAnimatorProperties(ref State, rUseTrendData);
			}
		}

		public bool IsMotionActive(int rLayerIndex, Type rType)
		{
			if (rLayerIndex >= MotionLayers.Count)
			{
				return false;
			}
			if (MotionLayers[rLayerIndex].ActiveMotion == null)
			{
				return false;
			}
			return MotionLayers[rLayerIndex].ActiveMotion.GetType() == rType;
		}

		public bool IsMotionActive(int rLayerIndex, string rName)
		{
			if (rLayerIndex >= MotionLayers.Count)
			{
				return false;
			}
			if (MotionLayers[rLayerIndex].ActiveMotion == null)
			{
				return false;
			}
			return string.Compare(MotionLayers[rLayerIndex].ActiveMotion.Name, rName, ignoreCase: true) == 0;
		}

		public T GetMotion<T>(bool rIncludeDisabled = false) where T : MotionControllerMotion
		{
			Type typeFromHandle = typeof(T);
			MotionControllerMotion motionControllerMotion = null;
			for (int i = 0; i < MotionLayers.Count; i++)
			{
				for (int j = 0; j < MotionLayers[i].Motions.Count; j++)
				{
					if (MotionLayers[i].Motions[j].GetType() == typeFromHandle)
					{
						motionControllerMotion = MotionLayers[i].Motions[j];
						if (rIncludeDisabled || motionControllerMotion.IsEnabled)
						{
							return (T)motionControllerMotion;
						}
					}
				}
			}
			return (T)motionControllerMotion;
		}

		public T GetMotion<T>(int rLayerIndex, bool rIncludeDisabled = false) where T : MotionControllerMotion
		{
			if (rLayerIndex >= MotionLayers.Count)
			{
				return null;
			}
			Type typeFromHandle = typeof(T);
			MotionControllerMotion motionControllerMotion = null;
			for (int i = 0; i < MotionLayers[rLayerIndex].Motions.Count; i++)
			{
				if (MotionLayers[rLayerIndex].Motions[i].GetType() == typeFromHandle)
				{
					motionControllerMotion = MotionLayers[rLayerIndex].Motions[i];
					if (rIncludeDisabled || motionControllerMotion.IsEnabled)
					{
						return (T)motionControllerMotion;
					}
				}
			}
			return (T)motionControllerMotion;
		}

		public MotionControllerMotion GetMotion(Type rType, bool rIncludeDisabled = false)
		{
			MotionControllerMotion motionControllerMotion = null;
			for (int i = 0; i < MotionLayers.Count; i++)
			{
				for (int j = 0; j < MotionLayers[i].Motions.Count; j++)
				{
					if (MotionLayers[i].Motions[j].GetType() == rType)
					{
						motionControllerMotion = MotionLayers[i].Motions[j];
						if (rIncludeDisabled || motionControllerMotion.IsEnabled)
						{
							return motionControllerMotion;
						}
					}
				}
			}
			return motionControllerMotion;
		}

		public MotionControllerMotion GetMotion(int rLayerIndex, Type rType, bool rIncludeDisabled = false)
		{
			if (rLayerIndex >= MotionLayers.Count)
			{
				return null;
			}
			MotionControllerMotion motionControllerMotion = null;
			for (int i = 0; i < MotionLayers[rLayerIndex].Motions.Count; i++)
			{
				if (MotionLayers[rLayerIndex].Motions[i].GetType() == rType)
				{
					motionControllerMotion = MotionLayers[rLayerIndex].Motions[i];
					if (rIncludeDisabled || motionControllerMotion.IsEnabled)
					{
						return motionControllerMotion;
					}
				}
			}
			return motionControllerMotion;
		}

		public MotionControllerMotion GetMotion(string rName, bool rIncludeDisabled = false)
		{
			if (rName.Length == 0)
			{
				return null;
			}
			MotionControllerMotion motionControllerMotion = null;
			for (int i = 0; i < MotionLayers.Count; i++)
			{
				for (int j = 0; j < MotionLayers[i].Motions.Count; j++)
				{
					if (string.Compare(MotionLayers[i].Motions[j].Name, rName, ignoreCase: true) == 0)
					{
						motionControllerMotion = MotionLayers[i].Motions[j];
						if (rIncludeDisabled || motionControllerMotion.IsEnabled)
						{
							return motionControllerMotion;
						}
					}
				}
			}
			if (motionControllerMotion == null)
			{
				for (int k = 0; k < MotionLayers.Count; k++)
				{
					for (int l = 0; l < MotionLayers[k].Motions.Count; l++)
					{
						if (string.Compare(MotionLayers[k].Motions[l].GetType().Name, rName, ignoreCase: true) == 0)
						{
							motionControllerMotion = MotionLayers[k].Motions[l];
							if (rIncludeDisabled || motionControllerMotion.IsEnabled)
							{
								return motionControllerMotion;
							}
						}
					}
				}
			}
			return motionControllerMotion;
		}

		public MotionControllerMotion GetMotion(int rLayerIndex, string rName, bool rIncludeDisabled = false)
		{
			MotionControllerMotion motionControllerMotion = null;
			for (int i = 0; i < MotionLayers[rLayerIndex].Motions.Count; i++)
			{
				if (string.Compare(MotionLayers[rLayerIndex].Motions[i].Name, rName, ignoreCase: true) == 0)
				{
					motionControllerMotion = MotionLayers[rLayerIndex].Motions[i];
					if (rIncludeDisabled || motionControllerMotion.IsEnabled)
					{
						return motionControllerMotion;
					}
				}
			}
			if (motionControllerMotion == null)
			{
				for (int j = 0; j < MotionLayers[rLayerIndex].Motions.Count; j++)
				{
					if (string.Compare(MotionLayers[rLayerIndex].Motions[j].GetType().Name, rName, ignoreCase: true) == 0)
					{
						motionControllerMotion = MotionLayers[rLayerIndex].Motions[j];
						if (rIncludeDisabled || motionControllerMotion.IsEnabled)
						{
							return motionControllerMotion;
						}
					}
				}
			}
			return motionControllerMotion;
		}

		public T GetMotionInterface<T>(int rLayerIndex = 0) where T : class
		{
			if (rLayerIndex < 0 || rLayerIndex >= MotionLayers.Count)
			{
				return null;
			}
			if (MotionLayers[rLayerIndex].Motions.Count == 0)
			{
				return null;
			}
			Type typeFromHandle = typeof(T);
			T result = null;
			for (int i = 0; i < MotionLayers[rLayerIndex].Motions.Count; i++)
			{
				Type type = MotionLayers[rLayerIndex].Motions[i].GetType();
				if (ReflectionHelper.IsAssignableFrom(typeFromHandle, type))
				{
					result = MotionLayers[rLayerIndex].Motions[i] as T;
					if (MotionLayers[rLayerIndex].Motions[i].IsEnabled)
					{
						return result;
					}
				}
			}
			return result;
		}

		public MotionControllerMotion GetActiveMotion(int rLayerIndex)
		{
			if (rLayerIndex >= MotionLayers.Count)
			{
				return null;
			}
			return MotionLayers[rLayerIndex].ActiveMotion;
		}

		public void ActivateMotion(MotionControllerMotion rMotion, int rParameter = 0)
		{
			rMotion?.MotionLayer.QueueMotion(rMotion, rParameter);
		}

		public MotionControllerMotion ActivateMotion(Type rMotion, int rParameter = 0)
		{
			for (int i = 0; i < MotionLayers.Count; i++)
			{
				for (int j = 0; j < MotionLayers[i].Motions.Count; j++)
				{
					MotionControllerMotion motionControllerMotion = MotionLayers[i].Motions[j];
					if (motionControllerMotion.GetType() == rMotion)
					{
						MotionLayers[i].QueueMotion(motionControllerMotion, rParameter);
						return motionControllerMotion;
					}
				}
			}
			return null;
		}

		public MotionControllerMotion ActivateMotion(string rMotionName, int rParameter = 0)
		{
			for (int i = 0; i < MotionLayers.Count; i++)
			{
				for (int j = 0; j < MotionLayers[i].Motions.Count; j++)
				{
					MotionControllerMotion motionControllerMotion = MotionLayers[i].Motions[j];
					if (motionControllerMotion._Name == rMotionName)
					{
						MotionLayers[i].QueueMotion(motionControllerMotion, rParameter);
						return motionControllerMotion;
					}
				}
			}
			for (int k = 0; k < MotionLayers.Count; k++)
			{
				for (int l = 0; l < MotionLayers[k].Motions.Count; l++)
				{
					MotionControllerMotion motionControllerMotion2 = MotionLayers[k].Motions[l];
					if (motionControllerMotion2.GetType().Name == rMotionName)
					{
						MotionLayers[k].QueueMotion(motionControllerMotion2, rParameter);
						return motionControllerMotion2;
					}
				}
			}
			return null;
		}

		public IEnumerator WaitAfterActivateMotion(int rLayerIndex, Type rType)
		{
			if (rLayerIndex >= MotionLayers.Count)
			{
				yield break;
			}
			for (int i = 0; i < MotionLayers[rLayerIndex].Motions.Count; i++)
			{
				if (!(MotionLayers[rLayerIndex].Motions[i].GetType() == rType))
				{
					continue;
				}
				MotionControllerMotion lMotion = MotionLayers[rLayerIndex].Motions[i];
				if (!lMotion.IsActive && !lMotion.QueueActivation)
				{
					while (MotionLayers[rLayerIndex]._AnimatorTransitionID != 0)
					{
						yield return null;
					}
					ActivateMotion(lMotion);
					while (lMotion.IsActive || lMotion.QueueActivation)
					{
						yield return null;
					}
					break;
				}
			}
		}

		public IEnumerator WaitAfterActivateMotion(int rLayerIndex, string rName, int rParameter = 0)
		{
			if (rLayerIndex >= MotionLayers.Count)
			{
				yield break;
			}
			for (int i = 0; i < MotionLayers[rLayerIndex].Motions.Count; i++)
			{
				if (string.Compare(MotionLayers[rLayerIndex].Motions[i].Name, rName, ignoreCase: true) != 0)
				{
					continue;
				}
				MotionControllerMotion lMotion = MotionLayers[rLayerIndex].Motions[i];
				if (!lMotion.IsActive && !lMotion.QueueActivation)
				{
					while (MotionLayers[rLayerIndex]._AnimatorTransitionID != 0)
					{
						yield return null;
					}
					lMotion.Parameter = rParameter;
					ActivateMotion(lMotion);
					while (lMotion.IsActive || lMotion.QueueActivation)
					{
						yield return null;
					}
					break;
				}
			}
		}

		public IEnumerator WaitForCurrentMotion(int rLayerIndex, bool rIncludeQueued)
		{
			if (rLayerIndex < MotionLayers.Count)
			{
				MotionControllerMotion lMotion = MotionLayers[rLayerIndex].ActiveMotion;
				while (lMotion != null && (lMotion.IsActive || (rIncludeQueued && lMotion.QueueActivation)))
				{
					yield return null;
				}
			}
		}

		public void SetTargetRotation(Quaternion rRotation)
		{
			_UseSimulatedInput = true;
			mTargetRotation = rRotation;
			mIsTargetRotationSet = true;
		}

		public void SetTargetVelocity(Vector3 rVelocity, float rNormalizedSpeed = 0f)
		{
			_UseSimulatedInput = true;
			mTargetVelocity = rVelocity;
			mTargetNormalizedSpeed = rNormalizedSpeed;
			mIsTargetMovementSet = true;
			if (mTargetVelocity.sqrMagnitude > 0f)
			{
				mTargetPosition = Vector3.zero;
			}
		}

		public void SetTargetPosition(Vector3 rPosition, float rNormalizedSpeed)
		{
			_UseSimulatedInput = true;
			mTargetPosition = rPosition;
			mTargetNormalizedSpeed = rNormalizedSpeed;
			mIsTargetMovementSet = true;
			if (mTargetPosition.sqrMagnitude > 0f)
			{
				mTargetVelocity = Vector3.zero;
			}
		}

		public void ClearTarget()
		{
			_UseSimulatedInput = false;
			mTargetVelocity = Vector3.zero;
			mTargetPosition = Vector3.zero;
			mIsTargetMovementSet = false;
			mTargetRotation = Quaternion.identity;
			mIsTargetRotationSet = false;
			mForceStrafing = false;
			mTargetNormalizedSpeed = 1f;
		}

		public void ClearTargetPosition()
		{
			mTargetVelocity = Vector3.zero;
			mTargetPosition = Vector3.zero;
			mIsTargetMovementSet = false;
			mForceStrafing = false;
			mTargetNormalizedSpeed = 1f;
		}

		public void ClearTargetRotation()
		{
			mTargetRotation = Quaternion.identity;
			mIsTargetRotationSet = false;
		}

		public IEnumerator MoveAndRotateTo(Vector3 rPosition, Quaternion rRotation, float rTime = 0f, bool rSmooth = true, bool rMove = true, bool rRotate = true)
		{
			if (rTime == 0f)
			{
				if (rMove)
				{
					_ActorController.SetPosition(rPosition);
				}
				if (rRotate)
				{
					_ActorController.SetRotation(rRotation);
				}
				yield break;
			}
			float lPercent = 0f;
			float lStartTime = Time.time;
			Vector3 lOldPosition = _ActorController._Transform.position;
			Quaternion lOldRotation = _ActorController._Transform.rotation;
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
					_ActorController.SetPosition(position);
				}
				if (rRotate)
				{
					Quaternion rotation = Quaternion.Lerp(lOldRotation, rRotation, lPercent);
					_ActorController.SetRotation(rotation);
				}
				yield return null;
			}
		}

		private void ProcessUserInput()
		{
			float movementX = _InputSource.MovementX;
			float movementY = _InputSource.MovementY;
			float value = Mathf.Sqrt(movementX * movementX + movementY * movementY);
			State.InputMagnitudeTrend.Value = value;
			if (movementY == 0f && movementX == 0f)
			{
				State.InputX = 0f;
				State.InputY = 0f;
				State.InputForward = Vector3.zero;
				State.InputFromAvatarAngle = 0f;
				State.InputFromCameraAngle = 0f;
				_InputSource.InputFromCameraAngle = float.NaN;
				_InputSource.InputFromAvatarAngle = float.NaN;
				return;
			}
			State.InputX = movementX;
			State.InputY = movementY;
			State.InputForward = new Vector3(movementX, 0f, movementY);
			if (_CameraTransform == null)
			{
				if (_InputSource == null)
				{
					State.InputFromCameraAngle = 0f;
					State.InputFromAvatarAngle = 0f;
				}
				else
				{
					State.InputFromCameraAngle = _InputSource.InputFromCameraAngle;
					State.InputFromAvatarAngle = _InputSource.InputFromAvatarAngle;
				}
			}
			else
			{
				Quaternion quaternion = QuaternionExt.FromToRotation(_Transform.up, Vector3.up);
				Vector3 rFrom = quaternion * _Transform.forward;
				Vector3 vector = quaternion * _CameraTransform.forward;
				Vector3 rTo = Quaternion.LookRotation(vector, Vector3.up) * State.InputForward;
				State.InputFromCameraAngle = NumberHelper.GetHorizontalAngle(vector, rTo);
				State.InputFromAvatarAngle = NumberHelper.GetHorizontalAngle(rFrom, rTo);
				_InputSource.InputFromCameraAngle = ((State.InputMagnitudeTrend.Value == 0f) ? float.NaN : State.InputFromCameraAngle);
				_InputSource.InputFromAvatarAngle = ((State.InputMagnitudeTrend.Value == 0f) ? float.NaN : State.InputFromAvatarAngle);
			}
		}

		private void ProcessMovementInput()
		{
			Vector3 velocity = _ActorController.State.Velocity;
			if (velocity.sqrMagnitude <= 0.04f && mTargetPosition.sqrMagnitude == 0f && mTargetRotation == Quaternion.identity)
			{
				State.InputX = 0f;
				State.InputY = 0f;
				State.InputForward = Vector3.zero;
				State.InputFromCameraAngle = 0f;
				State.InputFromAvatarAngle = 0f;
				State.InputMagnitudeTrend.Value = 0f;
				return;
			}
			float num = 0f;
			Vector3 rResult = Vector3.zero;
			if (velocity.sqrMagnitude > 0.04f)
			{
				rResult = velocity;
				if (_MaxSpeed > 0f)
				{
					mTargetNormalizedSpeed = Mathf.Clamp01(rResult.magnitude / _MaxSpeed);
					if (mTargetNormalizedSpeed < 0.5f)
					{
						mTargetNormalizedSpeed = 0.5f;
					}
				}
			}
			else
			{
				NumberHelper.GetHorizontalDifference(_Transform.position, mTargetPosition, ref rResult);
			}
			num = ((!mIsTargetRotationSet) ? NumberHelper.GetHorizontalAngle(_Transform.forward, rResult.normalized) : NumberHelper.GetHorizontalAngle(mTargetRotation.Forward(), rResult.normalized, _Transform.up));
			float num2 = 0f;
			float num3 = 0f;
			if (rResult.magnitude < 0.001f)
			{
				num2 = 0f;
				num3 = 0f;
			}
			else
			{
				num2 = 0f;
				num3 = mTargetNormalizedSpeed;
			}
			Vector3 vector = Quaternion.AngleAxis(num, _Transform.up).Forward();
			num2 = vector.x * mTargetNormalizedSpeed;
			num3 = vector.z * mTargetNormalizedSpeed;
			State.InputForward = new Vector3(num2, 0f, num3);
			State.InputX = State.InputForward.x;
			State.InputY = State.InputForward.z;
			State.InputMagnitudeTrend.Value = Mathf.Sqrt(num2 * num2 + num3 * num3);
			Vector3 forward = base.transform.forward;
			forward.y = 0f;
			forward.Normalize();
			if (_CameraTransform == null)
			{
				State.InputFromCameraAngle = num;
			}
			else
			{
				Vector3 forward2 = _CameraTransform.forward;
				forward2.y = 0f;
				forward2.Normalize();
				Vector3 rTo = Quaternion.LookRotation(forward2) * State.InputForward;
				State.InputFromCameraAngle = NumberHelper.GetHorizontalAngle(forward2, rTo);
			}
			State.InputFromAvatarAngle = num;
		}

		private void ProcessSimulatedInput()
		{
			if (mTargetVelocity.sqrMagnitude == 0f && mTargetPosition.sqrMagnitude == 0f && mTargetRotation == Quaternion.identity)
			{
				State.InputX = 0f;
				State.InputY = 0f;
				State.InputForward = Vector3.zero;
				State.InputFromCameraAngle = 0f;
				State.InputFromAvatarAngle = 0f;
				State.InputMagnitudeTrend.Value = 0f;
				return;
			}
			float num = 0f;
			Vector3 rResult = Vector3.zero;
			if (mIsTargetMovementSet)
			{
				if (mTargetVelocity.sqrMagnitude > 0f)
				{
					rResult = mTargetVelocity;
					if (mTargetNormalizedSpeed == 0f && _MaxSpeed > 0f)
					{
						mTargetNormalizedSpeed = Mathf.Clamp01(rResult.magnitude / _MaxSpeed);
					}
				}
				else
				{
					NumberHelper.GetHorizontalDifference(_Transform.position, mTargetPosition, ref rResult);
				}
				num = ((!mIsTargetRotationSet) ? NumberHelper.GetHorizontalAngle(_Transform.forward, rResult.normalized) : NumberHelper.GetHorizontalAngle(mTargetRotation.Forward(), rResult.normalized, _Transform.up));
			}
			float num2 = 0f;
			float num3 = 0f;
			if (rResult.magnitude < 0.001f)
			{
				num2 = 0f;
				num3 = 0f;
			}
			else
			{
				num2 = 0f;
				num3 = mTargetNormalizedSpeed;
			}
			if (mIsTargetMovementSet && mTargetPosition.sqrMagnitude > 0f && (mIsTargetRotationSet || mForceStrafing))
			{
				Vector3 vector = Quaternion.AngleAxis(num, _Transform.up).Forward();
				num2 = vector.x * mTargetNormalizedSpeed;
				num3 = vector.z * mTargetNormalizedSpeed;
			}
			State.InputForward = new Vector3(num2, 0f, num3);
			State.InputX = State.InputForward.x;
			State.InputY = State.InputForward.z;
			State.InputMagnitudeTrend.Value = Mathf.Sqrt(num2 * num2 + num3 * num3);
			Vector3 forward = base.transform.forward;
			forward.y = 0f;
			forward.Normalize();
			if (_CameraTransform == null)
			{
				State.InputFromCameraAngle = num;
			}
			else
			{
				Vector3 forward2 = _CameraTransform.forward;
				forward2.y = 0f;
				forward2.Normalize();
				Vector3 rTo = Quaternion.LookRotation(forward2) * State.InputForward;
				State.InputFromCameraAngle = NumberHelper.GetHorizontalAngle(forward2, rTo);
			}
			State.InputFromAvatarAngle = num;
		}

		public int GetAnimatorMotionPhase(int rLayerIndex)
		{
			if (rLayerIndex >= State.AnimatorStates.Length)
			{
				return 0;
			}
			return State.AnimatorStates[rLayerIndex].MotionPhase;
		}

		public void SetAnimatorMotionPhase(int rLayerIndex, int rPhase)
		{
			if (rLayerIndex >= State.AnimatorStates.Length)
			{
				return;
			}
			if (State.AnimatorStates[rLayerIndex].MotionPhase != rPhase)
			{
				if (State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID == State.AnimatorStates[rLayerIndex].TransitionInfo.fullPathHash)
				{
					State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID = 0;
				}
				else
				{
					State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID = State.AnimatorStates[rLayerIndex].TransitionInfo.fullPathHash;
				}
			}
			State.AnimatorStates[rLayerIndex].MotionPhase = rPhase;
			State.AnimatorStates[rLayerIndex].MotionForm = 0;
			State.AnimatorStates[rLayerIndex].AutoClearMotionPhase = false;
			State.AnimatorStates[rLayerIndex].AutoClearMotionPhaseReady = false;
			if (rPhase != 0)
			{
				State.AnimatorStates[rLayerIndex].SetTime = Time.time;
			}
		}

		public void SetAnimatorMotionPhase(int rLayerIndex, int rPhase, bool rAutoClear)
		{
			if (rLayerIndex >= State.AnimatorStates.Length)
			{
				return;
			}
			if (State.AnimatorStates[rLayerIndex].MotionPhase != rPhase)
			{
				if (State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID == State.AnimatorStates[rLayerIndex].TransitionInfo.fullPathHash)
				{
					State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID = 0;
				}
				else
				{
					State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID = State.AnimatorStates[rLayerIndex].TransitionInfo.fullPathHash;
				}
			}
			State.AnimatorStates[rLayerIndex].MotionPhase = rPhase;
			State.AnimatorStates[rLayerIndex].MotionForm = 0;
			State.AnimatorStates[rLayerIndex].AutoClearMotionPhase = rAutoClear;
			State.AnimatorStates[rLayerIndex].AutoClearMotionPhaseReady = false;
			if (rPhase != 0)
			{
				State.AnimatorStates[rLayerIndex].SetTime = Time.time;
			}
		}

		public void SetAnimatorMotionPhase(int rLayerIndex, int rPhase, int rParameter)
		{
			if (rLayerIndex >= State.AnimatorStates.Length)
			{
				return;
			}
			if (State.AnimatorStates[rLayerIndex].MotionPhase != rPhase)
			{
				if (State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID == State.AnimatorStates[rLayerIndex].TransitionInfo.fullPathHash)
				{
					State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID = 0;
				}
				else
				{
					State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID = State.AnimatorStates[rLayerIndex].TransitionInfo.fullPathHash;
				}
			}
			State.AnimatorStates[rLayerIndex].MotionPhase = rPhase;
			State.AnimatorStates[rLayerIndex].MotionForm = 0;
			State.AnimatorStates[rLayerIndex].MotionParameter = rParameter;
			State.AnimatorStates[rLayerIndex].AutoClearMotionPhase = false;
			State.AnimatorStates[rLayerIndex].AutoClearMotionPhaseReady = false;
			if (rPhase != 0)
			{
				State.AnimatorStates[rLayerIndex].SetTime = Time.time;
			}
		}

		public void SetAnimatorMotionPhase(int rLayerIndex, int rPhase, int rParameter, bool rAutoClear)
		{
			if (rLayerIndex >= State.AnimatorStates.Length)
			{
				return;
			}
			if (State.AnimatorStates[rLayerIndex].MotionPhase != rPhase)
			{
				if (State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID == State.AnimatorStates[rLayerIndex].TransitionInfo.fullPathHash)
				{
					State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID = 0;
				}
				else
				{
					State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID = State.AnimatorStates[rLayerIndex].TransitionInfo.fullPathHash;
				}
			}
			State.AnimatorStates[rLayerIndex].MotionPhase = rPhase;
			State.AnimatorStates[rLayerIndex].MotionForm = 0;
			State.AnimatorStates[rLayerIndex].MotionParameter = rParameter;
			State.AnimatorStates[rLayerIndex].AutoClearMotionPhase = rAutoClear;
			State.AnimatorStates[rLayerIndex].AutoClearMotionPhaseReady = false;
			if (rPhase != 0)
			{
				State.AnimatorStates[rLayerIndex].SetTime = Time.time;
			}
		}

		public void SetAnimatorMotionPhase(int rLayerIndex, int rPhase, int rForm, int rParameter, bool rAutoClear)
		{
			if (rLayerIndex >= State.AnimatorStates.Length)
			{
				return;
			}
			if (State.AnimatorStates[rLayerIndex].MotionPhase != rPhase)
			{
				if (State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID == State.AnimatorStates[rLayerIndex].TransitionInfo.fullPathHash)
				{
					State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID = 0;
				}
				else
				{
					State.AnimatorStates[rLayerIndex].AutoClearActiveTransitionID = State.AnimatorStates[rLayerIndex].TransitionInfo.fullPathHash;
				}
			}
			State.AnimatorStates[rLayerIndex].MotionPhase = rPhase;
			State.AnimatorStates[rLayerIndex].MotionForm = rForm;
			State.AnimatorStates[rLayerIndex].MotionParameter = rParameter;
			State.AnimatorStates[rLayerIndex].AutoClearMotionPhase = rAutoClear;
			State.AnimatorStates[rLayerIndex].AutoClearMotionPhaseReady = false;
			if (rPhase != 0)
			{
				State.AnimatorStates[rLayerIndex].SetTime = Time.time;
			}
		}

		public void SetAnimatorMotionParameter(int rLayerIndex, int rParameter)
		{
			if (rLayerIndex < State.AnimatorStates.Length)
			{
				State.AnimatorStates[rLayerIndex].MotionParameter = rParameter;
			}
		}

		private void SetAnimatorProperties(ref MotionState rState, bool rUseTrendData)
		{
			if (_Animator == null)
			{
				return;
			}
			_Animator.SetBool("IsGrounded", _ActorController.State.IsGrounded);
			_Animator.SetInteger("Stance", _ActorController.State.Stance);
			if (MotionLayers.Count > 0 && rState.AnimatorStates.Length != 0 && ForcedInput.sqrMagnitude > 0f)
			{
				_Animator.SetFloat("InputX", ForcedInput.x);
				_Animator.SetFloat("InputY", ForcedInput.y);
				_Animator.SetFloat("InputMagnitude", Mathf.Sqrt(ForcedInput.x * ForcedInput.x + ForcedInput.y * ForcedInput.y));
				if (rState.AnimatorStates[0].MotionPhase == 0 && MotionLayers[0]._AnimatorTransitionID == 0)
				{
					ForcedInput = Vector2.zero;
				}
			}
			else
			{
				_Animator.SetFloat("InputX", rState.InputX);
				_Animator.SetFloat("InputY", rState.InputY);
				mMecanimUpdateDelay -= Time.deltaTime;
				if (!rUseTrendData || mMecanimUpdateDelay <= 0f)
				{
					_Animator.SetFloat("InputMagnitude", rState.InputMagnitudeTrend.Value);
				}
			}
			_Animator.SetFloat("InputMagnitudeAvg", rState.InputMagnitudeTrend.Average);
			_Animator.SetFloat("InputAngleFromAvatar", rState.InputFromAvatarAngle);
			_Animator.SetFloat("InputAngleFromCamera", rState.InputFromCameraAngle);
			for (int i = 0; i < rState.AnimatorStates.Length; i++)
			{
				if (i < MotionLayers.Count)
				{
					AnimatorLayerState animatorLayerState = rState.AnimatorStates[i];
					if (_AnimatorClearType == 0)
					{
						_Animator.SetInteger(MOTION_PHASE_NAMES[i], animatorLayerState.MotionPhase);
					}
					else
					{
						int integer = _Animator.GetInteger(MOTION_PHASE_NAMES[i]);
						if (animatorLayerState.MotionPhase != 0 || integer == 0 || (_AnimatorClearType == 1 && animatorLayerState.SetTime + _AnimatorClearDelay < Time.time))
						{
							_Animator.SetInteger(MOTION_PHASE_NAMES[i], animatorLayerState.MotionPhase);
						}
					}
					if (mUseMotionForms)
					{
						_Animator.SetInteger(MOTION_STYLE_NAMES[i], animatorLayerState.MotionForm);
					}
					_Animator.SetInteger(MOTION_PARAMETER_NAMES[i], animatorLayerState.MotionParameter);
					if (mUseMotionStateTimes)
					{
						_Animator.SetFloat(MOTION_STATE_TIME[i], animatorLayerState.StateInfo.normalizedTime % 1f);
					}
				}
				if (i < MotionLayers.Count && MotionLayers[i].ActiveMotion != null && !MotionLayers[i].ActiveMotion.HasAutoGeneratedCode && rState.AnimatorStates[i].AutoClearMotionPhase && rState.AnimatorStates[i].AutoClearMotionPhaseReady && rState.AnimatorStates[i].MotionPhase != 0)
				{
					rState.AnimatorStates[i].MotionPhase = 0;
					rState.AnimatorStates[i].AutoClearActiveTransitionID = 0;
				}
			}
		}

		private void OnAnimatorStateChange(int rAnimatorLayer)
		{
			for (int i = 0; i < MotionLayers.Count; i++)
			{
				if (MotionLayers[i].AnimatorLayerIndex == rAnimatorLayer)
				{
					MotionLayers[i].OnAnimatorStateChange(rAnimatorLayer, PrevState.AnimatorStates[rAnimatorLayer].StateInfo.fullPathHash, State.AnimatorStates[rAnimatorLayer].StateInfo.fullPathHash);
				}
			}
		}

		public void OnAnimatorMove()
		{
			if (Time.deltaTime == 0f)
			{
				return;
			}
			if (_Animator == null)
			{
				mRootMotionMovement = Vector3.zero;
				mRootMotionRotation = Quaternion.identity;
				return;
			}
			mRootMotionMovement = Quaternion.Inverse(_Transform.rotation) * (_Animator.deltaPosition * rootMotionScale);
			if (_IsTimeSmoothingEnabled)
			{
				mRootMotionMovement = mRootMotionMovement / Time.deltaTime * TimeManager.SmoothedDeltaTime;
			}
			mRootMotionRotation = _Animator.deltaRotation;
		}

		public void OnAnimatorIK(int rLayerIndex)
		{
			if (_Animator == null)
			{
				return;
			}
			for (int i = 0; i < MotionLayers.Count; i++)
			{
				MotionControllerLayer motionControllerLayer = MotionLayers[i];
				if (motionControllerLayer.AnimatorLayerIndex == rLayerIndex)
				{
					motionControllerLayer.ActiveMotion?.OnAnimatorIK(_Animator, rLayerIndex);
				}
			}
		}

		public void OnAnimationEvent(AnimationEvent rEvent)
		{
			int num = 0;
			if (rEvent != null && rEvent.isFiredByAnimator)
			{
				num = rEvent.animatorStateInfo.fullPathHash;
			}
			for (int i = 0; i < MotionLayers.Count; i++)
			{
				if (num == 0 || MotionLayers[i]._AnimatorStateID == num)
				{
					MotionLayers[i].OnAnimationEvent(rEvent);
					if (num != 0)
					{
						break;
					}
				}
			}
		}

		public void SendMessage(IMessage rMessage)
		{
			rMessage.IsSent = true;
			rMessage.IsHandled = false;
			OnMessageReceived(rMessage);
		}

		private void OnMessageReceived(IMessage rMessage)
		{
			for (int i = 0; i < MotionLayers.Count; i++)
			{
				MotionLayers[i].OnMessageReceived(rMessage);
				if (rMessage.IsHandled)
				{
					break;
				}
			}
		}

		public GameObject GetStoredGameObject(int rIndex)
		{
			if (rIndex < 0 || rIndex >= _StoredGameObjects.Count)
			{
				return null;
			}
			return _StoredGameObjects[rIndex];
		}

		public GameObject GetStoredGameObject(ref int rIndex)
		{
			if (rIndex < 0 || rIndex >= _StoredGameObjects.Count)
			{
				rIndex = -1;
				return null;
			}
			if (_StoredGameObjects[rIndex] == null)
			{
				rIndex = -1;
				return null;
			}
			return _StoredGameObjects[rIndex];
		}

		public int StoreGameObject(int rIndex, GameObject rObject)
		{
			int num = rIndex;
			if (rObject == null)
			{
				if (num >= 0 && num < _StoredGameObjects.Count)
				{
					_StoredGameObjects[num] = null;
					int num2 = _StoredGameObjects.Count - 1;
					while (num2 >= 0 && _StoredGameObjects[num2] == null)
					{
						_StoredGameObjects.RemoveAt(num2);
						num2--;
					}
				}
				num = -1;
			}
			else
			{
				if (num == -1)
				{
					num = _StoredGameObjects.Count;
					_StoredGameObjects.Add(null);
				}
				_StoredGameObjects[num] = rObject;
			}
			return num;
		}

		private void LoadAnimatorData()
		{
			AddAnimatorName("Start");
			AddAnimatorName("Any State");
			for (int i = 0; i < MotionLayers.Count; i++)
			{
				MotionLayers[i].LoadAnimatorData();
			}
		}

		public int AddAnimatorName(string rName)
		{
			int num = Animator.StringToHash(rName);
			if (!AnimatorStateNames.ContainsKey(num))
			{
				AnimatorStateNames.Add(num, rName);
			}
			if (!AnimatorStateIDs.ContainsKey(rName))
			{
				AnimatorStateIDs.Add(rName, num);
			}
			return num;
		}

		public bool CompareAnimatorStateName(int rLayerIndex, string rStateName)
		{
			if (State.AnimatorStates[rLayerIndex].StateInfo.fullPathHash == AnimatorStateIDs[rStateName])
			{
				return true;
			}
			if (State.AnimatorStates[rLayerIndex].TransitionInfo.fullPathHash == AnimatorStateIDs[rStateName])
			{
				return true;
			}
			return false;
		}

		public bool CompareAnimatorTransitionName(int rLayerIndex, string rTransitionName)
		{
			return State.AnimatorStates[rLayerIndex].TransitionInfo.fullPathHash == AnimatorStateIDs[rTransitionName];
		}

		public string GetAnimatorStateName()
		{
			string text = "";
			for (int i = 0; i < Animator.layerCount; i++)
			{
				text = GetAnimatorStateName(i);
				if (text.Length > 0)
				{
					break;
				}
			}
			return text;
		}

		public string GetAnimatorStateAndTransitionName()
		{
			int fullPathHash = State.AnimatorStates[0].StateInfo.fullPathHash;
			int fullPathHash2 = State.AnimatorStates[0].TransitionInfo.fullPathHash;
			return AnimatorHashToString(fullPathHash, fullPathHash2);
		}

		public string GetAnimatorStateName(int rLayerIndex)
		{
			string result = "";
			int fullPathHash = State.AnimatorStates[rLayerIndex].StateInfo.fullPathHash;
			if (AnimatorStateNames.ContainsKey(fullPathHash))
			{
				result = AnimatorStateNames[fullPathHash];
			}
			return result;
		}

		public string GetAnimatorStateTransitionName(int rLayerIndex)
		{
			string result = "";
			int fullPathHash = State.AnimatorStates[rLayerIndex].StateInfo.fullPathHash;
			int fullPathHash2 = State.AnimatorStates[rLayerIndex].TransitionInfo.fullPathHash;
			if (fullPathHash2 != 0 && AnimatorStateNames.ContainsKey(fullPathHash2))
			{
				result = AnimatorStateNames[fullPathHash2];
			}
			else
			{
				fullPathHash2 = State.AnimatorStates[rLayerIndex].TransitionInfo.nameHash;
				if (fullPathHash2 != 0 && AnimatorStateNames.ContainsKey(fullPathHash2))
				{
					result = AnimatorStateNames[fullPathHash2];
				}
				else if (AnimatorStateNames.ContainsKey(fullPathHash))
				{
					result = AnimatorStateNames[fullPathHash];
				}
			}
			return result;
		}

		public string AnimatorHashToString(int rStateID, int rTransitionID)
		{
			string arg = (AnimatorStateNames.ContainsKey(rStateID) ? AnimatorStateNames[rStateID] : rStateID.ToString());
			string arg2 = (AnimatorStateNames.ContainsKey(rTransitionID) ? AnimatorStateNames[rTransitionID] : rTransitionID.ToString());
			return $"state:{arg} trans:{arg2}";
		}

		public string StateHashToString(int rStateID)
		{
			if (!AnimatorStateNames.ContainsKey(rStateID))
			{
				return rStateID.ToString();
			}
			return AnimatorStateNames[rStateID];
		}

		public string TransitionHashToString(int rTransitionID)
		{
			if (!AnimatorStateNames.ContainsKey(rTransitionID))
			{
				return rTransitionID.ToString();
			}
			return AnimatorStateNames[rTransitionID];
		}

		public string AnimatorHashToString(AnimatorStateInfo rState, AnimatorTransitionInfo rTransition)
		{
			string text = "0";
			string text2 = "0";
			int fullPathHash = rState.fullPathHash;
			text = ((fullPathHash == 0) ? fullPathHash.ToString() : (AnimatorStateNames.ContainsKey(fullPathHash) ? AnimatorStateNames[fullPathHash] : fullPathHash.ToString()));
			int fullPathHash2 = rTransition.fullPathHash;
			if (fullPathHash2 != 0)
			{
				if (AnimatorStateNames.ContainsKey(fullPathHash2))
				{
					text2 = AnimatorStateNames[fullPathHash2];
				}
				else
				{
					fullPathHash2 = rTransition.nameHash;
					text2 = ((!AnimatorStateNames.ContainsKey(fullPathHash2)) ? fullPathHash2.ToString() : AnimatorStateNames[fullPathHash2]);
				}
			}
			return string.Format("state[{1}]:{0} trans[{3}]:{2}", text, rState.normalizedTime.ToString("f3"), text2, (rTransition.normalizedTime - (float)(int)rTransition.normalizedTime).ToString("f3"));
		}

		public IBaseCameraRig ExtractCameraRig(Transform rCamera)
		{
			if (rCamera == null)
			{
				return null;
			}
			Transform transform = rCamera;
			while (transform != null)
			{
				IBaseCameraRig[] components = InterfaceHelper.GetComponents<IBaseCameraRig>(transform.gameObject);
				if (components != null && components.Length != 0)
				{
					for (int i = 0; i < components.Length; i++)
					{
						MonoBehaviour monoBehaviour = (MonoBehaviour)components[i];
						if (monoBehaviour.enabled && monoBehaviour.gameObject.activeSelf)
						{
							return components[i];
						}
					}
				}
				transform = transform.parent;
			}
			return null;
		}

		private void DetermineTrendData()
		{
			if (State.InputMagnitudeTrend.Value == PrevState.InputMagnitudeTrend.Value)
			{
				if (mSpeedTrendDirection != 0)
				{
					mSpeedTrendDirection = 0;
				}
			}
			else if (State.InputMagnitudeTrend.Value < PrevState.InputMagnitudeTrend.Value)
			{
				if (mSpeedTrendDirection != 1)
				{
					mSpeedTrendDirection = 1;
					if (mMecanimUpdateDelay <= 0f)
					{
						mMecanimUpdateDelay = 0.2f;
					}
				}
			}
			else if (State.InputMagnitudeTrend.Value > PrevState.InputMagnitudeTrend.Value && mSpeedTrendDirection != 2)
			{
				mSpeedTrendDirection = 2;
				if (mMecanimUpdateDelay <= 0f)
				{
					mMecanimUpdateDelay = 0.2f;
				}
			}
		}

		private void OnDrawGizmos()
		{
			for (int i = 0; i < MotionLayers.Count; i++)
			{
				MotionLayers[i].OnDrawGizmos();
			}
		}

		protected void Awake()
		{
			if (GetComponent<ITValleMotionControllerUpdater>() == null)
			{
				base.gameObject.AddComponent<DefaultMotionControllerUpdater>();
			}
			Awake_();
			if (_Animator != null)
			{
				_Animator.gameObject.AddComponent<MotionControllerAnimatorEventsListiner>();
			}
		}

		public void DoStart()
		{
			if (!m_stared)
			{
				Start();
			}
		}

		public void FixedUpdateMotion()
		{
			FixedUpdate_();
		}
	}
}
