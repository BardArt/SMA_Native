using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.BeachGirl.Controladores.Materiales.Test.Runtime.Scripts
{
	public class CharactererDummy : CustomMonobehaviour, ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable
	{
		private List<Material> clonnedMAts = new List<Material>();

		private bool m_apareienciaFisicaLoaded = true;

		ICharacter ICharacterTeleportable.self => this;

		public Sexo sexo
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

		public bool memoryApareienciaFisicaLoaded
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public bool apareienciaFisicaLoaded => m_apareienciaFisicaLoaded;

		public Animator bodyAnimator => GetComponentInChildren<Animator>();

		public Vector3 worldHeadPosition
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

		public ICharacter master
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

		public string nombreCompleto => base.name;

		public string nombre => base.name;

		public string apellido => base.name;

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

		public Transform trasnformParaComunicarse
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

		public bool loaded => true;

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

		public event Action<ICharacter> loadingApareienciaFisica;

		public event Action<ICharacter> onLoadApareienciaFisica;

		public event Action<ICharacter> loadedApareienciaFisica;

		public event Action<ICharacter> memoryLoadingApareienciaFisica;

		public event Action<ICharacter> memoryOnLoadApareienciaFisica;

		public event Action<ICharacter> memoryLoadedApareienciaFisica;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				List<Material> list = new List<Material>();
				Material[] sharedMaterials = renderer.sharedMaterials;
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					Material material = UnityEngine.Object.Instantiate(sharedMaterials[j]);
					material.name = material.name.Replace("(Clone)", "");
					list.Add(material);
				}
				clonnedMAts.AddRange(list);
				renderer.sharedMaterials = list.ToArray();
			}
			LoadApareienciaFisica();
		}

		protected virtual void LoadApareienciaFisica()
		{
			this.loadingApareienciaFisica?.Invoke(this);
			this.onLoadApareienciaFisica?.Invoke(this);
			m_apareienciaFisicaLoaded = true;
			this.loadedApareienciaFisica?.Invoke(this);
			this.loadingApareienciaFisica = null;
			this.onLoadApareienciaFisica = null;
			this.loadedApareienciaFisica = null;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			foreach (Material clonnedMAt in clonnedMAts)
			{
				UnityEngine.Object.Destroy(clonnedMAt);
			}
		}

		public T GetComponentEnRoot<T>()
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

		public bool ObjetoEsMiPene(Component obj)
		{
			throw new NotImplementedException();
		}

		public bool ObjetoEsMiDedo(Component obj)
		{
			throw new NotImplementedException();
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
