using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using com.ootii.Geometry;
using com.ootii.Graphics;
using com.ootii.Helpers;
using com.ootii.Physics;
using com.ootii.Utilities;
using com.ootii.Utilities.Debug;

namespace com.ootii.Actors
{
	[Serializable]
	[AddComponentMenu("ootii/Actor Controller")]
	public class ActorController : BaseSystemController, ICharacterController
	{
		public const float EPSILON = 0.0001f;

		public const float EPSILON_SQR = 1E-08f;

		public const float ONE_OVER_COS45 = 1.4142135f;

		public const float COLLISION_BUFFER = 0.001f;

		public const float MAX_SEGMENTS = 20f;

		public const float MAX_GROUNDING_ANGLE = 85f;

		public bool _IsEnabled = true;

		public bool _UseTransformPosition;

		public bool _UseTransformRotation = true;

		public bool _ProcessInLateUpdate = true;

		public int _StateCount = 20;

		public bool _InvertRotationOrder;

		public bool _ExtrapolatePhysics;

		public bool _IsGravityEnabled = true;

		public bool _IsGravityRelative;

		public Vector3 _Gravity = new Vector3(0f, 0f, 0f);

		public bool _ApplyGravityInFixedUpdate;

		public float _Height = 1.8f;

		public float _Radius = 0.35f;

		public float _Mass = 2f;

		protected Vector3 mCenter = new Vector3(0f, 0.9f, 0f);

		public float _SkinWidth = 0.01f;

		public float _AltSkinWidth = 0.5f;

		public float _GroundingStartOffset = 1f;

		public float _GroundingDistance = 3f;

		public bool _IsGroundingLayersEnabled;

		public int _GroundingLayers = 1;

		public float _GroundDampenFactor = 0.92f;

		public float _BaseRadius = 0.1f;

		public bool _FixGroundPenetration = true;

		public bool _ForceGrounding = true;

		public float _ForceGroundingDistance = 0.3f;

		public bool _IsCollisionEnabled = true;

		public bool _StopOnRotationCollision;

		public bool _AllowPushback;

		public int _CollisionLayers = 1;

		public float _OverlapRadius = 0.9f;

		public Vector3 _OverlapCenter = new Vector3(0f, 0.9f, 0f);

		public bool _IsSlidingEnabled;

		public float _MinSlopeAngle = 20f;

		public float _MinSlopeGravityCoefficient = 1f;

		public float _MaxSlopeAngle = 45f;

		public bool _UseStepHeightWithMaxSlope = true;

		public float _SlopeMovementStep = 0.01f;

		public bool _OrientToGround;

		public bool _KeepOrientationInAir;

		public float _OrientToGroundDistance = 2f;

		public float _OrientToGroundSpeed = 1f;

		public float _MinOrientToGroundAngleForSpeed = 5f;

		public float _MaxStepHeight = 0.3f;

		public float _MinStepDepth = 0.25f;

		public float _StepUpSpeed = 0.75f;

		public float _MaxStepUpAngle = 5f;

		public float _StepDownSpeed = 0.75f;

		public bool _FreezePositionX;

		public bool _FreezePositionY;

		public bool _FreezePositionZ;

		public bool _FreezeRotationX;

		public bool _FreezeRotationY;

		public bool _FreezeRotationZ;

		protected bool mOverrideProcessing;

		public bool _ShowDebug;

		[NonSerialized]
		public List<BodyShape> BodyShapes = new List<BodyShape>();

		protected float mGroundedDuration;

		protected float mFallDuration;

		protected Quaternion mYaw = Quaternion.identity;

		protected Quaternion mTilt = Quaternion.identity;

		protected ActorState mState = new ActorState();

		protected ActorState mPrevState = new ActorState();

		private Vector3 mAccumulatedVelocity = Vector3.zero;

		private Vector3 mAccumulatedMovement = Vector3.zero;

		private Vector3 mAccumulatedForceVelocity = Vector3.zero;

		protected List<Force> mAppliedForces = new List<Force>();

		protected bool mIgnoreUseTransform;

		protected ControllerLateUpdateDelegate mOnControllerPreLateUpdate;

		protected ControllerLateUpdateDelegate mOnControllerPostLateUpdate;

		protected ControllerMoveDelegate mOnPreControllerMove;

		protected int mStateIndex;

		protected ActorState[] mStates;

		protected float mFixedUpdates;

		protected Vector3 mWorldUp = Vector3.up;

		protected float mOrientToSpeed;

		protected Vector3 mOrientToGroundNormal = Vector3.up;

		protected Vector3 mOrientToGroundNormalTarget = Vector3.up;

		protected Transform mTargetGround;

		protected Vector3 mTargetGroundNormal = Vector3.zero;

		protected Quaternion mTargetRotation = new Quaternion(float.MaxValue, 0f, 0f, 0f);

		protected Quaternion mTargetRotate = Quaternion.identity;

		protected Quaternion mTargetTilt = Quaternion.identity;

		protected Vector3 mTargetRotationVelocity = Vector3.zero;

		protected Vector3 mTargetPosition = new Vector3(float.MaxValue, 0f, 0f);

		protected Vector3 mTargetMove = Vector3.zero;

		protected Vector3 mTargetVelocity = Vector3.zero;

		protected Vector3 mBorrowedFixedMovement = Vector3.zero;

		protected float mCurrentStepSpeed;

		protected List<BodyShapeHit> mBodyShapeHits = new List<BodyShapeHit>();

		[SerializeField]
		protected List<string> mBodyShapeDefinitions = new List<string>();

		[NonSerialized]
		protected List<Collider> mIgnoreCollisions;

		protected List<Transform> mIgnoreTransforms;

		protected Vector3 mSmoothStepModifier = Vector3.zero;

		public int EditorBodyShapeIndex;

		public bool EditorShowAdvanced;

		public bool EditorCollideWithObjects = true;

		public bool EditorWalkOnWalls;

		public bool EditorSlideOnSlopes;

		public bool EditorRespondToColliders;

		public bool IsEnabled
		{
			get
			{
				return _IsEnabled;
			}
			set
			{
				_IsEnabled = value;
				if (_IsEnabled)
				{
					ProcessGrounding(_Transform.position, Vector3.zero, _Transform.up, _Transform.up, _BaseRadius, out var _);
					mState.PrevGround = mState.Ground;
					mState.Position = _Transform.position;
					mState.Rotation = _Transform.rotation;
					mPrevState.Ground = mState.Ground;
					mPrevState.Position = _Transform.position;
					mPrevState.Rotation = _Transform.rotation;
				}
			}
		}

		public bool UseTransformPosition
		{
			get
			{
				return _UseTransformPosition;
			}
			set
			{
				_UseTransformPosition = value;
				if (!_UseTransformPosition)
				{
					_Transform.rotation.DecomposeSwingTwist(_Transform.up, ref mTilt, ref mYaw);
				}
			}
		}

		public bool UseTransformRotation
		{
			get
			{
				return _UseTransformRotation;
			}
			set
			{
				_UseTransformRotation = value;
			}
		}

		public bool ProcessInLateUpdate
		{
			get
			{
				return _ProcessInLateUpdate;
			}
			set
			{
				_ProcessInLateUpdate = value;
			}
		}

		public int StateCount
		{
			get
			{
				return _StateCount;
			}
			set
			{
				if (value > 0 && value != _StateCount)
				{
					_StateCount = value;
					if (mStateIndex >= _StateCount)
					{
						mStateIndex = _StateCount - 1;
					}
					if (mStates != null)
					{
						Array.Resize(ref mStates, _StateCount);
					}
				}
			}
		}

		public bool InvertRotationOrder
		{
			get
			{
				return _InvertRotationOrder;
			}
			set
			{
				_InvertRotationOrder = value;
			}
		}

		public bool ExtrapolatePhysics
		{
			get
			{
				return _ExtrapolatePhysics;
			}
			set
			{
				_ExtrapolatePhysics = value;
			}
		}

		public bool IsGravityEnabled
		{
			get
			{
				return _IsGravityEnabled;
			}
			set
			{
				_IsGravityEnabled = value;
			}
		}

		public bool IsGravityRelative
		{
			get
			{
				return _IsGravityRelative;
			}
			set
			{
				_IsGravityRelative = value;
			}
		}

		public Vector3 Gravity
		{
			get
			{
				return _Gravity;
			}
			set
			{
				_Gravity = value;
			}
		}

		public bool ApplyGravityInFixedUpdate
		{
			get
			{
				return _ApplyGravityInFixedUpdate;
			}
			set
			{
				_ApplyGravityInFixedUpdate = value;
			}
		}

		public float Height
		{
			get
			{
				if (_Height <= 0f)
				{
					for (int i = 0; i < BodyShapes.Count; i++)
					{
						float num = 0f;
						BodyShape bodyShape = BodyShapes[i];
						Transform transform = ((bodyShape._Transform != null) ? bodyShape._Transform : bodyShape._Parent);
						num = Vector3.Distance(transform.position + transform.rotation * bodyShape._Offset + bodyShape._Parent.up * bodyShape.Radius, _Transform.position);
						if (BodyShapes[i] is BodyCapsule)
						{
							BodyCapsule bodyCapsule = BodyShapes[i] as BodyCapsule;
							Transform transform2 = ((bodyCapsule._EndTransform != null) ? bodyCapsule._EndTransform : bodyCapsule._Parent);
							num = Mathf.Max(Vector3.Distance(transform2.position + transform2.rotation * bodyCapsule._EndOffset + bodyCapsule._Parent.up * bodyCapsule.Radius, _Transform.position), num);
						}
						_Height = Mathf.Max(num, _Height);
					}
				}
				return _Height;
			}
			set
			{
				_Height = value;
				mCenter.y = _Height * 0.5f;
			}
		}

		public float Radius
		{
			get
			{
				return _Radius;
			}
			set
			{
				_Radius = value;
			}
		}

		public float Mass
		{
			get
			{
				return _Mass;
			}
			set
			{
				_Mass = value;
			}
		}

		public Vector3 Center => mCenter;

		public float SkinWidth
		{
			get
			{
				return _SkinWidth;
			}
			set
			{
				_SkinWidth = value;
			}
		}

		public float AltSkinWidth
		{
			get
			{
				return _AltSkinWidth;
			}
			set
			{
				_AltSkinWidth = value;
			}
		}

		public float GroundingStartOffset
		{
			get
			{
				return _GroundingStartOffset;
			}
			set
			{
				_GroundingStartOffset = value;
			}
		}

		public float GroundingDistance
		{
			get
			{
				return _GroundingDistance;
			}
			set
			{
				_GroundingDistance = value;
			}
		}

		public bool IsGroundingLayersEnabled
		{
			get
			{
				return _IsGroundingLayersEnabled;
			}
			set
			{
				_IsGroundingLayersEnabled = value;
			}
		}

		public int GroundingLayers
		{
			get
			{
				return _GroundingLayers;
			}
			set
			{
				_GroundingLayers = value;
			}
		}

		public float GroundDampenFactor
		{
			get
			{
				return _GroundDampenFactor;
			}
			set
			{
				_GroundDampenFactor = value;
			}
		}

		public float BaseRadius
		{
			get
			{
				return _BaseRadius;
			}
			set
			{
				_BaseRadius = value;
			}
		}

		public bool FixGroundPenetration
		{
			get
			{
				return _FixGroundPenetration;
			}
			set
			{
				_FixGroundPenetration = value;
			}
		}

		public bool ForceGrounding
		{
			get
			{
				return _ForceGrounding;
			}
			set
			{
				_ForceGrounding = value;
			}
		}

		public float ForceGroundingDistance
		{
			get
			{
				return _ForceGroundingDistance;
			}
			set
			{
				_ForceGroundingDistance = value;
			}
		}

		public bool IsCollsionEnabled
		{
			get
			{
				return _IsCollisionEnabled;
			}
			set
			{
				_IsCollisionEnabled = value;
			}
		}

		public bool StopOnRotationCollision
		{
			get
			{
				return _StopOnRotationCollision;
			}
			set
			{
				_StopOnRotationCollision = value;
			}
		}

		public bool AllowPushback
		{
			get
			{
				return _AllowPushback;
			}
			set
			{
				_AllowPushback = value;
			}
		}

		public int CollisionLayers
		{
			get
			{
				return _CollisionLayers;
			}
			set
			{
				_CollisionLayers = value;
			}
		}

		public float OverlapRadius
		{
			get
			{
				return _OverlapRadius;
			}
			set
			{
				_OverlapRadius = value;
			}
		}

		public Vector3 OverlapCenter
		{
			get
			{
				return _OverlapCenter;
			}
			set
			{
				_OverlapCenter = value;
			}
		}

		public bool IsSlidingEnabled
		{
			get
			{
				return _IsSlidingEnabled;
			}
			set
			{
				_IsSlidingEnabled = value;
			}
		}

		public float MinSlopeAngle
		{
			get
			{
				return _MinSlopeAngle;
			}
			set
			{
				_MinSlopeAngle = value;
			}
		}

		public float MinSlopeGravityCoefficient
		{
			get
			{
				return _MinSlopeGravityCoefficient;
			}
			set
			{
				_MinSlopeGravityCoefficient = value;
			}
		}

		public float MaxSlopeAngle
		{
			get
			{
				return _MaxSlopeAngle;
			}
			set
			{
				_MaxSlopeAngle = value;
			}
		}

		public bool UseStepHeightWithMaxSlope
		{
			get
			{
				return _UseStepHeightWithMaxSlope;
			}
			set
			{
				_UseStepHeightWithMaxSlope = value;
			}
		}

		public float SlopeMovementStep
		{
			get
			{
				return _SlopeMovementStep;
			}
			set
			{
				_SlopeMovementStep = value;
			}
		}

		public bool OrientToGround
		{
			get
			{
				return _OrientToGround;
			}
			set
			{
				_OrientToGround = value;
				if (_OrientToGround)
				{
					mOrientToGroundNormal = _Transform.up;
					_Transform.rotation.DecomposeSwingTwist(Vector3.up, ref mTilt, ref mYaw);
					return;
				}
				mState.IsTilting = true;
				if (_Transform.up == Vector3.up)
				{
					mYaw = _Transform.rotation;
					mTilt = Quaternion.identity;
				}
			}
		}

		public bool KeepOrientationInAir
		{
			get
			{
				return _KeepOrientationInAir;
			}
			set
			{
				_KeepOrientationInAir = value;
			}
		}

		public float OrientToGroundDistance
		{
			get
			{
				return _OrientToGroundDistance;
			}
			set
			{
				_OrientToGroundDistance = value;
			}
		}

		public float OrientToGroundSpeed
		{
			get
			{
				return _OrientToGroundSpeed;
			}
			set
			{
				_OrientToGroundSpeed = value;
			}
		}

		public float MinOrientToGroundAngleForSpeed
		{
			get
			{
				return _MinOrientToGroundAngleForSpeed;
			}
			set
			{
				_MinOrientToGroundAngleForSpeed = value;
			}
		}

		public float MaxStepHeight
		{
			get
			{
				return _MaxStepHeight;
			}
			set
			{
				_MaxStepHeight = value;
			}
		}

		public float MinStepDepth
		{
			get
			{
				return _MinStepDepth;
			}
			set
			{
				_MinStepDepth = value;
			}
		}

		public float StepUpSpeed
		{
			get
			{
				return _StepUpSpeed;
			}
			set
			{
				_StepUpSpeed = value;
			}
		}

		public float MaxStepUpAngle
		{
			get
			{
				return _MaxStepUpAngle;
			}
			set
			{
				_MaxStepUpAngle = value;
			}
		}

		public float StepDownSpeed
		{
			get
			{
				return _StepDownSpeed;
			}
			set
			{
				_StepDownSpeed = value;
			}
		}

		public bool FreezePositionX
		{
			get
			{
				return _FreezePositionX;
			}
			set
			{
				_FreezePositionX = value;
			}
		}

		public bool FreezePositionY
		{
			get
			{
				return _FreezePositionY;
			}
			set
			{
				_FreezePositionY = value;
			}
		}

		public bool FreezePositionZ
		{
			get
			{
				return _FreezePositionZ;
			}
			set
			{
				_FreezePositionZ = value;
			}
		}

		public bool FreezeRotationX
		{
			get
			{
				return _FreezeRotationX;
			}
			set
			{
				_FreezeRotationX = value;
			}
		}

		public bool FreezeRotationY
		{
			get
			{
				return _FreezeRotationY;
			}
			set
			{
				_FreezeRotationY = value;
			}
		}

		public bool FreezeRotationZ
		{
			get
			{
				return _FreezeRotationZ;
			}
			set
			{
				_FreezeRotationZ = value;
			}
		}

		public bool OverrideProcessing
		{
			get
			{
				return mOverrideProcessing;
			}
			set
			{
				mOverrideProcessing = value;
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

		public bool IsGrounded => mState.IsGrounded;

		public float GroundedDuration => mGroundedDuration;

		public float FallDuration => mFallDuration;

		public Quaternion Rotation => _Transform.rotation;

		public Quaternion Yaw
		{
			get
			{
				return mYaw;
			}
			set
			{
				mYaw = value;
				_Transform.rotation = (_InvertRotationOrder ? (mYaw * mTilt) : (mTilt * mYaw));
			}
		}

		public Quaternion Tilt
		{
			get
			{
				return mTilt;
			}
			set
			{
				mTilt = value;
				_Transform.rotation = (_InvertRotationOrder ? (mYaw * mTilt) : (mTilt * mYaw));
			}
		}

		public Vector3 Position => _Transform.position;

		public Vector3 Velocity => mState.Velocity;

		public bool PrevIsGrounded => mPrevState.IsGrounded;

		public Vector3 PrevPosition => mPrevState.Position;

		public Vector3 PrevVelocity => mPrevState.Velocity;

		public ActorState State
		{
			get
			{
				return mState;
			}
			set
			{
				mState = value;
			}
		}

		public ActorState PrevState
		{
			get
			{
				return mPrevState;
			}
			set
			{
				mPrevState = value;
			}
		}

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

		public bool IgnoreUseTransform
		{
			get
			{
				return mIgnoreUseTransform;
			}
			set
			{
				mIgnoreUseTransform = value;
			}
		}

		public ControllerLateUpdateDelegate OnControllerPreLateUpdate
		{
			get
			{
				return mOnControllerPreLateUpdate;
			}
			set
			{
				mOnControllerPreLateUpdate = value;
			}
		}

		public ControllerLateUpdateDelegate OnControllerPostLateUpdate
		{
			get
			{
				return mOnControllerPostLateUpdate;
			}
			set
			{
				mOnControllerPostLateUpdate = value;
			}
		}

		public ControllerMoveDelegate OnPreControllerMove
		{
			get
			{
				return mOnPreControllerMove;
			}
			set
			{
				mOnPreControllerMove = value;
			}
		}

		public int StateIndex => mStateIndex;

		public ActorState[] States => mStates;

		public float FixedUpdates => mFixedUpdates;

		public int IgnoreCollisionCount
		{
			get
			{
				if (mIgnoreCollisions == null)
				{
					return 0;
				}
				return mIgnoreCollisions.Count;
			}
		}

		public event Action<ActorController> stared;

		protected override void Awake_()
		{
			base.Awake_();
		}

		protected override void Start()
		{
			mCenter.y = _Height * 0.5f;
			mStates = new ActorState[_StateCount];
			for (int i = 0; i < mStates.Length; i++)
			{
				mStates[i] = new ActorState();
			}
			mPrevState = mStates[mStates.Length - 2];
			mState = mStates[mStates.Length - 1];
			_Transform = base.transform;
			mOrientToGroundNormal = _Transform.up;
			_Transform.rotation.DecomposeSwingTwist(Vector3.up, ref mTilt, ref mYaw);
			DeserializeBodyShapes();
			for (int j = 0; j < BodyShapes.Count; j++)
			{
				if (BodyShapes[j]._UseUnityColliders)
				{
					BodyShapes[j].CreateUnityColliders();
				}
			}
			ProcessGrounding(_Transform.position, Vector3.zero, _Transform.up, _Transform.up, _BaseRadius, out var _);
			mState.PrevGround = mState.Ground;
			mState.Position = _Transform.position;
			mState.Rotation = _Transform.rotation;
			mPrevState.Ground = mState.Ground;
			mPrevState.Position = _Transform.position;
			mPrevState.Rotation = _Transform.rotation;
			base.Start();
			if (this.stared != null)
			{
				this.stared(this);
			}
			this.stared = null;
		}

		public void AddImpulse(Vector3 rForce)
		{
			if (mUpdateIndex == 1)
			{
				if (mAppliedForces == null)
				{
					mAppliedForces = new List<Force>();
				}
				Force force = Force.Allocate();
				force.Type = ForceMode.Impulse;
				force.Value = rForce;
				force.StartTime = Time.time;
				force.Duration = 0f;
				mAppliedForces.Add(force);
				mIgnoreUseTransform = true;
			}
		}

		public void AddForce(Vector3 rForce, float rDuration)
		{
			if (mUpdateIndex == 1)
			{
				if (mAppliedForces == null)
				{
					mAppliedForces = new List<Force>();
				}
				Force force = Force.Allocate();
				force.Type = ForceMode.Force;
				force.Value = rForce;
				force.StartTime = Time.time;
				force.Duration = rDuration;
				mAppliedForces.Add(force);
				mIgnoreUseTransform = true;
			}
		}

		protected override void FixedUpdate_()
		{
			base.FixedUpdate_();
			mFixedUpdates = 0f;
			if (mState.IsGrounded)
			{
				mAccumulatedForceVelocity = Vector3.zero;
			}
			Vector3 vector = ProcessForces(Time.fixedDeltaTime);
			mAccumulatedForceVelocity += vector;
			mWorldUp = Vector3.up;
			if (_IsGravityRelative)
			{
				if (mState.IsGrounded)
				{
					mWorldUp = Vector3.zero;
					int num = Mathf.Min(_StateCount, 20);
					for (int i = 0; i < num; i++)
					{
						int num2 = ((mStateIndex + i < _StateCount) ? (mStateIndex + i) : (mStateIndex + i - _StateCount));
						if (mStates[num2] != null)
						{
							mWorldUp += mStates[num2].GroundSurfaceDirectNormal;
						}
					}
					mWorldUp = mWorldUp.normalized;
				}
				else
				{
					mWorldUp = Vector3.up;
					if (mTargetGroundNormal.sqrMagnitude > 0f)
					{
						mWorldUp = mTargetGroundNormal;
					}
					else if (_KeepOrientationInAir || (mAccumulatedForceVelocity.sqrMagnitude == 0f && mState.GroundSurfaceDistance < _OrientToGroundDistance))
					{
						if (mState.GroundSurfaceDirectNormal.sqrMagnitude == 0f)
						{
							mWorldUp = _Transform.up;
						}
						else
						{
							mWorldUp = mState.GroundSurfaceDirectNormal;
						}
					}
				}
			}
			else if (_Gravity.sqrMagnitude > 0f)
			{
				mWorldUp = -_Gravity.normalized;
			}
			else if (UnityEngine.Physics.gravity.sqrMagnitude > 0f)
			{
				mWorldUp = -UnityEngine.Physics.gravity.normalized;
			}
			if (mState.IsGrounded)
			{
				Vector3 vector2 = Vector3.Project(mAccumulatedVelocity, mWorldUp);
				if (Vector3.Dot(vector2.normalized, mWorldUp) <= 0f)
				{
					Vector3 vector3 = mAccumulatedVelocity - vector2;
					vector2 = Vector3.zero;
					vector3 *= _GroundDampenFactor;
					mAccumulatedVelocity = vector2 + vector3;
				}
			}
			Vector3 zero = Vector3.zero;
			if (_IsGravityEnabled && _ApplyGravityInFixedUpdate)
			{
				zero = ((_Gravity.sqrMagnitude == 0f) ? UnityEngine.Physics.gravity : _Gravity);
				if (_IsGravityRelative)
				{
					zero = -mWorldUp * zero.magnitude;
				}
				mAccumulatedVelocity += zero * Time.fixedDeltaTime;
			}
			mAccumulatedVelocity += vector;
			if (mAccumulatedVelocity.sqrMagnitude > 0f && _ApplyGravityInFixedUpdate)
			{
				Vector3 vector4 = mAccumulatedVelocity * Time.fixedDeltaTime;
				if (vector4.sqrMagnitude < mBorrowedFixedMovement.sqrMagnitude)
				{
					vector4 = Vector3.zero;
				}
				else
				{
					vector4 -= mBorrowedFixedMovement;
				}
				mAccumulatedMovement += vector4;
			}
			mBorrowedFixedMovement = Vector3.zero;
		}

		protected override void LateUpdate_()
		{
			base.LateUpdate_();
			if (mOnControllerPostLateUpdate == null)
			{
				return;
			}
			if (mUpdateCount > 0)
			{
				for (int i = 1; i <= mUpdateCount; i++)
				{
					mOnControllerPostLateUpdate(this, _DeltaTime, i);
				}
			}
			else
			{
				mOnControllerPostLateUpdate(this, _DeltaTime, 0);
			}
		}

		public override void ControllerUpdate(float rDeltaTime, int rUpdateIndex)
		{
			if (!_ProcessInLateUpdate)
			{
				InternalUpdate(rDeltaTime, rUpdateIndex);
			}
		}

		public override void ControllerLateUpdate(float rDeltaTime, int rUpdateIndex)
		{
			if (_ProcessInLateUpdate)
			{
				InternalUpdate(rDeltaTime, rUpdateIndex);
			}
		}

		public void ForceInternalUpdate(float rDeltaTime)
		{
			InternalUpdate(rDeltaTime, 1);
		}

		private void InternalUpdate(float rDeltaTime, int rUpdateIndex)
		{
			if (rUpdateIndex == 0)
			{
				return;
			}
			Vector3 up = _Transform.up;
			if (mOnControllerPreLateUpdate != null)
			{
				mOnControllerPreLateUpdate(this, rDeltaTime, rUpdateIndex);
			}
			if (!_IsEnabled)
			{
				return;
			}
			mPrevState = mState;
			mStateIndex = ActorState.Shift(ref mStates, mStateIndex);
			mState = mStates[mStateIndex];
			for (int i = 0; i < BodyShapes.Count; i++)
			{
				BodyShapes[i].LateUpdate();
			}
			Quaternion identity = Quaternion.identity;
			Quaternion identity2 = Quaternion.identity;
			if (!mIgnoreUseTransform && _UseTransformPosition && _UseTransformRotation)
			{
				mTargetRotate = Quaternion.identity;
				mTargetRotation = Quaternion.identity;
				mTargetRotation.x = float.MaxValue;
				mTargetRotationVelocity = Vector3.zero;
				Quaternion rotation = _Transform.rotation;
				rotation.DecomposeSwingTwist(_Transform.up, ref mTilt, ref mYaw);
				mState.Rotation = rotation;
				mState.RotationYaw = mYaw;
				mState.RotationTilt = mTilt;
			}
			else if (mTargetRotation.x != float.MaxValue)
			{
				mYaw = mTargetRotation;
				mTilt = mTargetTilt;
				mState.Rotation = (_InvertRotationOrder ? (mYaw * mTilt) : (mTilt * mYaw));
				_Transform.rotation = mState.Rotation;
				mTargetRotation = Quaternion.identity;
				mTargetRotation.x = float.MaxValue;
				mTargetTilt = Quaternion.identity;
			}
			else
			{
				if (!_FreezeRotationY)
				{
					Quaternion quaternion = Quaternion.Euler(mTargetRotationVelocity * rDeltaTime);
					identity *= quaternion;
					identity *= mTargetRotate;
				}
				if (!_FreezeRotationX)
				{
					identity2 *= mTargetTilt;
				}
				mTargetRotate = Quaternion.identity;
				mTargetTilt = Quaternion.identity;
			}
			if (!mIgnoreUseTransform && _UseTransformPosition)
			{
				mTargetMove = Vector3.zero;
				mTargetVelocity = Vector3.zero;
				mTargetPosition = Vector3.zero;
				mTargetPosition.x = float.MaxValue;
				mAccumulatedForceVelocity = Vector3.zero;
				if (mAppliedForces != null)
				{
					mAppliedForces.Clear();
				}
				mYaw *= identity;
				mTilt *= identity2;
				Vector3 position = _Transform.position;
				mState.Position = position;
				mState.Velocity = (mState.Position - mPrevState.Position) / Time.deltaTime;
				if (mTargetGround == null)
				{
					mState.IsGrounded = ProcessGrounding(_Transform.position, Vector3.zero, _Transform.up, mWorldUp, _BaseRadius, out var _);
					if (mState.IsGrounded && _OrientToGround && Mathf.Abs(mState.GroundSurfaceAngle) > _MinOrientToGroundAngleForSpeed)
					{
						Vector3 u = (mTilt * mYaw).Up();
						mTilt = QuaternionExt.FromToRotation(u, mState.GroundSurfaceDirectNormal) * mTilt;
						mState.Rotation = mTilt * mYaw;
						mState.RotationYaw = mYaw;
						mState.RotationTilt = mTilt;
					}
				}
				else
				{
					mState.IsGrounded = true;
					mState.Ground = mTargetGround;
					mState.GroundPosition = mTargetGround.position;
					mState.GroundRotation = mTargetGround.rotation;
				}
				_Transform.rotation = mState.Rotation;
			}
			else if (mTargetPosition.x != float.MaxValue)
			{
				mYaw *= identity;
				mTilt *= identity2;
				mState.IsMoveRequested = true;
				mState.Velocity = Vector3.zero;
				mState.Position = mTargetPosition;
				_Transform.position = mTargetPosition;
				ProcessGrounding(_Transform.position, mState.MovementPlatformAdjust, up, mWorldUp, _BaseRadius, out var _);
				mTargetPosition.x = float.MaxValue;
			}
			else
			{
				UpdateMovement(rDeltaTime, rUpdateIndex, identity, identity2);
			}
		}

		public void UpdateMovement(float rDeltaTime, int rUpdateIndex, Quaternion rFrameYaw, Quaternion rFrameTilt)
		{
			Vector3 up = _Transform.up;
			Vector3 zero = Vector3.zero;
			Quaternion identity = Quaternion.identity;
			mState.Movement = mTargetVelocity * rDeltaTime;
			mState.Movement += mTargetMove;
			mTargetMove = Vector3.zero;
			mState.IsMoveRequested = mState.Movement.sqrMagnitude > 1E-08f;
			_ = mState.IsMoveRequested;
			if (mPrevState.IsGrounded)
			{
				ProcessPlatforming(mPrevState);
			}
			mYaw *= rFrameYaw;
			mTilt *= rFrameTilt;
			if (_ApplyGravityInFixedUpdate)
			{
				if (_ExtrapolatePhysics && mFixedUpdates > 0f)
				{
					mBorrowedFixedMovement = mAccumulatedVelocity * (rDeltaTime / (mFixedUpdates + 1f));
					mAccumulatedMovement = mBorrowedFixedMovement;
				}
				mState.MovementForceAdjust = mAccumulatedMovement;
				mFixedUpdates += 1f;
				mAccumulatedMovement = Vector3.zero;
			}
			else if (_IsGravityEnabled)
			{
				Vector3 vector = ((_Gravity.sqrMagnitude == 0f) ? UnityEngine.Physics.gravity : _Gravity);
				if (_IsGravityRelative)
				{
					vector = -mWorldUp * vector.magnitude;
				}
				mAccumulatedVelocity += vector * rDeltaTime;
				mState.MovementForceAdjust = mAccumulatedVelocity * rDeltaTime;
			}
			Vector3 vector2 = Vector3.Project(mState.MovementForceAdjust, up);
			float num = Vector3.Dot(vector2, up);
			if (mPrevState.IsGrounded && num < 0f)
			{
				mState.MovementForceAdjust -= vector2;
				vector2 = Vector3.zero;
				num = 0f;
			}
			float num2 = 0.1f;
			float num3 = 0f;
			Vector3 vector3 = _Transform.position;
			Vector3 vector4 = mState.Movement + mState.MovementPlatformAdjust + mState.MovementForceAdjust;
			float num4 = vector4.magnitude;
			Vector3 normalized = vector4.normalized;
			Vector3 zero2 = Vector3.zero;
			float num5 = 0f;
			do
			{
				num5 += num2;
				if (num5 > num4)
				{
					num2 -= num5 - num4;
					num5 = num4;
				}
				zero2 += normalized * num2;
				Vector3 rPosition = _Transform.position + zero2 + mState.MovementGroundAdjust + mState.MovementCounterAdjust;
				num3 = GetGroundDistance(rPosition, up);
				if (num3 < _SkinWidth)
				{
					mState.IsGrounded = true;
					if ((_ForceGrounding && num3 > 0f) || (_FixGroundPenetration && num3 < 0f))
					{
						mState.MovementGroundAdjust += up * (0f - num3);
					}
				}
				else if (_ForceGrounding && _FixGroundPenetration && num < 0.0001f)
				{
					float num6 = ((_ForceGroundingDistance > 0f) ? _ForceGroundingDistance : _SkinWidth);
					if (mPrevState.IsGrounded && num3 < num6)
					{
						mState.IsGrounded = true;
						mState.MovementGroundAdjust += up * (0f - num3);
					}
				}
				if (_IsSlidingEnabled && mState.IsGrounded && (_MinSlopeAngle > 0f || _MaxSlopeAngle > 0f) && (mState.GroundSurfaceAngle >= _MaxSlopeAngle || !mState.IsMoveRequested))
				{
					float num7 = 1f;
					float num8 = ((_MaxSlopeAngle > 0f) ? _MaxSlopeAngle : 85f);
					float num9 = ((_MinSlopeAngle > 0f) ? _MinSlopeAngle : (num8 * 0.5f));
					if (mState.GroundSurfaceAngle > num9 && mPrevState.GroundSurfaceAngle > num9)
					{
						num7 = (mState.GroundSurfaceAngle - num9) / (num8 - num9);
						Vector3 vector5 = ((_Gravity.sqrMagnitude == 0f) ? UnityEngine.Physics.gravity : _Gravity);
						Vector3 lhs = Vector3.Cross(mState.GroundSurfaceNormal, vector5.normalized);
						if (lhs.sqrMagnitude == 0f)
						{
							lhs = Vector3.Cross(mState.GroundSurfaceNormal, -mWorldUp);
						}
						Vector3 vector6 = Vector3.Cross(lhs, mState.GroundSurfaceNormal);
						mState.MovementSlideAdjust = vector6 * (vector5.magnitude * _MinSlopeGravityCoefficient * num7 * rDeltaTime);
					}
				}
				if (_IsCollisionEnabled)
				{
					Vector3 vector7 = _Transform.position + zero2 + mState.MovementGroundAdjust + mState.MovementSlideAdjust + mState.MovementCounterAdjust;
					Vector3 rSegmentPositionDelta = vector3 - _Transform.position;
					Vector3 rSegmentMovement = vector7 - vector3;
					Vector3 rRemainingMovement = Vector3.zero;
					if (ProcessCollisions(rSegmentPositionDelta, ref rSegmentMovement, ref rRemainingMovement))
					{
						mState.IsColliding = true;
					}
					mState.MovementCounterAdjust -= rRemainingMovement;
					if (rRemainingMovement.sqrMagnitude > 1E-08f)
					{
						Vector3 rSegmentMovement2 = rRemainingMovement - Vector3.Project(rRemainingMovement, mState.ColliderHit.normal);
						if (_ShowDebug)
						{
							GraphicsManager.DrawArrow(mState.ColliderHit.point, mState.ColliderHit.point + mState.ColliderHit.normal, Color.red, null, 5f);
							GraphicsManager.DrawArrow(mState.ColliderHit.point, mState.ColliderHit.point + rSegmentMovement2.normalized, Color.blue, null, 5f);
						}
						if (mState.IsGrounded)
						{
							Vector3 vector8 = Vector3.Project(rSegmentMovement2, up);
							float num10 = Vector3.Dot(vector8, up);
							if (num10 > 0f)
							{
								rSegmentMovement2 -= vector8;
							}
							else if (num10 < 0f && mState.MovementGroundAdjust.magnitude < _SkinWidth)
							{
								rSegmentMovement2 -= vector8;
							}
						}
						Vector3 vector9 = Vector3.Project(rSegmentMovement2, mState.Movement.normalized);
						if (Vector3.Dot(vector9.normalized, mState.Movement.normalized) < 0f)
						{
							rSegmentMovement2 -= vector9;
						}
						if (Vector3.Dot(Vector3.Project(mState.ColliderHit.normal, up), up) < -0.05f && Vector3.Dot(Vector3.Project(mAccumulatedVelocity, up).normalized, up) > 0f)
						{
							mAccumulatedVelocity = Vector3.zero;
						}
						Vector3 vector10 = rSegmentMovement2 - Vector3.Project(rSegmentMovement2, up);
						mState.IsMovementBlocked = vector10.sqrMagnitude < 0.0002f;
						normalized = rSegmentMovement2.normalized;
						num4 -= rRemainingMovement.magnitude - rSegmentMovement2.magnitude;
						rRemainingMovement = Vector3.zero;
						ProcessCollisions(vector3 - _Transform.position + rSegmentMovement, ref rSegmentMovement2, ref rRemainingMovement);
						mState.MovementCounterAdjust += rSegmentMovement2;
					}
				}
				if (mState.IsGrounded && _MaxSlopeAngle > 0f && mState.GroundSurfaceAngle > _MaxSlopeAngle)
				{
					Vector3 vector11 = _Transform.position + zero2 + mState.MovementGroundAdjust + mState.MovementSlideAdjust + mState.MovementCounterAdjust - vector3;
					Vector3 vector12 = Vector3.Project(vector11, up);
					Vector3 vector13 = vector11 - vector12;
					if (Vector3.Dot(vector12.normalized, up) > 0f)
					{
						if (_ShowDebug)
						{
							GraphicsManager.DrawLine(vector3 + up * _MaxStepHeight, vector3 + up * _MaxStepHeight + vector13.normalized * 2f, Color.magenta, null, 2f);
						}
						if (RaycastExt.SafeRaycast(vector3 + up * _MaxStepHeight, vector13.normalized, out var rHitInfo, 2f, _GroundingLayers, _Transform, mIgnoreTransforms) && Vector3.Angle(rHitInfo.normal, up) > _MaxSlopeAngle)
						{
							mState.MovementSlideAdjust -= vector11;
							Vector3 vector14 = Vector3.Project(rHitInfo.normal, up);
							Vector3 vector15 = rHitInfo.normal - vector14;
							Vector3 vector16 = vector13 - Vector3.Project(vector13, vector15.normalized);
							mState.IsMovementBlocked = vector16.sqrMagnitude < 0.0002f;
							if (vector16.sqrMagnitude < 1E-08f)
							{
								vector3 = _Transform.position + zero2 + mState.MovementGroundAdjust + mState.MovementSlideAdjust + mState.MovementCounterAdjust;
								break;
							}
							mState.MovementSlideAdjust += vector16;
							normalized = vector16.normalized;
						}
					}
				}
				vector3 = _Transform.position + zero2 + mState.MovementGroundAdjust + mState.MovementSlideAdjust + mState.MovementCounterAdjust;
			}
			while (!(num5 >= num4));
			Vector3 vector17 = _Transform.position + mState.Movement + mState.MovementPlatformAdjust + mState.MovementForceAdjust + mState.MovementGroundAdjust + mState.MovementSlideAdjust + mState.MovementCounterAdjust;
			mState.MovementCounterAdjust += vector3 - vector17;
			bool flag = _AllowPushback;
			bool flag2 = _StopOnRotationCollision;
			if (_OrientToGround || mPrevState.IsTilting || mState.IsTilting)
			{
				mOrientToGroundNormalTarget = Vector3.up;
				if (_OrientToGround)
				{
					if (mTargetGroundNormal.sqrMagnitude > 0f)
					{
						mOrientToGroundNormalTarget = mTargetGroundNormal;
					}
					else if (mState.IsGrounded || _KeepOrientationInAir || (mAccumulatedForceVelocity.sqrMagnitude == 0f && mState.GroundSurfaceDistance < _OrientToGroundDistance))
					{
						mOrientToGroundNormalTarget = mState.GroundSurfaceDirectNormal;
					}
				}
				Vector3 vector18 = (mTilt * mYaw).Up();
				float num11 = Vector3.Angle(vector18, mOrientToGroundNormalTarget);
				if (num11 == 0f)
				{
					mOrientToSpeed = 0f;
					if (!_OrientToGround && vector18 == Vector3.up && mState.IsGrounded)
					{
						mState.IsTilting = false;
						mYaw = _Transform.rotation;
						mTilt = Quaternion.identity;
					}
					else if (mPrevState.IsTilting && (!_OrientToGround || !mState.IsGrounded))
					{
						mState.IsTilting = true;
						flag = true;
						flag2 = true;
					}
				}
				else
				{
					bool flag3 = false;
					float num12 = mState.GroundSurfaceAngle;
					if (!mPrevState.IsTilting && num11 > 45f)
					{
						int num13 = Mathf.Min(_StateCount, 20);
						for (int i = 0; i < num13; i++)
						{
							int num14 = ((mStateIndex + i < _StateCount) ? (mStateIndex + i) : (mStateIndex + i - _StateCount));
							if (mStates[num14] != null)
							{
								num12 += mStates[num14].GroundSurfaceAngle;
							}
						}
						num12 /= (float)num13;
						if (mState.GroundSurfaceAngle - num12 > 30f)
						{
							flag3 = true;
						}
					}
					if (!flag3)
					{
						if (!mPrevState.IsTilting)
						{
							if (_OrientToGroundSpeed == 0f || _MinOrientToGroundAngleForSpeed == 0f || num11 < _MinOrientToGroundAngleForSpeed)
							{
								mOrientToGroundNormal = mOrientToGroundNormalTarget;
							}
							else
							{
								mState.IsTilting = true;
								flag = true;
								flag2 = true;
								float num15 = Mathf.Max((num11 - _MinOrientToGroundAngleForSpeed) / (180f - _MinOrientToGroundAngleForSpeed), 0.1f);
								mOrientToSpeed = num11 / _OrientToGroundSpeed / num15;
								mOrientToGroundNormal = Vector3.RotateTowards(mOrientToGroundNormal, mOrientToGroundNormalTarget, mOrientToSpeed * rDeltaTime * (MathF.PI / 180f), 0f);
							}
						}
						else if (num11 < 0.1f)
						{
							mOrientToGroundNormal = mOrientToGroundNormalTarget;
						}
						else
						{
							mState.IsTilting = true;
							flag = true;
							flag2 = true;
							float num16 = Mathf.Max((num11 - _MinOrientToGroundAngleForSpeed) / (180f - _MinOrientToGroundAngleForSpeed), 0.1f);
							mOrientToSpeed = Mathf.Max(num11 / _OrientToGroundSpeed / num16, mOrientToSpeed);
							mOrientToGroundNormal = Vector3.RotateTowards(mOrientToGroundNormal, mOrientToGroundNormalTarget, mOrientToSpeed * rDeltaTime * (MathF.PI / 180f), 0f);
						}
					}
					mTilt = QuaternionExt.FromToRotation(vector18, mOrientToGroundNormal) * mTilt;
					if (QuaternionExt.IsEqual(mTilt, Quaternion.identity))
					{
						mTilt = Quaternion.identity;
						mState.IsTilting = false;
					}
				}
			}
			else if (!_OrientToGround && Vector3.Angle(up, Vector3.up) > 0f && mTilt.eulerAngles.sqrMagnitude < 0.001f)
			{
				Quaternion quaternion = QuaternionExt.FromToRotation(_Transform.up, Vector3.up);
				mYaw = quaternion * mYaw;
				mTilt = Quaternion.identity;
			}
			_ = mState.Movement.sqrMagnitude;
			_ = 0f;
			num3 = GetGroundDistance(vector3, up);
			zero = vector3 - _Transform.position;
			identity = _Transform.rotation.RotationTo(_InvertRotationOrder ? (mYaw * mTilt) : (mTilt * mYaw));
			flag = flag || (_MaxSlopeAngle > 0f && mState.GroundSurfaceAngle >= _MaxSlopeAngle);
			if (_IsCollisionEnabled && (flag || flag2))
			{
				for (int j = 0; j < BodyShapes.Count; j++)
				{
					BodyShape bodyShape = BodyShapes[j];
					if (((bodyShape.IsEnabledOnGround && mState.IsGrounded) || (bodyShape.IsEnabledAboveGround && !mState.IsGrounded)) && bodyShape.CollisionOverlapTavo(zero, identity, _CollisionLayers, out var hit))
					{
						if (flag)
						{
							Vector3 normalized2 = (hit.HitOrigin - hit.HitPoint).normalized;
							zero += normalized2 * (0f - hit.HitDistance);
						}
						if (flag2)
						{
							mYaw = mPrevState.RotationYaw;
							mTilt = mPrevState.RotationTilt;
							identity = Quaternion.identity;
							mOrientToGroundNormal = (mTilt * mYaw).Up();
						}
						break;
					}
				}
			}
			mState.IsSteppingUp = false;
			mState.IsSteppingDown = false;
			bool flag4 = true;
			if (flag4 && !_FixGroundPenetration)
			{
				flag4 = false;
			}
			if (flag4 && !mState.IsGrounded)
			{
				flag4 = false;
			}
			if (flag4 && mState.GroundSurfaceAngle > 0.0001f)
			{
				flag4 = false;
			}
			if (flag4 && mPrevState.GroundSurfaceAngle > 0.0001f)
			{
				flag4 = false;
			}
			if (flag4 && mState.MovementSlideAdjust.sqrMagnitude > 1E-08f)
			{
				flag4 = false;
			}
			if (flag4 && mState.MovementPlatformAdjust.sqrMagnitude > 1E-08f)
			{
				flag4 = false;
			}
			if (flag4)
			{
				Vector3 vector19 = Vector3.Project(zero, up);
				Vector3 vector20 = zero - vector19;
				float num17 = Vector3.Dot(vector19, up);
				if (num17 > 0.0001f)
				{
					if (_StepUpSpeed > 0f)
					{
						mState.IsSteppingUp = true;
						vector19 = Vector3.MoveTowards(Vector3.zero, vector19, Mathf.Max(vector20.magnitude, Time.deltaTime * 1f) * _StepUpSpeed);
						zero = vector20 + vector19;
					}
				}
				else if (num17 < -0.0001f && _StepDownSpeed > 0f)
				{
					bool flag5 = true;
					Vector3 vector21 = Vector3.Project(mAccumulatedVelocity, up);
					if (Vector3.Dot(vector21.normalized, up) < 0f)
					{
						Vector3 vector22 = ((_Gravity.sqrMagnitude == 0f) ? UnityEngine.Physics.gravity : _Gravity) * rDeltaTime;
						if (vector21.magnitude > vector22.magnitude * 2f)
						{
							flag5 = false;
						}
					}
					if (flag5)
					{
						mState.IsSteppingDown = true;
						vector19 = Vector3.MoveTowards(Vector3.zero, vector19, Mathf.Max(vector20.magnitude, Time.deltaTime * 1f) * _StepDownSpeed);
						zero = vector20 + vector19;
					}
				}
			}
			else if (_FixGroundPenetration && num3 < 0f)
			{
				mState.IsGrounded = true;
				if (_MaxSlopeAngle > 0f && mState.GroundSurfaceAngle < _MaxSlopeAngle)
				{
					zero += up * (0f - num3);
				}
			}
			if (_FreezeRotationX || _FreezeRotationY || _FreezeRotationZ)
			{
				Vector3 eulerAngles = identity.eulerAngles;
				if (_FreezeRotationX)
				{
					eulerAngles.x = 0f;
				}
				if (_FreezeRotationY)
				{
					eulerAngles.y = 0f;
				}
				if (_FreezeRotationZ)
				{
					eulerAngles.z = 0f;
				}
				identity.eulerAngles = eulerAngles;
			}
			if (zero.sqrMagnitude > 0f)
			{
				if (_FreezePositionX)
				{
					zero.x = 0f;
				}
				if (_FreezePositionY)
				{
					zero.y = 0f;
				}
				if (_FreezePositionZ)
				{
					zero.z = 0f;
				}
			}
			Quaternion rFinalRotation = _Transform.rotation * identity;
			Vector3 rFinalPosition = _Transform.position + zero;
			if (mOnPreControllerMove != null)
			{
				mState.RotationYaw = mYaw;
				mState.RotationTilt = mTilt;
				mState.Rotation = rFinalRotation;
				mState.Position = rFinalPosition;
				mState.Velocity = (rFinalPosition - mPrevState.Position) / Time.deltaTime;
				mOnPreControllerMove(this, ref rFinalPosition, ref rFinalRotation);
			}
			if (_ShowDebug)
			{
				Log.FileScreenWrite($"isG:{mState.IsGrounded} gDist:{num3:f3} gAng:{mState.GroundSurfaceAngle:f3} gFwdAng:{mState.GroundSurfaceForwardAngle:f3} spd:{zero.magnitude / Time.deltaTime:f3}", 1);
				Log.FileScreenWrite($"isUp:{mState.IsSteppingUp} isDn:{mState.IsSteppingDown} isUser:{mState.IsMoveRequested} isBlk:{mState.IsMovementBlocked} isTlt:{mState.IsTilting}", 2);
				Log.FileWrite(".");
			}
			_Transform.rotation = rFinalRotation;
			_Transform.position = rFinalPosition;
			mState.RotationYaw = mYaw;
			mState.RotationTilt = mTilt;
			mState.Rotation = rFinalRotation;
			mState.Position = rFinalPosition;
			mState.Velocity = (rFinalPosition - mPrevState.Position) / Time.deltaTime;
			if (mTargetGround != null)
			{
				mState.IsGrounded = true;
				mState.Ground = mTargetGround;
			}
			if (mState.Ground != null)
			{
				mState.GroundPosition = mState.Ground.position;
				mState.GroundRotation = mState.Ground.rotation;
			}
			if (mState.IsGrounded)
			{
				Vector3 vector23 = Vector3.Project(mAccumulatedVelocity, up);
				Vector3 vector24 = mAccumulatedVelocity - vector23;
				mAccumulatedVelocity = Vector3.zero + vector24;
			}
			if (mIgnoreUseTransform && mAppliedForces.Count == 0 && mAccumulatedVelocity.sqrMagnitude < 1E-08f)
			{
				mIgnoreUseTransform = false;
			}
		}

		public void SetGround(Transform rGround)
		{
			mTargetGround = rGround;
			if (mTargetGround == null)
			{
				mAccumulatedVelocity = Vector3.zero;
				mAccumulatedMovement = Vector3.zero;
			}
		}

		public void SetTargetGroundNormal(Vector3 rTargetGroundNormal)
		{
			if (_OrientToGround)
			{
				mTargetGroundNormal = rTargetGroundNormal;
			}
		}

		public void SetYaw(Quaternion rYaw)
		{
			mTargetRotation = rYaw;
			mTargetTilt = mTilt;
		}

		public void SetRotation(Quaternion rRotation)
		{
			mTargetRotation = Quaternion.Inverse(mTilt) * rRotation;
			mTargetTilt = mTilt;
		}

		public void SetRotation(Quaternion rYaw, Quaternion rTilt)
		{
			mTargetRotation = rYaw;
			mTargetTilt = rTilt;
		}

		public void Rotate(Quaternion rYaw)
		{
			mTargetRotate *= rYaw;
			mTargetTilt = Quaternion.identity;
		}

		public void Rotate(Quaternion rYaw, Quaternion rTilt)
		{
			mTargetRotate *= rYaw;
			mTargetTilt *= rTilt;
		}

		public void SetRotationVelocity(Vector3 rVelocity)
		{
			mTargetRotationVelocity = rVelocity;
		}

		public void SetPosition(Vector3 rPosition)
		{
			mTargetPosition = rPosition;
		}

		public void Move(Vector3 rMovement)
		{
			mTargetMove += rMovement;
		}

		public void RelativeMove(Vector3 rMovement)
		{
			mTargetMove += _Transform.rotation * rMovement;
		}

		public void SetVelocity(Vector3 rVelocity)
		{
			mTargetVelocity = rVelocity;
		}

		public void SetRelativeVelocity(Vector3 rVelocity)
		{
			mTargetVelocity = _Transform.rotation * rVelocity;
		}

		public Vector3 ClosestPoint(Vector3 rOrigin)
		{
			Vector3 result = Vector3Ext.Null;
			float num = float.MaxValue;
			for (int i = 0; i < BodyShapes.Count; i++)
			{
				Vector3 vector = BodyShapes[i].ClosestPoint(rOrigin);
				if (vector != Vector3Ext.Null)
				{
					float sqrMagnitude = (vector - rOrigin).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						result = vector;
						num = sqrMagnitude;
					}
				}
			}
			return result;
		}

		public bool IsIgnoringCollision(Collider rCollider)
		{
			if (mIgnoreCollisions == null)
			{
				return false;
			}
			return mIgnoreCollisions.Contains(rCollider);
		}

		public void ClearIgnoreCollisions()
		{
			if (mIgnoreCollisions == null)
			{
				return;
			}
			for (int i = 0; i < mIgnoreCollisions.Count; i++)
			{
				for (int j = 0; j < BodyShapes.Count; j++)
				{
					if (BodyShapes[j].Colliders != null)
					{
						for (int k = 0; k < BodyShapes[j].Colliders.Length; k++)
						{
							UnityEngine.Physics.IgnoreCollision(BodyShapes[j].Colliders[k], mIgnoreCollisions[i], ignore: false);
						}
					}
				}
			}
			mIgnoreCollisions.Clear();
			mIgnoreTransforms.Clear();
		}

		public void IgnoreCollision(Collider rCollider, bool rIgnore = true)
		{
			if ((rIgnore && IsIgnoringCollision(rCollider)) || (!rIgnore && !IsIgnoringCollision(rCollider)))
			{
				return;
			}
			for (int i = 0; i < BodyShapes.Count; i++)
			{
				if (BodyShapes[i].Colliders != null)
				{
					for (int j = 0; j < BodyShapes[i].Colliders.Length; j++)
					{
						UnityEngine.Physics.IgnoreCollision(BodyShapes[i].Colliders[j], rCollider, rIgnore);
					}
				}
			}
			if (rIgnore)
			{
				if (mIgnoreCollisions == null)
				{
					mIgnoreCollisions = new List<Collider>();
				}
				if (!mIgnoreCollisions.Contains(rCollider))
				{
					mIgnoreCollisions.Add(rCollider);
				}
				if (mIgnoreTransforms == null)
				{
					mIgnoreTransforms = new List<Transform>();
				}
				if (!mIgnoreTransforms.Contains(rCollider.transform))
				{
					mIgnoreTransforms.Add(rCollider.transform);
				}
			}
			else
			{
				if (mIgnoreCollisions != null)
				{
					mIgnoreCollisions.Remove(rCollider);
				}
				if (mIgnoreTransforms != null)
				{
					mIgnoreTransforms.Remove(rCollider.transform);
				}
			}
		}

		protected bool TestGrounding(Vector3 rPosition, Vector3 rActorUp, Vector3 rWorldUp, out RaycastHit rGroundHitInfo)
		{
			Vector3 rRayStart = rPosition + rActorUp * _GroundingStartOffset;
			Vector3 rRayDirection = -rActorUp;
			float rDistance = _GroundingStartOffset + _GroundingDistance;
			bool flag = false;
			flag = ((!_IsGroundingLayersEnabled) ? RaycastExt.SafeRaycast(rRayStart, rRayDirection, out rGroundHitInfo, rDistance, -1, _Transform, mIgnoreTransforms) : RaycastExt.SafeRaycast(rRayStart, rRayDirection, out rGroundHitInfo, rDistance, _GroundingLayers, _Transform, mIgnoreTransforms));
			if (flag)
			{
				rGroundHitInfo.distance -= _GroundingStartOffset;
			}
			return flag;
		}

		protected bool TestSlope(Vector3 rPosition, Vector3 rActorUp, Vector3 rMovement, Vector3 rPlatformMovement, float rCurrentGroundSurfaceAngle, ref Vector3 rSafeMovement, ref Vector3 rGroundNormal)
		{
			if (rMovement.sqrMagnitude == 0f)
			{
				return false;
			}
			Vector3 vector = rMovement - rPlatformMovement;
			Vector3 normalized = vector.normalized;
			float magnitude = vector.magnitude;
			bool flag = false;
			if (!((!_IsGroundingLayersEnabled) ? RaycastExt.SafeRaycast(rPosition + rActorUp * 0.0001f, normalized, out var rHitInfo, magnitude + _SkinWidth, -1, _Transform, mIgnoreTransforms) : RaycastExt.SafeRaycast(rPosition + rActorUp * 0.0001f, normalized, out rHitInfo, magnitude + _SkinWidth, _GroundingLayers, _Transform, mIgnoreTransforms)))
			{
				return false;
			}
			if (_Transform.InverseTransformPoint(rHitInfo.point).y < _MaxStepHeight)
			{
				if (!((!_IsGroundingLayersEnabled) ? RaycastExt.SafeRaycast(rPosition + rActorUp * _MaxStepHeight, normalized, out var rHitInfo2, _MinStepDepth * 2f, -1, _Transform, mIgnoreTransforms) : RaycastExt.SafeRaycast(rPosition + rActorUp * _MaxStepHeight, normalized, out rHitInfo2, _MinStepDepth * 2f, _GroundingLayers, _Transform, mIgnoreTransforms)))
				{
					return false;
				}
				float num = ((_MinStepDepth > 0f) ? _MinStepDepth : Radius);
				if (rHitInfo2.distance >= num)
				{
					Vector3 vector2 = Vector3.Project(rHitInfo2.normal, rActorUp);
					if (vector2.sqrMagnitude == 0f)
					{
						return false;
					}
					if (Vector3.Dot(vector2.normalized, rActorUp) < 0.1f)
					{
						return false;
					}
				}
			}
			if (Vector3.Dot(Vector3.Project(rHitInfo.normal, rActorUp).normalized, rActorUp) == 0f)
			{
				return false;
			}
			float num2 = Vector3.Angle(rHitInfo.normal, rActorUp);
			rGroundNormal = rHitInfo.normal;
			bool flag2 = false;
			Vector3 vector3 = rPosition;
			Vector3 vector4 = rPosition;
			Vector3 vector5 = rPosition + normalized * rHitInfo.distance;
			Vector3 vector6 = vector4 + (vector5 - vector4) / 2f;
			float sqrMagnitude = (vector5 - vector4).sqrMagnitude;
			float num3 = _SlopeMovementStep * _SlopeMovementStep;
			if (num3 > sqrMagnitude)
			{
				num3 = sqrMagnitude;
			}
			int num4 = 0;
			while (num4 < 20 && sqrMagnitude > 1E-08f && sqrMagnitude >= num3)
			{
				num4++;
				flag2 = false;
				flag = ((!_IsGroundingLayersEnabled) ? RaycastExt.SafeRaycast(vector6 + rActorUp * _MaxStepHeight, -rActorUp, out rHitInfo, _MaxStepHeight + 0.05f, -1, _Transform, mIgnoreTransforms) : RaycastExt.SafeRaycast(vector6 + rActorUp * _MaxStepHeight, -rActorUp, out rHitInfo, _MaxStepHeight + 0.05f, _GroundingLayers, _Transform, mIgnoreTransforms));
				if (flag && Vector3.Angle(rHitInfo.normal, rActorUp) == num2)
				{
					flag2 = true;
				}
				if (flag2)
				{
					vector5 = vector6;
				}
				else
				{
					vector4 = vector6;
					vector3 = vector6;
				}
				sqrMagnitude = (vector5 - vector4).sqrMagnitude;
				vector6 = vector4 + (vector5 - vector4) / 2f;
			}
			rSafeMovement = vector3 - rPosition;
			return true;
		}

		protected bool ProcessCollisions(Vector3 rSegmentPositionDelta, ref Vector3 rSegmentMovement, ref Vector3 rRemainingMovement)
		{
			for (int i = 0; i < mBodyShapeHits.Count; i++)
			{
				BodyShapeHit.Release(mBodyShapeHits[i]);
			}
			mBodyShapeHits.Clear();
			_Transform.rotation = (_InvertRotationOrder ? (mYaw * mTilt) : (mTilt * mYaw));
			for (int j = 0; j < BodyShapes.Count; j++)
			{
				if ((!mState.IsGrounded && !BodyShapes[j].IsEnabledAboveGround) || (mState.IsGrounded && !BodyShapes[j].IsEnabledOnGround) || (mState.IsGrounded && mState.GroundSurfaceAngle > 5f && !BodyShapes[j].IsEnabledOnSlope))
				{
					continue;
				}
				Vector3 normalized = rSegmentMovement.normalized;
				BodyShapeHit[] array = BodyShapes[j].CollisionCastAll(rSegmentPositionDelta, normalized, rSegmentMovement.magnitude, _CollisionLayers);
				if (array == null || array.Length == 0)
				{
					continue;
				}
				for (int k = 0; k < array.Length; k++)
				{
					if (array[k] != null && (!mState.IsGrounded || !(_MaxStepHeight > 0f) || !(array[k].HitRootDistance < _MaxStepHeight)))
					{
						float num = Vector3.Dot(array[k].HitNormal, _Transform.up);
						if ((!(_MaxStepHeight <= 0f) || !(num > 0.8f)) && !(Vector3.Dot(normalized, array[k].HitNormal) > -0.0001f))
						{
							BodyShapeHit item = BodyShapeHit.Allocate(array[k]);
							mBodyShapeHits.Add(item);
						}
					}
				}
				for (int l = 0; l < array.Length; l++)
				{
					BodyShapeHit.Release(array[l]);
				}
			}
			if (mBodyShapeHits.Count > 1)
			{
				mBodyShapeHits = mBodyShapeHits.OrderBy((BodyShapeHit x) => x.HitDistance).ToList();
			}
			if (mBodyShapeHits.Count > 0)
			{
				int index = 0;
				BodyShapeHit bodyShapeHit = mBodyShapeHits[index];
				mState.IsColliding = true;
				mState.Collider = bodyShapeHit.HitCollider;
				mState.ColliderHit = bodyShapeHit.Hit;
				mState.ColliderHit.point = bodyShapeHit.HitPoint;
				mState.ColliderHit.normal = bodyShapeHit.HitNormal;
				mState.ColliderHitOrigin = bodyShapeHit.HitOrigin;
				Vector3 vector = Vector3.zero;
				if (bodyShapeHit.HitDistance > 0.001f)
				{
					vector = rSegmentMovement.normalized * Mathf.Min(bodyShapeHit.HitDistance - 0.001f, rSegmentMovement.magnitude);
				}
				else if (bodyShapeHit.HitDistance < 0.001f)
				{
					vector = (bodyShapeHit.HitPoint - bodyShapeHit.HitOrigin).normalized * (bodyShapeHit.HitDistance - 0.001f);
				}
				rRemainingMovement += rSegmentMovement - vector;
				rSegmentMovement = vector;
			}
			return mBodyShapeHits.Count > 0;
		}

		protected bool ProcessGrounding(Vector3 rActorPosition, Vector3 rOffset, Vector3 rActorUp, Vector3 rWorldUp, float rGroundRadius, out RaycastHit rGroundHitInfo)
		{
			Vector3 rRayStart = rActorPosition + rOffset + rActorUp * _GroundingStartOffset;
			Vector3 vector = -rActorUp;
			float rDistance = _GroundingStartOffset + _GroundingDistance;
			bool flag = false;
			flag = ((!_IsGroundingLayersEnabled) ? RaycastExt.SafeRaycast(rRayStart, vector, out rGroundHitInfo, rDistance, -1, _Transform, mIgnoreTransforms) : RaycastExt.SafeRaycast(rRayStart, vector, out rGroundHitInfo, rDistance, _GroundingLayers, _Transform, mIgnoreTransforms));
			if (flag)
			{
				float num = ((!mIgnoreUseTransform && _UseTransformPosition) ? _AltSkinWidth : _SkinWidth);
				flag = rGroundHitInfo.distance - _GroundingStartOffset < num + 0.0001f;
				mState.Ground = rGroundHitInfo.collider.gameObject.transform;
				mState.GroundPosition = mState.Ground.position;
				mState.GroundRotation = mState.Ground.rotation;
				mState.GroundSurfaceAngle = Vector3.Angle(rGroundHitInfo.normal, rActorUp);
				mState.GroundSurfaceNormal = rGroundHitInfo.normal;
				mState.GroundSurfaceDistance = rGroundHitInfo.distance - _GroundingStartOffset;
				mState.GroundSurfacePoint = rGroundHitInfo.point;
				mState.GroundSurfaceDirection = vector;
				Vector3 tangent = _Transform.forward;
				Vector3 normal = mState.GroundSurfaceNormal;
				Vector3.OrthoNormalize(ref normal, ref tangent);
				mState.GroundSurfaceForwardAngle = 0f - Vector3Ext.SignedAngle(_Transform.forward, tangent, _Transform.right);
				mState.IsGroundSurfaceDirect = true;
				mState.GroundSurfaceDirectNormal = mState.GroundSurfaceNormal;
				mState.GroundSurfaceDirectDistance = mState.GroundSurfaceDistance;
				rDistance = rGroundHitInfo.distance + rGroundRadius;
				if (!flag && rGroundHitInfo.collider is TerrainCollider && mState.GroundSurfaceAngle > 10f && mState.GroundSurfaceDistance < 0.03f)
				{
					flag = true;
				}
			}
			else if (_KeepOrientationInAir)
			{
				mState.GroundSurfaceNormal = mPrevState.GroundSurfaceNormal;
				mState.GroundSurfaceDirectNormal = mPrevState.GroundSurfaceDirectNormal;
			}
			if (!flag)
			{
				bool flag2 = false;
				Vector3 vector2 = rGroundHitInfo.point;
				rRayStart = rActorPosition + rOffset + rActorUp * rGroundRadius;
				int num2 = 0;
				Collider[] rColliderArray = null;
				num2 = ((!_IsGroundingLayersEnabled) ? RaycastExt.SafeOverlapSphere(rRayStart, rGroundRadius * 1.4142135f, out rColliderArray, -1, _Transform, mIgnoreTransforms) : RaycastExt.SafeOverlapSphere(rRayStart, rGroundRadius * 1.4142135f, out rColliderArray, _GroundingLayers, _Transform, mIgnoreTransforms));
				if (rColliderArray == null || num2 == 0)
				{
					flag2 = true;
					flag = false;
				}
				else if (num2 == 1)
				{
					vector2 = GeometryExt.ClosestPoint(rRayStart, rColliderArray[0]);
					if (vector2 != Vector3Ext.Null)
					{
						Vector3 vector3 = _Transform.InverseTransformPoint(vector2 - rOffset);
						vector3.y = 0f;
						if (vector3.magnitude > rGroundRadius * 0.25f)
						{
							float num3 = ((_MaxSlopeAngle > 0f) ? (_MaxSlopeAngle - 0.5f) : 85f);
							if (rGroundHitInfo.collider == rColliderArray[0] && mState.GroundSurfaceAngle < num3 + 0.0001f)
							{
								flag2 = false;
								flag = true;
							}
							else
							{
								flag2 = true;
								flag = false;
								if (mState.GroundSurfaceDistance < 0.01f)
								{
									mState.GroundSurfaceDistance = float.MaxValue;
								}
							}
						}
					}
				}
				else
				{
					bool flag3 = true;
					int num4 = 0;
					Vector3[] array = new Vector3[num2];
					Vector3[] array2 = new Vector3[num2];
					float[] array3 = new float[num2];
					for (int i = 0; i < num2; i++)
					{
						if (rColliderArray[i] == rGroundHitInfo.collider)
						{
							continue;
						}
						Vector3 vector4 = GeometryExt.ClosestPoint(rRayStart, rColliderArray[i]);
						if (vector4 == Vector3Ext.Null)
						{
							continue;
						}
						Vector3 vector5 = _Transform.InverseTransformPoint(vector4 - rOffset);
						if (!(vector5.y >= rGroundRadius + 0.0001f) && !(0f - vector5.y > _SkinWidth + 0.0001f))
						{
							vector5.y = 0f;
							if (vector5.magnitude < rGroundRadius * 0.25f)
							{
								vector2 = vector4;
								flag = true;
								flag3 = false;
								break;
							}
							array[num4] = vector4;
							array2[num4] = vector5;
							array3[num4] = Vector3Ext.SignedAngle(vector5.normalized, _Transform.forward);
							num4++;
						}
					}
					if (flag3)
					{
						if (num4 > 0)
						{
							flag2 = true;
							for (int j = 0; j < num4; j++)
							{
								for (int k = j + 1; k < num4; k++)
								{
									if (Vector3.Angle(array2[j], array2[k]) > 60f)
									{
										vector2 = array[j];
										if (Vector3.SqrMagnitude(array[k] - rRayStart) < Vector3.SqrMagnitude(vector2 - rRayStart))
										{
											vector2 = array[k];
										}
										flag2 = false;
										flag = true;
										break;
									}
								}
								if (!flag2)
								{
									break;
								}
							}
						}
						else
						{
							flag2 = true;
						}
					}
					if (flag2)
					{
						flag = false;
					}
				}
				if (!flag2)
				{
					Vector3 vector6 = _Transform.InverseTransformPoint(vector2 - rOffset);
					Vector3 vector7 = vector2 - rRayStart;
					vector = vector7.normalized;
					rDistance = vector7.magnitude + _SkinWidth;
					bool flag4 = false;
					if ((!_IsGroundingLayersEnabled) ? RaycastExt.SafeRaycast(rRayStart, vector, out var rHitInfo, rDistance, -1, _Transform, mIgnoreTransforms) : RaycastExt.SafeRaycast(rRayStart, vector, out rHitInfo, rDistance, _GroundingLayers, _Transform, mIgnoreTransforms))
					{
						flag = rHitInfo.distance - rGroundRadius < (_SkinWidth + 0.0001f) * 1.4142135f;
						mState.Ground = rHitInfo.collider.gameObject.transform;
						mState.GroundPosition = mState.Ground.position;
						mState.GroundRotation = mState.Ground.rotation;
						mState.GroundSurfaceAngle = Vector3.Angle(rHitInfo.normal, rActorUp);
						mState.GroundSurfaceNormal = rHitInfo.normal;
						mState.GroundSurfaceDistance = 0f - vector6.y;
						mState.GroundSurfacePoint = vector2;
						mState.GroundSurfaceDirection = vector;
						mState.IsGroundSurfaceDirect = false;
						Vector3 tangent2 = _Transform.forward;
						Vector3 normal2 = mState.GroundSurfaceNormal;
						Vector3.OrthoNormalize(ref normal2, ref tangent2);
						mState.GroundSurfaceForwardAngle = 0f - Vector3Ext.SignedAngle(_Transform.forward, tangent2, _Transform.right);
						rGroundHitInfo = rHitInfo;
					}
				}
			}
			mState.IsGrounded = flag;
			return flag;
		}

		protected float GetGroundDistance(Vector3 rPosition, Vector3 rActorUp)
		{
			Vector3 rRayStart = rPosition + rActorUp * _GroundingStartOffset;
			Vector3 vector = -rActorUp;
			float rDistance = _GroundingStartOffset + _GroundingDistance;
			bool flag = false;
			bool flag2 = false;
			flag = ((!_IsGroundingLayersEnabled) ? RaycastExt.SafeRaycast(rRayStart, vector, out var rHitInfo, rDistance, -1, _Transform, mIgnoreTransforms) : RaycastExt.SafeRaycast(rRayStart, vector, out rHitInfo, rDistance, _GroundingLayers, _Transform, mIgnoreTransforms));
			float num = float.MaxValue;
			if (flag)
			{
				float num2 = (_ForceGrounding ? _ForceGroundingDistance : _SkinWidth);
				float num3 = ((!mIgnoreUseTransform && _UseTransformPosition) ? _AltSkinWidth : num2);
				flag2 = rHitInfo.distance - _GroundingStartOffset < num3 + 0.0001f;
				num = rHitInfo.distance - _GroundingStartOffset;
				mState.Ground = rHitInfo.collider.transform;
				mState.GroundSurfacePoint = rHitInfo.point;
				mState.GroundSurfaceDistance = num;
				mState.GroundSurfaceDirection = vector;
				mState.GroundSurfaceNormal = rHitInfo.normal;
				mState.GroundSurfaceAngle = Vector3.Angle(rHitInfo.normal, rActorUp);
				Vector3 tangent = _Transform.forward;
				Vector3 normal = mState.GroundSurfaceNormal;
				Vector3.OrthoNormalize(ref normal, ref tangent);
				mState.GroundSurfaceForwardAngle = 0f - Vector3Ext.SignedAngle(_Transform.forward, tangent, _Transform.right);
				mState.IsGroundSurfaceDirect = true;
				mState.GroundSurfaceDirectDistance = num;
				mState.GroundSurfaceDirectNormal = rHitInfo.normal;
			}
			if (!flag2)
			{
				bool flag3 = false;
				Vector3 vector2 = rHitInfo.point;
				rRayStart = rPosition + rActorUp * _BaseRadius;
				if (_ShowDebug)
				{
					GraphicsManager.DrawSphere(rRayStart, _BaseRadius, Color.magenta, 0.1f);
					GraphicsManager.DrawSphere(rRayStart, _BaseRadius * 1.4142135f, Color.magenta, 0.1f);
				}
				int num4 = 0;
				Collider[] rColliderArray = null;
				num4 = ((!_IsGroundingLayersEnabled) ? RaycastExt.SafeOverlapSphere(rRayStart, _BaseRadius * 1.4142135f, out rColliderArray, -1, _Transform, mIgnoreTransforms) : RaycastExt.SafeOverlapSphere(rRayStart, _BaseRadius * 1.4142135f, out rColliderArray, _GroundingLayers, _Transform, mIgnoreTransforms));
				if (rColliderArray == null || num4 == 0)
				{
					flag3 = true;
					flag2 = false;
				}
				else if (num4 == 1)
				{
					vector2 = GeometryExt.ClosestPoint(rPosition + _Transform.up * 0.05f, rColliderArray[0]);
					if (vector2 != Vector3Ext.Null)
					{
						if (_ShowDebug)
						{
							GraphicsManager.DrawPoint(vector2, Color.red);
						}
						Vector3 vector3 = _Transform.InverseTransformPoint(vector2);
						vector3.y = 0f;
						if (vector3.magnitude < _BaseRadius)
						{
							flag3 = false;
							flag2 = true;
						}
						else
						{
							flag3 = true;
							flag2 = false;
						}
					}
				}
				else
				{
					bool flag4 = true;
					int num5 = 0;
					Vector3[] array = new Vector3[num4];
					Vector3[] array2 = new Vector3[num4];
					float[] array3 = new float[num4];
					for (int i = 0; i < num4; i++)
					{
						if (rColliderArray[i] == rHitInfo.collider)
						{
							continue;
						}
						Vector3 vector4 = GeometryExt.ClosestPoint(rPosition + _Transform.up * 0.05f, rColliderArray[i]);
						if (vector4 == Vector3Ext.Null)
						{
							continue;
						}
						if (_ShowDebug)
						{
							GraphicsManager.DrawPoint(vector4, Color.red);
						}
						Vector3 vector5 = _Transform.InverseTransformPoint(vector4);
						if (!(vector5.y >= _BaseRadius + 0.0001f))
						{
							vector5.y = 0f;
							if (vector5.magnitude < _BaseRadius)
							{
								vector2 = vector4;
								flag2 = true;
								flag4 = false;
								break;
							}
							array[num5] = vector4;
							array2[num5] = vector5;
							array3[num5] = Vector3Ext.SignedAngle(vector5.normalized, _Transform.forward);
							num5++;
						}
					}
					if (flag4)
					{
						if (num5 > 0)
						{
							flag3 = true;
							for (int j = 0; j < num5; j++)
							{
								for (int k = j + 1; k < num5; k++)
								{
									if (Vector3.Angle(array2[j], array2[k]) > 60f)
									{
										vector2 = array[j];
										if (Vector3.SqrMagnitude(array[k] - rRayStart) < Vector3.SqrMagnitude(vector2 - rRayStart))
										{
											vector2 = array[k];
										}
										flag3 = false;
										flag2 = true;
										break;
									}
								}
								if (!flag3)
								{
									break;
								}
							}
						}
						else
						{
							flag3 = true;
						}
					}
					if (flag3)
					{
						flag2 = false;
					}
				}
				if (!flag3)
				{
					Vector3 vector6 = _Transform.InverseTransformPoint(vector2);
					rRayStart = vector2 + rActorUp * _BaseRadius;
					vector = -rActorUp;
					rDistance = _BaseRadius + _SkinWidth;
					bool flag5 = false;
					if ((!_IsGroundingLayersEnabled) ? RaycastExt.SafeRaycast(rRayStart, vector, out var rHitInfo2, rDistance, -1, _Transform, mIgnoreTransforms) : RaycastExt.SafeRaycast(rRayStart, vector, out rHitInfo2, rDistance, _GroundingLayers, _Transform, mIgnoreTransforms))
					{
						num = rHitInfo2.distance - _BaseRadius - vector6.y;
						flag2 = num < (_SkinWidth + 0.0001f) * 1.4142135f;
						mState.Ground = rHitInfo2.collider.gameObject.transform;
						mState.GroundPosition = mState.Ground.position;
						mState.GroundRotation = mState.Ground.rotation;
						mState.GroundSurfaceAngle = Vector3.Angle(rHitInfo2.normal, rActorUp);
						mState.GroundSurfaceNormal = rHitInfo2.normal;
						mState.GroundSurfaceDistance = num;
						mState.GroundSurfacePoint = vector2;
						mState.GroundSurfaceDirection = vector;
						mState.IsGroundSurfaceDirect = false;
						Vector3 tangent2 = _Transform.forward;
						Vector3 normal2 = mState.GroundSurfaceNormal;
						Vector3.OrthoNormalize(ref normal2, ref tangent2);
						mState.GroundSurfaceForwardAngle = 0f - Vector3Ext.SignedAngle(_Transform.forward, tangent2, _Transform.right);
						if (_ShowDebug)
						{
							Log.FileScreenWrite("multip hit grounding l-y:" + vector6.y.ToString("f3") + " angle:" + mState.GroundSurfaceAngle.ToString("f3") + " nml:" + StringHelper.ToString(mState.GroundSurfaceNormal), 6);
						}
						rHitInfo = rHitInfo2;
					}
				}
			}
			return num;
		}

		protected Vector3 ProcessForces(float rDeltaTime)
		{
			Vector3 zero = Vector3.zero;
			if (mAppliedForces != null)
			{
				for (int num = mAppliedForces.Count - 1; num >= 0; num--)
				{
					Force force = mAppliedForces[num];
					if (force.StartTime == 0f)
					{
						force.StartTime = Time.time;
					}
					if (force.Value.sqrMagnitude == 0f)
					{
						mAppliedForces.RemoveAt(num);
						Force.Release(force);
					}
					else if (force.StartTime <= Time.time)
					{
						if (force.Type == ForceMode.Impulse)
						{
							zero += force.Value / _Mass;
							mAppliedForces.RemoveAt(num);
							Force.Release(force);
						}
						else if (force.Duration > 0f && force.StartTime + force.Duration < Time.time)
						{
							mAppliedForces.RemoveAt(num);
							Force.Release(force);
						}
						else
						{
							zero += force.Value / _Mass;
						}
					}
				}
			}
			return zero;
		}

		protected void ProcessPlatforming(ActorState rPrevState)
		{
			Transform ground = rPrevState.Ground;
			bool flag = rPrevState.IsGrounded;
			if (mTargetGround != null)
			{
				flag = true;
				ground = mTargetGround;
			}
			if (ground == null)
			{
				return;
			}
			Vector3 movementPlatformAdjust = Vector3.zero;
			Quaternion identity = Quaternion.identity;
			if (!flag)
			{
				return;
			}
			Quaternion rSwing = Quaternion.identity;
			Quaternion rTwist = Quaternion.identity;
			if (ground != null && ground == rPrevState.PrevGround)
			{
				Matrix4x4 matrix4x = Matrix4x4.TRS(mPrevState.GroundPosition, mPrevState.GroundRotation, ground.lossyScale);
				Matrix4x4 matrix4x2 = Matrix4x4.TRS(ground.position, ground.rotation, ground.lossyScale);
				if (matrix4x != matrix4x2)
				{
					Vector3 vector = matrix4x.inverse.MultiplyVector(_Transform.forward);
					vector = matrix4x2.MultiplyVector(vector);
					Vector3 vector2 = matrix4x.inverse.MultiplyVector(_Transform.up);
					vector2 = matrix4x2.MultiplyVector(vector2);
					Quaternion.LookRotation(vector, vector2).DecomposeSwingTwist(vector2, ref rSwing, ref rTwist);
					mYaw = rTwist;
					mTilt = rSwing;
					if (!_OrientToGround)
					{
						mTilt = QuaternionExt.FromToRotation(vector2, mWorldUp) * mTilt;
					}
					Vector3 point = matrix4x.inverse.MultiplyPoint(_Transform.position);
					point = matrix4x2.MultiplyPoint(point);
					movementPlatformAdjust = point - _Transform.position;
				}
			}
			mState.RotationPlatformAdjust = identity;
			mState.MovementPlatformAdjust = movementPlatformAdjust;
		}

		public BodyShape GetBodyShape(string rName)
		{
			for (int i = 0; i < BodyShapes.Count; i++)
			{
				if (BodyShapes[i].Name == rName)
				{
					return BodyShapes[i];
				}
			}
			return null;
		}

		public void AddBodyShape(BodyShape rBodyShape)
		{
			if (!BodyShapes.Contains(rBodyShape))
			{
				rBodyShape._CharacterController = this;
				rBodyShape._Parent = _Transform;
				BodyShapes.Add(rBodyShape);
				SerializeBodyShapes();
			}
		}

		public void RemoveBodyShape(BodyShape rBodyShape)
		{
			if (rBodyShape != null)
			{
				if (BodyShapes.Contains(rBodyShape))
				{
					rBodyShape.DestroyUnityColliders();
					BodyShapes.Remove(rBodyShape);
				}
				SerializeBodyShapes();
			}
		}

		public void RemoveBodyShape(string rName)
		{
			for (int num = BodyShapes.Count - 1; num >= 0; num--)
			{
				if (BodyShapes[num].Name == rName)
				{
					BodyShapes[num].DestroyUnityColliders();
					BodyShapes.RemoveAt(num);
				}
			}
			SerializeBodyShapes();
		}

		public void RemoveBodyShapes()
		{
			for (int num = BodyShapes.Count - 1; num >= 0; num--)
			{
				BodyShapes[num].DestroyUnityColliders();
			}
			BodyShapes.Clear();
			mBodyShapeDefinitions.Clear();
		}

		public void SerializeBodyShapes()
		{
			mBodyShapeDefinitions.Clear();
			for (int i = 0; i < BodyShapes.Count; i++)
			{
				string item = BodyShapes[i].Serialize();
				mBodyShapeDefinitions.Add(item);
			}
		}

		public void DeserializeBodyShapes()
		{
			int count = BodyShapes.Count;
			int count2 = mBodyShapeDefinitions.Count;
			for (int num = count - 1; num > count2; num--)
			{
				BodyShapes.RemoveAt(num);
			}
			for (int i = 0; i < count2; i++)
			{
				string text = mBodyShapeDefinitions[i];
				JSONNode jSONNode = JSONNode.Parse(text);
				if (jSONNode == null)
				{
					continue;
				}
				BodyShape bodyShape = null;
				string value = jSONNode["Type"].Value;
				Type type = Type.GetType(value);
				if (type == null)
				{
					continue;
				}
				if (BodyShapes.Count <= i || value != BodyShapes[i].GetType().AssemblyQualifiedName)
				{
					bodyShape = Activator.CreateInstance(type) as BodyShape;
					if (BodyShapes.Count <= i)
					{
						BodyShapes.Add(bodyShape);
					}
					else
					{
						BodyShapes[i] = bodyShape;
					}
				}
				else
				{
					bodyShape = BodyShapes[i];
				}
				if (bodyShape != null)
				{
					bodyShape._Parent = base.transform;
					bodyShape._CharacterController = this;
					bodyShape.Deserialize(text);
				}
			}
		}

		GameObject ICharacterController.gameObject => base.gameObject;
	}
}
