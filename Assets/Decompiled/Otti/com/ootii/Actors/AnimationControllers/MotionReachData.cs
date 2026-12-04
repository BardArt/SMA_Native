using UnityEngine;
using com.ootii.Collections;

namespace com.ootii.Actors.AnimationControllers
{
	public class MotionReachData
	{
		public int StateID;

		public int TransitionID;

		public float StartTime;

		public float EndTime;

		public int Power;

		public bool IsReachTargetLocal;

		public Vector3 _ReachTarget;

		public Transform _ReachTargetGround;

		public bool IsComplete;

		private static ObjectPool<MotionReachData> sPool = new ObjectPool<MotionReachData>(10, 5);

		public Vector3 ReachTarget
		{
			get
			{
				if (IsReachTargetLocal && _ReachTargetGround != null)
				{
					return _ReachTargetGround.TransformPoint(_ReachTarget);
				}
				return _ReachTarget;
			}
			set
			{
				_ReachTarget = value;
				if (_ReachTargetGround != null)
				{
					IsReachTargetLocal = true;
					_ReachTarget = _ReachTargetGround.InverseTransformPoint(_ReachTarget);
				}
			}
		}

		public Transform ReachTargetGround
		{
			get
			{
				return _ReachTargetGround;
			}
			set
			{
				if (IsReachTargetLocal && _ReachTargetGround != null)
				{
					IsReachTargetLocal = false;
					_ReachTarget = _ReachTargetGround.TransformPoint(_ReachTarget);
				}
				_ReachTargetGround = value;
				if (_ReachTargetGround != null)
				{
					IsReachTargetLocal = true;
					_ReachTarget = _ReachTargetGround.InverseTransformPoint(_ReachTarget);
				}
			}
		}

		public static int Length => sPool.Length;

		public static MotionReachData Allocate()
		{
			return sPool.Allocate();
		}

		public static void Release(MotionReachData rInstance)
		{
			rInstance.StateID = 0;
			rInstance.TransitionID = 0;
			rInstance.Power = 1;
			rInstance.IsReachTargetLocal = false;
			rInstance._ReachTarget = Vector3.zero;
			rInstance._ReachTargetGround = null;
			rInstance.StartTime = 0f;
			rInstance.EndTime = 0f;
			rInstance.IsComplete = false;
			sPool.Release(rInstance);
		}
	}
}
