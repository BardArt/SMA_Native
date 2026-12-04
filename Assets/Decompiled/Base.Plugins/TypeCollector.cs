using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

public class TypeCollector
{
	public static List<Type> GetTypesBy(Func<Type, bool> evaluator)
	{
		List<Type> list = new List<Type>();
		foreach (Assembly item in from assembly in AppDomain.CurrentDomain.GetAssemblies()
			where assembly.FullName.Contains("Assembly")
			select assembly)
		{
			list.AddRange(item.GetTypes().Where(evaluator));
		}
		return list;
	}

	public static List<Type> GetTypesBy(Func<Type, bool> evaluator, HashSet<Type> ignored)
	{
		List<Type> typesBy = GetTypesBy(evaluator);
		typesBy.RemoveAll((Type t) => ignored.Contains(t));
		return typesBy;
	}

	public static Func<Type, bool> PublicClassNoAbstract()
	{
		return (Type t) => t.IsPublic && t.IsClass && !t.IsAbstract;
	}

	public static Func<Type, bool> PublicClassNoAbstractInherited(Type baseType)
	{
		return (Type t) => t.IsPublic && t.IsClass && !t.IsAbstract && baseType.IsAssignableFrom(t);
	}

	public static Func<Type, bool> PublicClassNoAbstractInherited<TBase>() where TBase : class
	{
		return PublicClassNoAbstractInherited(typeof(TBase));
	}
}
