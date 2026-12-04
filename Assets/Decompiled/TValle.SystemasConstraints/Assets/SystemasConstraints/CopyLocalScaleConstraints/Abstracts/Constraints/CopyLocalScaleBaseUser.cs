using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints.CopyLocalScaleConstraints.Abstracts.Constraints
{
	public abstract class CopyLocalScaleBaseUser<TConstraint, TUser, TSystema> : BaseConstraint<TConstraint, TUser, TSystema> where TConstraint : CopyLocalScaleBaseUser<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseCopyLocalScale<TSystema, TUser>
	{
		[Header("StretchTo References")]
		[SerializeField]
		protected Transform m_constrained;

		[SerializeField]
		protected Transform m_target;

		[Header("StretchTo Configs")]
		public bool flagUpdateConfig;

		public CopyLocalScaleConfig copyLocalScaleConfig = new CopyLocalScaleConfig();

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
		}

		protected override void Initiated()
		{
		}

		protected override void Scheduling(TSystema system, bool firstSchedulingForUser)
		{
			if (firstSchedulingForUser)
			{
				system.UpdateUserTransforms((TUser)(TConstraint)this, m_constrained, m_target);
			}
			if (firstSchedulingForUser || flagUpdateConfig)
			{
				flagUpdateConfig = false;
				system.UpdateConfigData((TUser)(TConstraint)this, copyLocalScaleConfig.uses);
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
			Gizmos.color = Color.green;
			Gizmos.DrawRay(m_constrained.position, m_constrained.forward * 0.01f);
			Gizmos.color = Color.red;
			Gizmos.DrawRay(m_target.position, m_target.forward * 0.01f);
		}
	}
}
