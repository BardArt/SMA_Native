using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public class SimpleCharacter : Character, ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable, ICharacterIdentificable, ICharacterUnico
	{
		public override bool isAlive => true;

		public override Vector3 boneForward => Vector3.forward;

		public override Vector3 boneUp => Vector3.up;

		public override Vector3 worldHeadPosition => base.transform.position;

		public override Vector3 centerOfMassVelocity => Vector3.zero;

		public override Quaternion centerOfMassRotation => base.transform.rotation;

		public override Vector3 centerOfMassPosition => base.transform.position;

		public override Vector3 centerOfMassUpDirection => base.transform.up;

		public override Vector3 centerOfMassForwardDirection => base.transform.forward;

		public override Vector3 centerOfMassRightDirection => base.transform.right;

		public override Vector3 worldFirstPersonViewPoint => base.transform.position;

		public override Vector3 worldViewDirection => base.transform.forward;

		public override Vector3 localFPSOffset => Vector3.zero;

		public override Vector3 localEarFormHeadR => Vector3.zero;

		public override Vector3 localEarFormHeadL => Vector3.zero;

		public override Vector3 worldHeadUp => base.transform.up;

		public override float altura => 1f;

		public override float escala => 1f;

		public override Transform trasnformParaObservar => base.transform;

		public override Transform trasnformParaManipular => base.transform;

		public override Transform trasnformParaComunicarse => base.transform;

		public override Transform animatorRootMotionTransform => base.transform;

		public override Animator bodyAnimator => null;

		public override Animator headAnimator => null;

		public override Transform rootBoneTransform => base.transform;

		public override Vector3 posicion => base.transform.position;

		public override Quaternion rotacion => base.transform.rotation;

		public override ICharacter master => null;

		public override float defaultEstatura => 1f;

		public override float defaultHandWidth => 1f;

		public override float defaultHandHeight => 1f;

		public override void IgnorarCollosionesConMano(Collider other, Side side, bool ignore)
		{
		}

		public override void IgnorarCollosionesConManos(Collider other, bool ignore)
		{
		}

		public override bool ObjetoEsMiAnteBrazo(Transform obj)
		{
			return obj.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiDedo(Collider obj)
		{
			return obj.transform.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiDedo(Rigidbody obj)
		{
			return obj.transform.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiDedo(Transform obj)
		{
			return obj.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiDedo(Component obj)
		{
			return obj.transform.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiMano(Collider obj)
		{
			return obj.transform.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiMano(Rigidbody obj)
		{
			return obj.transform.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiMano(Transform obj)
		{
			return obj.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiPene(Collider obj)
		{
			return obj.transform.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiPene(Rigidbody obj)
		{
			return obj.transform.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiPene(Transform obj)
		{
			return obj.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiPene(Component obj)
		{
			return obj.transform.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiPierna(Collider obj)
		{
			return obj.transform.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiPierna(Rigidbody obj)
		{
			return obj.transform.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiPierna(Transform obj)
		{
			return obj.transform.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiTorzo(Collider obj)
		{
			return obj.transform.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiTorzo(Rigidbody obj)
		{
			return obj.transform.IsChildOf(base.transform);
		}

		public override bool ObjetoEsMiTorzo(Transform obj)
		{
			return obj.transform.IsChildOf(base.transform);
		}

		public override Rigidbody TryObtenerPartePhysica(HumanBodyBones boneEnum)
		{
			return null;
		}

		public override Rigidbody TryObtenerPartePhysica(Transform characterBone)
		{
			return null;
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
