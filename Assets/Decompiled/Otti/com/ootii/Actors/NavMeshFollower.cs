using UnityEngine;
using UnityEngine.AI;
using com.ootii.Geometry;

namespace com.ootii.Actors
{
	[AddComponentMenu("ootii/Actor Drivers/Nav Mesh Follower")]
	public class NavMeshFollower : MonoBehaviour
	{
		public const float EPSILON = 0.01f;

		public bool _IsEnabled = true;

		public Transform _Target;

		public Vector3 _TargetPosition = Vector3.zero;

		public bool _ClearTargetOnStop = true;

		protected bool mIsTargetSet;

		protected bool mHasArrived;

		protected NavMeshAgent mNavMeshAgent;

		protected Vector3 mAgentDestination = Vector3.zero;

		public bool IsEnabled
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
					mIsTargetSet = false;
					_TargetPosition = Vector3Ext.Null;
					return;
				}
				mIsTargetSet = true;
				_TargetPosition = _Target.position;
				if (Application.isPlaying)
				{
					SetDestination(_TargetPosition);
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
					mIsTargetSet = false;
				}
				else
				{
					mIsTargetSet = true;
				}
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

		public bool IsTargetSet => mIsTargetSet;

		public bool HasArrived => mHasArrived;

		protected void Awake()
		{
			mNavMeshAgent = base.gameObject.GetComponent<NavMeshAgent>();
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
		}

		protected void Update()
		{
			if (_IsEnabled && !(mNavMeshAgent == null) && mIsTargetSet)
			{
				if (_Target != null)
				{
					_TargetPosition = _Target.position;
				}
				SetDestination(_TargetPosition);
				if (!mNavMeshAgent.pathPending && mNavMeshAgent.pathStatus == NavMeshPathStatus.PathComplete && mNavMeshAgent.remainingDistance == 0f)
				{
					ClearTarget();
					mHasArrived = true;
					OnArrived();
				}
			}
		}

		protected virtual void SetDestination(Vector3 rDestination)
		{
			if (mHasArrived || !(mAgentDestination == rDestination))
			{
				mHasArrived = false;
				mAgentDestination = rDestination;
				if (!mNavMeshAgent.pathPending)
				{
					mNavMeshAgent.ResetPath();
					mNavMeshAgent.SetDestination(mAgentDestination);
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
