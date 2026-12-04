using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Penes
{
	public class DummyProp : CustomMonobehaviour, IDefinedProp, IPertenecibleDeCharacter, ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable
	{
		public TipoDeProp tipoDeProp;

		public ICharacter inmediateOwner => this;

		public ICharacter master => this;

		public Sexo sexo
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public string nombreCompleto
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public string nombre
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public string apellido
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public bool isAlive
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public float escala
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public float estatura
		{
			get
			{
				throw new NotImplementedException();
			}
		}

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

		public Vector3 worldHeadPosition
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Vector3 worldFirstPersonViewPoint
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Transform animatorRootMotionTransform
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Transform rootBoneTransform
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Transform hips
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Transform trasnformParaComunicarse
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Vector3 posicion
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Quaternion rotacion
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public bool loaded
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public bool memoryApareienciaFisicaLoaded
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public bool apareienciaFisicaLoaded
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Vector3 centerOfMassVelocity
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Vector3 centerOfMassPosition
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Quaternion centerOfMassRotation
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Vector3 centerOfMassUpDirection
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Vector3 centerOfMassForwardDirection
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Vector3 centerOfMassRightDirection
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public Animator bodyAnimator
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public ICharacter self => this;

		TipoDeProp IDefinedProp.tipo => tipoDeProp;

		public event Action<ICharacter> loadingApareienciaFisica;

		public event Action<ICharacter> onLoadApareienciaFisica;

		public event Action<ICharacter> loadedApareienciaFisica;

		public event Action<ICharacter> memoryLoadingApareienciaFisica;

		public event Action<ICharacter> memoryOnLoadApareienciaFisica;

		public event Action<ICharacter> memoryLoadedApareienciaFisica;

		public T GetComponentEnRoot<T>()
		{
			throw new NotImplementedException();
		}

		public T GetComponentNotNull<T>() where T : Component
		{
			throw new NotImplementedException();
		}

		public void IgnorarCollosionesConMano(IReadOnlyList<Collider> others, Side side, bool ignore)
		{
			throw new NotImplementedException();
		}

		public void IgnorarCollosionesConMano(IList<Collider> others, Side side, bool ignore)
		{
			throw new NotImplementedException();
		}

		public void IgnorarCollosionesConMano(Collider other, Side side, bool ignore)
		{
			throw new NotImplementedException();
		}

		public void IgnorarCollosionesConManos(IReadOnlyList<Collider> others, bool ignore)
		{
			throw new NotImplementedException();
		}

		public void IgnorarCollosionesConManos(IList<Collider> others, bool ignore)
		{
			throw new NotImplementedException();
		}

		public void IgnorarCollosionesConManos(Collider other, bool ignore)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiAnteBrazo(Transform obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiDedo(Collider obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiDedo(Rigidbody obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiDedo(Transform obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiDedo(Component obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiMano(Collider obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiMano(Rigidbody obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiMano(Transform obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiPene(Collider obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiPene(Rigidbody obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiPene(Transform obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiPene(Component obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiPierna(Collider obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiPierna(Rigidbody obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiPierna(Transform obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiTorzo(Collider obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiTorzo(Rigidbody obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiTorzo(Transform obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsProp(Transform obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoMePertenece(Transform obj)
		{
			throw new NotImplementedException();
		}

		public void SetPositionAndRotation(Transform targetTransform)
		{
			throw new NotImplementedException();
		}

		public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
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
