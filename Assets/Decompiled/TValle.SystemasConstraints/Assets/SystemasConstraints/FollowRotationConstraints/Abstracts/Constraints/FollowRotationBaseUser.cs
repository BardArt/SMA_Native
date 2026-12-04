using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints.FollowRotationConstraints.Abstracts.Constraints
{
	public abstract class FollowRotationBaseUser<TConstraint, TUser, TSystema> : BaseConstraint<TConstraint, TUser, TSystema> where TConstraint : FollowRotationBaseUser<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseFollowRotation<TSystema, TUser>
	{
		[Header("FollowRotation References")]
		[SerializeField]
		protected Transform m_constrained;

		[SerializeField]
		protected Transform m_target;

		[Header("FollowRotation Configs")]
		public bool flagUpdateConfig;

		public float weight = 0.5f;

		private Quaternion m_constrainedInitialLocalRotation;

		private Quaternion m_constrainedInitialLocalRotationFromTarget;

		private void OnValidate()
		{
			flagUpdateConfig = true;
		}

		protected override bool PuedeAutoInit()
		{
			if (m_constrained == null || m_target == null)
			{
				return false;
			}
			return true;
		}

		protected override void Initiating()
		{
			ObtenerInitialData(out m_constrainedInitialLocalRotation, out m_constrainedInitialLocalRotationFromTarget);
		}

		protected override void Initiated()
		{
		}

		protected abstract void ObtenerInitialData(out Quaternion constraintInitialLocalRotation, out Quaternion constraintInitialLocalRotationFromTarget);

		protected override void Scheduling(TSystema system, bool firstSchedulingForUser)
		{
			if (firstSchedulingForUser)
			{
				system.UpdateUserTransforms((TUser)(TConstraint)this, m_constrained, m_target);
				system.UpdateUserInitialData((TUser)(TConstraint)this, m_constrainedInitialLocalRotationFromTarget, m_constrainedInitialLocalRotation);
			}
			if (firstSchedulingForUser || flagUpdateConfig)
			{
				flagUpdateConfig = false;
				system.UpdateConfigData((TUser)(TConstraint)this, weight);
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
			else if (m_constrained == null || m_target == null)
			{
				return;
			}
			Gizmos.color = Color.cyan;
			Gizmos.DrawRay(m_constrained.position, m_constrained.forward * 0.1f);
			Gizmos.color = Color.magenta;
			Gizmos.DrawRay(m_target.position, m_target.forward * 0.1f);
		}
	}
}
