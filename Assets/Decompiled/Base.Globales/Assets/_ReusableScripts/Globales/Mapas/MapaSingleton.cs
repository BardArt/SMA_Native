using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.Globales.Mapas
{
	public abstract class MapaSingleton : AplicableScriptable, IMapaSingleton
	{
		public static List<MapaSingleton> CargarTodosLosSingletones()
		{
			if (Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			if (!Application.isEditor)
			{
				throw new InvalidOperationException();
			}
			return new Dictionary<Type, MapaSingleton>().Values.ToList();
		}

		public static object SingletonDe(Type type)
		{
			return null;
		}

		void IMapaSingleton.OnLanzado()
		{
			if (!Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			OnLanzado();
		}

		protected abstract void OnLanzado();

		protected abstract void OnFinalizado();

		void IMapaSingleton.OnFinalizado()
		{
			OnFinalizado();
		}
	}
	public abstract class MapaSingleton<T> : MapaSingleton where T : MapaSingleton<T>
	{
		[NonSerialized]
		private static T m_Singleton;

		public static bool Existe
		{
			get
			{
				if (Application.isPlaying)
				{
					return init;
				}
				return singleton != null;
			}
		}

		protected static bool init => m_Singleton != null;

		public static T instance => singleton;

		public static T singleton
		{
			get
			{
				if (m_Singleton == null)
				{
					if (Application.isPlaying)
					{
						Debug.LogWarning("ninguna instancia de tipo singleton " + typeof(T).Name + " se ha asignado.");
						throw new InvalidOperationException("OnLoad debe ejecutarse antes de intentar usar el MapaSingleton de " + typeof(T).Name);
					}
					if (!Application.isEditor)
					{
						throw new InvalidOperationException("solo se puede buscar el singleton de " + typeof(T).Name + " en editor time.");
					}
					throw new NotSupportedException("solo se puede buscar el singleton de " + typeof(T).Name + " en editor time");
				}
				return m_Singleton;
			}
		}

		protected bool OnLoad(T ins)
		{
			if (init)
			{
				return false;
			}
			if (ins == null)
			{
				throw new ArgumentNullException("ins", "ins null reference.");
			}
			m_Singleton = ins;
			return true;
		}

		protected bool OnFinal()
		{
			if (!init)
			{
				return false;
			}
			m_Singleton = null;
			return true;
		}

		protected sealed override void OnLanzado()
		{
			if (OnLoad((T)this))
			{
				OnJuegoLanzado();
			}
		}

		protected sealed override void OnFinalizado()
		{
			if (OnFinal())
			{
				OnJuegoFinalizado();
			}
		}

		protected abstract void OnJuegoLanzado();

		protected virtual void OnJuegoFinalizado()
		{
		}
	}
}
