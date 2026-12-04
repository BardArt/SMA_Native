using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints.DualQuaternionConstraints.Abstracts.Constraints
{
	public abstract class DualQuaternionBaseUserForSkeleton<TConstraint, TUser, TSystema> : DualQuaternionBaseUser<TConstraint, TUser, TSystema> where TConstraint : DualQuaternionBaseUserForSkeleton<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseDualQuaternion<TSystema, TUser>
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

		public void Init(ConstrainedSkeleton skeleton, string constrained, string target, string _01, string _02)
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
			Transform _3 = BaseConstraint.ObtenerBone(skeleton, _01);
			Transform _4 = BaseConstraint.ObtenerBone(skeleton, _02);
			Init(skeleton, constrained2, target2, _3, _4);
		}

		public void Init(ConstrainedSkeleton skeleton, Transform constrained, Transform target, Transform _01, Transform _02)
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
			if (_01 == null)
			{
				throw new ArgumentNullException("_01", "_01 null reference.");
			}
			if (_02 == null)
			{
				throw new ArgumentNullException("_02", "_02 null reference.");
			}
			m_skeleton = skeleton;
			m_constrained = constrained;
			m_target = target;
			m_01 = _01;
			m_02 = _02;
			Init();
		}

		protected override void ObtenerInitialData(out Quaternion constraintInitialLocalRotation, out Quaternion targetInitialLocalRotation, out Quaternion _01InitialLocalRotation, out Quaternion _02InitialLocalRotation)
		{
			Transform parent = m_constrained.parent;
			Transform parent2 = m_target.parent;
			Matrix4x4 matrix4x = BaseConstraint.ObtenerBindPose(m_skeleton, m_constrained);
			Matrix4x4 parentBindPose = BaseConstraint.ObtenerBindPose(m_skeleton, parent);
			Matrix4x4 boneBindPose = BaseConstraint.ObtenerBindPose(m_skeleton, m_target);
			Matrix4x4 parentBindPose2 = BaseConstraint.ObtenerBindPose(m_skeleton, parent2);
			Matrix4x4 mat = PosesHelper.ProducirLocalPose(matrix4x, parentBindPose);
			Matrix4x4 mat2 = PosesHelper.ProducirLocalPose(boneBindPose, parentBindPose2);
			constraintInitialLocalRotation = mat.Rotacion();
			targetInitialLocalRotation = mat2.Rotacion();
			Matrix4x4 boneBindPose2 = BaseConstraint.ObtenerBindPose(m_skeleton, m_01);
			Matrix4x4 boneBindPose3 = BaseConstraint.ObtenerBindPose(m_skeleton, m_02);
			Matrix4x4 mat3 = PosesHelper.ProducirLocalPose(boneBindPose2, matrix4x);
			Matrix4x4 mat4 = PosesHelper.ProducirLocalPose(boneBindPose3, matrix4x);
			_01InitialLocalRotation = mat3.Rotacion();
			_02InitialLocalRotation = mat4.Rotacion();
		}
	}
}
