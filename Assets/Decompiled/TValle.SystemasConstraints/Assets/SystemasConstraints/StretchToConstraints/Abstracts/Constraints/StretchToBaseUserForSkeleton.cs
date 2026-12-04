using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints.StretchToConstraints.Abstracts.Constraints
{
	public abstract class StretchToBaseUserForSkeleton<TConstraint, TUser, TSystema> : StretchToBaseUser<TConstraint, TUser, TSystema> where TConstraint : StretchToBaseUserForSkeleton<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseStretchTo<TSystema, TUser>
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
			if (!skeleton.TryObtenerBone(constrained, out var bone))
			{
				Debug.LogWarning("No se encontro bone: " + constrained + " en skeleton.", skeleton);
				bone = skeleton.transform.FindDeep(constrained);
			}
			if (!skeleton.TryObtenerBone(target, out var bone2))
			{
				Debug.LogWarning("No se encontro bone: " + target + " en skeleton.", skeleton);
				bone2 = skeleton.transform.FindDeep(target);
			}
			Init(skeleton, bone, bone2);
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

		protected override void ObtenerInitialData(out Quaternion initialLocalRotation, out float restLength, out Vector3 initialLocalScale)
		{
			Transform parent = m_constrained.parent;
			if (!m_skeleton.TryObtenerBindPose(m_constrained, out var bindPose))
			{
				Debug.LogWarning("No se encontro bind pose de bone: " + m_constrained.name + " en skeleton.", m_skeleton);
				bindPose = m_constrained.worldToLocalMatrix;
			}
			if (!m_skeleton.TryObtenerBindPose(parent, out var bindPose2))
			{
				Debug.LogWarning("No se encontro bone: " + parent.name + " en skeleton.", m_skeleton);
				bindPose2 = parent.worldToLocalMatrix;
			}
			if (!m_skeleton.TryObtenerBindPose(m_target, out var bindPose3))
			{
				Debug.LogWarning("No se encontro bone: " + m_target.name + " en skeleton.", m_skeleton);
				bindPose3 = m_target.worldToLocalMatrix;
			}
			Matrix4x4 mat = PosesHelper.ProducirLocalPose(bindPose, bindPose2);
			initialLocalRotation = mat.Rotacion();
			initialLocalScale = mat.Escala();
			Vector3 point = bindPose3.inverse.Posicion();
			Vector3 vector = bindPose2.MultiplyPoint3x4(point);
			restLength = (vector - mat.Posicion()).magnitude;
		}
	}
}
