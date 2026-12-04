using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomIKs
{
	public sealed class LimbIKTValle : IK
	{
		public IKSolverLimbTValle solver = new IKSolverLimbTValle();

		public override IKSolver GetIKSolver()
		{
			return solver;
		}

		private void OnDrawGizmosSelected()
		{
			if (Application.isPlaying)
			{
				return;
			}
			switch (solver.bendModifier)
			{
			case IKSolverLimbTValle.BendModifier.Parent:
			{
				Transform obj = solver.bone1?.transform?.parent;
				Transform transform = solver.bone1?.transform;
				Transform transform2 = solver.bone2?.transform;
				Transform transform3 = solver.bone3?.transform;
				if (obj != null && transform != null && transform2 != null && transform3 != null)
				{
					Vector3 vector = (solver.inicilizarBendNormalComoLocalDeBone2 ? transform2.transform.TransformDirection(solver.bendNormal.normalized) : solver.bendNormal.normalized);
					DebugExtension.DrawArrow(transform.position, vector * 0.008f, Color.cyan);
					DebugExtension.DrawArrow(transform2.position, vector * 0.022f, Color.cyan);
					DebugExtension.DrawArrow(transform3.position, vector * 0.008f, Color.cyan);
				}
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(solver.bendModifier.ToString());
			case IKSolverLimbTValle.BendModifier.Animation:
			case IKSolverLimbTValle.BendModifier.Target:
			case IKSolverLimbTValle.BendModifier.Arm:
			case IKSolverLimbTValle.BendModifier.Goal:
				break;
			}
		}

		[ContextMenu("User Manual")]
		protected override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page7.html");
		}

		[ContextMenu("Scrpt Reference")]
		protected override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_limb_i_k.html");
		}

		[ContextMenu("Support Group")]
		private void SupportGroup()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		[ContextMenu("Asset Store Thread")]
		private void ASThread()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}
	}
}
