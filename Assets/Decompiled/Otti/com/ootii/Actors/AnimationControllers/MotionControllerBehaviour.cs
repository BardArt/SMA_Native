using System.Collections.Generic;
using UnityEngine;

namespace com.ootii.Actors.AnimationControllers
{
	public class MotionControllerBehaviour : StateMachineBehaviour
	{
		public string _MotionKey = "";

		protected int mMotionCount;

		protected List<MotionControllerMotion> mMotions = new List<MotionControllerMotion>();

		public string MotionKey => _MotionKey;

		public virtual void AddMotion(MotionControllerMotion rMotion)
		{
			if (mMotions.IndexOf(rMotion) < 0)
			{
				mMotions.Add(rMotion);
			}
			mMotionCount = mMotions.Count;
		}

		public virtual void RemoveMotion(MotionControllerMotion rMotion)
		{
			mMotions.Remove(rMotion);
			mMotionCount = mMotions.Count;
		}

		public override void OnStateMachineEnter(Animator rAnimator, int rStateMachinePathHash)
		{
			for (int i = 0; i < mMotionCount; i++)
			{
				mMotions[i].OnStateMachineEnter(rAnimator, rStateMachinePathHash);
			}
		}

		public override void OnStateMachineExit(Animator rAnimator, int rStateMachinePathHash)
		{
			for (int i = 0; i < mMotionCount; i++)
			{
				mMotions[i].OnStateMachineExit(rAnimator, rStateMachinePathHash);
			}
		}

		public override void OnStateEnter(Animator rAnimator, AnimatorStateInfo rAnimatorStateInfo, int rLayerIndex)
		{
			for (int i = 0; i < mMotionCount; i++)
			{
				mMotions[i].OnStateEnter(rAnimator, rAnimatorStateInfo, rLayerIndex);
			}
		}

		public override void OnStateExit(Animator rAnimator, AnimatorStateInfo rAnimatorStateInfo, int rLayerIndex)
		{
			for (int i = 0; i < mMotionCount; i++)
			{
				mMotions[i].OnStateExit(rAnimator, rAnimatorStateInfo, rLayerIndex);
			}
		}

		public override void OnStateIK(Animator rAnimator, AnimatorStateInfo rAnimatorStateInfo, int rLayerIndex)
		{
			for (int i = 0; i < mMotionCount; i++)
			{
				mMotions[i].OnStateIK(rAnimator, rAnimatorStateInfo, rLayerIndex);
			}
		}

		public override void OnStateMove(Animator rAnimator, AnimatorStateInfo rAnimatorStateInfo, int rLayerIndex)
		{
			for (int i = 0; i < mMotionCount; i++)
			{
				mMotions[i].OnStateMove(rAnimator, rAnimatorStateInfo, rLayerIndex);
			}
		}

		public override void OnStateUpdate(Animator rAnimator, AnimatorStateInfo rAnimatorStateInfo, int rLayerIndex)
		{
			for (int i = 0; i < mMotionCount; i++)
			{
				mMotions[i].OnStateUpdate(rAnimator, rAnimatorStateInfo, rLayerIndex);
			}
		}
	}
}
