using System;
using UnityEngine;

namespace Assets._ReusableScripts.Globales
{
	public abstract class GlobalSingletonV2<T> : SingletonV2<T> where T : GlobalSingletonV2<T>
	{
		protected bool globalizar = true;

		protected bool instanciaEsRepetida;

		public static T instance => singleton;

		public static T singleton
		{
			get
			{
				if (!Application.isPlaying)
				{
					T val = UnityEngine.Object.FindObjectOfType<T>();
					if (val == null)
					{
						Debug.LogWarning("singleton: " + typeof(T).Name + " no esta en la scena.");
						return null;
					}
					val.InitData(esEditorTime: true);
					return val;
				}
				if (!SingletonV2<T>.init)
				{
					if (SingletonV2<T>.m_finalizado)
					{
						Debug.LogWarning("singleton: " + typeof(T).Name + " ya fue destruido/finalizado pero se esta intentando acederlo.");
					}
					else
					{
						Debug.LogError("singleton: " + typeof(T).Name + " no esta en la scena O no ha sido iniciado.");
					}
				}
				return SingletonV2<T>.m_Singleton;
			}
		}

		public static void FinalizarSingleton()
		{
			T val = SingletonV2<T>.m_Singleton;
			SingletonV2<T>.ResetSingleton();
			SingletonV2.FinalizarSingleton(val);
		}

		public static T InstanciarSingleton(GameObject target, Action<T> beforeInit = null, Action<T> beforeAwake = null)
		{
			if (SingletonV2<T>.IsInScene)
			{
				throw new NotSupportedException("singleton de tipo " + typeof(T).Name + " ya existe en scena");
			}
			SingletonV2<T>.m_ManualAwake = true;
			T val = target.AddComponent<T>();
			SingletonV2.AddSingleton(val);
			beforeInit?.Invoke(val);
			SingletonV2<T>.Iniciar();
			beforeAwake?.Invoke(val);
			val.InternalManualAwake();
			return val;
		}

		protected abstract void OnAwake();

		protected abstract void OnGlobalizado();

		protected sealed override void InternalManualAwake()
		{
			if (SingletonV2<T>.m_awakeCalls > 0)
			{
				instanciaEsRepetida = true;
				base.enabled = false;
				string text = typeof(T).Name;
				Debug.Log("Destruyendo sinleton repetido: " + text);
				UnityEngine.Object.Destroy(this);
				return;
			}
			base.InternalManualAwake();
			if (!SingletonV2<T>.init)
			{
				throw new InvalidOperationException("singleton de tipo:" + typeof(T).Name + ", de nombre: " + base.name + ". requiere el uso de [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] par llamar  Iniciar()");
			}
			OnAwake();
			if (globalizar)
			{
				if (base.transform.parent != null)
				{
					base.transform.SetParent(null, worldPositionStays: true);
				}
				UnityEngine.Object.DontDestroyOnLoad(this);
				OnGlobalizado();
			}
		}
	}
}
