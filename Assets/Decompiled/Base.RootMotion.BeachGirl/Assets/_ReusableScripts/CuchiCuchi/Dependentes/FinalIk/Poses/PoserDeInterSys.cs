using System;
using RootMotion;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Poses
{
	public abstract class PoserDeInterSys : SolverManager
	{
		public InteractionSystem system;

		private InteractionSystem m_currentSystem;

		private FullBodyBipedIK m_currentIK;

		public Transform poseRoot;

		[Range(0f, 1f)]
		public float weight;

		[Range(0f, 1f)]
		public float localRotationWeight = 1f;

		[Range(0f, 1f)]
		public float localPositionWeight;

		private bool initiated;

		public abstract void AutoMapping();

		protected abstract void InitiatePoser();

		protected abstract void UpdatePoser();

		protected abstract void FixPoserTransforms();

		private void OnDestroy()
		{
			Unsubscribe();
		}

		private void Subscribe()
		{
			if (m_currentIK != null)
			{
				IKSolverFullBodyBiped solver = m_currentIK.solver;
				solver.OnPostSolve = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPostSolve, new IKSolver.UpdateDelegate(OnIKPostSolve));
				IKSolverFullBodyBiped solver2 = m_currentIK.solver;
				solver2.OnFixTransforms = (IKSolver.UpdateDelegate)Delegate.Combine(solver2.OnFixTransforms, new IKSolver.UpdateDelegate(OnIKFixTransforms));
			}
		}

		private void Unsubscribe()
		{
			if (m_currentIK != null)
			{
				IKSolverFullBodyBiped solver = m_currentIK.solver;
				solver.OnPostSolve = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPostSolve, new IKSolver.UpdateDelegate(OnIKPostSolve));
				IKSolverFullBodyBiped solver2 = m_currentIK.solver;
				solver2.OnFixTransforms = (IKSolver.UpdateDelegate)Delegate.Remove(solver2.OnFixTransforms, new IKSolver.UpdateDelegate(OnIKFixTransforms));
			}
		}

		private void OnIKPostSolve()
		{
			UpdateSolver();
		}

		private void OnIKFixTransforms()
		{
			FixTransforms();
		}

		protected override void UpdateSolver()
		{
			base.enabled = false;
			if (!initiated)
			{
				InitiateSolver();
			}
			if (initiated)
			{
				UpdateSystem();
				UpdatePoser();
			}
		}

		public void UpdateSystem()
		{
			if (system != m_currentSystem)
			{
				base.enabled = false;
				Unsubscribe();
				m_currentSystem = system;
				m_currentIK = system?.ik;
				Subscribe();
			}
			else if (m_currentSystem?.ik != m_currentIK)
			{
				base.enabled = false;
				Unsubscribe();
				m_currentIK = m_currentSystem?.ik;
				Subscribe();
			}
		}

		protected override void InitiateSolver()
		{
			if (!initiated)
			{
				InitiatePoser();
				initiated = true;
			}
		}

		protected override void FixTransforms()
		{
			if (initiated)
			{
				FixPoserTransforms();
			}
		}
	}
}
