using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts.Constraints;
using Assets.SystemasConstraints._Abstract;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Systemas;
using Assets._ReusableScripts.Bones.V2.ConstraintsV2.Systemas.Users;
using UnityEngine;

namespace Assets.Base.Bones.Runtime.V2.ConstraintsV2.Users
{
	public sealed class StretchToAfterLastStandaloneUser : StretchToBaseUser<StretchToAfterLastStandaloneUser, ISystemaStretchToAfterLastUser, SystemaStretchToAfterLast>, ISystemaStretchToAfterLastUser, IUserDeSystema<SystemaStretchToAfterLast>, IUserDeSystema
	{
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

		protected override void ObtenerInitialData(out Quaternion initialLocalRotation, out float restLength, out Vector3 initialLocalScale)
		{
			Transform parent = m_constrained.parent;
			Matrix4x4 worldToLocalMatrix = m_constrained.worldToLocalMatrix;
			Matrix4x4 worldToLocalMatrix2 = parent.worldToLocalMatrix;
			Matrix4x4 worldToLocalMatrix3 = m_target.worldToLocalMatrix;
			Matrix4x4 mat = PosesHelper.ProducirLocalPose(worldToLocalMatrix, worldToLocalMatrix2);
			initialLocalRotation = mat.Rotacion();
			initialLocalScale = mat.Escala();
			Vector3 point = worldToLocalMatrix3.inverse.Posicion();
			Vector3 vector = worldToLocalMatrix2.MultiplyPoint3x4(point);
			restLength = (vector - mat.Posicion()).magnitude;
		}
	}
}
