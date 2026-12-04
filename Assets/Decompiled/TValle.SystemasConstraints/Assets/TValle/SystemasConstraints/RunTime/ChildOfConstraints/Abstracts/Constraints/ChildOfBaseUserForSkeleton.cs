using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts.Constraints
{
	public abstract class ChildOfBaseUserForSkeleton<TConstraint, TUser, TSystema> : ChildOfBaseUser<TConstraint, TUser, TSystema> where TConstraint : ChildOfBaseUserForSkeleton<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseChildOf<TSystema, TUser>
	{
		[Header("Skeleton References")]
		[SerializeField]
		protected ConstrainedSkeleton m_skeleton;

		protected override bool PuedeAutoInit()
		{
			if (base.PuedeAutoInit())
			{
				return m_skeleton != null;
			}
			return false;
		}

		public void Init(ConstrainedSkeleton skeleton, string constrained, string target)
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton null reference.");
			}
			if (!skeleton.initiated)
			{
				throw new InvalidOperationException();
			}
			Transform constrained2 = BaseConstraint.ObtenerBone(skeleton, constrained);
			Transform transform = BaseConstraint.ObtenerBone(skeleton, target);
			Init(skeleton, constrained2, transform);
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
			Matrix4x4 boneBindPose = BaseConstraint.ObtenerBindPose(m_skeleton, m_constrained);
			Matrix4x4 parentBindPose = BaseConstraint.ObtenerBindPose(m_skeleton, m_constrained.parent);
			Matrix4x4 parentBindPose2 = BaseConstraint.ObtenerBindPose(m_skeleton, m_target);
			initialLocalToLocalParent = PosesHelper.ProducirLocalPose(boneBindPose, parentBindPose);
			initialLocalToLocalTarget = PosesHelper.ProducirLocalPose(boneBindPose, parentBindPose2);
		}
	}
}
