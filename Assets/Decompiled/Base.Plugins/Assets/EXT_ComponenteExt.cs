using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Assets
{
	public static class EXT_ComponenteExt
	{
		public static T GetCopyOf<T>(this Component comp, T other) where T : Component
		{
			Type type = comp.GetType();
			if (type != other.GetType())
			{
				return null;
			}
			BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			PropertyInfo[] properties = type.GetProperties(bindingAttr);
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.CanWrite)
				{
					try
					{
						propertyInfo.SetValue(comp, propertyInfo.GetValue(other, null), null);
					}
					catch
					{
					}
				}
			}
			FieldInfo[] fields = type.GetFields(bindingAttr);
			foreach (FieldInfo fieldInfo in fields)
			{
				fieldInfo.SetValue(comp, fieldInfo.GetValue(other));
			}
			return comp as T;
		}

		[Obsolete("bugueado, copia la referencia al objeto C++", true)]
		public static T CopyComponent<T>(this T original, GameObject destination) where T : Component
		{
			Type type = original.GetType();
			T val = destination.GetComponent(type) as T;
			if (!val)
			{
				val = destination.AddComponent(type) as T;
			}
			foreach (FieldInfo allField in GetAllFields(type))
			{
				if (!allField.IsStatic && !(allField.Name == "m_InstanceID"))
				{
					Debug.Log(allField.Name);
					Debug.Log(allField.GetValue(original).ToString());
					allField.SetValue(val, allField.GetValue(original));
				}
			}
			PropertyInfo[] properties = type.GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.CanWrite && propertyInfo.CanRead && !(propertyInfo.Name == "name"))
				{
					propertyInfo.SetValue(val, propertyInfo.GetValue(original, null), null);
				}
			}
			return val;
		}

		public static IEnumerable<FieldInfo> GetAllFields(Type t)
		{
			if (t == null)
			{
				return Enumerable.Empty<FieldInfo>();
			}
			BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
			return t.GetFields(bindingAttr).Concat(GetAllFields(t.BaseType));
		}
	}
}
