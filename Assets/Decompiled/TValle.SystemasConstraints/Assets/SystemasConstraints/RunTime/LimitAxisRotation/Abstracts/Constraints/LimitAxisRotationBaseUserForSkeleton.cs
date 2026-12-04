using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints.RunTime.LimitAxisRotation.Abstracts.Constraints
{
	public abstract class LimitAxisRotationBaseUserForSkeleton<TConstraint, TUser, TSystema> : LimitAxisRotationBaseUser<TConstraint, TUser, TSystema> where TConstraint : LimitAxisRotationBaseUserForSkeleton<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseLimitAxisRotation<TSystema, TUser>
	{
		[Header("Skeleton References")]
		[SerializeField]
		protected ConstrainedSkeleton m_skeleton;

		[SerializeField]
		protected Transform m_constrainedParentBoneOverride;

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
			if (!skeleton.TryObtenerBone(constrained, out var bone))
			{
				Debug.LogWarning("No se encontro bone: " + constrained + " en skeleton.", skeleton);
				bone = skeleton.transform.FindDeep(constrained);
			}
			Init(skeleton, bone);
		}

		public void Init(ConstrainedSkeleton skeleton, Transform constrained, Transform ConstrainedParentBoneOverride = null)
		{
			if (constrained == null)
			{
				throw new ArgumentNullException("constrained", "constrained null reference.");
			}
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton null reference.");
			}
			m_constrainedParentBoneOverride = ConstrainedParentBoneOverride;
			m_skeleton = skeleton;
			m_constrained = constrained;
			Init();
		}

		protected override void ObtenerInitialData(out Quaternion initialLocalRotation)
		{
			Transform transform = ((!(m_constrainedParentBoneOverride == null)) ? m_constrainedParentBoneOverride : m_constrained.parent);
			if (!m_skeleton.TryObtenerBindPose(m_constrained, out var bindPose))
			{
				Debug.LogWarning("No se encontro bind pose de bone: " + m_constrained.name + " en skeleton.", m_skeleton);
				bindPose = m_constrained.worldToLocalMatrix;
			}
			if (!m_skeleton.TryObtenerBindPose(transform, out var bindPose2))
			{
				Debug.LogWarning("No se encontro bone: " + transform.name + " en skeleton.", m_skeleton);
				bindPose2 = transform.worldToLocalMatrix;
			}
			Matrix4x4 mat = PosesHelper.ProducirLocalPose(bindPose, bindPose2);
			initialLocalRotation = mat.Rotacion();
		}
	}
}
