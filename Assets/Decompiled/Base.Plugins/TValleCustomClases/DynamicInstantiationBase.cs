using System;
using System.Collections.Generic;
using System.Reflection;

namespace TValleCustomClases
{
	public abstract class DynamicInstantiationBase<TDelegate> where TDelegate : class
	{
		protected abstract Dictionary<Type, TDelegate> cache { get; }

		static DynamicInstantiationBase()
		{
			if (!typeof(TDelegate).IsSubclassOf(typeof(Delegate)))
			{
				throw new InvalidOperationException(typeof(TDelegate).Name + " is not a delegate type");
			}
		}

		protected abstract TDelegate GetActivator(ConstructorInfo ctor);

		protected abstract bool EvaluateConstructor(ConstructorInfo ctor);

		protected abstract bool EvaluateType(Type type);

		protected virtual TDelegate AddToCache(Type type)
		{
			if (!EvaluateType(type))
			{
				throw new InvalidOperationException("Type " + type.Name + " is not a valid Type for DynamicInstantiation: " + GetType().Name);
			}
			ConstructorInfo constructor = GetConstructor(type);
			TDelegate activator = GetActivator(constructor);
			cache.Add(type, activator);
			return activator;
		}

		protected virtual ConstructorInfo GetConstructor(Type type)
		{
			ConstructorInfo[] constructors = type.GetConstructors();
			foreach (ConstructorInfo constructorInfo in constructors)
			{
				if (EvaluateConstructor(constructorInfo))
				{
					return constructorInfo;
				}
			}
			throw new InvalidOperationException(" No valid constructor found in " + type.Name + ". DynamicInstantiation: " + GetType().Name);
		}
	}
}
