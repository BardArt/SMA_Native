using UnityEngine;
using UnityEngine.AI;
using com.ootii.Geometry;
using com.ootii.Timing;

namespace com.ootii.Actors
{
	[AddComponentMenu("ootii/Actor Drivers/Nav Mesh Driver")]
	public class NavMeshDriver : AnimatorDriver
	{
		public const float EPSILON = 0.01f;

		public bool _UseNavMeshPosition;

		public Transform _Target;

		public Vector3 _TargetPosition = Vector3.zero;

		public float _StopDistance = 0.1f;

		public float _SlowDistance = 4f;

		public float _SlowFactor = 0.25f;

		public bool _ClearTargetOnStop = true;

		public float _PathHeight = 0.05f;

		protected bool mIsTargetSet;

		protected bool mHasArrived;

		protected bool mIsInSlowDistance;

		protected Vector3 mWaypoint = Vector3.zero;

		protected Vector3 mAgentDestination = Vector3.zero;

		protected Vector3 mTargetVector = Vector3.zero;

		protected float mTargetDistance;

		protected NavMeshAgent mNavMeshAgent;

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

		public bool UseNavMeshPosition
		{
			get
			{
				return _UseNavMeshPosition;
			}
			set
			{
				_UseNavMeshPosition = value;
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
					mActorController.SetRelativeVelocity(Vector3.zero);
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
					mActorController.SetRelativeVelocity(Vector3.zero);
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

		public bool ClearTargetOnStop
		{
			get
			{
				return _ClearTargetOnStop;
			}
			set
			{
				_ClearTargetOnStop = value;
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

		protected override void Awake()
		{
			base.Awake();
			mNavMeshAgent = base.gameObject.GetComponent<NavMeshAgent>();
			if (mNavMeshAgent != null)
			{
				mNavMeshAgent.updatePosition = false;
				mNavMeshAgent.updateRotation = false;
				if (_MovementSpeed > 0f)
				{
					mNavMeshAgent.speed = _MovementSpeed;
				}
				if (_RotationSpeed > 0f)
				{
					mNavMeshAgent.angularSpeed = _RotationSpeed;
				}
			}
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

		public void ClearTarget()
		{
			if (_ClearTargetOnStop)
			{
				_Target = null;
				_TargetPosition = Vector3Ext.Null;
				mIsTargetSet = false;
			}
			mNavMeshAgent.isStopped = true;
			mHasArrived = false;
			mIsPathValid = true;
			mFirstPathSet = false;
			mFirstPathValid = false;
			mIsInSlowDistance = false;
			mActorController.SetRelativeVelocity(Vector3.zero);
		}

		protected override void Update()
		{
			if (!_IsEnabled || mActorController == null || mNavMeshAgent == null || !mIsTargetSet)
			{
				return;
			}
			Vector3 rMove = Vector3.zero;
			Quaternion rRotate = Quaternion.identity;
			if (mFirstPathSet && mNavMeshAgent.hasPath && !mNavMeshAgent.pathPending)
			{
				mFirstPathValid = true;
			}
			if (_Target != null)
			{
				_TargetPosition = _Target.position;
			}
			SetDestination(_TargetPosition);
			mTargetVector = mAgentDestination - base.transform.position;
			mTargetDistance = mTargetVector.magnitude;
			if (_UseNavMeshPosition)
			{
				if (!mNavMeshAgent.pathPending && mNavMeshAgent.pathStatus == NavMeshPathStatus.PathComplete && mNavMeshAgent.remainingDistance == 0f)
				{
					ClearTarget();
					mHasArrived = true;
					mFirstPathSet = false;
					mFirstPathValid = false;
					OnArrived();
				}
			}
			else if (mTargetDistance < _StopDistance)
			{
				ClearTarget();
				mHasArrived = true;
				OnArrived();
			}
			if (!mHasArrived && mFirstPathValid)
			{
				if (mNavMeshAgent.hasPath && !mNavMeshAgent.pathPending)
				{
					mIsPathValid = true;
					mWaypoint = mNavMeshAgent.steeringTarget;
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
				CalculateMove(mWaypoint, ref rMove, ref rRotate);
				mActorController.Move(rMove);
				mActorController.Rotate(rRotate);
				if (!_UseNavMeshPosition)
				{
					mNavMeshAgent.nextPosition = base.transform.position;
				}
			}
			SetAnimatorProperties(Vector3.zero, rMove, rRotate);
		}

		protected virtual void CalculateMove(Vector3 rWaypoint, ref Vector3 rMove, ref Quaternion rRotate)
		{
			float smoothedDeltaTime = TimeManager.SmoothedDeltaTime;
			Vector3 vector = rWaypoint - base.transform.position;
			vector.y -= _PathHeight;
			vector.Normalize();
			Vector3 vector2 = Vector3.Project(vector, base.transform.up);
			Vector3 rTo = vector - vector2;
			float num = Vector3Ext.SignedAngle(base.transform.forward, rTo);
			if (_RotationSpeed == 0f)
			{
				rRotate = Quaternion.AngleAxis(num, base.transform.up);
			}
			else
			{
				rRotate = Quaternion.AngleAxis(Mathf.Sign(num) * Mathf.Min(Mathf.Abs(num), _RotationSpeed * smoothedDeltaTime), base.transform.up);
			}
			if (_UseNavMeshPosition)
			{
				rMove = mNavMeshAgent.nextPosition - base.transform.position;
				return;
			}
			float num2 = mRootMotionMovement.magnitude / smoothedDeltaTime;
			if (num2 == 0f)
			{
				num2 = _MovementSpeed;
			}
			float num3 = 1f;
			if (mIsInSlowDistance && _SlowFactor > 0f)
			{
				float num4 = (mTargetDistance - _StopDistance) / (_SlowDistance - _StopDistance);
				num3 = (1f - _SlowFactor) * num4 + _SlowFactor;
			}
			if (mIsInSlowDistance && _SlowFactor > 0f)
			{
				num2 = _SlowFactor;
				num3 = 1f;
			}
			Quaternion rThis = base.transform.rotation * rRotate;
			rMove = rThis.Forward() * (num2 * num3 * smoothedDeltaTime);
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
	}
}
