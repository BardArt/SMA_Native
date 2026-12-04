using System;

namespace Battlehub.RTCommon
{
	public static class IOC
	{
		private static IOCContainer m_container;

		public static void Register<T>(string name, Func<T> func)
		{
			m_container.Register(name, func);
		}

		public static void Register<T>(string name, T instance)
		{
			m_container.Register(name, instance);
		}

		public static void Unregister<T>(string name, Func<T> func)
		{
			m_container.Unregister(name, func);
		}

		public static void Unregister<T>(string name, T instance)
		{
			m_container.Unregister(name, instance);
		}

		public static void Register<T>(Func<T> func)
		{
			m_container.Register(func);
		}

		public static void Register<T>(T instance)
		{
			m_container.Register(instance);
		}

		public static void Unregister<T>(Func<T> func)
		{
			m_container.Unregister(func);
		}

		public static void Unregister<T>(T instance)
		{
			m_container.Unregister(instance);
		}

		public static void Unregister<T>()
		{
			m_container.Unregister<T>();
		}

		public static void RegisterFallback<T>(Func<T> func)
		{
			m_container.RegisterFallback(func);
		}

		public static void RegisterFallback<T>(T instance)
		{
			m_container.RegisterFallback(instance);
		}

		public static void UnregisterFallback<T>(Func<T> func)
		{
			m_container.UnregisterFallback(func);
		}

		public static void UnregisterFallback<T>(T instance)
		{
			m_container.UnregisterFallback(instance);
		}

		public static void UnregisterFallback<T>()
		{
			m_container.UnregisterFallback<T>();
		}

		public static T Resolve<T>(string name)
		{
			return m_container.Resolve<T>(name);
		}

		public static T Resolve<T>()
		{
			return m_container.Resolve<T>();
		}

		static IOC()
		{
			m_container = new IOCContainer();
		}

		public static void ClearAll()
		{
			m_container.Clear();
		}
	}
}
