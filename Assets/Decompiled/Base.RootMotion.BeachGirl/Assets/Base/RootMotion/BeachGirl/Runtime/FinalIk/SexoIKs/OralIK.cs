using System;
using Assets.TValle.BeachGirl.Runtime;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.SexoIKs
{
	[RequireComponent(typeof(LookAtIK))]
	[RequireComponent(typeof(OralIKInitializador))]
	public sealed class OralIK : SexIKBase<OralIKInitializador>, IOralAt, ISexAt, IComponentStartable, ILookAtSolverIK, ILookAt
	{
		public override TipoDeSexIK tipo
		{
			get
			{
				return TipoDeSexIK.facial;
			}
			set
			{
				throw new NotSupportedException("oral ik solo puede ser facial");
			}
		}

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			base.tipoDeSexIK = TipoDeSexIK.facial;
		}

		protected override void UpdateEstadisticasHaciaTarget()
		{
			Quaternion currentWorldRotation = m_IAnimatorCharacter.bones.chest.currentWorldRotation;
			Vector3 worldDirection = Vector3.Lerp(currentWorldRotation * Vector3.forward, m_target - base.mainBone.position, (m_LookAtIK.solver.headWeight * m_LookAtIK.solver.IKPositionWeight).OutPow(2f));
			estadisticasHaciaTarget.Actualizar(currentWorldRotation, worldDirection);
		}

		protected override void UpdateEstadisticasHead()
		{
			Quaternion currentWorldRotation = m_IAnimatorCharacter.bones.chest.currentWorldRotation;
			Vector3 currentForward = m_IAnimatorCharacter.bones.head.currentForward;
			estadisticasHead.Actualizar(currentWorldRotation, currentForward);
		}
	}
}
