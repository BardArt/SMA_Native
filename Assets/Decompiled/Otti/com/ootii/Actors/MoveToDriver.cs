using UnityEngine;
using com.ootii.Geometry;
using com.ootii.Timing;

namespace com.ootii.Actors
{
	[AddComponentMenu("ootii/Actor Drivers/Move To Driver")]
	public class MoveToDriver : MonoBehaviour
	{
		public const float EPSILON = 0.01f;

		public bool _IsEnabled = true;

		public Transform _Target;

		public Vector3 _TargetPosition = Vector3.zero;

		public float _FastSpeed = 5f;

		public float _SlowSpeed = 2f;

		public float _RotationSpeed = 360f;

		public float _StopDistance = 0.1f;

		public float _SlowDistance = 1f;

		public bool _ClearTargetOnStop = true;

		protected bool mIsTargetSet;

		protected bool mHasArrived;

		protected bool mIsInSlowDistance;

		protected Vector3 mTargetVector = Vector3.zero;

		protected float mTargetDistance;

		protected ActorController mActorController;

		protected float mDegreesPer60FPSTick = 1f;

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

		public float FastSpeed
		{
			get
			{
				return _FastSpeed;
			}
			set
			{
				_FastSpeed = value;
			}
		}

		public float SlowSpeed
		{
			get
			{
				return _SlowSpeed;
			}
			set
			{
				_SlowSpeed = value;
			}
		}

		public virtual float RotationSpeed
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

		public bool IsInSlowDistance => IsInSlowDistance;

		protected void Awake()
		{
			mActorController = base.gameObject.GetComponent<ActorController>();
			mDegreesPer60FPSTick = _RotationSpeed / 60f;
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
			mHasArrived = false;
			mIsInSlowDistance = false;
			mActorController.SetRelativeVelocity(Vector3.zero);
		}

		protected void Update()
		{
			if (!_IsEnabled || !mIsTargetSet || mActorController == null)
			{
				return;
			}
			Vector3 rMove = Vector3.zero;
			Quaternion rRotate = Quaternion.identity;
			if (_Target != null)
			{
				_TargetPosition = _Target.position;
			}
			mTargetVector = _TargetPosition - base.transform.position;
			mTargetDistance = mTargetVector.magnitude;
			if (mTargetDistance <= _StopDistance)
			{
				ClearTarget();
				mHasArrived = true;
				OnArrived();
				return;
			}
			if (_SlowDistance > 0f && mTargetDistance < _SlowDistance)
			{
				if (!mIsInSlowDistance)
				{
					OnSlowDistanceEntered();
				}
				mIsInSlowDistance = true;
			}
			CalculateMove(_TargetPosition, ref rMove, ref rRotate);
			mActorController.Move(rMove);
			mActorController.Rotate(rRotate);
		}

		protected virtual void CalculateMove(Vector3 rWaypoint, ref Vector3 rMove, ref Quaternion rRotate)
		{
			float smoothedDeltaTime = TimeManager.SmoothedDeltaTime;
			Vector3 vector = rWaypoint - base.transform.position;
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
			float num2 = _FastSpeed;
			if (mIsInSlowDistance && _SlowSpeed > 0f)
			{
				num2 = _SlowSpeed;
			}
			Quaternion rThis = base.transform.rotation * rRotate;
			rMove = rThis.Forward() * (num2 * smoothedDeltaTime);
		}

		protected virtual void OnArrived()
		{
		}

		protected virtual void OnSlowDistanceEntered()
		{
		}
	}
}
