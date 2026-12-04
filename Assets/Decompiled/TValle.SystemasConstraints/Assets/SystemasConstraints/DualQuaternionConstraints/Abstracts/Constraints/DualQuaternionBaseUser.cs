using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints.DualQuaternionConstraints.Abstracts.Constraints
{
	public abstract class DualQuaternionBaseUser<TConstraint, TUser, TSystema> : BaseConstraint<TConstraint, TUser, TSystema> where TConstraint : DualQuaternionBaseUser<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseDualQuaternion<TSystema, TUser>
	{
		[Header("StretchTo References")]
		[SerializeField]
		protected Transform m_constrained;

		[SerializeField]
		protected Transform m_target;

		[SerializeField]
		protected Transform m_01;

		[SerializeField]
		protected Transform m_02;

		[Header("StretchTo Configs")]
		public bool flagUpdateConfig;

		public DualQuaternionConfig dualQuaternionConfig = new DualQuaternionConfig();

		private Quaternion m_constraintInitialLocalRotation;

		private Quaternion m_targetInitialLocalRotation;

		private Quaternion m_01InitialLocalRotation;

		private Quaternion m_02InitialLocalRotation;

		private void OnValidate()
		{
			flagUpdateConfig = true;
		}

		protected override bool PuedeAutoInit()
		{
			if (m_constrained == null || m_target == null || m_01 == null || m_02 == null)
			{
				return false;
			}
			return true;
		}

		protected override void Initiating()
		{
			ObtenerInitialData(out m_constraintInitialLocalRotation, out m_targetInitialLocalRotation, out m_01InitialLocalRotation, out m_02InitialLocalRotation);
		}

		protected override void Initiated()
		{
		}

		protected abstract void ObtenerInitialData(out Quaternion constraintInitialLocalRotation, out Quaternion targetInitialLocalRotation, out Quaternion _01InitialLocalRotation, out Quaternion _02InitialLocalRotation);

		protected override void Scheduling(TSystema system, bool firstSchedulingForUser)
		{
			if (firstSchedulingForUser)
			{
				system.UpdateUserTransforms((TUser)(TConstraint)this, m_constrained, m_target, m_01, m_02);
				system.UpdateUserInitialData((TUser)(TConstraint)this, m_constraintInitialLocalRotation, m_targetInitialLocalRotation, m_01InitialLocalRotation, m_02InitialLocalRotation);
			}
			if (firstSchedulingForUser || flagUpdateConfig)
			{
				flagUpdateConfig = false;
				system.UpdateConfigData((TUser)(TConstraint)this, dualQuaternionConfig.forwardAxis, dualQuaternionConfig.weights);
			}
		}

		protected override void Completed(TSystema system)
		{
		}

		private void OnDrawGizmosSelected()
		{
			if (Application.isPlaying)
			{
				if (!base.initiated)
				{
					return;
				}
			}
			else if (m_constrained == null || m_target == null || m_01 == null || m_02 == null)
			{
				return;
			}
			Gizmos.color = Color.blue;
			Gizmos.DrawLine(m_constrained.position, m_target.position);
			Gizmos.color = Color.clear;
			Gizmos.DrawLine(m_01.position, m_02.position);
		}
	}
}
