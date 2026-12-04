using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints.FollowTransform.Abstracts.Constraints
{
	public abstract class FollowTransformBaseUser<TConstraint, TUser, TSystema> : BaseConstraint<TConstraint, TUser, TSystema> where TConstraint : FollowTransformBaseUser<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseFollowTransform<TSystema, TUser>
	{
		[Header("FollowRotation References")]
		[SerializeField]
		protected Transform m_constrained;

		[SerializeField]
		protected Transform m_target;

		[SerializeField]
		protected Transform m_constrainedScaler;

		[SerializeField]
		protected Transform m_targetScaler;

		protected override bool PuedeAutoInit()
		{
			if (m_constrained == null || m_target == null || m_constrainedScaler == null || m_targetScaler == null)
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

		public void Init(Transform constrained, Transform constrainedScaler, Transform target, Transform targetScaler)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target1", "target1 null reference.");
			}
			if (constrained == null)
			{
				throw new ArgumentNullException("constrained", "constrained null reference.");
			}
			if (constrainedScaler == null)
			{
				throw new ArgumentNullException("constrainedScaler", "constrainedScaler null reference.");
			}
			if (targetScaler == null)
			{
				throw new ArgumentNullException("targetScaler", "targetScaler null reference.");
			}
			m_constrained = constrained;
			m_target = target;
			m_constrainedScaler = constrainedScaler;
			m_targetScaler = targetScaler;
			Init();
		}

		protected override void Scheduling(TSystema system, bool firstSchedulingForUser)
		{
			if (firstSchedulingForUser)
			{
				system.UpdateUserTransforms((TUser)(TConstraint)this, m_constrained, m_constrainedScaler, m_target, m_targetScaler);
			}
		}

		protected override void Completed(TSystema system)
		{
		}
	}
}
