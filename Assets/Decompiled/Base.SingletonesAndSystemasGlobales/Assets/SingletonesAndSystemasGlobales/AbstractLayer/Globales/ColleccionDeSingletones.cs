using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales
{
	public sealed class ColleccionDeSingletones : MonoBehaviour
	{
		private static ColleccionDeSingletones m_instance;

		[NonSerialized]
		private static Dictionary<Type, Singleton> m_systemas = new Dictionary<Type, Singleton>();

		[Obsolete("", true)]
		public static bool estaIniciado => m_systemas != null;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void OnJuegoLanzado()
		{
			Iniciar();
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			Finalizar();
		}

		[Obsolete("", true)]
		public static void TryIniciar()
		{
			if (!estaIniciado)
			{
				Iniciar();
			}
		}

		[Obsolete("", true)]
		public static void TryFinalizar()
		{
			if (estaIniciado)
			{
				Finalizar();
			}
		}

		private static void Iniciar()
		{
			m_systemas = GetSingletones();
		}

		private static void Finalizar()
		{
			m_systemas = new Dictionary<Type, Singleton>();
		}

		private static Dictionary<Type, Singleton> GetSingletones()
		{
			Singleton[] array = UnityEngine.Object.FindObjectsByType<Singleton>(FindObjectsInactive.Include, FindObjectsSortMode.None);
			Dictionary<Type, Singleton> dictionary = new Dictionary<Type, Singleton>(array.Length);
			Singleton[] array2 = array;
			foreach (Singleton singleton in array2)
			{
				Type type = singleton.GetType();
				if (dictionary.ContainsKey(type))
				{
					Debug.LogError("singleton: " + type.Name + " repetido en scena. O no se limpio");
				}
				else
				{
					dictionary.Add(type, singleton);
				}
			}
			return dictionary;
		}

		public static void AddSystem(Singleton systema)
		{
			Type type = systema.GetType();
			if (!m_systemas.ContainsKey(type))
			{
				m_systemas.Add(type, systema);
			}
		}

		public static void RemoveSystem(Singleton systema)
		{
			m_systemas.Remove(systema.GetType());
		}

		public static void RemoveSystem<T>() where T : Singleton
		{
			m_systemas.Remove(typeof(T));
		}

		public static T ObtenerSystema<T>(bool silence) where T : Singleton
		{
			if (!m_systemas.TryGetValue(typeof(T), out var value) && !silence)
			{
				Debug.LogError("No se encontro singleton; " + typeof(T).Name);
			}
			return value as T;
		}

		private void Awake()
		{
			if (m_instance != null)
			{
				base.enabled = false;
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			if (m_systemas == null || m_systemas.Count == 0)
			{
				Iniciar();
			}
			if (base.transform.parent != null)
			{
				base.transform.SetParent(null, worldPositionStays: true);
			}
			UnityEngine.Object.DontDestroyOnLoad(this);
			m_instance = this;
		}
	}
}
