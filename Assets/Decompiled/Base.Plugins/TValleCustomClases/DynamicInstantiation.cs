using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace TValleCustomClases
{
	public class DynamicInstantiation : DynamicInstantiationBase<Instantiator>
	{
		private static DynamicInstantiation m_singleton;

		private Dictionary<Type, Instantiator> m_Cache;

		public static DynamicInstantiation instance
		{
			get
			{
				if (m_singleton == null)
				{
					m_singleton = new DynamicInstantiation();
				}
				return m_singleton;
			}
		}

		protected override Dictionary<Type, Instantiator> cache => m_Cache;

		protected DynamicInstantiation()
		{
			m_Cache = new Dictionary<Type, Instantiator>();
		}

		public static object InstantiateType(Type type)
		{
			return instance.Instantiate(type);
		}

		protected object Instantiate(Type type)
		{
			if (!m_Cache.TryGetValue(type, out var value))
			{
				value = AddToCache(type);
			}
			return value();
		}

		protected override Instantiator GetActivator(ConstructorInfo ctor)
		{
			NewExpression body = Expression.New(ctor);
			return (Instantiator)Expression.Lambda(typeof(Instantiator), body).Compile();
		}

		protected override bool EvaluateConstructor(ConstructorInfo ctor)
		{
			return ctor.GetParameters().Length == 0;
		}

		protected override bool EvaluateType(Type type)
		{
			return true;
		}
	}
	public class DynamicInstantiation<TParam> : DynamicInstantiationBase<Instantiator<TParam>>
	{
		private static DynamicInstantiation<TParam> m_singleton;

		private Dictionary<Type, Instantiator<TParam>> m_Cache;

		public static DynamicInstantiation<TParam> instance
		{
			get
			{
				if (m_singleton == null)
				{
					m_singleton = new DynamicInstantiation<TParam>();
				}
				return m_singleton;
			}
		}

		protected override Dictionary<Type, Instantiator<TParam>> cache => m_Cache;

		protected DynamicInstantiation()
		{
			m_Cache = new Dictionary<Type, Instantiator<TParam>>();
		}

		public static object InstantiateType(Type type, TParam param)
		{
			return instance.Instantiate(type, param);
		}

		protected object Instantiate(Type type, TParam param)
		{
			if (!m_Cache.TryGetValue(type, out var value))
			{
				value = AddToCache(type);
			}
			return value(param);
		}

		protected override Instantiator<TParam> GetActivator(ConstructorInfo ctor)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(TParam), "param");
			NewExpression body = Expression.New(ctor, parameterExpression);
			return (Instantiator<TParam>)Expression.Lambda(typeof(Instantiator<TParam>), body, parameterExpression).Compile();
		}

		protected override bool EvaluateConstructor(ConstructorInfo ctor)
		{
			ParameterInfo[] parameters = ctor.GetParameters();
			if (parameters.Length != 1)
			{
				return false;
			}
			return parameters[0].ParameterType.IsAssignableFrom(typeof(TParam));
		}

		protected override bool EvaluateType(Type type)
		{
			return true;
		}
	}
	public class DynamicInstantiation<TParam1, TParam2> : DynamicInstantiationBase<Instantiator<TParam1, TParam2>>
	{
		private static DynamicInstantiation<TParam1, TParam2> m_singleton;

		private Dictionary<Type, Instantiator<TParam1, TParam2>> m_Cache;

		public static DynamicInstantiation<TParam1, TParam2> instance
		{
			get
			{
				if (m_singleton == null)
				{
					m_singleton = new DynamicInstantiation<TParam1, TParam2>();
				}
				return m_singleton;
			}
		}

		protected override Dictionary<Type, Instantiator<TParam1, TParam2>> cache => m_Cache;

		protected DynamicInstantiation()
		{
			m_Cache = new Dictionary<Type, Instantiator<TParam1, TParam2>>();
		}

		public static object InstantiateType(Type type, TParam1 param1, TParam2 param2)
		{
			return instance.Instantiate(type, param1, param2);
		}

		protected object Instantiate(Type type, TParam1 param1, TParam2 param2)
		{
			if (!m_Cache.TryGetValue(type, out var value))
			{
				value = AddToCache(type);
			}
			return value(param1, param2);
		}

		protected override Instantiator<TParam1, TParam2> GetActivator(ConstructorInfo ctor)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(TParam1), "param1");
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(TParam2), "param2");
			NewExpression body = Expression.New(ctor, parameterExpression, parameterExpression2);
			return (Instantiator<TParam1, TParam2>)Expression.Lambda(typeof(Instantiator<TParam1, TParam2>), body, parameterExpression, parameterExpression2).Compile();
		}

		protected override bool EvaluateConstructor(ConstructorInfo ctor)
		{
			ParameterInfo[] parameters = ctor.GetParameters();
			if (parameters.Length != 2)
			{
				return false;
			}
			ParameterInfo parameterInfo = parameters[0];
			ParameterInfo parameterInfo2 = parameters[1];
			if (parameterInfo.ParameterType.IsAssignableFrom(typeof(TParam1)))
			{
				return parameterInfo2.ParameterType.IsAssignableFrom(typeof(TParam2));
			}
			return false;
		}

		protected override bool EvaluateType(Type type)
		{
			return true;
		}
	}
	public class DynamicInstantiation<TParam1, TParam2, TParam3> : DynamicInstantiationBase<Instantiator<TParam1, TParam2, TParam3>>
	{
		private static DynamicInstantiation<TParam1, TParam2, TParam3> m_singleton;

		private Dictionary<Type, Instantiator<TParam1, TParam2, TParam3>> m_Cache;

		public static DynamicInstantiation<TParam1, TParam2, TParam3> instance
		{
			get
			{
				if (m_singleton == null)
				{
					m_singleton = new DynamicInstantiation<TParam1, TParam2, TParam3>();
				}
				return m_singleton;
			}
		}

		protected override Dictionary<Type, Instantiator<TParam1, TParam2, TParam3>> cache => m_Cache;

		protected DynamicInstantiation()
		{
			m_Cache = new Dictionary<Type, Instantiator<TParam1, TParam2, TParam3>>();
		}

		public static object InstantiateType(Type type, TParam1 param1, TParam2 param2, TParam3 param3)
		{
			return instance.Instantiate(type, param1, param2, param3);
		}

		protected object Instantiate(Type type, TParam1 param1, TParam2 param2, TParam3 param3)
		{
			if (!m_Cache.TryGetValue(type, out var value))
			{
				value = AddToCache(type);
			}
			return value(param1, param2, param3);
		}

		protected override Instantiator<TParam1, TParam2, TParam3> GetActivator(ConstructorInfo ctor)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(TParam1), "param1");
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(TParam2), "param2");
			ParameterExpression parameterExpression3 = Expression.Parameter(typeof(TParam3), "param3");
			NewExpression body = Expression.New(ctor, parameterExpression, parameterExpression2, parameterExpression3);
			return (Instantiator<TParam1, TParam2, TParam3>)Expression.Lambda(typeof(Instantiator<TParam1, TParam2, TParam3>), body, parameterExpression, parameterExpression2, parameterExpression3).Compile();
		}

		protected override bool EvaluateConstructor(ConstructorInfo ctor)
		{
			ParameterInfo[] parameters = ctor.GetParameters();
			if (parameters.Length != 3)
			{
				return false;
			}
			ParameterInfo parameterInfo = parameters[0];
			ParameterInfo parameterInfo2 = parameters[1];
			ParameterInfo parameterInfo3 = parameters[2];
			if (parameterInfo.ParameterType.IsAssignableFrom(typeof(TParam1)) && parameterInfo2.ParameterType.IsAssignableFrom(typeof(TParam2)))
			{
				return parameterInfo3.ParameterType.IsAssignableFrom(typeof(TParam3));
			}
			return false;
		}

		protected override bool EvaluateType(Type type)
		{
			return true;
		}
	}
}
