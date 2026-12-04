using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public static class InterpretacionHelper
	{
		public delegate int PropGetter<T>(ref T instance) where T : struct;

		public delegate void PropSetter<T>(ref T instance, int value) where T : struct;

		public static void InitProperties<T>(Dictionary<string, (PropertyInfo, PropGetter<T>)> getters, Dictionary<string, (PropertyInfo, PropSetter<T>)> setters, string sufijo) where T : struct
		{
			getters.Clear();
			setters.Clear();
			PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);
			Dictionary<string, PropertyInfo> dictionary = properties.ToDictionary((PropertyInfo p) => p.Name);
			PropertyInfo[] array = properties;
			foreach (PropertyInfo propertyInfo in array)
			{
				if (!(propertyInfo.PropertyType != typeof(int)))
				{
					PropertyInfo propertyInfo2;
					try
					{
						propertyInfo2 = dictionary[propertyInfo.Name.Replace(sufijo, "")];
					}
					catch (Exception)
					{
						throw;
					}
					MethodInfo getMethod = propertyInfo.GetGetMethod(nonPublic: true);
					MethodInfo setMethod = propertyInfo.GetSetMethod(nonPublic: true);
					PropGetter<T> item;
					try
					{
						item = (PropGetter<T>)Delegate.CreateDelegate(typeof(PropGetter<T>), getMethod);
					}
					catch (Exception)
					{
						throw;
					}
					PropSetter<T> item2;
					try
					{
						item2 = (PropSetter<T>)Delegate.CreateDelegate(typeof(PropSetter<T>), setMethod);
					}
					catch (Exception)
					{
						throw;
					}
					getters.Add(propertyInfo2.Name, (propertyInfo2, item));
					setters.Add(propertyInfo2.Name, (propertyInfo2, item2));
				}
			}
		}

		public static void InitDisplays<T>(Dictionary<string, Dictionary<string, string>> displaysLocalizados)
		{
			displaysLocalizados.Clear();
			PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);
			foreach (PropertyInfo propertyInfo in properties)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				displaysLocalizados.Add(propertyInfo.Name, dictionary);
				InitLocal<T>(propertyInfo, dictionary);
			}
		}

		private static void InitLocal<T>(PropertyInfo field, Dictionary<string, string> dicc)
		{
			IEnumerable<TextoLocalizadoAttribute> enumerable;
			try
			{
				enumerable = field.GetCustomAttributes(inherit: false).OfType<TextoLocalizadoAttribute>();
			}
			catch (Exception)
			{
				throw;
			}
			foreach (TextoLocalizadoAttribute item in enumerable)
			{
				if (!dicc.ContainsKey(item.localizationID))
				{
					dicc.Add(item.localizationID, item.text);
				}
			}
		}
	}
}
