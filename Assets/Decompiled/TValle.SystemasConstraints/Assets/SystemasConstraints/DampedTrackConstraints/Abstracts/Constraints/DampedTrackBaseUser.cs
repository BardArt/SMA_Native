using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints.DampedTrackConstraints.Abstracts.Constraints
{
	public abstract class DampedTrackBaseUser<TConstraint, TUser, TSystema> : BaseConstraint<TConstraint, TUser, TSystema> where TConstraint : DampedTrackBaseUser<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseDampedTrack<TSystema, TUser>
	{
		[Header("StretchTo References")]
		[SerializeField]
		protected Transform m_constrained;

		[SerializeField]
		protected Transform m_target;

		[Header("StretchTo Configs")]
		public bool flagUpdateConfig;

		public DampedTrackConfig dampedTrackConfig = new DampedTrackConfig();

		private Quaternion m_initialLocalRotation;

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
				system.UpdateUserTransforms((TUser)(TConstraint)this, m_constrained, m_target);
				system.UpdateUserInitialDampedTrackData((TUser)(TConstraint)this, m_initialLocalRotation);
			}
			if (firstSchedulingForUser || flagUpdateConfig)
			{
				flagUpdateConfig = false;
				system.UpdateDampedConfigData((TUser)(TConstraint)this, dampedTrackConfig.forwardAxis);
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
			Gizmos.DrawLine(m_constrained.position, m_target.position);
		}
	}
}
