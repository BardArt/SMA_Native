using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Globales
{
	public abstract class SingletonV2 : AplicableCustomMonobehaviour
	{
		[NonSerialized]
		private static bool singletonesCargados = false;

		[NonSerialized]
		private static Dictionary<Type, SingletonV2> m_singletones = new Dictionary<Type, SingletonV2>();

		protected static void LoadSingletones()
		{
			if (!singletonesCargados)
			{
				SingletonV2[] array = UnityEngine.Object.FindObjectsByType<SingletonV2>(FindObjectsInactive.Include, FindObjectsSortMode.None);
				for (int i = 0; i < array.Length; i++)
				{
					AddSingleton(array[i]);
				}
				singletonesCargados = true;
			}
		}

		protected static void AddSingleton(SingletonV2 singleton)
		{
			Type type = singleton.GetType();
			if (m_singletones.ContainsKey(type))
			{
				Debug.LogError("singleton: " + type.Name + " repetido en scena. O no se limpio");
			}
			else
			{
				m_singletones.Add(type, singleton);
			}
		}

		protected static void FinalizarSingleton(SingletonV2 singleton)
		{
			Type type = singleton.GetType();
			m_singletones.Remove(type);
		}

		protected static void FinalizarSingletones()
		{
			singletonesCargados = false;
			if (m_singletones == null)
			{
				m_singletones = new Dictionary<Type, SingletonV2>();
			}
			if (m_singletones.Count > 0)
			{
				m_singletones.Clear();
			}
		}

		protected static T GetSingleton<T>() where T : SingletonV2
		{
			Type typeFromHandle = typeof(T);
			if (!singletonesCargados)
			{
				Debug.LogError("singleton: " + typeFromHandle.Name + " no se puede cargar, por que los singletones no se han cargado.");
			}
			if (m_singletones.TryGetValue(typeFromHandle, out var value))
			{
				return value as T;
			}
			return null;
		}
	}
	public abstract class SingletonV2<T> : SingletonV2 where T : SingletonV2<T>
	{
		[NonSerialized]
		protected static T m_Singleton;

		[NonSerialized]
		protected static int m_awakeCalls;

		[NonSerialized]
		protected static bool m_finalizado;

		[NonSerialized]
		protected static bool m_ManualAwake;

		[NonSerialized]
		protected static bool m_inizializadoManualMente;

		public static bool IsInScene
		{
			get
			{
				if (!Application.isPlaying)
				{
					return UnityEngine.Object.FindObjectOfType<T>() != null;
				}
				return init;
			}
		}

		public bool isInScene => IsInScene;

		public static bool isAwake => m_awakeCalls > 0;

		protected static bool init => m_Singleton != null;

		public static bool TryIniciar()
		{
			if (m_inizializadoManualMente)
			{
				return false;
			}
			if (init)
			{
				return false;
			}
			Iniciar();
			m_inizializadoManualMente = init;
			return m_inizializadoManualMente;
		}

		protected static void Iniciar()
		{
			if (!Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			if (m_inizializadoManualMente)
			{
				return;
			}
			if (init)
			{
				Debug.LogError("singleton: " + typeof(T).Name + " repetido en scena. O no se limpio");
				return;
			}
			SingletonV2.LoadSingletones();
			T val = SingletonV2.GetSingleton<T>();
			if (val == null)
			{
				val = UnityEngine.Object.FindObjectOfType<T>(includeInactive: true);
				if (val != null)
				{
					if (val.isActiveAndEnabled)
					{
						Debug.LogError("singleton: " + typeof(T).Name + " no se encontro en singletones, se cargara de forma manual, siendo mucho mas lento.", val);
					}
					else
					{
						Debug.Log("singleton: " + typeof(T).Name + " esta desactivado.", val);
					}
				}
			}
			if (val == null)
			{
				if (m_finalizado)
				{
					Debug.LogWarning("singleton: " + typeof(T).Name + " ya fue destruido pero se esta intentando acederlo.");
				}
			}
			else
			{
				m_finalizado = false;
				m_Singleton = val;
				m_Singleton.BeforeInitData();
				m_Singleton.InitData(esEditorTime: false);
			}
		}

		protected static void Finalizar()
		{
			ResetSingleton();
			SingletonV2.FinalizarSingletones();
		}

		protected static void ResetSingleton()
		{
			m_Singleton = null;
			m_awakeCalls = 0;
			m_finalizado = false;
			m_inizializadoManualMente = false;
		}

		protected abstract void BeforeInitData();

		protected abstract void InitData(bool esEditorTime);

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (!m_ManualAwake)
			{
				InternalManualAwake();
			}
		}

		protected virtual void InternalManualAwake()
		{
			m_awakeCalls++;
			if (m_awakeCalls > 1)
			{
				Debug.LogError("singleton: " + typeof(T).Name + " repetido en scena.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_awakeCalls--;
			m_finalizado = true;
		}
	}
}
