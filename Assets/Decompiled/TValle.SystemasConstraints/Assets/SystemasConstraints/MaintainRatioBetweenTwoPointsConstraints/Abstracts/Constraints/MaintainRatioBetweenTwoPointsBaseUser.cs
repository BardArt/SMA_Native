using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints.MaintainRatioBetweenTwoPointsConstraints.Abstracts.Constraints
{
	public abstract class MaintainRatioBetweenTwoPointsBaseUser<TConstraint, TUser, TSystema> : BaseConstraint<TConstraint, TUser, TSystema> where TConstraint : MaintainRatioBetweenTwoPointsBaseUser<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseMaintainRatioBetweenTwoPoints<TSystema, TUser>
	{
		[Header("SemiTrack References")]
		[SerializeField]
		protected Transform m_constrained;

		[SerializeField]
		protected Transform m_target1;

		[SerializeField]
		protected Transform m_target2;

		private Vector3 m_initialTarget1Position;

		private Vector3 m_initialTarget2Position;

		private Vector3 m_initialConstrainedPosition;

		protected override bool PuedeAutoInit()
		{
			if (m_constrained == null || m_target1 == null || m_target2 == null)
			{
				return false;
			}
			return true;
		}

		protected override void Initiating()
		{
			ObtenerInitialData(out m_initialTarget1Position, out m_initialTarget2Position, out m_initialConstrainedPosition);
		}

		protected override void Initiated()
		{
		}

		protected abstract void ObtenerInitialData(out Vector3 initialTarget1Position, out Vector3 initialTarget2Position, out Vector3 initialConstrainedPosition);

		protected override void Scheduling(TSystema system, bool firstSchedulingForUser)
		{
			if (firstSchedulingForUser)
			{
				system.UpdateUserTransforms((TUser)(TConstraint)this, m_constrained, m_target1, m_target2);
				system.UpdateUserInitialData((TUser)(TConstraint)this, m_initialTarget1Position, m_initialTarget2Position, m_initialConstrainedPosition);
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
			else if (m_constrained == null || m_target1 == null || m_target2 == null)
			{
				return;
			}
			Gizmos.color = Color.magenta;
			Gizmos.DrawLine(m_target1.position, m_target2.position);
			Gizmos.color = Color.yellow;
			Gizmos.DrawSphere(m_constrained.position, 0.002f);
		}
	}
}
