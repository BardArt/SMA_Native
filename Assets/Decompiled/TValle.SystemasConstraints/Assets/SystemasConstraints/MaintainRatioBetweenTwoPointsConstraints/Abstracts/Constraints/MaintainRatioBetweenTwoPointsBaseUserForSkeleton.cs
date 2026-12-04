using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints.MaintainRatioBetweenTwoPointsConstraints.Abstracts.Constraints
{
	public abstract class MaintainRatioBetweenTwoPointsBaseUserForSkeleton<TConstraint, TUser, TSystema> : MaintainRatioBetweenTwoPointsBaseUser<TConstraint, TUser, TSystema> where TConstraint : MaintainRatioBetweenTwoPointsBaseUserForSkeleton<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseMaintainRatioBetweenTwoPoints<TSystema, TUser>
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

		public void Init(ConstrainedSkeleton skeleton, string constrained, string target1, string target2)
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
			if (!skeleton.TryObtenerBone(target1, out var bone2))
			{
				Debug.LogWarning("No se encontro bone: " + target1 + " en skeleton.", skeleton);
				bone2 = skeleton.transform.FindDeep(target1);
			}
			if (!skeleton.TryObtenerBone(target2, out var bone3))
			{
				Debug.LogWarning("No se encontro bone: " + target2 + " en skeleton.", skeleton);
				bone3 = skeleton.transform.FindDeep(target2);
			}
			Init(skeleton, bone, bone2, bone3);
		}

		public void Init(ConstrainedSkeleton skeleton, Transform constrained, Transform target1, Transform target2)
		{
			if (target2 == null)
			{
				throw new ArgumentNullException("target2", "target2 null reference.");
			}
			if (target1 == null)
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
			m_target1 = target1;
			m_target2 = target2;
			Init();
		}

		protected override void ObtenerInitialData(out Vector3 initialTarget1Position, out Vector3 initialTarget2Position, out Vector3 initialConstrainedPosition)
		{
			if (!m_skeleton.TryObtenerBindPose(m_constrained, out var bindPose))
			{
				Debug.LogWarning("No se encontro bind pose de bone: " + m_constrained.name + " en skeleton.", m_skeleton);
				bindPose = m_constrained.worldToLocalMatrix;
			}
			if (!m_skeleton.TryObtenerBindPose(m_target1, out var bindPose2))
			{
				Debug.LogWarning("No se encontro bone: " + m_target1.name + " en skeleton.", m_skeleton);
				bindPose2 = m_target1.worldToLocalMatrix;
			}
			if (!m_skeleton.TryObtenerBindPose(m_target2, out var bindPose3))
			{
				Debug.LogWarning("No se encontro bone: " + m_target2.name + " en skeleton.", m_skeleton);
				bindPose3 = m_target2.worldToLocalMatrix;
			}
			bindPose = bindPose.inverse;
			bindPose2 = bindPose2.inverse;
			bindPose3 = bindPose3.inverse;
			initialTarget1Position = bindPose2.Posicion();
			initialTarget2Position = bindPose3.Posicion();
			initialConstrainedPosition = bindPose.Posicion();
		}
	}
}
