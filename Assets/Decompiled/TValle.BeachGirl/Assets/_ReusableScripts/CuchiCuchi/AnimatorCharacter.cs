using System;
using System.Collections;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public abstract class AnimatorCharacter : Character, IAnimatorCharacter, ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable
	{
		[Serializable]
		private class DefaultLimbsRotations
		{
			public Quaternion forearm_l;

			public Quaternion forearm_r;

			public Quaternion calf_l;

			public Quaternion calf_r;
		}

		[HideInInspector]
		[SerializeField]
		protected Animator m_Animator;

		protected AnimatorCallbacks m_AnimatorCallbacks;

		[SerializeField]
		protected Vector3 m_localFromHeadFPSOffset = new Vector3(0f, 0f, 0.1f);

		[HideInInspector]
		[SerializeField]
		private DefaultLimbsRotations m_DefaultLimbsRotations;

		[HideInInspector]
		[SerializeField]
		private bool m_areLimbsFixed;

		private Quaternion m_currentBodyRotation;

		private Vector3 m_currentBodyPosition;

		private Vector3 m_currentBodyVelocity;

		private BonesTransforms m_Bones = new BonesTransforms();

		private InteractedBodyRootMotionTransform m_InteractedBodyRootMotionTransform;

		protected abstract GlobalUpdater.UpdateType postProcesadoDeAnimacionresEvento { get; }

		public override int updateEvent1Index => (int)postProcesadoDeAnimacionresEvento;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.lateUpdate1;

		public BonesTransforms bones => m_Bones;

		public Animator animator
		{
			get
			{
				if (!base.isAwaken && m_Animator == null)
				{
					m_Animator = GetComponentInChildren<Animator>();
				}
				return m_Animator;
			}
		}

		public bool areLimbsFixed => m_areLimbsFixed;

		public sealed override Vector3 worldFirstPersonViewPoint
		{
			get
			{
				if (m_Bones.eyeL.transform == null || m_Bones.eyeR.transform == null)
				{
					return m_Bones.head.transform.TransformPoint(localFPSOffset);
				}
				Vector3 position = m_Bones.eyeL.transform.position + m_Bones.eyeR.transform.position;
				position /= 2f;
				Vector3 position2 = m_Bones.head.transform.InverseTransformPoint(position) + localFPSOffset;
				return m_Bones.head.transform.TransformPoint(position2);
			}
		}

		public override Vector3 worldHeadPosition => m_Bones.head.transform.position;

		public override Quaternion centerOfMassRotation => m_currentBodyRotation;

		public override Vector3 centerOfMassPosition => m_currentBodyPosition;

		public override Vector3 centerOfMassVelocity => m_currentBodyVelocity;

		public override Vector3 centerOfMassUpDirection => m_currentBodyRotation * Vector3.up;

		public override Vector3 centerOfMassForwardDirection => m_currentBodyRotation * Vector3.forward;

		public override Vector3 centerOfMassRightDirection => m_currentBodyRotation * Vector3.right;

		public override Vector3 localFPSOffset => m_localFromHeadFPSOffset;

		public override Vector3 worldHeadUp => (m_Bones.neck.transform.position - m_Bones.head.transform.position).normalized;

		public sealed override Transform trasnformParaObservar => m_Bones.eyeL.transform;

		public override Quaternion rotacion => bodyAnimator.transform.rotation;

		public override Vector3 posicion => bodyAnimator.transform.position;

		public abstract IMapaDeHuesosDeCharacter mapaDeHuesos { get; }

		public Transform interactedBodyAnimatorRootMotionTransform => m_InteractedBodyRootMotionTransform.rootMotionTransform;

		public override Transform trasnformParaManipular => bodyAnimator.GetBoneTransform(HumanBodyBones.RightHand);

		public override Transform trasnformParaComunicarse => bodyAnimator.GetBoneTransform(HumanBodyBones.Jaw);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteractedBodyRootMotionTransform = GetComponentNotNull<InteractedBodyRootMotionTransform>();
			m_Animator = GetComponentInChildren<Animator>();
			if (m_Animator == null)
			{
				throw new ArgumentNullException("m_Animator", "m_Animator null reference.");
			}
			m_AnimatorCallbacks = m_Animator.GetComponentNotNull<AnimatorCallbacks>();
			m_AnimatorCallbacks.onAnimatorMove += OnAnimatorMove;
			m_AnimatorCallbacks.onAnimatorIK += OnAnimatorIK;
			m_Bones.Init(m_Animator, this);
		}

		public override bool ObjetoEsMiPierna(Collider col)
		{
			return ObjetoEsMiPierna(col.transform);
		}

		public override bool ObjetoEsMiPierna(Rigidbody obj)
		{
			return ObjetoEsMiPierna(obj.transform);
		}

		public override bool ObjetoEsMiPierna(Transform obj)
		{
			if (!obj.IsChildOf(m_Bones.legR.transform))
			{
				return obj.IsChildOf(m_Bones.legR.transform);
			}
			return true;
		}

		public override bool ObjetoEsMiTorzo(Collider col)
		{
			return ObjetoEsMiTorzo(col.transform);
		}

		public override bool ObjetoEsMiTorzo(Rigidbody obj)
		{
			return ObjetoEsMiTorzo(obj.transform);
		}

		public override bool ObjetoEsMiTorzo(Transform obj)
		{
			if ((obj.IsChildOf(m_Bones.hips.transform) || obj.IsChildOf(m_Bones.spine.transform) || obj.IsChildOf(m_Bones.chest.transform)) && !obj.IsChildOf(m_Bones.armsL.transform) && !obj.IsChildOf(m_Bones.armsR.transform) && !obj.IsChildOf(m_Bones.legL.transform) && !obj.IsChildOf(m_Bones.legR.transform) && !obj.IsChildOf(m_Bones.head.transform))
			{
				return true;
			}
			return false;
		}

		public override bool ObjetoEsMiMano(Collider col)
		{
			if (!col.transform.IsChildOf(m_Bones.handL.transform))
			{
				return col.transform.IsChildOf(m_Bones.handR.transform);
			}
			return true;
		}

		public override bool ObjetoEsMiMano(Rigidbody rigid)
		{
			if (!rigid.transform.IsChildOf(m_Bones.handL.transform))
			{
				return rigid.transform.IsChildOf(m_Bones.handR.transform);
			}
			return true;
		}

		public override bool ObjetoEsMiMano(Transform obj)
		{
			if (!obj.IsChildOf(m_Bones.handL.transform))
			{
				return obj.IsChildOf(m_Bones.handR.transform);
			}
			return true;
		}

		public override bool ObjetoEsMiAnteBrazo(Transform obj)
		{
			if (!obj.IsChildOf(m_Bones.foreArmsL.transform))
			{
				return obj.IsChildOf(m_Bones.foreArmsR.transform);
			}
			return true;
		}

		public override bool ObjetoEsMiDedo(Collider obj)
		{
			return false;
		}

		public override bool ObjetoEsMiDedo(Rigidbody obj)
		{
			return false;
		}

		public override bool ObjetoEsMiDedo(Transform obj)
		{
			return false;
		}

		[Obsolete("la pose se tiene q arreglar antes de importar el char")]
		public void FixLimbRotations()
		{
			if (m_Animator == null)
			{
				m_Animator = GetComponent<Animator>();
			}
			if (m_Animator == null)
			{
				Debug.LogError(base.gameObject, base.gameObject);
				return;
			}
			Transform boneTransform = m_Animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
			Transform boneTransform2 = m_Animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
			Transform boneTransform3 = m_Animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
			Transform boneTransform4 = m_Animator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
			m_DefaultLimbsRotations = new DefaultLimbsRotations();
			m_DefaultLimbsRotations.forearm_l = boneTransform.localRotation;
			m_DefaultLimbsRotations.forearm_r = boneTransform2.localRotation;
			m_DefaultLimbsRotations.calf_l = boneTransform3.localRotation;
			m_DefaultLimbsRotations.calf_r = boneTransform4.localRotation;
			FixLocalRot(boneTransform, (Vector3 v) => new Vector3(v.x, v.y + 7f, v.z));
			FixLocalRot(boneTransform2, (Vector3 v) => new Vector3(v.x, v.y - 7f, v.z));
			FixLocalRot(boneTransform3, (Vector3 v) => new Vector3(v.x - 7f, v.y, v.z));
			FixLocalRot(boneTransform4, (Vector3 v) => new Vector3(v.x - 7f, v.y, v.z));
			m_areLimbsFixed = true;
		}

		protected virtual void OnAnimatorMove()
		{
		}

		protected virtual void OnAnimatorIK(int layer)
		{
			m_currentBodyRotation = m_Animator.bodyRotation;
			m_currentBodyPosition = m_Animator.bodyPosition;
			m_currentBodyVelocity = m_Animator.velocity;
		}

		[Obsolete("la pose se tiene q arreglar antes de importar el char")]
		public void RevertLimbRotations()
		{
			if (m_areLimbsFixed)
			{
				if (m_Animator == null)
				{
					m_Animator = GetComponent<Animator>();
				}
				if (m_Animator == null)
				{
					Debug.LogError(base.gameObject, base.gameObject);
					return;
				}
				Transform boneTransform = m_Animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
				Transform boneTransform2 = m_Animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
				Transform boneTransform3 = m_Animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
				Transform boneTransform4 = m_Animator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
				boneTransform.localRotation = m_DefaultLimbsRotations.forearm_l;
				boneTransform2.localRotation = m_DefaultLimbsRotations.forearm_r;
				boneTransform3.localRotation = m_DefaultLimbsRotations.calf_l;
				boneTransform4.localRotation = m_DefaultLimbsRotations.calf_r;
				m_areLimbsFixed = false;
			}
		}

		private void FixLocalRot(Transform target, Func<Vector3, Vector3> Getter)
		{
			Vector3 eulerAngles = target.localRotation.eulerAngles;
			target.localEulerAngles = Getter(eulerAngles);
		}

		public sealed override void OnUpdateEvent2()
		{
			m_Bones.OnPostAnimaciones();
		}

		public sealed override void OnUpdateEvent1()
		{
			m_Bones.OnPostProcesadoDeAnimaciones();
		}

		Transform ICharacterRoot.transform => base.transform;

		T ICharacterRoot.GetComponentInChildren<T>()
		{
			return GetComponentInChildren<T>();
		}

		T ICharacterRoot.GetComponentInParent<T>()
		{
			return GetComponentInParent<T>();
		}

		T ICharacterRoot.GetComponentInParent<T>(bool includeInactive)
		{
			return GetComponentInParent<T>(includeInactive);
		}

		T ICharacterRoot.GetComponentInChildren<T>(bool includeInactive)
		{
			return GetComponentInChildren<T>(includeInactive);
		}

		T ICharacterRoot.GetComponent<T>()
		{
			return GetComponent<T>();
		}

		void ICharacterRoot.GetComponentsInChildren<T>(List<T> results)
		{
			GetComponentsInChildren(results);
		}

		void ICharacterRoot.GetComponentsInChildren<T>(bool includeInactive, List<T> result)
		{
			GetComponentsInChildren(includeInactive, result);
		}

		T[] ICharacterRoot.GetComponentsInChildren<T>(bool includeInactive)
		{
			return GetComponentsInChildren<T>(includeInactive);
		}

		Coroutine ICharacterRoot.StartCoroutine(IEnumerator routine)
		{
			return StartCoroutine(routine);
		}

		bool IComponentAwakeable.isAwaken => base.isAwaken;

		void IComponentAwakeable.ManualAwake()
		{
			ManualAwake();
		}
	}
}
