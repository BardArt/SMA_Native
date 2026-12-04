using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts.Constraints
{
	public abstract class ChildOfBaseUserForSkeletonProxyBone<TConstraint, TUser, TSystema> : ChildOfBaseUser<TConstraint, TUser, TSystema> where TConstraint : ChildOfBaseUserForSkeletonProxyBone<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseChildOf<TSystema, TUser>
	{
		[Header("Skeleton References")]
		[SerializeField]
		protected ConstrainedSkeleton m_skeleton;

		[SerializeField]
		protected Transform m_proxyConstrained;

		protected override bool PuedeAutoInit()
		{
			if (base.PuedeAutoInit())
			{
				return m_skeleton != null;
			}
			return false;
		}

		public void Init(ConstrainedSkeleton skeleton, Transform constrained, string proxyConstrained, string target)
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton null reference.");
			}
			if (!skeleton.initiated)
			{
				throw new InvalidOperationException();
			}
			m_proxyConstrained = BaseConstraint.ObtenerBone(skeleton, proxyConstrained);
			Transform transform = BaseConstraint.ObtenerBone(skeleton, target);
			Init(skeleton, constrained, transform);
		}

		public void Init(ConstrainedSkeleton skeleton, Transform constrained, Transform target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target1", "target1 null reference.");
			}
			if (constrained == null)
			{
				throw new ArgumentNullException("constrained", "constrained null reference.");
			}
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton null reference.");
			}
			if (!skeleton.initiated)
			{
				throw new InvalidOperationException();
			}
			m_skeleton = skeleton;
			m_constrained = constrained;
			m_target = target;
			Init();
		}

		protected override void ObtenerInitialData(out Matrix4x4 initialLocalToLocalTarget, out Matrix4x4 initialLocalToLocalParent)
		{
			Matrix4x4 boneBindPose = BaseConstraint.ObtenerBindPose(m_skeleton, m_proxyConstrained);
			Matrix4x4 parentBindPose = BaseConstraint.ObtenerBindPose(m_skeleton, m_proxyConstrained.parent);
			Matrix4x4 parentBindPose2 = BaseConstraint.ObtenerBindPose(m_skeleton, m_target);
			initialLocalToLocalParent = PosesHelper.ProducirLocalPose(boneBindPose, parentBindPose);
			initialLocalToLocalTarget = PosesHelper.ProducirLocalPose(boneBindPose, parentBindPose2);
		}
	}
}
