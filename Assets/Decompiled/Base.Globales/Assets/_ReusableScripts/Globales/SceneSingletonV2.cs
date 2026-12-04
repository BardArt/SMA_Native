using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets._ReusableScripts.Globales
{
	public abstract class SceneSingletonV2 : AplicableBehaviour
	{
		protected static Dictionary<(Scene, Type), SceneSingletonV2> m_singletones = new Dictionary<(Scene, Type), SceneSingletonV2>();

		protected static HashSet<(Scene, Type)> m_Finalizado = new HashSet<(Scene, Type)>();

		protected static void Finalizar()
		{
			m_singletones = new Dictionary<(Scene, Type), SceneSingletonV2>();
			m_Finalizado = new HashSet<(Scene, Type)>();
		}
	}
	public abstract class SceneSingletonV2<T> : SceneSingletonV2 where T : SceneSingletonV2<T>
	{
		public static T Instance(Scene scene)
		{
			if (!Application.isPlaying)
			{
				T val = UnityEngine.Object.FindObjectsOfType<T>().FirstOrDefault((T obj) => obj.gameObject.scene == scene);
				if (val == null)
				{
					Debug.LogWarning("singleton de tipo: " + typeof(T).Name + " no esta en la scena: " + scene.name);
					return null;
				}
				val.InitData(esEditorTime: true);
				return val;
			}
			(Scene, Type) key = (scene, typeof(T));
			if (!Init(key))
			{
				if (Finalizado(key))
				{
					Debug.LogWarning("singleton: " + key.Item2.Name + " ya fue destruido/finalizado pero se esta intentando acederlo.");
				}
				else
				{
					IniciarTodos();
				}
			}
			if (Init(key))
			{
				return (T)SceneSingletonV2.m_singletones[key];
			}
			Debug.LogWarning("singleton de tipo: " + typeof(T).Name + " no esta en la scena: " + scene.name);
			return null;
		}

		public static T2 Instance<T2>(Scene scene) where T2 : T
		{
			return Instance(scene) as T2;
		}

		public static bool IsInScene<T_Other>(Scene scene)
		{
			if (!Application.isPlaying)
			{
				return UnityEngine.Object.FindObjectsByType<T>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).FirstOrDefault((T obj) => obj.gameObject.scene == scene) != null;
			}
			(Scene, Type) key = (scene, typeof(T_Other));
			if (!SceneSingletonV2.m_singletones.TryGetValue(key, out var value))
			{
				return false;
			}
			return value is T_Other;
		}

		protected static bool Init((Scene, Type) key)
		{
			return SceneSingletonV2.m_singletones.ContainsKey(key);
		}

		protected static bool Finalizado((Scene, Type) key)
		{
			return SceneSingletonV2.m_Finalizado.Contains(key);
		}

		private static void Iniciar(T single)
		{
			if (!Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			(Scene, Type) tuple = (single.gameObject.scene, typeof(T));
			if (SceneSingletonV2.m_singletones.ContainsKey(tuple))
			{
				Debug.LogError("singleton: " + single.GetType().Name + " repetido en scena: " + single.gameObject.scene.name);
				return;
			}
			SceneSingletonV2.m_Finalizado.Remove(tuple);
			SceneSingletonV2.m_singletones.Add(tuple, single);
			single.InitData(esEditorTime: false);
		}

		private static void Finalizar(T single)
		{
			if (!Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			(Scene, Type) key = (single.gameObject.scene, typeof(T));
			if (SceneSingletonV2.m_singletones.ContainsKey(key))
			{
				SceneSingletonV2.m_singletones.Remove(key);
				single.FinalizarData();
			}
		}

		protected static void IniciarTodos()
		{
			if (!Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			T[] array = UnityEngine.Object.FindObjectsByType<T>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
			foreach (T val in array)
			{
				if (!Init((val.gameObject.scene, typeof(T))))
				{
					if (!val.isAwaken)
					{
						val.ManualAwake();
					}
					else
					{
						Debug.LogError("singleton: " + val.GetType().Name + " no se registro en scena: " + val.gameObject.scene.name);
					}
				}
			}
		}

		protected abstract void InitData(bool esEditorTime);

		protected abstract void FinalizarData();

		protected abstract void OnAwake();

		protected abstract void OnDestroyed();

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Iniciar((T)this);
			OnAwake();
		}

		protected sealed override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			(Scene, Type) item = (base.gameObject.scene, typeof(T));
			SceneSingletonV2.m_Finalizado.Add(item);
			OnDestroyed();
		}
	}
}
