using System;
using System.Collections;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public abstract class Character : AplicableBehaviour, ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable, ICharacterIdentificable, ICharacterUnico, ICharacterGuardableToMemory
	{
		public delegate void MovingHandler(ref Vector3 position, ref Quaternion rotation);

		public delegate void MovedHandler(Vector3 position, Quaternion rotation);

		[SerializeField]
		private bool m_noRegistrar;

		private Guid m_ID_Unico;

		[ReadOnlyUI]
		[SerializeField]
		private string m_ID_UnicoString;

		[ReadOnlyUI]
		[SerializeField]
		private string m_nombreCompleto;

		[ReadOnlyUI]
		[SerializeField]
		private string m_Nombre;

		[ReadOnlyUI]
		[SerializeField]
		private string m_Apellido;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_isBinded;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_armatureOrientationOffSet;

		public Transform flagMoveTo;

		private CamaraAtable m_camera;

		private bool m_apareienciaFisicaLoaded;

		private bool m_memoryApareienciaFisicaLoaded;

		private bool m_AILoaded;

		[SerializeField]
		private ModificableDeBool m_isLoadedAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		private bool m_isMemoryLoaded;

		ICharacter ICharacterTeleportable.self => this;

		public string ID_UnicoString => m_ID_UnicoString;

		public Guid ID_Unico => m_ID_Unico;

		public string nombreCompleto => m_nombreCompleto;

		public string nombre => m_Nombre;

		public string apellido => m_Apellido;

		public virtual Sexo sexo => Sexo.noDefinido;

		public bool isBinded => m_isBinded;

		public Quaternion armatureOrientationOffSet => m_armatureOrientationOffSet;

		public abstract bool isAlive { get; }

		public Transform hips => bodyAnimator.GetBoneTransform(HumanBodyBones.Hips);

		public abstract Vector3 boneForward { get; }

		public abstract Vector3 boneUp { get; }

		public abstract Vector3 worldHeadPosition { get; }

		public abstract Vector3 centerOfMassVelocity { get; }

		public abstract Quaternion centerOfMassRotation { get; }

		public abstract Vector3 centerOfMassPosition { get; }

		public abstract Vector3 centerOfMassUpDirection { get; }

		public abstract Vector3 centerOfMassForwardDirection { get; }

		public abstract Vector3 centerOfMassRightDirection { get; }

		public abstract Vector3 worldFirstPersonViewPoint { get; }

		public abstract Vector3 worldViewDirection { get; }

		public abstract Vector3 localFPSOffset { get; }

		public abstract Vector3 localEarFormHeadR { get; }

		public abstract Vector3 localEarFormHeadL { get; }

		public abstract Vector3 worldHeadUp { get; }

		public abstract float altura { get; }

		public abstract float escala { get; }

		public abstract float defaultEstatura { get; }

		public abstract float defaultHandWidth { get; }

		public abstract float defaultHandHeight { get; }

		public float estatura => altura;

		public abstract Transform trasnformParaObservar { get; }

		public abstract Transform trasnformParaManipular { get; }

		public abstract Transform trasnformParaComunicarse { get; }

		public abstract Transform animatorRootMotionTransform { get; }

		public abstract Animator bodyAnimator { get; }

		public abstract Animator headAnimator { get; }

		public abstract Transform rootBoneTransform { get; }

		public Transform cameraAtadaTransform
		{
			get
			{
				if (!m_camera)
				{
					return null;
				}
				return m_camera.transform;
			}
		}

		public CamaraAtable cameraAtada => m_camera;

		public abstract Vector3 posicion { get; }

		public abstract Quaternion rotacion { get; }

		public bool apareienciaFisicaLoaded => m_apareienciaFisicaLoaded;

		public bool memoryApareienciaFisicaLoaded => m_memoryApareienciaFisicaLoaded;

		public abstract ICharacter master { get; }

		public bool isAILoaded => m_AILoaded;

		public ModificableDeBool isLoadedAND => m_isLoadedAND;

		public bool loaded
		{
			get
			{
				if (apareienciaFisicaLoaded && memoryApareienciaFisicaLoaded && isAILoaded && isMemoryLoaded)
				{
					return m_isLoadedAND.And(base.isActiveAndEnabled);
				}
				return false;
			}
		}

		public bool isMemoryLoaded => m_isMemoryLoaded;

		public bool doSaveOnlyWhenActive => true;

		public bool doLoadOnlyWhenActive => true;

		public event MovingHandler teleporting;

		public event MovedHandler teleported;

		public event Action<ICharacter> loadingApareienciaFisica;

		public event Action<ICharacter> onLoadApareienciaFisica;

		public event Action<ICharacter> loadedApareienciaFisica;

		public event Action<ICharacter> memoryLoadingApareienciaFisica;

		public event Action<ICharacter> memoryOnLoadApareienciaFisica;

		public event Action<ICharacter> memoryLoadedApareienciaFisica;

		public event Action<Character> loadingAI;

		public event Action<Character> onLoadAI;

		public event Action<Character> loadedAI;

		public event ICharacterGuardableToMemory.SaveHandler memorySaving;

		public event ICharacterGuardableToMemory.SaveHandler memoryOnSave;

		public event ICharacterGuardableToMemory.SaveHandler memorySaved;

		public event ICharacterGuardableToMemory.LoadHandler memoryLoading;

		public event ICharacterGuardableToMemory.LoadHandler memoryOnLoad;

		public event ICharacterGuardableToMemory.LoadHandler memoryLoaded;

		public event Action<Character> charMemoryLoading;

		public event Action<Character> charMemoryOnLoad;

		public event Action<Character> charMemoryJustLoaded;

		public event Action<Character> charMemoryLoaded;

		public virtual void Bind(string nuevoNombreCompleto, string nuevoNombre, string nuevoApellido, Guid nuevoID, object extradata)
		{
			Bind(nuevoNombreCompleto, nuevoNombre, nuevoApellido, nuevoID);
		}

		public virtual void Bind(string nuevoNombreCompleto, string nuevoNombre, string nuevoApellido, Guid nuevoID)
		{
			if (isBinded)
			{
				throw new InvalidOperationException();
			}
			if (Singleton<CharacteresActivos>.IsInScene)
			{
				Singleton<CharacteresActivos>.instance.Unregistrar(this);
			}
			if (Singleton<CharacteresExistentesEnScena>.IsInScene)
			{
				Singleton<CharacteresExistentesEnScena>.instance.Unregistrar(this);
			}
			m_ID_Unico = nuevoID;
			m_ID_UnicoString = m_ID_Unico.ToString();
			if (bodyAnimator != null)
			{
				bodyAnimator.name = nuevoNombreCompleto;
			}
			m_nombreCompleto = nuevoNombreCompleto;
			m_Nombre = nuevoNombre;
			m_Apellido = nuevoApellido;
			if (base.isActiveAndEnabled && base.isStared && !m_noRegistrar)
			{
				if (Singleton<CharacteresActivos>.IsInScene)
				{
					Singleton<CharacteresActivos>.instance.Registrar(this);
				}
				if (Singleton<CharacteresExistentesEnScena>.IsInScene)
				{
					Singleton<CharacteresExistentesEnScena>.instance.Registrar(this);
				}
			}
			m_isBinded = true;
			if (apareienciaFisicaLoaded && !memoryApareienciaFisicaLoaded)
			{
				LoadMemoriaApareienciaFisica();
			}
			if (isAILoaded && !isMemoryLoaded)
			{
				LoadMemoria();
			}
		}

		public void UpdateName(string nuevoNombreCompleto, string nuevoNombre, string nuevoApellido)
		{
			if (!isBinded)
			{
				throw new InvalidOperationException();
			}
			if (bodyAnimator != null)
			{
				bodyAnimator.name = nuevoNombreCompleto;
			}
			m_nombreCompleto = nuevoNombreCompleto;
			m_Nombre = nuevoNombre;
			m_Apellido = nuevoApellido;
		}

		private void OnEnableStateChanged()
		{
			if (Singleton<CharacteresActivos>.IsInScene)
			{
				Singleton<CharacteresActivos>.instance.Unregistrar(this);
				if (base.isActiveAndEnabled && isBinded && !m_noRegistrar)
				{
					Singleton<CharacteresActivos>.instance.Registrar(this);
				}
			}
		}

		private void OnExistStateChanged()
		{
			if (Singleton<CharacteresExistentesEnScena>.IsInScene)
			{
				Singleton<CharacteresExistentesEnScena>.instance.Unregistrar(this);
				if (!base.isDestroyed && !base.isDestroying && isBinded && !m_noRegistrar)
				{
					Singleton<CharacteresExistentesEnScena>.instance.Registrar(this);
				}
			}
		}

		protected void SoftBind()
		{
			if (Singleton<CharacteresActivos>.IsInScene)
			{
				Singleton<CharacteresActivos>.instance.Unregistrar(this);
			}
			if (Singleton<CharacteresExistentesEnScena>.IsInScene)
			{
				Singleton<CharacteresExistentesEnScena>.instance.Unregistrar(this);
			}
			Guid iD_Unico = Guid.NewGuid();
			string text = iD_Unico.ToString();
			m_ID_Unico = iD_Unico;
			if (Application.isEditor)
			{
				m_ID_UnicoString = m_ID_Unico.ToString();
			}
			if (bodyAnimator != null)
			{
				bodyAnimator.name = text;
			}
			m_nombreCompleto = text;
			if (base.isActiveAndEnabled && base.isStared && !m_noRegistrar && !m_noRegistrar)
			{
				if (Singleton<CharacteresActivos>.IsInScene)
				{
					Singleton<CharacteresActivos>.instance.Registrar(this);
				}
				if (Singleton<CharacteresExistentesEnScena>.IsInScene)
				{
					Singleton<CharacteresExistentesEnScena>.instance.Registrar(this);
				}
			}
		}

		public abstract Rigidbody TryObtenerPartePhysica(HumanBodyBones boneEnum);

		public abstract Rigidbody TryObtenerPartePhysica(Transform characterBone);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			base.internalAfterStared += Character_internalAfterStared;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				OnEnableStateChanged();
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (boneForward == Vector3.zero)
			{
				throw new InvalidOperationException();
			}
			if (boneUp == Vector3.zero)
			{
				throw new InvalidOperationException();
			}
			if (!ExtendedMonoBehaviour.AlmostEqual(Vector3.Dot(boneForward, boneUp), 0f))
			{
				throw new InvalidOperationException();
			}
			m_armatureOrientationOffSet = Quaternion.Inverse(Quaternion.identity) * Quaternion.LookRotation(boneForward, boneUp);
			OnEnableStateChanged();
			OnExistStateChanged();
		}

		private void Character_internalAfterStared()
		{
			if (!isBinded)
			{
				SoftBind();
				Debug.Log("Character " + base.name + " was auto Soft-Binded...", this);
			}
			LoadApareienciaFisica();
			if (isBinded)
			{
				LoadMemoriaApareienciaFisica();
			}
			LoadAI();
			if (isBinded)
			{
				LoadMemoria();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			OnEnableStateChanged();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			OnExistStateChanged();
		}

		public void SetPositionAndRotation(Transform targetTransform)
		{
			if (targetTransform == null)
			{
				throw new ArgumentNullException("targetTransform", "targetTransform null reference.");
			}
			SetPositionAndRotation(targetTransform.position, targetTransform.rotation);
		}

		public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
		{
			Transform obj = animatorRootMotionTransform;
			OnChangingPositionAndRotation(ref position, ref rotation);
			this.teleporting?.Invoke(ref position, ref rotation);
			obj.SetPositionAndRotation(position, rotation);
			OnChangedPositionAndRotation(position, rotation);
			this.teleported?.Invoke(position, rotation);
		}

		protected virtual void OnChangingPositionAndRotation(ref Vector3 posicion, ref Quaternion rotacion)
		{
		}

		protected virtual void OnChangedPositionAndRotation(Vector3 posicion, Quaternion rotacion)
		{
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

		protected virtual void LoadMemoriaApareienciaFisica()
		{
			this.memoryLoadingApareienciaFisica?.Invoke(this);
			this.memoryOnLoadApareienciaFisica?.Invoke(this);
			m_memoryApareienciaFisicaLoaded = true;
			this.memoryLoadedApareienciaFisica?.Invoke(this);
			this.memoryLoadingApareienciaFisica = null;
			this.memoryOnLoadApareienciaFisica = null;
			this.memoryLoadedApareienciaFisica = null;
		}

		protected virtual void LoadAI()
		{
			this.loadingAI?.Invoke(this);
			this.onLoadAI?.Invoke(this);
			m_AILoaded = true;
			this.loadedAI?.Invoke(this);
			this.loadingAI = null;
			this.onLoadAI = null;
			this.loadedAI = null;
		}

		protected virtual void LoadMemoria()
		{
			this.charMemoryLoading?.Invoke(this);
			this.charMemoryOnLoad?.Invoke(this);
			m_isMemoryLoaded = true;
			this.charMemoryJustLoaded?.Invoke(this);
			this.charMemoryLoaded?.Invoke(this);
			this.charMemoryLoading = null;
			this.charMemoryOnLoad = null;
			this.charMemoryJustLoaded = null;
			this.charMemoryLoaded = null;
		}

		void ICharacterGuardableToMemory.DoLoadFromMemory(object fromMemory)
		{
			this.memoryLoading?.Invoke(fromMemory, this);
			this.memoryOnLoad?.Invoke(fromMemory, this);
			this.memoryLoaded?.Invoke(fromMemory, this);
		}

		void ICharacterGuardableToMemory.DoSaveToMemory(object toMemory)
		{
			this.memorySaving?.Invoke(toMemory, this);
			this.memoryOnSave?.Invoke(toMemory, this);
			this.memorySaved?.Invoke(toMemory, this);
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			if (flagMoveTo == null)
			{
				return null;
			}
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				editorTimeVisible = false,
				text = "Mover A transform"
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			SetPositionAndRotation(flagMoveTo);
			flagMoveTo = null;
		}

		[Obsolete("usar la extencion")]
		public ParteQuePuedeEstimular ParteDeObjeto(Transform obj)
		{
			return this.ParteQuePuedeEstimularDeTransform(obj);
		}

		public virtual bool ObjetoEsProp(Transform obj)
		{
			return false;
		}

		public virtual bool ObjetoMePertenece(Transform obj)
		{
			return obj.IsChildOf(base.transform);
		}

		public abstract bool ObjetoEsMiPierna(Collider obj);

		public abstract bool ObjetoEsMiPierna(Rigidbody obj);

		public abstract bool ObjetoEsMiPierna(Transform obj);

		public abstract bool ObjetoEsMiTorzo(Collider obj);

		public abstract bool ObjetoEsMiTorzo(Rigidbody obj);

		public abstract bool ObjetoEsMiTorzo(Transform obj);

		public abstract bool ObjetoEsMiPene(Collider obj);

		public abstract bool ObjetoEsMiPene(Rigidbody obj);

		public abstract bool ObjetoEsMiPene(Transform obj);

		public abstract bool ObjetoEsMiPene(Component obj);

		public abstract bool ObjetoEsMiMano(Collider obj);

		public abstract bool ObjetoEsMiMano(Rigidbody obj);

		public abstract bool ObjetoEsMiMano(Transform obj);

		public abstract bool ObjetoEsMiAnteBrazo(Transform obj);

		public abstract bool ObjetoEsMiDedo(Collider obj);

		public abstract bool ObjetoEsMiDedo(Rigidbody obj);

		public abstract bool ObjetoEsMiDedo(Transform obj);

		public abstract bool ObjetoEsMiDedo(Component obj);

		public void IgnorarCollosionesConManos(IReadOnlyList<Collider> others, bool ignore)
		{
			for (int i = 0; i < others.Count; i++)
			{
				IgnorarCollosionesConManos(others[i], ignore);
			}
		}

		public void IgnorarCollosionesConManos(IList<Collider> others, bool ignore)
		{
			for (int i = 0; i < others.Count; i++)
			{
				IgnorarCollosionesConManos(others[i], ignore);
			}
		}

		public abstract void IgnorarCollosionesConManos(Collider other, bool ignore);

		public void IgnorarCollosionesConMano(IReadOnlyList<Collider> others, Side side, bool ignore)
		{
			for (int i = 0; i < others.Count; i++)
			{
				IgnorarCollosionesConMano(others[i], side, ignore);
			}
		}

		public void IgnorarCollosionesConMano(IList<Collider> others, Side side, bool ignore)
		{
			for (int i = 0; i < others.Count; i++)
			{
				IgnorarCollosionesConMano(others[i], side, ignore);
			}
		}

		public abstract void IgnorarCollosionesConMano(Collider other, Side side, bool ignore);

		public virtual void SetCamera(Transform camera)
		{
			m_camera = camera.GetComponentNotNull<CamaraAtable>();
			m_camera.OnAtada(this);
		}

		public virtual void ClearCamera()
		{
			m_camera.Coalescing()?.OnDesatada();
			m_camera = null;
		}

		public T GetComponentEnRoot<T>()
		{
			return MonoExtenciones__.GetComponentEnRoot<T>(this);
		}

		public T GetComponentNotNull<T>() where T : Component
		{
			return ExtComponent.GetComponentNotNull<T>(this);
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
