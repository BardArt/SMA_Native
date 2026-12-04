using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Characteres.Props
{
	public class DummyCharacterParaProps : CustomMonobehaviour, ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable, IMaleCharacter, ICharacterUnico, IPertenecibleDeCharacter, IPropCharacter
	{
		[SerializeField]
		private Animator m_Animator;

		private IGrabableProp m_prop;

		private Guid m_id;

		private HashSetList<Collider> m_colliders;

		private HashSetList<Transform> m_collidersParents;

		private HashSetList<Transform> m_collidersRigidsTransforms;

		public IGrabableProp prop => m_prop;

		public IReadOnlyList<Collider> colliders => m_colliders;

		public Sexo sexo => Sexo.noDefinido;

		public bool isAlive => true;

		public float escala
		{
			get
			{
				if (!(m_Animator != null))
				{
					return 1f;
				}
				return m_Animator.transform.lossyScale.Escala();
			}
		}

		public Vector3 worldHeadPosition => base.transform.position;

		public Vector3 worldFirstPersonViewPoint => base.transform.position;

		public Transform animatorRootMotionTransform => m_Animator.transform;

		public Transform rootBoneTransform => m_Animator.transform;

		public Transform hips => m_Animator.transform;

		public Vector3 posicion => base.transform.position;

		public Quaternion rotacion => base.transform.rotation;

		public bool loaded => true;

		public bool memoryApareienciaFisicaLoaded => true;

		public bool apareienciaFisicaLoaded => true;

		public Vector3 centerOfMassVelocity => Vector3.zero;

		public Quaternion centerOfMassRotation => m_Animator.transform.rotation;

		public Vector3 centerOfMassUpDirection => m_Animator.transform.up;

		public Vector3 centerOfMassForwardDirection => m_Animator.transform.forward;

		public Vector3 centerOfMassRightDirection => m_Animator.transform.right;

		public Vector3 centerOfMassPosition => m_Animator.transform.position;

		public Animator bodyAnimator => m_Animator;

		public ICharacter master => MainChar.current;

		public virtual IPene peneDeCharacter => null;

		public virtual IPene dedoPeneDeCharacter => null;

		public Guid ID_Unico => m_id;

		public string nombreCompleto => base.name;

		public string nombre => base.name;

		public string apellido => base.name;

		public virtual float estatura => m_prop.worldLength;

		public Transform trasnformParaComunicarse => null;

		public float defaultEstatura
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public float defaultHandWidth
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public float defaultHandHeight
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public string ID_UnicoString => m_id.ToString();

		public ICharacter inmediateOwner => master;

		ICharacter ICharacterTeleportable.self => this;

		public event Action<ICharacter> loadingApareienciaFisica;

		public event Action<ICharacter> onLoadApareienciaFisica;

		public event Action<ICharacter> loadedApareienciaFisica;

		public event Action<ICharacter> memoryLoadingApareienciaFisica;

		public event Action<ICharacter> memoryOnLoadApareienciaFisica;

		public event Action<ICharacter> memoryLoadedApareienciaFisica;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
			m_id = Guid.NewGuid();
			Collider[] componentsInChildren = GetComponentsInChildren<Collider>(includeInactive: true);
			m_colliders = new HashSetList<Collider>(componentsInChildren);
			m_collidersParents = new HashSetList<Transform>(componentsInChildren.Select((Collider c) => c.transform).Distinct());
			m_collidersRigidsTransforms = new HashSetList<Transform>((from c in componentsInChildren
				where c.attachedRigidbody != null
				select c.attachedRigidbody.transform).Distinct());
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (Singleton<CharacteresActivos>.IsInScene && base.isActiveAndEnabled && base.isStared)
			{
				Singleton<CharacteresActivos>.instance.Registrar(this);
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<CharacteresActivos>.IsInScene)
			{
				Singleton<CharacteresActivos>.instance.Unregistrar(this);
			}
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (m_prop == null)
			{
				m_prop = GetComponentInChildren<IGrabableProp>(includeInactive: true);
				yield return null;
			}
			if (Singleton<CharacteresActivos>.IsInScene)
			{
				Singleton<CharacteresActivos>.instance.Registrar(this);
			}
		}

		public T GetComponentEnRoot<T>()
		{
			return GetComponentInChildren<T>();
		}

		public void IgnorarCollosionesConMano(IReadOnlyList<Collider> others, Side side, bool ignore)
		{
		}

		public void IgnorarCollosionesConMano(IList<Collider> others, Side side, bool ignore)
		{
		}

		public void IgnorarCollosionesConMano(Collider other, Side side, bool ignore)
		{
		}

		public void IgnorarCollosionesConManos(IReadOnlyList<Collider> others, bool ignore)
		{
		}

		public void IgnorarCollosionesConManos(IList<Collider> others, bool ignore)
		{
		}

		public void IgnorarCollosionesConManos(Collider other, bool ignore)
		{
		}

		public bool ObjetoEsMiAnteBrazo(Transform obj)
		{
			return false;
		}

		public bool ObjetoEsMiDedo(Collider obj)
		{
			return false;
		}

		public bool ObjetoEsMiDedo(Rigidbody obj)
		{
			return false;
		}

		public bool ObjetoEsMiDedo(Transform obj)
		{
			return false;
		}

		public bool ObjetoEsMiDedo(Component obj)
		{
			return false;
		}

		public bool ObjetoEsMiMano(Collider obj)
		{
			return false;
		}

		public bool ObjetoEsMiMano(Rigidbody obj)
		{
			return false;
		}

		public bool ObjetoEsMiMano(Transform obj)
		{
			return false;
		}

		public bool ObjetoEsMiPene(Transform obj)
		{
			return false;
		}

		public bool ObjetoEsMiPene(Rigidbody obj)
		{
			return false;
		}

		public bool ObjetoEsMiPene(Collider obj)
		{
			return false;
		}

		public bool ObjetoEsMiPene(Component obj)
		{
			return false;
		}

		public bool ObjetoEsMiPierna(Collider obj)
		{
			return false;
		}

		public bool ObjetoEsMiPierna(Rigidbody obj)
		{
			return false;
		}

		public bool ObjetoEsMiPierna(Transform obj)
		{
			return false;
		}

		public bool ObjetoEsMiTorzo(Collider obj)
		{
			return false;
		}

		public bool ObjetoEsMiTorzo(Rigidbody obj)
		{
			return false;
		}

		public bool ObjetoEsMiTorzo(Transform obj)
		{
			return false;
		}

		public virtual bool ObjetoEsProp(Transform obj)
		{
			Transform skeletonRoot = m_prop.skeletonRoot;
			Transform physcisRoot = m_prop.physcisRoot;
			if ((!(physcisRoot != null) || !obj.IsChildOf(physcisRoot)) && (!(skeletonRoot != null) || !obj.IsChildOf(skeletonRoot)) && !m_collidersParents.Contains(obj))
			{
				return m_collidersRigidsTransforms.Contains(obj);
			}
			return true;
		}

		public bool ObjetoMePertenece(Transform obj)
		{
			if (!obj.IsChildOf(base.transform))
			{
				return ObjetoEsProp(obj);
			}
			return true;
		}

		public void SetPositionAndRotation(Transform targetTransform)
		{
			SetPositionAndRotation(targetTransform.position, targetTransform.rotation);
		}

		public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
		{
			base.transform.SetPositionAndRotation(position, rotation);
		}

		public T GetComponentNotNull<T>() where T : Component
		{
			throw new NotImplementedException();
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
