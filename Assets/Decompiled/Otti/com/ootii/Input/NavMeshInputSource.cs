using System;
using UnityEngine;
using UnityEngine.AI;
using com.ootii.Actors;
using com.ootii.Actors.AnimationControllers;
using com.ootii.Geometry;
using com.ootii.Helpers;
using com.ootii.Timing;

namespace com.ootii.Input
{
	[AddComponentMenu("ootii/Input Sources/Nav Mesh Input Source")]
	public class NavMeshInputSource : UnityInputSource
	{
		public const float EPSILON = 0.01f;

		public float _NormalizedSpeed = 1f;

		public bool _UseStrafingInput;

		public Transform _Target;

		public Vector3 _TargetPosition = Vector3.zero;

		public float _StopDistance = 0.5f;

		public float _SlowDistance = 4f;

		public float _SlowFactor = 0.5f;

		public bool _AllowUserInput;

		public float _PathHeight = 0.05f;

		protected bool mIsTargetSet;

		protected bool mHasArrived;

		protected bool mIsInSlowDistance;

		protected float mInputFromCameraAngle;

		protected float mInputFromAvatarAngle;

		protected float mMovementX;

		protected float mMovementY;

		protected float mViewX;

		protected float mViewY;

		public float _MaxViewSpeed = 1f;

		protected Transform _Transform;

		protected NavMeshAgent mNavMeshAgent;

		protected ActorController mActorController;

		protected MotionController mMotionController;

		protected Vector3 mWaypoint = Vector3.zero;

		protected Vector3 mAgentDestination = Vector3Ext.Null;

		protected float mViewSpeedPer60FPSTick = 1f;

		protected Vector3 mTargetVector = Vector3.zero;

		protected float mTargetDistance;

		protected Vector3 mWaypointVector = Vector3.zero;

		protected float mWaypointDistance;

		protected bool mFirstPathSet;

		protected bool mFirstPathValid;

		protected bool mIsPathValid = true;

		public override bool IsEnabled
		{
			get
			{
				return _IsEnabled;
			}
			set
			{
				if (_IsEnabled && !value)
				{
					if (mIsTargetSet)
					{
						mNavMeshAgent.isStopped = true;
					}
				}
				else if (!_IsEnabled && value && mIsTargetSet)
				{
					SetDestination(_TargetPosition);
				}
				_IsEnabled = value;
			}
		}

		public float NormalizedSpeed
		{
			get
			{
				return _NormalizedSpeed;
			}
			set
			{
				_NormalizedSpeed = Mathf.Clamp01(value);
			}
		}

		public bool UseStrafingInput
		{
			get
			{
				return _UseStrafingInput;
			}
			set
			{
				_UseStrafingInput = value;
			}
		}

		public Transform Target
		{
			get
			{
				return _Target;
			}
			set
			{
				_Target = value;
				if (_Target == null)
				{
					mNavMeshAgent.isStopped = true;
					mHasArrived = false;
					mIsInSlowDistance = false;
					mIsTargetSet = false;
					_TargetPosition = Vector3Ext.Null;
				}
				else
				{
					mIsTargetSet = true;
					_TargetPosition = _Target.position;
				}
			}
		}

		public Vector3 TargetPosition
		{
			get
			{
				return _TargetPosition;
			}
			set
			{
				_Target = null;
				_TargetPosition = value;
				if (_TargetPosition == Vector3Ext.Null)
				{
					mNavMeshAgent.isStopped = true;
					mHasArrived = false;
					mIsInSlowDistance = false;
					mIsTargetSet = false;
				}
				else
				{
					mIsTargetSet = true;
				}
			}
		}

		public float StopDistance
		{
			get
			{
				return _StopDistance;
			}
			set
			{
				_StopDistance = value;
			}
		}

		public float SlowDistance
		{
			get
			{
				return _SlowDistance;
			}
			set
			{
				_SlowDistance = value;
			}
		}

		public float SlowFactor
		{
			get
			{
				return _SlowFactor;
			}
			set
			{
				_SlowFactor = value;
			}
		}

		public bool AllowUserInput
		{
			get
			{
				return _AllowUserInput;
			}
			set
			{
				_AllowUserInput = value;
			}
		}

		public float PathHeight
		{
			get
			{
				return _PathHeight;
			}
			set
			{
				_PathHeight = value;
			}
		}

		public bool IsTargetSet => mIsTargetSet;

		public bool HasArrived => mHasArrived;

		public bool IsInSlowDistance => IsInSlowDistance;

		public override float InputFromCameraAngle
		{
			get
			{
				if (!_IsEnabled)
				{
					return 0f;
				}
				return mInputFromCameraAngle;
			}
			set
			{
			}
		}

		public override float InputFromAvatarAngle
		{
			get
			{
				if (!_IsEnabled)
				{
					return 0f;
				}
				return mInputFromAvatarAngle;
			}
			set
			{
			}
		}

		public override float MovementX
		{
			get
			{
				if (!_IsEnabled)
				{
					return 0f;
				}
				return mMovementX;
			}
		}

		public override float MovementY
		{
			get
			{
				if (!_IsEnabled)
				{
					return 0f;
				}
				return mMovementY;
			}
		}

		public override bool IsViewingActivated => mViewX != 0f;

		public override float ViewX
		{
			get
			{
				if (!_IsEnabled)
				{
					return 0f;
				}
				return mViewX;
			}
		}

		public override float ViewY
		{
			get
			{
				if (!_IsEnabled)
				{
					return 0f;
				}
				return mViewY;
			}
		}

		public float MaxViewSpeed
		{
			get
			{
				return _MaxViewSpeed;
			}
			set
			{
				_MaxViewSpeed = value;
				mViewSpeedPer60FPSTick = _MaxViewSpeed * 60f;
			}
		}

		protected void Awake()
		{
			_Transform = base.gameObject.transform;
			mActorController = base.gameObject.GetComponent<ActorController>();
			if (base.enabled)
			{
				OnEnable();
			}
			mMotionController = base.gameObject.GetComponent<MotionController>();
			mNavMeshAgent = base.gameObject.GetComponent<NavMeshAgent>();
			if (mNavMeshAgent != null)
			{
				mNavMeshAgent.updatePosition = false;
				mNavMeshAgent.updateRotation = false;
			}
			mViewSpeedPer60FPSTick = _MaxViewSpeed * 60f;
		}

		protected virtual void Start()
		{
			if (_Target != null)
			{
				Target = _Target;
			}
			else if (_TargetPosition.magnitude > 0f)
			{
				TargetPosition = _TargetPosition;
			}
		}

		protected void OnEnable()
		{
			if (mActorController != null)
			{
				if (mActorController.OnControllerPreLateUpdate != null)
				{
					ActorController actorController = mActorController;
					actorController.OnControllerPreLateUpdate = (ControllerLateUpdateDelegate)Delegate.Remove(actorController.OnControllerPreLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
				}
				ControllerLateUpdateDelegate onControllerPreLateUpdate = mActorController.OnControllerPreLateUpdate;
				mActorController.OnControllerPreLateUpdate = OnControllerLateUpdate;
				ActorController actorController2 = mActorController;
				actorController2.OnControllerPreLateUpdate = (ControllerLateUpdateDelegate)Delegate.Combine(actorController2.OnControllerPreLateUpdate, onControllerPreLateUpdate);
			}
		}

		protected void OnDisable()
		{
			if (mActorController != null && mActorController.OnControllerPreLateUpdate != null)
			{
				ActorController actorController = mActorController;
				actorController.OnControllerPreLateUpdate = (ControllerLateUpdateDelegate)Delegate.Remove(actorController.OnControllerPreLateUpdate, new ControllerLateUpdateDelegate(OnControllerLateUpdate));
			}
		}

		public void ClearTarget()
		{
			_Target = null;
			_TargetPosition = Vector3Ext.Null;
			mNavMeshAgent.isStopped = true;
			mHasArrived = false;
			mIsPathValid = true;
			mFirstPathSet = false;
			mFirstPathValid = false;
			mIsInSlowDistance = false;
			mIsTargetSet = false;
			mViewX = 0f;
			mViewY = 0f;
			mMovementX = 0f;
			mMovementY = 0f;
			mInputFromAvatarAngle = 0f;
			mInputFromCameraAngle = 0f;
		}

		public override bool IsJustPressed(KeyCode rKey)
		{
			if (_AllowUserInput)
			{
				return base.IsJustPressed(rKey);
			}
			return false;
		}

		public override bool IsJustPressed(int rKey)
		{
			if (_AllowUserInput)
			{
				return base.IsJustPressed(rKey);
			}
			return false;
		}

		public override bool IsJustPressed(string rAction)
		{
			if (_AllowUserInput)
			{
				return base.IsJustPressed(rAction);
			}
			return false;
		}

		public override bool IsPressed(KeyCode rKey)
		{
			if (_AllowUserInput)
			{
				return base.IsPressed(rKey);
			}
			return false;
		}

		public override bool IsPressed(int rKey)
		{
			if (_AllowUserInput)
			{
				return base.IsPressed(rKey);
			}
			return false;
		}

		public override bool IsPressed(string rAction)
		{
			if (rAction == "ActivateRotation")
			{
				return mViewX != 0f;
			}
			if (_AllowUserInput)
			{
				return base.IsPressed(rAction);
			}
			return false;
		}

		public override bool IsJustReleased(KeyCode rKey)
		{
			if (_AllowUserInput)
			{
				return base.IsJustReleased(rKey);
			}
			return false;
		}

		public override bool IsJustReleased(int rKey)
		{
			if (_AllowUserInput)
			{
				return base.IsJustReleased(rKey);
			}
			return false;
		}

		public override bool IsJustReleased(string rAction)
		{
			if (_AllowUserInput)
			{
				return base.IsJustReleased(rAction);
			}
			return false;
		}

		public override bool IsReleased(KeyCode rKey)
		{
			if (_AllowUserInput)
			{
				return base.IsReleased(rKey);
			}
			return true;
		}

		public override bool IsReleased(int rKey)
		{
			if (_AllowUserInput)
			{
				return base.IsReleased(rKey);
			}
			return true;
		}

		public override bool IsReleased(string rAction)
		{
			if (_AllowUserInput)
			{
				return base.IsReleased(rAction);
			}
			return true;
		}

		public override float GetValue(int rKey)
		{
			if (_AllowUserInput)
			{
				return base.GetValue(rKey);
			}
			return 0f;
		}

		public override float GetValue(string rAction)
		{
			if (_AllowUserInput)
			{
				return base.GetValue(rAction);
			}
			return 0f;
		}

		protected void OnControllerLateUpdate(ICharacterController rController, float rDeltaTime, int rUpdateIndex)
		{
			if (!_IsEnabled || mActorController == null || mNavMeshAgent == null || !mIsTargetSet)
			{
				return;
			}
			mViewX = 0f;
			mViewY = 0f;
			mMovementX = 0f;
			mMovementY = 0f;
			mInputFromAvatarAngle = 0f;
			mInputFromCameraAngle = 0f;
			if (mFirstPathSet && mNavMeshAgent.hasPath && !mNavMeshAgent.pathPending)
			{
				mFirstPathValid = true;
			}
			if (_Target != null)
			{
				_TargetPosition = _Target.position;
			}
			SetDestination(_TargetPosition);
			mTargetVector = mAgentDestination - _Transform.position;
			mTargetDistance = mTargetVector.magnitude;
			if (mTargetDistance < _StopDistance)
			{
				ClearTarget();
				mHasArrived = true;
				mFirstPathSet = false;
				mFirstPathValid = false;
				OnArrived();
				mNavMeshAgent.nextPosition = _Transform.position;
			}
			if (mHasArrived || !mFirstPathValid)
			{
				return;
			}
			if (mNavMeshAgent.hasPath && !mNavMeshAgent.pathPending)
			{
				mIsPathValid = true;
				mWaypoint = mNavMeshAgent.steeringTarget;
				mWaypointVector = mNavMeshAgent.desiredVelocity;
				mWaypointDistance = mWaypointVector.magnitude;
				if (mTargetDistance > _SlowDistance)
				{
					mIsInSlowDistance = false;
				}
			}
			if (_SlowDistance > 0f && mTargetDistance < _SlowDistance)
			{
				if (!mIsInSlowDistance)
				{
					OnSlowDistanceEntered();
				}
				mIsInSlowDistance = true;
			}
			if (_UseStrafingInput)
			{
				SimulateStrafeInput();
			}
			else
			{
				SimulateInput();
			}
			mNavMeshAgent.nextPosition = _Transform.position;
		}

		protected void SimulateStrafeInput()
		{
			Vector3 vector = mWaypointVector;
			vector.y -= _PathHeight;
			vector.Normalize();
			Vector3 vector2 = Vector3.Project(vector, _Transform.up);
			Vector3 normalized = (vector - vector2).normalized;
			mInputFromAvatarAngle = Vector3Ext.SignedAngle(_Transform.forward, normalized);
			if (mTargetDistance > _StopDistance)
			{
				float num = _NormalizedSpeed;
				if (mIsInSlowDistance && _SlowFactor > 0f)
				{
					float num2 = (mTargetDistance - _StopDistance) / (_SlowDistance - _StopDistance);
					num = (1f - _SlowFactor) * num2 + _SlowFactor;
				}
				if (mIsInSlowDistance && _SlowFactor > 0f)
				{
					num = _SlowFactor;
				}
				normalized = _Transform.InverseTransformDirection(normalized);
				mMovementX = normalized.x * num;
				mMovementY = normalized.z * num;
				mMotionController.TargetNormalizedSpeed = num;
			}
			if (mMotionController._CameraTransform == null)
			{
				mInputFromCameraAngle = mInputFromAvatarAngle;
				return;
			}
			Vector3 vector3 = new Vector3(mMovementX, 0f, mMovementY);
			Quaternion quaternion = QuaternionExt.FromToRotation(_Transform.up, Vector3.up);
			Vector3 vector4 = quaternion * mMotionController._CameraTransform.forward;
			Vector3 rTo = Quaternion.LookRotation(vector4, quaternion * _Transform.up) * vector3;
			mInputFromCameraAngle = NumberHelper.GetHorizontalAngle(vector4, rTo);
		}

		protected void SimulateInput()
		{
			float smoothedDeltaTime = TimeManager.SmoothedDeltaTime;
			Vector3 vector = mWaypointVector;
			vector.y -= _PathHeight;
			vector.Normalize();
			Vector3 vector2 = Vector3.Project(vector, _Transform.up);
			Vector3 rTo = vector - vector2;
			mInputFromAvatarAngle = Vector3Ext.SignedAngle(_Transform.forward, rTo);
			float num = Mathf.Min(Mathf.Abs(mInputFromAvatarAngle * smoothedDeltaTime), mViewSpeedPer60FPSTick * smoothedDeltaTime);
			if (num < 0.01f)
			{
				num = 0f;
			}
			mViewX = Mathf.Sign(mInputFromAvatarAngle) * num;
			if (mTargetDistance > _StopDistance)
			{
				float num2 = _NormalizedSpeed;
				if (mIsInSlowDistance && _SlowFactor > 0f)
				{
					float num3 = (mTargetDistance - _StopDistance) / (_SlowDistance - _StopDistance);
					num2 = (1f - _SlowFactor) * num3 + _SlowFactor;
				}
				if (mIsInSlowDistance && _SlowFactor > 0f)
				{
					num2 = _SlowFactor;
				}
				mMovementY = 1f * num2;
				mMotionController.TargetNormalizedSpeed = num2;
			}
			if (mMotionController._CameraTransform == null)
			{
				mInputFromCameraAngle = mInputFromAvatarAngle;
				return;
			}
			Vector3 vector3 = new Vector3(mMovementX, 0f, mMovementY);
			Quaternion quaternion = QuaternionExt.FromToRotation(_Transform.up, Vector3.up);
			Vector3 vector4 = quaternion * mMotionController._CameraTransform.forward;
			Vector3 rTo2 = Quaternion.LookRotation(vector4, quaternion * _Transform.up) * vector3;
			mInputFromCameraAngle = NumberHelper.GetHorizontalAngle(vector4, rTo2);
		}

		protected virtual void SetDestination(Vector3 rDestination)
		{
			if (mHasArrived || !(mAgentDestination == rDestination))
			{
				mHasArrived = false;
				mAgentDestination = rDestination;
				if (mIsPathValid && !mNavMeshAgent.pathPending)
				{
					mIsPathValid = false;
					mNavMeshAgent.updatePosition = false;
					mNavMeshAgent.updateRotation = false;
					mNavMeshAgent.stoppingDistance = _StopDistance;
					mNavMeshAgent.ResetPath();
					mNavMeshAgent.SetDestination(mAgentDestination);
					mFirstPathSet = true;
				}
			}
		}

		protected virtual void OnArrived()
		{
		}

		protected virtual void OnSlowDistanceEntered()
		{
		}

		protected void OnDrawGizmos()
		{
			if (!(mNavMeshAgent == null) && mNavMeshAgent.path != null)
			{
				Color color = Gizmos.color;
				Gizmos.color = Color.green;
				for (int i = 1; i < mNavMeshAgent.path.corners.Length; i++)
				{
					Gizmos.DrawLine(mNavMeshAgent.path.corners[i - 1], mNavMeshAgent.path.corners[i]);
				}
				Gizmos.color = Color.yellow;
				Gizmos.DrawSphere(mNavMeshAgent.steeringTarget, 0.1f);
				Gizmos.color = Color.blue;
				Gizmos.DrawSphere(mWaypoint, 0.1f);
				Gizmos.DrawRay(base.transform.position, mTargetVector.normalized);
				Gizmos.color = Color.red;
				Gizmos.DrawWireSphere(mAgentDestination, _StopDistance);
				Gizmos.color = Color.yellow;
				Gizmos.DrawWireSphere(mAgentDestination, _SlowDistance);
				Gizmos.color = color;
			}
		}
	}
}
