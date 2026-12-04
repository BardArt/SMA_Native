using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Bones.V2.Constraints.DeOjos.Abstracts;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.ConstraintsScripts.DeOjos
{
	public class LimitarConstraintDeParpadoSegunParpadeo : CustomMonobehaviour
	{
		[SerializeField]
		private float m_outPower = 1f;

		[SerializeField]
		private Side m_lado;

		private IControlDeParpadeo m_control;

		private List<ConstraintDeParpado> m_constraints = new List<ConstraintDeParpado>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			GetComponents(m_constraints);
			m_control = this.GetComponentEnRoot<IControlDeParpadeo>();
			if (m_control == null)
			{
				throw new ArgumentNullException("m_control", "m_control null reference.");
			}
			Side lado = m_lado;
			if ((uint)(lado - 1) > 1u)
			{
				throw new ArgumentOutOfRangeException(m_lado.ToString());
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			foreach (ConstraintDeParpado constraint in m_constraints)
			{
				constraint.updating += M_constraint_updating;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			foreach (ConstraintDeParpado constraint in m_constraints)
			{
				if (constraint != null)
				{
					constraint.updating -= M_constraint_updating;
				}
			}
		}

		private void M_constraint_updating(ConstraintDeParpadosBase obj)
		{
			switch (m_lado)
			{
			case Side.L:
				obj.weight = (1f - m_control.cerradoWeightL).OutPow(m_outPower);
				break;
			case Side.R:
				obj.weight = (1f - m_control.cerradoWeightR).OutPow(m_outPower);
				break;
			default:
				throw new ArgumentOutOfRangeException(m_lado.ToString());
			}
		}
	}
}
