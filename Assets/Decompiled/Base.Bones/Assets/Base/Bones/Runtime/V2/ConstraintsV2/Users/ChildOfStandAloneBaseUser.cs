using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts;
using Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts.Constraints;
using UnityEngine;

namespace Assets.Base.Bones.Runtime.V2.ConstraintsV2.Users
{
	public abstract class ChildOfStandAloneBaseUser<TConstraint, TUser, TSystema> : ChildOfBaseUser<TConstraint, TUser, TSystema> where TConstraint : ChildOfBaseUser<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseChildOf<TSystema, TUser>
	{
		[ReadOnlyUI]
		[SerializeField]
		private Matrix4x4 m_initialLocalToLocalTargetSerial;

		[ReadOnlyUI]
		[SerializeField]
		private Matrix4x4 m_initialLocalToLocalParentSerial;

		public void SetReferences(Transform constrained, Transform target)
		{
			if (base.initiated)
			{
				throw new InvalidOperationException();
			}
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
			Matrix4x4 localToWorldMatrix = m_constrained.localToWorldMatrix;
			Matrix4x4 localToWorldMatrix2 = m_constrained.parent.localToWorldMatrix;
			Matrix4x4 localToWorldMatrix3 = m_target.localToWorldMatrix;
			m_initialLocalToLocalParentSerial = localToWorldMatrix2.inverse * localToWorldMatrix;
			m_initialLocalToLocalTargetSerial = localToWorldMatrix3.inverse * localToWorldMatrix;
		}

		protected override void ObtenerInitialData(out Matrix4x4 initialLocalToLocalTarget, out Matrix4x4 initialLocalToLocalParent)
		{
			initialLocalToLocalTarget = m_initialLocalToLocalTargetSerial;
			initialLocalToLocalParent = m_initialLocalToLocalParentSerial;
		}
	}
}
