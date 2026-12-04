using System;
using UnityEngine;

namespace Assets
{
	public abstract class DatosDeBoneBase
	{
		[SerializeField]
		[ReadOnlyUI]
		private bool m_initiated;

		public Transform transform;

		public Transform parentBone;

		public Animator anim;

		public Vector3 defaultForward;

		public Vector3 defaultUp;

		public Vector3 defaultRight;

		public Quaternion offSetToForward;

		public Quaternion initialLocalRotation;

		public Vector3 initialLocalPosition;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_posicionFinal;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_rotacionFinal;

		[ReadOnlyUI]
		[SerializeField]
		private Matrix4x4 m_localToWorldFinal;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_animationLocalPosition;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_animationPosition;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_animationRotacion;

		public Quaternion initialCurrentWorldRotation => parentBone.rotation * initialLocalRotation * offSetToForward;

		public Quaternion currentWorldRotation => transform.rotation * offSetToForward;

		public Vector3 currentForward => transform.TransformDirection(defaultForward);

		public Vector3 currentUp => transform.TransformDirection(defaultUp);

		public Vector3 currentRight => transform.TransformDirection(defaultRight);

		public Vector3 posicionFinal => m_posicionFinal;

		public Quaternion rotacionFinal => m_rotacionFinal;

		public Matrix4x4 localToWorldFinal => m_localToWorldFinal;

		public Vector3 animationPosition => m_animationPosition;

		public Vector3 animationLocalPosition => m_animationLocalPosition;

		public Quaternion animationRotacion => m_animationRotacion;

		public Vector3 AnimationTransformPoint(Vector3 point)
		{
			return Matrix4x4.TRS(m_animationPosition, m_animationRotacion, transform.lossyScale).MultiplyPoint3x4(point);
		}

		public Vector3 AnimationInverseTransformPoint(Vector3 point)
		{
			return Matrix4x4.TRS(m_animationPosition, m_animationRotacion, transform.lossyScale).inverse.MultiplyPoint3x4(point);
		}

		public Vector3 AnimationCorrectedTransformPoint(Vector3 point)
		{
			return Matrix4x4.TRS(m_animationPosition, m_animationRotacion * offSetToForward, transform.lossyScale).MultiplyPoint3x4(point);
		}

		public Vector3 AnimationCorrectedInverseTransformPoint(Vector3 point)
		{
			return Matrix4x4.TRS(m_animationPosition, m_animationRotacion * offSetToForward, transform.lossyScale).inverse.MultiplyPoint3x4(point);
		}

		public Vector3 AnimationTransformVector(Vector3 point)
		{
			return Matrix4x4.TRS(m_animationPosition, m_animationRotacion, Vector3.one).MultiplyPoint3x4(point);
		}

		public Vector3 AnimationInverseTransformVector(Vector3 point)
		{
			return Matrix4x4.TRS(m_animationPosition, m_animationRotacion, Vector3.one).inverse.MultiplyPoint3x4(point);
		}

		public Vector3 AnimationCorrectedTransformVector(Vector3 point)
		{
			return Matrix4x4.TRS(m_animationPosition, m_animationRotacion * offSetToForward, Vector3.one).MultiplyPoint3x4(point);
		}

		public Vector3 AnimationCorrectedInverseTransformVector(Vector3 point)
		{
			return Matrix4x4.TRS(m_animationPosition, m_animationRotacion * offSetToForward, Vector3.one).inverse.MultiplyPoint3x4(point);
		}

		protected virtual void OnInit(Animator Anim, Transform bone)
		{
			if (m_initiated)
			{
				throw new InvalidOperationException();
			}
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			if (Anim == null)
			{
				throw new ArgumentNullException("Anim", "Anim null reference.");
			}
			anim = Anim;
			parentBone = bone.parent;
			initialLocalRotation = bone.localRotation;
			initialLocalPosition = bone.localPosition;
			m_initiated = true;
			transform = bone;
			defaultForward = transform.InverseTransformDirection(anim.transform.forward);
			defaultUp = transform.InverseTransformDirection(anim.transform.up);
			defaultRight = transform.InverseTransformDirection(anim.transform.right);
			offSetToForward = Quaternion.Inverse(bone.rotation) * anim.transform.rotation;
		}

		public void OnPostAnimation()
		{
			if (!m_initiated)
			{
				throw new InvalidOperationException("No se Inicio datos de bone: " + transform.name);
			}
			m_animationLocalPosition = anim.transform.InverseTransformPoint(transform.position);
			m_animationPosition = transform.position;
			m_animationRotacion = transform.rotation;
		}

		public void OnPostProcesado()
		{
			if (!m_initiated)
			{
				throw new InvalidOperationException("No se Inicio datos de bone: " + transform.name);
			}
			m_posicionFinal = transform.position;
			m_rotacionFinal = transform.rotation;
			m_localToWorldFinal = transform.localToWorldMatrix;
		}
	}
}
