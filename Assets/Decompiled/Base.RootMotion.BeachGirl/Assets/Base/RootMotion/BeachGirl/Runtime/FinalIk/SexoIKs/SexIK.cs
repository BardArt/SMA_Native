using Assets.TValle.BeachGirl.Runtime;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.SexoIKs
{
	[RequireComponent(typeof(LookAtIK))]
	[RequireComponent(typeof(SexIKInitializador))]
	public sealed class SexIK : SexIKBase<SexIKInitializador>, IVagAnalAt, ISexAt, IComponentStartable, ILookAtSolverIK, ILookAt
	{
		protected override void UpdateEstadisticasHaciaTarget()
		{
			Quaternion currentWorldRotation = m_IAnimatorCharacter.bones.chest.currentWorldRotation;
			Vector3 worldDirection = Vector3.Lerp(currentWorldRotation * Vector3.forward, m_target - base.mainBone.position, (m_LookAtIK.solver.headWeight * m_LookAtIK.solver.IKPositionWeight).OutPow(2f));
			estadisticasHaciaTarget.Actualizar(currentWorldRotation, worldDirection);
		}

		protected override void UpdateEstadisticasHead()
		{
			Quaternion currentWorldRotation = m_IAnimatorCharacter.bones.chest.currentWorldRotation;
			Vector3 currentForward = m_IAnimatorCharacter.bones.pelvis.currentForward;
			estadisticasHead.Actualizar(currentWorldRotation, currentForward);
		}
	}
}
