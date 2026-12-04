using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts.Constraints
{
	public abstract class ChildOfBaseUser<TConstraint, TUser, TSystema> : BaseConstraint<TConstraint, TUser, TSystema> where TConstraint : ChildOfBaseUser<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseChildOf<TSystema, TUser>
	{
		[Header("References")]
		[SerializeField]
		protected Transform m_constrained;

		[SerializeField]
		protected Transform m_target;

		[Header("Configs")]
		public bool flagUpdateConfig;

		public ChildOfConfig config = new ChildOfConfig();

		private Matrix4x4 m_initialLocalToLocalTarget;

		private Matrix4x4 m_initialLocalToLocalParent;

		public Transform target => m_target;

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
			ObtenerInitialData(out m_initialLocalToLocalTarget, out m_initialLocalToLocalParent);
		}

		protected override void Initiated()
		{
		}

		protected abstract void ObtenerInitialData(out Matrix4x4 initialLocalToLocalTarget, out Matrix4x4 initialLocalToLocalParent);

		protected override void Scheduling(TSystema system, bool firstSchedulingForUser)
		{
			if (firstSchedulingForUser)
			{
				system.UpdateUserTransforms((TUser)(TConstraint)this, m_constrained, m_target);
				system.UpdateUserInitialLocalToLocal((TUser)(TConstraint)this, m_initialLocalToLocalTarget, m_initialLocalToLocalParent);
			}
			if (firstSchedulingForUser || flagUpdateConfig)
			{
				flagUpdateConfig = false;
				system.UpdateConfigData((TUser)(TConstraint)this, config.weight, config.usarPosicion, config.usarRotacion, config.usarScala, config.weightPosicion, config.weightRotacion, config.weightScala);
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
			Gizmos.color = Color.gray;
			Gizmos.DrawLine(m_constrained.position, m_target.position);
		}
	}
}
