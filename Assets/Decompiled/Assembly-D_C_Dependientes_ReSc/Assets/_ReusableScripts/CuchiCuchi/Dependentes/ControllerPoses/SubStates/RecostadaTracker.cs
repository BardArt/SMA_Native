using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.ControllerPoses.SubStates
{
	public class RecostadaTracker : StateMachineBehaviour
	{
		public override void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
		{
			animator.SetBool(FemaleAnimController.FemaleAnimatorVariables.Recostada, value: true);
		}

		public override void OnStateMachineExit(Animator animator, int stateMachinePathHash)
		{
			animator.SetBool(FemaleAnimController.FemaleAnimatorVariables.Recostada, value: false);
		}
	}
}
