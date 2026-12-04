using System;
using System.Collections;
using UnityEngine;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales
{
	public abstract class AsyncSingleton<TSystema> : Singleton where TSystema : AsyncSingleton<TSystema>
	{
		[NonSerialized]
		private static bool m_instanceInitiated;

		[NonSerialized]
		private static bool m_dataLoaded;

		[NonSerialized]
		private static bool m_initiating;

		[NonSerialized]
		private static bool m_instanceAwaked;

		[NonSerialized]
		private static TSystema m_instance;

		[Tooltip("en lugar de inicializarce en el primer uso, se inicializa en el awake")]
		public bool autoInit;

		public static TSystema inyectableDataInstance
		{
			get
			{
				if (!Application.isPlaying)
				{
					return UnityEngine.Object.FindObjectOfType<TSystema>();
				}
				if (instanceInitiated)
				{
					throw new InvalidOperationException("no se puede inyectar data despues de iniciada");
				}
				return ColleccionDeSingletones.ObtenerSystema<TSystema>(silence: false);
			}
		}

		public static TSystema instance
		{
			get
			{
				if (!Application.isPlaying)
				{
					TSystema val = UnityEngine.Object.FindObjectOfType<TSystema>();
					val?.InitSyncData(esEditorTime: true);
					if ((object)val != null)
					{
						val.InitiatedEditorTime();
						return val;
					}
					return val;
				}
				if (!instanceInitiated)
				{
					throw new InvalidOperationException("se debe esperar a que el singleton cargue: " + typeof(TSystema).Name);
				}
				return m_instance;
			}
		}

		public static bool IsInScene => existeEnScena;

		public static bool existeEnScena => ColleccionDeSingletones.ObtenerSystema<TSystema>(silence: true) != null;

		public static bool instanceInitiated
		{
			get
			{
				if (m_instanceInitiated)
				{
					return m_dataLoaded;
				}
				return false;
			}
		}

		protected static TSystema self => m_instance;

		public sealed override bool initiated => instanceInitiated;

		protected sealed override bool OnAwaking()
		{
			if (m_instanceAwaked)
			{
				destroyingCopy = true;
				base.enabled = false;
				OnDestroyingThisDuplicated();
				UnityEngine.Object.Destroy(this);
				return false;
			}
			Awaking();
			return true;
		}

		protected virtual void Awaking()
		{
		}

		protected sealed override void Awaked()
		{
		}

		protected IEnumerator Start()
		{
			if (autoInit)
			{
				yield return TryIniciar();
			}
		}

		public static IEnumerator TryIniciar()
		{
			while (m_initiating)
			{
				yield return null;
			}
			if (!instanceInitiated)
			{
				TSystema val = ColleccionDeSingletones.ObtenerSystema<TSystema>(silence: false);
				yield return val.Init();
			}
		}

		private IEnumerator Init()
		{
			if (m_instanceAwaked)
			{
				destroyingCopy = true;
				base.enabled = false;
				OnDestroyingThisDuplicated();
				UnityEngine.Object.Destroy(this);
				yield break;
			}
			if (m_initiating)
			{
				Debug.LogError("dos singletones o dos llamadas a init parallelas");
			}
			m_initiating = true;
			if (GetType() != typeof(TSystema))
			{
				throw new InvalidOperationException("Singleton " + GetType().Name + ", No es " + typeof(TSystema).Name);
			}
			if (m_instance != null)
			{
				Debug.LogError("Dos instancias de Singletones repetidos: " + typeof(TSystema).Name + ", se ignorara: " + m_instance.name, m_instance);
			}
			bool globalizarEstado = esGlobal;
			Initiating();
			m_instance = (TSystema)this;
			m_instanceInitiated = true;
			yield return PreInitData();
			InitSyncData(esEditorTime: false);
			yield return PostInitData();
			m_dataLoaded = true;
			if (globalizarEstado != esGlobal)
			{
				Debug.LogError("Es inutil cambiar el estado de esGlobal en init, no tiene efecto. usar Awaking", this);
			}
			if (!base.isAwaken && !base.isAwakening && Application.isPlaying)
			{
				ManualAwake();
			}
			m_instanceAwaked = true;
			m_initiating = false;
			Initiated();
		}

		protected virtual void Initiating()
		{
		}

		protected virtual IEnumerator PreInitData()
		{
			yield break;
		}

		protected virtual void InitSyncData(bool esEditorTime)
		{
		}

		protected virtual IEnumerator PostInitData()
		{
			yield break;
		}

		protected virtual void Initiated()
		{
		}

		protected virtual void InitiatedEditorTime()
		{
		}

		protected void OnDestroy()
		{
			if (!destroyingCopy)
			{
				bool wasInitiated = m_instanceInitiated;
				ColleccionDeSingletones.RemoveSystem<TSystema>();
				m_instanceInitiated = false;
				m_dataLoaded = false;
				m_initiating = false;
				m_instanceAwaked = false;
				m_instance = null;
				OnDestroyed(wasInitiated);
			}
		}

		protected virtual void OnDestroyingThisDuplicated()
		{
		}

		protected virtual void OnDestroyed(bool wasInitiated)
		{
		}
	}
}
