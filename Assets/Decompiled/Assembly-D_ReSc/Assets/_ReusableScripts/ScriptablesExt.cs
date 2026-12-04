using System;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public static class ScriptablesExt
	{
		public static T Clonar<T>(this T source, bool clonarUnityObjects, bool clonarValores, bool debugElapsed = false) where T : ScriptableObject
		{
			try
			{
				Stopwatch stopwatch = null;
				if (debugElapsed)
				{
					stopwatch = new Stopwatch();
					stopwatch.Start();
				}
				T val = UnityEngine.Object.Instantiate(source);
				SetFields(typeof(T), source, val, clonarUnityObjects, clonarValores);
				if (debugElapsed)
				{
					UnityEngine.Debug.Log(stopwatch.Elapsed.TotalMilliseconds);
				}
				return val;
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning(ex.Message);
				throw ex;
			}
		}

		private static bool IsValue(Type FieldType)
		{
			if (!FieldType.IsValueType)
			{
				return FieldType == typeof(string);
			}
			return true;
		}

		private static bool IsUnityObject(Type FieldType)
		{
			return typeof(UnityEngine.Object).IsAssignableFrom(FieldType);
		}

		private static bool IsNestedObject(Type FieldType)
		{
			if (!FieldType.IsClass || typeof(Delegate).IsAssignableFrom(FieldType))
			{
				if (FieldType.IsInterface)
				{
					return !FieldType.IsValueType;
				}
				return false;
			}
			return true;
		}

		private static void SetFields(Type tipo, object source, object target, bool clonarUnityObjects, bool clonarValores)
		{
			if (source == null || target == null)
			{
				return;
			}
			FieldInfo[] fields = tipo.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				Type fieldType = fieldInfo.FieldType;
				bool flag = fieldType.IsDefined(typeof(SerializeField)) || fieldType.IsDefined(typeof(SerializableAttribute));
				if ((!fieldType.IsPublic && !flag) || fieldType.IsDefined(typeof(NonSerializedAttribute)))
				{
					continue;
				}
				if (fieldType.IsGenericType && typeof(IList).IsAssignableFrom(fieldType))
				{
					Type type = fieldType.GetGenericArguments().FirstOrDefault();
					if (type == null || IsValue(type))
					{
						if (clonarValores)
						{
							object value = fieldInfo.GetValue(source);
							fieldInfo.SetValue(target, value);
						}
					}
					else if (IsUnityObject(type))
					{
						if (!clonarUnityObjects || !(fieldInfo.GetValue(source) is IList list))
						{
							continue;
						}
						IList list2 = Activator.CreateInstance(fieldType) as IList;
						for (int j = 0; j < list.Count; j++)
						{
							UnityEngine.Object obj = list[j] as UnityEngine.Object;
							if (!(obj == null))
							{
								UnityEngine.Object value2 = UnityEngine.Object.Instantiate(obj);
								list2.Add(value2);
							}
						}
						fieldInfo.SetValue(target, list2);
					}
					else if (IsNestedObject(type) && clonarValores)
					{
						UnityEngine.Debug.LogError("aun no es compatible con lista de clases");
					}
				}
				else if (IsValue(fieldType))
				{
					if (clonarValores)
					{
						object value3 = fieldInfo.GetValue(source);
						fieldInfo.SetValue(target, value3);
					}
				}
				else if (IsUnityObject(fieldType))
				{
					if (clonarUnityObjects)
					{
						UnityEngine.Object obj2 = fieldInfo.GetValue(source) as UnityEngine.Object;
						if (!(obj2 == null))
						{
							UnityEngine.Object value4 = UnityEngine.Object.Instantiate(obj2);
							fieldInfo.SetValue(target, value4);
						}
					}
				}
				else if (IsNestedObject(fieldType))
				{
					object value5 = fieldInfo.GetValue(source);
					object value6 = fieldInfo.GetValue(target);
					SetFields(fieldType, value5, value6, clonarUnityObjects, clonarValores);
				}
			}
		}
	}
}
