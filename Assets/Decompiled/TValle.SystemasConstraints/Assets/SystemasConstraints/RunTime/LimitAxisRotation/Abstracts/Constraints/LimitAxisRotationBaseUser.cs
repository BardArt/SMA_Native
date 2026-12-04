using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints.RunTime.LimitAxisRotation.Abstracts.Constraints
{
	public abstract class LimitAxisRotationBaseUser<TConstraint, TUser, TSystema> : BaseConstraint<TConstraint, TUser, TSystema> where TConstraint : LimitAxisRotationBaseUser<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseLimitAxisRotation<TSystema, TUser>
	{
		[Header("StretchTo References")]
		[SerializeField]
		protected Transform m_constrained;

		[Header("StretchTo Configs")]
		public bool flagUpdateConfig;

		public LimitAxisRotationConfig limitAxisRotationConfig = new LimitAxisRotationConfig();

		private Quaternion m_initialLocalRotation;

		private void OnValidate()
		{
			flagUpdateConfig = true;
		}

		protected override bool PuedeAutoInit()
		{
			if (m_constrained == null)
			{
				return false;
			}
			return true;
		}

		protected override void Initiating()
		{
			ObtenerInitialData(out m_initialLocalRotation);
		}

		protected override void Initiated()
		{
		}

		protected abstract void ObtenerInitialData(out Quaternion initialLocalRotation);

		protected override void Scheduling(TSystema system, bool firstSchedulingForUser)
		{
			if (firstSchedulingForUser)
			{
				system.UpdateUserTransforms((TUser)(TConstraint)this, m_constrained);
				system.UpdateUserInitialDampedTrackData((TUser)(TConstraint)this, m_initialLocalRotation);
			}
			if (firstSchedulingForUser || flagUpdateConfig)
			{
				flagUpdateConfig = false;
				system.UpdateLimitAxisConfigData((TUser)(TConstraint)this, limitAxisRotationConfig.maxAngle, limitAxisRotationConfig.rotationAxis);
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
			else if (m_constrained == null)
			{
				return;
			}
			Gizmos.color = Color.cyan;
			Gizmos.DrawRay(m_constrained.position, m_constrained.rotation * limitAxisRotationConfig.rotationAxis * 0.1f);
		}
	}
}
