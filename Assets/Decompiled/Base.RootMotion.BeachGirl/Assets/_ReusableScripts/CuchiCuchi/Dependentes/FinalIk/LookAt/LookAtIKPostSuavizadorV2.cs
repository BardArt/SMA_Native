using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.LookAt
{
	[RequireComponent(typeof(LookAtIK))]
	public sealed class LookAtIKPostSuavizadorV2 : PostSuavizadorDeRotacionesGenerico
	{
		private LookAtIK m_LookAtIK;

		public bool autoSpineWeight = true;

		[Range(0f, 1f)]
		public float autoSpineWeightMod = 0.75f;

		[Range(0f, 10f)]
		public float spineWeight = 1f;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_LookAtIK = GetComponent<LookAtIK>();
			if (m_LookAtIK.solver.initiated)
			{
				Initiate();
				return;
			}
			IKSolverLookAt solver = m_LookAtIK.solver;
			solver.OnPostInitiate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPostInitiate, new IKSolver.UpdateDelegate(Initiate));
		}

		private void Initiate()
		{
			IKSolverLookAt solver = m_LookAtIK.solver;
			solver.OnPostInitiate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPostInitiate, new IKSolver.UpdateDelegate(Initiate));
			IKSolverLookAt.LookAtBone[] spine = m_LookAtIK.solver.spine;
			foreach (IKSolverLookAt.LookAtBone lookAtBone in spine)
			{
				Add(lookAtBone.transform, 1f);
			}
			if (m_LookAtIK.solver.headWeight > 0f)
			{
				Add(m_LookAtIK.solver.head.transform, 1f);
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			IKSolverLookAt solver = m_LookAtIK.solver;
			solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPreUpdate, new IKSolver.UpdateDelegate(M_updater_updating));
			IKSolverLookAt solver2 = m_LookAtIK.solver;
			solver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver2.OnPostUpdate, new IKSolver.UpdateDelegate(M_updater_updated));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_LookAtIK?.solver != null)
			{
				IKSolverLookAt solver = m_LookAtIK.solver;
				solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPreUpdate, new IKSolver.UpdateDelegate(M_updater_updating));
				IKSolverLookAt solver2 = m_LookAtIK.solver;
				solver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver2.OnPostUpdate, new IKSolver.UpdateDelegate(M_updater_updated));
			}
		}

		private static float IkStep(int i, int spineLength)
		{
			return 1f / (float)(spineLength - 1) * (float)i;
		}

		private void M_updater_updating()
		{
			int num = m_LookAtIK.solver.spine.Length;
			for (int i = 0; i < num; i++)
			{
				Transform key = m_LookAtIK.solver.spine[i].transform;
				float num2 = spineWeight;
				if (autoSpineWeight)
				{
					float b = m_LookAtIK.solver.spineWeightCurve.Evaluate(IkStep(i, num));
					num2 *= Mathf.Lerp(1f, b, autoSpineWeightMod);
				}
				m_TargetDeTrans[key].weight = num2;
			}
			OnPreIKUpdate();
		}

		private void M_updater_updated()
		{
			OnPostIKUpdate();
		}
	}
}
