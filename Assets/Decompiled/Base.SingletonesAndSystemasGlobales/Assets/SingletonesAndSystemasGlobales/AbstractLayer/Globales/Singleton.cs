using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales
{
	public abstract class Singleton<TSystema> : Singleton where TSystema : Singleton<TSystema>
	{
		[NonSerialized]
		private static bool m_instanceInitiated;

		[NonSerialized]
		private static bool m_instanceAwaked;

		[NonSerialized]
		private static TSystema m_instance;

		[Tooltip("en lugar de inicializarce en el primer uso, se inicializa en el awake")]
		public bool autoInit;

		public static TSystema instance
		{
			get
			{
				if (!Application.isPlaying)
				{
					TSystema val = UnityEngine.Object.FindObjectOfType<TSystema>();
					val?.InitData(esEditorTime: true);
					if ((object)val != null)
					{
						val.InitiatedEditorTime();
						return val;
					}
					return val;
				}
				if (!m_instanceInitiated)
				{
					TSystema val2 = ColleccionDeSingletones.ObtenerSystema<TSystema>(silence: false);
					try
					{
						val2.Init();
					}
					catch (Exception)
					{
						Type typeFromHandle = typeof(TSystema);
						Debug.LogError("Type of Singleton " + typeFromHandle.Name + " was null, always call IsInScene to check first");
						throw;
					}
				}
				return m_instance;
			}
		}

		public static bool IsInScene => existeEnScena;

		public static bool existeEnScena => ColleccionDeSingletones.ObtenerSystema<TSystema>(silence: true) != null;

		public static bool instanceInitiated => m_instanceInitiated;

		protected static TSystema self => m_instance;

		public sealed override bool initiated => m_instanceInitiated;

		public static TSystema TryIniciar()
		{
			return instance;
		}

		protected sealed override bool OnAwaking()
		{
			if (m_instanceAwaked)
			{
				destroyingCopy = true;
				base.enabled = false;
				OnThisIsDuplicated_Destroy();
				UnityEngine.Object.Destroy(this);
				return false;
			}
			if (autoInit)
			{
				TryIniciar();
			}
			Awaking();
			return true;
		}

		protected virtual void OnAwaked()
		{
		}

		protected virtual void Awaking()
		{
		}

		protected sealed override void Awaked()
		{
			OnAwaked();
		}

		private void Init()
		{
			if (m_instanceAwaked)
			{
				destroyingCopy = true;
				base.enabled = false;
				OnThisIsDuplicated_Destroy();
				UnityEngine.Object.Destroy(this);
				return;
			}
			if (GetType() != typeof(TSystema))
			{
				throw new InvalidOperationException("Singleton " + GetType().Name + ", No es " + typeof(TSystema).Name);
			}
			if (m_instance != null)
			{
				Debug.LogError("Dos instancias de Singletones repetidos: " + typeof(TSystema).Name + ", se ignorara: " + m_instance.name, m_instance);
			}
			bool num = esGlobal;
			Initiating();
			m_instance = (TSystema)this;
			m_instanceInitiated = true;
			InitData(esEditorTime: false);
			Initiated();
			if (num != esGlobal)
			{
				Debug.LogError("Es inutil cambiar el estado de esGlobal en init, no tiene efecto. usar Awaking", this);
			}
			if (!base.isAwaken && !base.isAwakening && Application.isPlaying)
			{
				ManualAwake();
			}
			m_instanceAwaked = true;
		}

		protected virtual void Initiating()
		{
		}

		protected virtual void InitData(bool esEditorTime)
		{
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
				m_instanceAwaked = false;
				m_instance = null;
				OnDestroyed(wasInitiated);
			}
		}

		protected virtual void OnThisIsDuplicated_Destroy()
		{
		}

		protected virtual void OnDestroyed(bool wasInitiated)
		{
		}
	}
	public abstract class Singleton : MonoBehaviour
	{
		private static HashSet<Type> m_CheckedObsolete = new HashSet<Type>();

		private static readonly Type m_ObsoleteType = typeof(ObsoleteAttribute);

		[NonSerialized]
		[Obsolete("ahora los singletones NO requieren ser globalizados", true)]
		public bool globalizar = true;

		public bool esGlobal;

		public bool esGlobalSlave;

		[NonSerialized]
		private bool m_isAwaken;

		[NonSerialized]
		private bool m_isAwakening;

		protected bool destroyingCopy;

		public abstract bool initiated { get; }

		public bool isAwaken => m_isAwaken;

		protected bool isAwakening => m_isAwakening;

		private static void CheckObsolete(Component comp)
		{
			Type type = comp.GetType();
			if (!m_CheckedObsolete.Contains(type))
			{
				if (type.IsDefined(m_ObsoleteType, inherit: true))
				{
					Debug.LogError("Type " + type.Name + " is marked obsolete but is being use in " + comp.name, comp);
				}
				m_CheckedObsolete.Add(type);
			}
		}

		protected void Awake()
		{
			if (!m_isAwaken)
			{
				ManualAwake();
			}
		}

		protected abstract bool OnAwaking();

		protected virtual void DoAwake()
		{
		}

		protected abstract void Awaked();

		public void ManualAwake()
		{
			if (m_isAwaken)
			{
				throw new InvalidOperationException();
			}
			m_isAwakening = true;
			if (!OnAwaking())
			{
				return;
			}
			if (esGlobal)
			{
				if (base.transform.parent != null)
				{
					base.transform.SetParent(null, worldPositionStays: true);
				}
				UnityEngine.Object.DontDestroyOnLoad(this);
			}
			try
			{
				if (!m_isAwaken)
				{
					DoAwake();
				}
			}
			finally
			{
				m_isAwaken = true;
				m_isAwakening = false;
				Awaked();
			}
		}

		public virtual SingletonEditorBotones Boton1()
		{
			return null;
		}

		public virtual SingletonEditorBotones Boton2()
		{
			return null;
		}

		public virtual SingletonEditorBotones Boton3()
		{
			return null;
		}

		public virtual SingletonEditorBotones Boton4()
		{
			return null;
		}

		public virtual SingletonEditorBotones Boton5()
		{
			return null;
		}

		public virtual SingletonEditorBotones Boton6()
		{
			return null;
		}

		public virtual void Aplicar1()
		{
		}

		public virtual void Aplicar2()
		{
		}

		public virtual void Aplicar3()
		{
		}

		public virtual void Aplicar4()
		{
		}

		public virtual void Aplicar5()
		{
		}

		public virtual void Aplicar6()
		{
		}
	}
}
