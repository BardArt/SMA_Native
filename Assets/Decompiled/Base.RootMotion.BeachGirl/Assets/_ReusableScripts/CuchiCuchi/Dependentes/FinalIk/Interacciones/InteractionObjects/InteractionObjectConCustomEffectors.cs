using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.InteractionObjects
{
	public sealed class InteractionObjectConCustomEffectors : InteractionObjectV2Base
	{
		[Header("CustomEffectors Configs")]
		public List<MultiplicadorNormal> multiplicadores = new List<MultiplicadorNormal>();

		public List<CurvaForCustomEffector> customCurvas = new List<CurvaForCustomEffector>();

		public List<MultiplicadorCustom> multiplicadoresDeCustomCurvas = new List<MultiplicadorCustom>();

		public override void Applyed(IKSolverFullBodyBiped solver, InteractionEffector interactionEffector, FullBodyBipedEffector effector, InteractionTarget target, float timer, float weight, bool stoped)
		{
			try
			{
				ApplyCustomTargets(solver, timer, weight, customCurvas, stoped);
				ApplyDefaultTypeMultiV2(solver, timer, weight, multiplicadores, stoped);
				ApplyCustomTypeMulti(solver, timer, weight, multiplicadoresDeCustomCurvas, customCurvas, stoped);
			}
			finally
			{
				base.Applyed(solver, interactionEffector, effector, target, timer, weight, stoped);
			}
		}
	}
}
