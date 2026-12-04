using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	public class StateMachineBehaviourTesting : StateMachineBehaviour
	{
		private Transform neckBone;

		private Transform headBone;

		private Vector3 locaCharForward = Vector3.up;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			Debug.Log("OnStateEnter");
			neckBone = animator.GetBoneTransform(HumanBodyBones.Neck);
			headBone = animator.GetBoneTransform(HumanBodyBones.Head);
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			Debug.Log("OnStateExit");
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			Debug.Log("OnStateUpdate");
		}

		public override void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			Debug.Log("OnStateMove");
		}

		public override void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			Debug.Log("OnStateIK");
		}
	}
}
