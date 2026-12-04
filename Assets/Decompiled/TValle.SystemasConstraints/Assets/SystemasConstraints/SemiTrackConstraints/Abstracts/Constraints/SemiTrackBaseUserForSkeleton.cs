using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints.SemiTrackConstraints.Abstracts.Constraints
{
	public abstract class SemiTrackBaseUserForSkeleton<TConstraint, TUser, TSystema> : SemiTrackBaseUser<TConstraint, TUser, TSystema> where TConstraint : SemiTrackBaseUserForSkeleton<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseSemiTrack<TSystema, TUser>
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
			Transform target2 = BaseConstraint.ObtenerBone(skeleton, target);
			Init(skeleton, constrained2, target2);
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
			m_skeleton = skeleton;
			m_constrained = constrained;
			m_target = target;
			Init();
		}

		protected override void ObtenerInitialData(out Quaternion constraintInitialLocalRotation)
		{
			Transform parent = m_constrained.parent;
			Matrix4x4 boneBindPose = BaseConstraint.ObtenerBindPose(m_skeleton, m_constrained);
			Matrix4x4 parentBindPose = BaseConstraint.ObtenerBindPose(m_skeleton, parent);
			Matrix4x4 mat = PosesHelper.ProducirLocalPose(boneBindPose, parentBindPose);
			constraintInitialLocalRotation = mat.Rotacion();
		}
	}
}
