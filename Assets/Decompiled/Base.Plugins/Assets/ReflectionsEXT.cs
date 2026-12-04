using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Assets
{
	public static class ReflectionsEXT
	{
		private static readonly Type objectType = typeof(object);

		private static readonly Dictionary<(Type, BindingFlags), FieldInfo[]> m_BindedFiledsDeType = new Dictionary<(Type, BindingFlags), FieldInfo[]>();

		private static readonly Dictionary<(Type, BindingFlags), PropertyInfo[]> m_BindedPropertiesDeType = new Dictionary<(Type, BindingFlags), PropertyInfo[]>();

		private static readonly Dictionary<(Type, BindingFlags, string), FieldInfo> m_FieldDeTypes = new Dictionary<(Type, BindingFlags, string), FieldInfo>();

		private static readonly Dictionary<(Type, BindingFlags, string), PropertyInfo> m_PropertyDeTypes = new Dictionary<(Type, BindingFlags, string), PropertyInfo>();

		private static readonly Dictionary<(Type, BindingFlags, string), MemberInfo> m_MemberDeTypes = new Dictionary<(Type, BindingFlags, string), MemberInfo>();

		public static Type GetUnderlyingType(this MemberInfo member)
		{
			switch (member.MemberType)
			{
			case MemberTypes.Event:
				return ((EventInfo)member).EventHandlerType;
			case MemberTypes.Method:
				return ((MethodInfo)member).ReturnType;
			case MemberTypes.Field:
			{
				Type fieldType = ((FieldInfo)member).FieldType;
				if (fieldType.IsArray)
				{
					return fieldType.GetElementType();
				}
				if (fieldType.IsGenericType)
				{
					return fieldType.GetGenericArguments().First();
				}
				return fieldType;
			}
			case MemberTypes.Property:
			{
				Type propertyType = ((PropertyInfo)member).PropertyType;
				if (propertyType.IsArray)
				{
					return propertyType.GetElementType();
				}
				if (propertyType.IsGenericType)
				{
					return propertyType.GetGenericArguments().First();
				}
				return propertyType;
			}
			default:
				throw new ArgumentException("Input MemberInfo must be if type EventInfo, FieldInfo, MethodInfo, or PropertyInfo");
			}
		}

		public static bool IsCollection(this MemberInfo member)
		{
			return member.MemberType switch
			{
				MemberTypes.Method => typeof(ICollection).IsAssignableFrom(((MethodInfo)member).ReturnType), 
				MemberTypes.Field => typeof(ICollection).IsAssignableFrom(((FieldInfo)member).FieldType), 
				MemberTypes.Property => typeof(ICollection).IsAssignableFrom(((PropertyInfo)member).PropertyType), 
				_ => false, 
			};
		}

		public static FieldInfo[] GetFieldsFlattenHierarchy(this Type type, BindingFlags bindingAttr)
		{
			List<FieldInfo> list = type.GetFields(bindingAttr).ToList();
			if (type.BaseType != null && type.BaseType != objectType)
			{
				list.AddRange(type.BaseType.GetFieldsFlattenHierarchy(bindingAttr));
			}
			return list.ToArray();
		}

		public static PropertyInfo[] GetPropertiesFlattenHierarchy(this Type type, BindingFlags bindingAttr)
		{
			List<PropertyInfo> list = type.GetProperties(bindingAttr).ToList();
			while (type.BaseType != null && type.BaseType != objectType)
			{
				list.AddRange(type.BaseType.GetPropertiesFlattenHierarchy(bindingAttr));
			}
			return list.Distinct().ToArray();
		}

		public static MemberInfo GetMemberFlattenHierarchy(this Type type, string name, BindingFlags bindingAttr)
		{
			MemberInfo[] member = type.GetMember(name, bindingAttr);
			Type baseType = type.BaseType;
			while (member.Length == 0 && baseType != null && type.BaseType != objectType)
			{
				member = baseType.GetMember(name, bindingAttr);
				baseType = baseType.BaseType;
			}
			if (member.Length == 0)
			{
				return null;
			}
			return member[0];
		}

		public static FieldInfo GetFieldFlattenHierarchy(this Type type, string name, BindingFlags bindingAttr)
		{
			FieldInfo field = type.GetField(name, bindingAttr);
			Type baseType = type.BaseType;
			while (field == null && baseType != null && type.BaseType != objectType)
			{
				field = baseType.GetField(name, bindingAttr);
				baseType = baseType.BaseType;
			}
			return field;
		}

		public static PropertyInfo GetPropertyFlattenHierarchy(this Type type, string name, BindingFlags bindingAttr)
		{
			PropertyInfo property = type.GetProperty(name, bindingAttr);
			Type baseType = type.BaseType;
			while (property == null && baseType != null && type.BaseType != objectType)
			{
				property = baseType.GetProperty(name, bindingAttr);
				baseType = baseType.BaseType;
			}
			return property;
		}

		public static IReadOnlyList<FieldInfo> GetFieldsOptimizado(this Type type, BindingFlags bindingAttr)
		{
			(Type, BindingFlags) key = (type, bindingAttr);
			if (!m_BindedFiledsDeType.TryGetValue(key, out var value))
			{
				value = type.GetFields(bindingAttr);
				m_BindedFiledsDeType.Add(key, value);
			}
			return value;
		}

		public static IReadOnlyList<PropertyInfo> GettPropertiesOptimizado(this Type type, BindingFlags bindingAttr)
		{
			(Type, BindingFlags) key = (type, bindingAttr);
			if (!m_BindedPropertiesDeType.TryGetValue(key, out var value))
			{
				value = type.GetProperties(bindingAttr);
				m_BindedPropertiesDeType.Add(key, value);
			}
			return value;
		}

		public static FieldInfo GetFieldOptimizado(this Type type, BindingFlags bindingAttr, string name)
		{
			(Type, BindingFlags, string) key = (type, bindingAttr, name);
			if (!m_FieldDeTypes.TryGetValue(key, out var value))
			{
				value = type.GetFieldFlattenHierarchy(name, bindingAttr);
				if (value != null)
				{
					m_FieldDeTypes.Add(key, value);
				}
			}
			return value;
		}

		public static PropertyInfo GetPropertyOptimizado(this Type type, BindingFlags bindingAttr, string name)
		{
			(Type, BindingFlags, string) key = (type, bindingAttr, name);
			if (!m_PropertyDeTypes.TryGetValue(key, out var value))
			{
				value = type.GetPropertyFlattenHierarchy(name, bindingAttr);
				if (value != null)
				{
					m_PropertyDeTypes.Add(key, value);
				}
			}
			return value;
		}

		public static MemberInfo GetMemberOptimizado(this Type type, BindingFlags bindingAttr, string name)
		{
			(Type, BindingFlags, string) key = (type, bindingAttr, name);
			if (!m_MemberDeTypes.TryGetValue(key, out var value))
			{
				FieldInfo fieldFlattenHierarchy = type.GetFieldFlattenHierarchy(name, bindingAttr);
				PropertyInfo propertyFlattenHierarchy = type.GetPropertyFlattenHierarchy(name, bindingAttr);
				if (fieldFlattenHierarchy != null)
				{
					value = fieldFlattenHierarchy;
					m_MemberDeTypes.Add(key, value);
				}
				if (propertyFlattenHierarchy != null)
				{
					value = propertyFlattenHierarchy;
					m_MemberDeTypes.Add(key, value);
				}
			}
			return value;
		}

		public static FieldInfo GetFieldNestedOptimizado(this Type type, BindingFlags bindingAttr, string ruta, char separador)
		{
			return type.GetFieldNestedOptimizado(bindingAttr, ruta.Split(separador));
		}

		public static FieldInfo GetFieldNestedOptimizado(this Type type, BindingFlags bindingAttr, IReadOnlyList<string> ruta)
		{
			if (ruta.Count == 0)
			{
				throw new InvalidOperationException();
			}
			FieldInfo fieldInfo = null;
			for (int i = 0; i < ruta.Count; i++)
			{
				string name = ruta[i];
				fieldInfo = type.GetFieldOptimizado(bindingAttr, name);
				if (!(fieldInfo != null))
				{
					break;
				}
				type = fieldInfo.FieldType;
			}
			return fieldInfo;
		}

		public static T GetMemberNestedOptimizado<T>(this Type type, BindingFlags bindingAttr, string ruta, char separador) where T : MemberInfo
		{
			return type.GetMemberNestedOptimizado<T>(bindingAttr, ruta.Split(separador));
		}

		public static T GetMemberNestedOptimizado<T>(this Type type, BindingFlags bindingAttr, IReadOnlyList<string> ruta, List<MemberInfo> acendencia = null) where T : MemberInfo
		{
			if (ruta.Count == 0)
			{
				throw new InvalidOperationException();
			}
			MemberInfo memberInfo = null;
			for (int i = 0; i < ruta.Count; i++)
			{
				string name = ruta[i];
				memberInfo = type.GetMemberOptimizado(bindingAttr, name);
				if (!(memberInfo != null))
				{
					break;
				}
				acendencia?.Add(memberInfo);
				if (memberInfo is FieldInfo)
				{
					type = ((FieldInfo)memberInfo).FieldType;
					continue;
				}
				if (!(memberInfo is PropertyInfo))
				{
					break;
				}
				type = ((PropertyInfo)memberInfo).PropertyType;
			}
			acendencia?.Remove(memberInfo);
			return memberInfo as T;
		}

		public static object GetValueNestedOptimizado(this object instance, BindingFlags bindingAttr, string ruta, char separador)
		{
			return instance.GetValueNestedOptimizado(bindingAttr, ruta.Split(separador));
		}

		public static object GetValueNestedOptimizado(this object instance, BindingFlags bindingAttr, IReadOnlyList<string> ruta)
		{
			if (ruta.Count == 0)
			{
				throw new InvalidOperationException();
			}
			Type type = instance.GetType();
			MemberInfo memberInfo = null;
			for (int i = 0; i < ruta.Count; i++)
			{
				if (instance == null)
				{
					break;
				}
				string name = ruta[i];
				memberInfo = type.GetMemberOptimizado(bindingAttr, name);
				if (!(memberInfo != null))
				{
					break;
				}
				if (memberInfo is FieldInfo)
				{
					FieldInfo obj = (FieldInfo)memberInfo;
					type = obj.FieldType;
					instance = obj.GetValue(instance);
					continue;
				}
				if (!(memberInfo is PropertyInfo))
				{
					break;
				}
				PropertyInfo obj2 = (PropertyInfo)memberInfo;
				type = obj2.PropertyType;
				instance = obj2.GetValue(instance);
			}
			return instance;
		}

		public static PropertyInfo GetPropertyNestedOptimizado(this Type type, BindingFlags bindingAttr, string ruta, char separador)
		{
			return type.GetPropertyNestedOptimizado(bindingAttr, ruta.Split(separador));
		}

		public static PropertyInfo GetPropertyNestedOptimizado(this Type type, BindingFlags bindingAttr, IReadOnlyList<string> ruta)
		{
			if (ruta.Count == 0)
			{
				throw new InvalidOperationException();
			}
			PropertyInfo propertyInfo = null;
			for (int i = 0; i < ruta.Count; i++)
			{
				string name = ruta[i];
				propertyInfo = type.GetPropertyOptimizado(bindingAttr, name);
				if (!(propertyInfo != null))
				{
					break;
				}
				type = propertyInfo.PropertyType;
			}
			return propertyInfo;
		}
	}
}
