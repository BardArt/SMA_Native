using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.TValle.SystemasConstraints.RunTime.FixTransformConstraints.Abstracts.Constraints
{
	public abstract class FixTransformBaseUserForSkeleton<TConstraint, TUser, TSystema> : FixTransformBaseUser<TConstraint, TUser, TSystema> where TConstraint : FixTransformBaseUserForSkeleton<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseFixTransform<TSystema, TUser>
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

		public void Init(ConstrainedSkeleton skeleton, string constrained)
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
			Init(skeleton, constrained2);
		}

		public void Init(ConstrainedSkeleton skeleton, Transform constrained)
		{
			if (constrained == null)
			{
				throw new ArgumentNullException("constrained", "constrained null reference.");
			}
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton null reference.");
			}
			m_skeleton = skeleton;
			m_constrained = constrained;
			Init();
		}

		protected override void ObtenerInitialData(out Matrix4x4 initialLocalToLocalParent)
		{
			Matrix4x4 boneBindPose = BaseConstraint.ObtenerBindPose(m_skeleton, m_constrained);
			Matrix4x4 parentBindPose = BaseConstraint.ObtenerBindPose(m_skeleton, m_constrained.parent);
			initialLocalToLocalParent = PosesHelper.ProducirLocalPose(boneBindPose, parentBindPose);
		}
	}
}
