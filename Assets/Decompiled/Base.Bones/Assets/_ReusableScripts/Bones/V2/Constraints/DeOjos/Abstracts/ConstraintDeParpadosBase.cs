using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Bones.V2.Constraints.DeOjos.Abstracts
{
	public abstract class ConstraintDeParpadosBase : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public bool invertirPolaridad;

			public float rotadorMaxUpAngle;

			public float rotadorMaxDownAngle;

			public float parpadoMaxUpAngle;

			public float parpadoMaxDownAngle;
		}

		public bool debugDraw;

		[Range(0f, 1f)]
		public float weight = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_rotadorDeOjoBone;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_parpadoBone;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_mutualParentBone;

		public Config config = new Config();

		private Vector3 m_rPlane;

		private Vector3 m_initialForwardDeRotadorFromVirtualTransform;

		private Quaternion offSetDeMutualParentToForward;

		private Quaternion m_initialParpadoLocalrotation;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.onAnimationConstraints;

		public event Action<ConstraintDeParpadosBase> updating;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_rotadorDeOjoBone = LoadRotadorDeOjoBone();
			m_parpadoBone = LoadParpadoBone();
			m_mutualParentBone = LoadMutualParentBone();
			Animator animator = LoadAnimator();
			if (animator == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			if (m_parpadoBone == null)
			{
				throw new ArgumentNullException("m_parpadoBone", "m_parpadoBone null reference.");
			}
			if (m_mutualParentBone == null)
			{
				throw new ArgumentNullException("m_mutualParentBone", "m_mutualParentBone null reference.");
			}
			if (m_rotadorDeOjoBone == null)
			{
				throw new ArgumentNullException("m_rotadorDeOjoBone", "m_rotadorDeOjoBone null reference.");
			}
			if (!m_rotadorDeOjoBone.IsChildOf(m_mutualParentBone))
			{
				throw new InvalidOperationException();
			}
			if (!m_parpadoBone.IsChildOf(m_mutualParentBone))
			{
				throw new InvalidOperationException();
			}
			m_initialParpadoLocalrotation = m_parpadoBone.localRotation;
			offSetDeMutualParentToForward = Quaternion.Inverse(m_mutualParentBone.rotation) * animator.transform.rotation;
			Quaternion rotation = m_mutualParentBone.rotation * offSetDeMutualParentToForward;
			m_initialForwardDeRotadorFromVirtualTransform = Math3d.InverseTransformDirectionMath(rotation, m_rotadorDeOjoBone.forward);
			m_rPlane = Math3d.InverseTransformDirectionMath(rotation, animator.transform.right);
			Vector3 planeNormal = Math3d.TransformDirectionMath(rotation, m_rPlane);
			if (Vector3.Angle(Math3d.ProjectVectorOnPlane(planeNormal, m_parpadoBone.forward), m_parpadoBone.forward) > 0.1f)
			{
				throw new InvalidOperationException("posicion inicial de parpado bone no es valida, debe estar alineado con el plane derecho de " + m_mutualParentBone.name);
			}
			if (Vector3.Angle(Math3d.ProjectVectorOnPlane(planeNormal, m_rotadorDeOjoBone.forward), m_rotadorDeOjoBone.forward) > 0.1f)
			{
				throw new InvalidOperationException("posicion inicial de rotador de ojo bone no es valida, debe estar alineado con el plane derecho de " + m_mutualParentBone.name);
			}
			if (Vector3.Angle(m_rotadorDeOjoBone.forward, m_parpadoBone.forward) > 0.1f)
			{
				throw new InvalidOperationException("posicion inicial de parpado bone no es valida, debe apuntar a la misma direccion q rotador de ojo: " + m_rotadorDeOjoBone.name);
			}
		}

		protected abstract Animator LoadAnimator();

		protected abstract Transform LoadRotadorDeOjoBone();

		protected abstract Transform LoadParpadoBone();

		protected abstract Transform LoadMutualParentBone();

		public override void OnUpdateEvent1()
		{
			this.updating?.Invoke(this);
			if (weight <= 0f)
			{
				m_parpadoBone.localRotation = m_initialParpadoLocalrotation;
				return;
			}
			float num = ObtenerAngleDeRotador();
			float num2;
			if (num >= 0f)
			{
				num2 = ObtenerAngleTarget(num, config.rotadorMaxUpAngle, config.parpadoMaxUpAngle);
				num2 *= -1f;
			}
			else
			{
				num2 = ObtenerAngleTarget(Mathf.Abs(num), config.rotadorMaxDownAngle, config.parpadoMaxDownAngle);
			}
			m_parpadoBone.localRotation = Quaternion.Lerp(m_initialParpadoLocalrotation, m_initialParpadoLocalrotation * Quaternion.AngleAxis(num2, Vector3.right), weight);
		}

		private float ObtenerAngleTarget(float currentRotadorAngle, float rotadorMaxAngle, float parpadoMaxAngle)
		{
			float t = Mathf.InverseLerp(0f, rotadorMaxAngle, currentRotadorAngle);
			return Mathf.Lerp(0f, parpadoMaxAngle, t);
		}

		private float ObtenerAngleDeRotador()
		{
			Quaternion rotation = m_mutualParentBone.rotation * offSetDeMutualParentToForward;
			_ = debugDraw;
			Vector3 vector = Math3d.InverseTransformDirectionMath(rotation, m_rotadorDeOjoBone.forward);
			Vector3 vector2 = Math3d.ProjectVectorOnPlane(m_rPlane, vector);
			float num = Vector3.Angle(vector2, m_initialForwardDeRotadorFromVirtualTransform);
			float num2 = ((vector2.y >= m_initialForwardDeRotadorFromVirtualTransform.y) ? 1f : (-1f));
			if (config.invertirPolaridad)
			{
				num2 *= -1f;
			}
			return num * num2;
		}
	}
}
