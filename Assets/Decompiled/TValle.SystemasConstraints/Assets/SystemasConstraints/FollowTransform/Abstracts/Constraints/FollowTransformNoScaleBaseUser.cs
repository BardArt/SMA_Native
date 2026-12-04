using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints.FollowTransform.Abstracts.Constraints
{
	public abstract class FollowTransformNoScaleBaseUser<TConstraint, TUser, TSystema> : BaseConstraint<TConstraint, TUser, TSystema> where TConstraint : FollowTransformNoScaleBaseUser<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseFollowTransformNoScale<TSystema, TUser>
	{
		[Header("FollowRotation References")]
		[SerializeField]
		protected Transform m_constrained;

		[SerializeField]
		protected Transform m_target;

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

		public void Init(Transform constrained, Transform target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target1", "target1 null reference.");
			}
			if (constrained == null)
			{
				throw new ArgumentNullException("constrained", "constrained null reference.");
			}
			m_constrained = constrained;
			m_target = target;
			Init();
		}

		protected override void Scheduling(TSystema system, bool firstSchedulingForUser)
		{
			if (firstSchedulingForUser)
			{
				system.UpdateUserTransforms((TUser)(TConstraint)this, m_constrained, m_target);
			}
		}

		protected override void Completed(TSystema system)
		{
		}
	}
}
