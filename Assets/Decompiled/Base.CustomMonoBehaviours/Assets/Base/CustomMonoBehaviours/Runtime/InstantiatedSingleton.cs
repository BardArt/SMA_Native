using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.CustomMonoBehaviours.Runtime
{
	public abstract class InstantiatedSingleton : CustomMonobehaviour
	{
		private static HashSet<Type> m_CheckedObsolete = new HashSet<Type>();

		private static readonly Type m_ObsoleteType = typeof(ObsoleteAttribute);

		[NonSerialized]
		private static Dictionary<Type, InstantiatedSingleton> m_singles = new Dictionary<Type, InstantiatedSingleton>();

		public abstract bool initiated { get; }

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

		public static void AddSingle(InstantiatedSingleton systema)
		{
			Type type = systema.GetType();
			if (!m_singles.ContainsKey(type))
			{
				m_singles.Add(type, systema);
			}
		}

		public static void RemoveSingle(InstantiatedSingleton systema)
		{
			m_singles.Remove(systema.GetType());
		}

		public static void RemoveSingle<T>() where T : InstantiatedSingleton
		{
			m_singles.Remove(typeof(T));
		}

		public static T ObtenerSingle<T>(bool silence) where T : InstantiatedSingleton
		{
			if (!m_singles.TryGetValue(typeof(T), out var value) && !silence)
			{
				Debug.LogError("No se encontro singleton; " + typeof(T).Name);
			}
			return value as T;
		}

		protected override void AwakeUnityEvent()
		{
			AddSingle(this);
			base.AwakeUnityEvent();
		}
	}
	public abstract class InstantiatedSingleton<TSingleton> : InstantiatedSingleton where TSingleton : InstantiatedSingleton<TSingleton>
	{
		[NonSerialized]
		private static bool m_instanceInitiated;

		[NonSerialized]
		private static bool m_instanceAwaked;

		[NonSerialized]
		private static TSingleton m_instance;

		protected bool m_destroyingCopy;

		public static bool IsInScene => existeEnScena;

		public static bool existeEnScena => InstantiatedSingleton.ObtenerSingle<TSingleton>(silence: true) != null;

		public static TSingleton instance
		{
			get
			{
				if (!Application.isPlaying)
				{
					TSingleton val = UnityEngine.Object.FindObjectOfType<TSingleton>();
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
					InstantiatedSingleton.ObtenerSingle<TSingleton>(silence: false).Init();
				}
				return m_instance;
			}
		}

		public sealed override bool initiated => m_instanceInitiated;

		private void Init()
		{
			if (!CheckDuplicated())
			{
				if (GetType() != typeof(TSingleton))
				{
					throw new InvalidOperationException("Singleton " + GetType().Name + ", No es " + typeof(TSingleton).Name);
				}
				if (m_instance != null)
				{
					Debug.LogError("Dos instancias de Singletones repetidos: " + typeof(TSingleton).Name + ", se ignorara: " + m_instance.name, m_instance);
				}
				m_instance = (TSingleton)this;
				m_instanceInitiated = true;
				InitData(esEditorTime: false);
				if (!base.isAwaken && Application.isPlaying)
				{
					ManualAwake();
				}
				m_instanceAwaked = true;
			}
		}

		private bool CheckDuplicated()
		{
			if (m_instanceAwaked)
			{
				m_destroyingCopy = true;
				base.enabled = false;
				UnityEngine.Object.Destroy(this);
				return true;
			}
			return false;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (!m_destroyingCopy)
			{
				InstantiatedSingleton.RemoveSingle<TSingleton>();
				m_instanceInitiated = false;
				m_instanceAwaked = false;
				m_instance = null;
			}
		}

		protected virtual void InitData(bool esEditorTime)
		{
		}

		protected virtual void InitiatedEditorTime()
		{
		}
	}
}
