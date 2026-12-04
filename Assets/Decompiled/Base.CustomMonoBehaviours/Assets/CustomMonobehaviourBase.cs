using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public abstract class CustomMonobehaviourBase : ExtendedMonoBehaviour, IInicializable, IComponentStartable, IComponentEnabable
	{
		[Serializable]
		public class CustomUpdatedConfig
		{
			[ReadOnlyUI]
			public bool manualStart;

			[ReadOnlyUI]
			public bool yieldStart;

			[NonSerialized]
			public bool ignoreManualStartWarning;

			[SerializeField]
			private bool m_profilePerformance;

			public bool profilePerformance => m_profilePerformance;
		}

		private static HashSet<Type> m_CheckedObsolete = new HashSet<Type>();

		private static readonly Type m_ObsoleteType = typeof(ObsoleteAttribute);

		public static bool ignoreManualStartWarningGlobal = false;

		public CustomUpdatedConfig customUpdatedConfig = new CustomUpdatedConfig();

		[NonSerialized]
		private bool m_isAwaking;

		[NonSerialized]
		private bool m_isAwaken;

		[NonSerialized]
		private bool m_isStared;

		[NonSerialized]
		private bool m_isDestroyed;

		[NonSerialized]
		private bool m_isDestroying;

		[HideInInspector]
		[SerializeField]
		private bool m_isAdded;

		private bool? m_init;

		[NonSerialized]
		private bool m_ApplicationQuit;

		public bool initPendiente
		{
			get
			{
				if (m_init.HasValue)
				{
					return !m_init.Value;
				}
				return false;
			}
		}

		public bool isAwaken => m_isAwaken;

		public bool isStared => m_isStared;

		public bool isDestroyed => m_isDestroyed;

		public bool isDestroying => m_isDestroying;

		public bool isInitiated => m_init == true;

		protected bool applicationQuit => m_ApplicationQuit;

		public event CustomMonobehaviourEventHandler staring
		{
			add
			{
				if (isStared)
				{
					Debug.LogError("se esta intentando subcribir al evento staring pero este behaviour ya a pasdo por el start", this);
				}
				else
				{
					m_staring += value;
				}
			}
			remove
			{
				m_staring -= value;
			}
		}

		public event CustomMonobehaviourEventHandler justStared
		{
			add
			{
				if (isStared)
				{
					Debug.LogError("se esta intentando subcribir al evento justStared pero este behaviour ya a pasdo por el start", this);
				}
				else
				{
					m_justStared += value;
				}
			}
			remove
			{
				m_justStared -= value;
			}
		}

		public event CustomMonobehaviourEventHandler stared
		{
			add
			{
				if (isStared)
				{
					Debug.LogError("se esta intentando subcribir al evento stared pero este behaviour ya a pasdo por el start", this);
				}
				else
				{
					m_stared += value;
				}
			}
			remove
			{
				m_stared -= value;
			}
		}

		private event CustomMonobehaviourEventHandler m_staring;

		private event CustomMonobehaviourEventHandler m_justStared;

		private event CustomMonobehaviourEventHandler m_stared;

		public event Action<object> onInitiated;

		public event Action<object> onEnabled;

		public event Action<object> onDisabled;

		public event Action<object> onDestroyed;

		protected event Action internalAfterStared;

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

		protected void Reset()
		{
			if (!m_isAdded)
			{
				m_isAdded = true;
				EditorAdded();
			}
			ResetUnityEvent();
		}

		protected void Awake()
		{
			if (!m_isAwaken)
			{
				ManualAwake();
			}
		}

		protected IEnumerator Start()
		{
			if (!customUpdatedConfig.manualStart && !m_isStared)
			{
				if (customUpdatedConfig.yieldStart)
				{
					yield return YieldManualStartFromCourutine();
				}
				else
				{
					ManualStart();
				}
			}
		}

		protected void Initialize()
		{
			if (m_init.HasValue && m_init.Value)
			{
				throw new InvalidOperationException("no se puede usar inicializar dos veces. objeto: " + base.name);
			}
			m_init = true;
			this.onInitiated?.Invoke(this);
			this.onInitiated = null;
			OnAfterInit();
		}

		public void SetInicializable()
		{
			if (m_init.HasValue)
			{
				InvalidOperationException ex = new InvalidOperationException("no se puede usar SetInicializable despues de Initialize, o dos veces");
				Debug.LogException(ex, base.gameObject);
				throw ex;
			}
			m_init = false;
		}

		public void CancelInicializable()
		{
			if (m_init.HasValue && m_init.Value)
			{
				InvalidOperationException ex = new InvalidOperationException("no se puede usar CancelInicializable despues de Initialize");
				Debug.LogException(ex, base.gameObject);
				throw ex;
			}
			m_init = null;
		}

		public void SetManualStart()
		{
			if (isStared)
			{
				throw new InvalidOperationException("no se puede hacer que un objeto sea manual Start, si ya se ejecuto Start.");
			}
			customUpdatedConfig.manualStart = true;
			customUpdatedConfig.ignoreManualStartWarning = true;
		}

		public void SetYieldStart()
		{
			if (isStared)
			{
				throw new InvalidOperationException("no se puede hacer que un objeto sea Yield Start, si ya se ejecuto Start.");
			}
			customUpdatedConfig.yieldStart = true;
		}

		public void SetAutoStart()
		{
			if (isStared)
			{
				throw new InvalidOperationException("no se puede hacer que un objeto sea manual Start, si ya se ejecuto Start.");
			}
			customUpdatedConfig.manualStart = false;
			customUpdatedConfig.ignoreManualStartWarning = false;
		}

		public void ManualAwake()
		{
			if (isAwaken)
			{
				InvalidOperationException ex = new InvalidOperationException("no se puede dar Awake a un mono dos veces. " + base.name);
				Debug.LogError(ex, base.gameObject);
				throw ex;
			}
			m_isAwaking = true;
			if (!ignoreManualStartWarningGlobal && !customUpdatedConfig.ignoreManualStartWarning && customUpdatedConfig.manualStart && Application.isEditor)
			{
				Debug.LogWarning("Manual Start desde editor en objeto: " + base.name + " de tipo: " + GetType().Name, this);
			}
			try
			{
				OnAwakeInternal();
				AwakeUnityEvent();
			}
			finally
			{
				m_isAwaking = false;
				m_isAwaken = true;
			}
		}

		public void ManualStart()
		{
			if (customUpdatedConfig.yieldStart)
			{
				InvalidOperationException ex = new InvalidOperationException("no se puede usar: ManualStart en un behaviour con yield start");
				Debug.Log("USAR YieldManualStartFromCourutine METODO");
				Debug.LogException(ex, this);
				throw ex;
			}
			manualStart();
		}

		public IEnumerator YieldManualStartFromCourutine()
		{
			if (!customUpdatedConfig.yieldStart)
			{
				InvalidOperationException ex = new InvalidOperationException("no se puede usar: YieldManualStartFromCourutine en un behaviour sin yield start");
				Debug.LogException(ex, this);
				throw ex;
			}
			yield return yieldManualStart();
		}

		public Coroutine YieldManualStartFromMethod()
		{
			if (!customUpdatedConfig.yieldStart)
			{
				InvalidOperationException ex = new InvalidOperationException("no se puede usar: YieldManualStartFromMethod en un behaviour sin yield start");
				Debug.LogException(ex, this);
				throw ex;
			}
			return StartCoroutine(yieldManualStart());
		}

		private void CheckStart()
		{
			if (isStared)
			{
				InvalidOperationException ex = new InvalidOperationException("no se puede dar start a un mono dos veces. " + base.name);
				Debug.LogError(ex, base.gameObject);
				throw ex;
			}
			if (initPendiente)
			{
				InvalidOperationException ex2 = new InvalidOperationException("se tiene que ejecutar Initialize, antes que el evento start, object: " + base.name);
				Debug.LogError(ex2, base.gameObject);
				throw ex2;
			}
			if (!m_isAwaken)
			{
				base.gameObject.SetActive(value: true);
			}
		}

		private void Staring()
		{
			try
			{
				this.m_staring?.Invoke(this);
				this.m_staring = null;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		private void Stared()
		{
			try
			{
				this.m_justStared?.Invoke(this);
				this.m_justStared = null;
				this.m_stared?.Invoke(this);
				this.m_stared = null;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
			this.internalAfterStared?.Invoke();
			this.internalAfterStared = null;
		}

		private IEnumerator yieldManualStart()
		{
			if (!isAwaken && !m_isAwaking)
			{
				ManualAwake();
			}
			CheckStart();
			Staring();
			try
			{
				yield return YieldStartUnityEvent();
			}
			finally
			{
				CustomMonobehaviourBase customMonobehaviourBase = this;
				customMonobehaviourBase.m_isStared = true;
				customMonobehaviourBase.AfterStartUnityEvent();
			}
			Stared();
		}

		private void manualStart()
		{
			if (!isAwaken && !m_isAwaking)
			{
				ManualAwake();
			}
			CheckStart();
			Staring();
			try
			{
				StartUnityEvent();
			}
			finally
			{
				m_isStared = true;
				AfterStartUnityEvent();
			}
			Stared();
		}

		protected abstract void OnAwakeInternal();

		protected void OnDisable()
		{
			OnDisableUnityEvent(m_ApplicationQuit);
			this.onDisabled?.Invoke(this);
		}

		protected void OnEnable()
		{
			OnEnableUnityEvent();
			this.onEnabled?.Invoke(this);
		}

		protected void OnValidate()
		{
			OnValidateUnityEvent();
		}

		protected void OnDestroy()
		{
			m_isDestroying = true;
			OnDestroyUnityEvent(m_ApplicationQuit);
			this.onDestroyed?.Invoke(this);
			m_isDestroyed = true;
		}

		protected void OnApplicationQuit()
		{
			m_ApplicationQuit = true;
			OnApplicationQuitUnityEvent();
		}

		protected virtual void OnAfterInit()
		{
		}

		protected virtual void EditorAdded()
		{
		}

		protected virtual void ResetUnityEvent()
		{
		}

		protected virtual void AwakeUnityEvent()
		{
		}

		protected virtual void StartUnityEvent()
		{
		}

		protected virtual IEnumerator YieldStartUnityEvent()
		{
			throw new NotImplementedException();
		}

		protected virtual void AfterStartUnityEvent()
		{
		}

		protected virtual void OnDisableUnityEvent(bool quitting)
		{
		}

		protected virtual void OnEnableUnityEvent()
		{
		}

		protected virtual void OnApplicationQuitUnityEvent()
		{
		}

		protected virtual void OnDestroyUnityEvent(bool quitting)
		{
		}

		protected virtual void OnValidateUnityEvent()
		{
		}

		void IInicializable.Inicializar()
		{
			if (!m_isAwaken)
			{
				ManualAwake();
			}
		}

		bool IComponentEnabable.isActiveAndEnabled => base.isActiveAndEnabled;
	}
}
