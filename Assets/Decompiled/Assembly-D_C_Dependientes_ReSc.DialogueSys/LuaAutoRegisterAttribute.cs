using System;
using System.Collections.Generic;
using System.Reflection;
using PixelCrushers.DialogueSystem;
using UnityEngine;

[AttributeUsage(AttributeTargets.Method)]
public class LuaAutoRegisterAttribute : Attribute
{
	private static Dictionary<Type, HashSet<MethodInfo>> m_IN_Type_Registrables = new Dictionary<Type, HashSet<MethodInfo>>();

	public static void Load(Type type)
	{
		MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public);
		foreach (MethodInfo methodInfo in methods)
		{
			if (!m_IN_Type_Registrables.TryGetValue(type, out var value))
			{
				value = new HashSet<MethodInfo>();
				m_IN_Type_Registrables.Add(type, value);
			}
			if (methodInfo.GetCustomAttribute<LuaAutoRegisterAttribute>() != null)
			{
				value.Add(methodInfo);
			}
		}
	}

	public static void Register(object instance)
	{
		if (!m_IN_Type_Registrables.TryGetValue(instance.GetType(), out var value))
		{
			Debug.LogError("cant register lua functions from " + instance.GetType().Name);
			return;
		}
		foreach (MethodInfo item in value)
		{
			Lua.RegisterFunction(item.Name, instance, item);
		}
	}

	public static void Unregister(object instance)
	{
		if (!m_IN_Type_Registrables.TryGetValue(instance.GetType(), out var value))
		{
			Debug.LogError("cant unregister lua functions from " + instance.GetType().Name);
			return;
		}
		foreach (MethodInfo item in value)
		{
			Lua.UnregisterFunction(item.Name);
		}
	}
}
