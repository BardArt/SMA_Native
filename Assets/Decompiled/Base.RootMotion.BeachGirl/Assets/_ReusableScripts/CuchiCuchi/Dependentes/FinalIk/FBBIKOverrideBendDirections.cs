using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public class FBBIKOverrideBendDirections : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Point
		{
			[Tooltip("el axis local al bone 2(canilla,antebraxo ETC) q se va a usar como bendDirection")]
			public Vector3 localAxis;

			[NonSerialized]
			public Quaternion initialB1Rotation;

			[NonSerialized]
			public Quaternion initialB2Rotation;

			public void Initiate(Animator anim, HumanBodyBones bone1, HumanBodyBones bone2)
			{
				Transform boneTransform = anim.GetBoneTransform(bone1);
				Transform boneTransform2 = anim.GetBoneTransform(bone2);
				initialB1Rotation = boneTransform.rotation;
				initialB2Rotation = boneTransform2.rotation;
			}
		}

		public Point canillaR;

		public Point canillaL;

		private FullBodyBipedIK m_ik;

		private Animator m_animator;

		public bool debugDraw;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ik = GetComponentInChildren<IUserFullBodyBipedIK>().IK;
			if (m_ik == null)
			{
				throw new ArgumentNullException("m_ik", "m_ik null reference.");
			}
			m_animator = GetComponentInChildren<Animator>();
			if (m_animator == null)
			{
				throw new ArgumentNullException("m_animator", "m_animator null reference.");
			}
			if (m_ik.solver.initiated)
			{
				canillaR.Initiate(m_animator, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg);
				canillaL.Initiate(m_animator, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg);
				OnPostInitiate();
			}
			else
			{
				IKSolverFullBodyBiped solver = m_ik.solver;
				solver.OnPostInitiate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPostInitiate, new IKSolver.UpdateDelegate(OnPostInitiate));
				canillaR.Initiate(m_animator, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg);
				canillaL.Initiate(m_animator, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg);
			}
		}

		private void OnPostInitiate()
		{
			IKSolverFullBodyBiped solver = m_ik.solver;
			solver.OnPostInitiate = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPostInitiate, new IKSolver.UpdateDelegate(OnPostInitiate));
			FBIKChain chain = m_ik.solver.GetChain(FullBodyBipedChain.RightLeg);
			FBIKChain chain2 = m_ik.solver.GetChain(FullBodyBipedChain.LeftLeg);
			IKConstraintBend bendConstraint = chain.bendConstraint;
			IKConstraintBend bendConstraint2 = chain2.bendConstraint;
			SetBendDirection(canillaR, bendConstraint);
			SetBendDirection(canillaL, bendConstraint2);
		}

		private void SetBendDirection(Point punto, IKConstraintBend constraint)
		{
			_ = debugDraw;
			Vector3 vector = punto.initialB2Rotation * punto.localAxis.normalized;
			Vector3 defaultLocalDirection = Quaternion.Inverse(constraint.bone1.rotation) * vector;
			constraint.direction = vector;
			constraint.defaultLocalDirection = defaultLocalDirection;
			Vector3 vector2 = Vector3.Cross((constraint.bone3.position - constraint.bone1.position).normalized, vector);
			constraint.defaultChildDirection = Quaternion.Inverse(constraint.bone3.rotation) * vector2;
			_ = debugDraw;
		}
	}
}
