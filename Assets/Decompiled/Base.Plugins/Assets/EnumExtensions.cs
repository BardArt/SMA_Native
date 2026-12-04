using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets
{
	public static class EnumExtensions
	{
		private static Dictionary<Type, Array> m_values = new Dictionary<Type, Array>();

		private static Dictionary<Type, Array> m_valuesClean = new Dictionary<Type, Array>();

		private static Dictionary<Type, string[]> m_valuesNombres = new Dictionary<Type, string[]>();

		private static Dictionary<Type, int[]> m_valuesInt = new Dictionary<Type, int[]>();

		private static Dictionary<Type, IReadOnlyCollection<int>> m_valuesIntSet = new Dictionary<Type, IReadOnlyCollection<int>>();

		private static Dictionary<Type, int> m_maxValues = new Dictionary<Type, int>();

		private static Dictionary<Type, int> m_minValues = new Dictionary<Type, int>();

		private static Dictionary<Type, int> m_allValues = new Dictionary<Type, int>();

		public static int GetSetBitCount(long lValue)
		{
			int num = 0;
			while (lValue != 0L)
			{
				lValue &= lValue - 1;
				num++;
			}
			return num;
		}

		[Obsolete("extremadamente costoso", true)]
		public static bool HasFlag(this Enum variable, Enum value)
		{
			Debug.LogWarning("este methodo es cara, crear uno para este tipo de enum especifico");
			try
			{
				if (variable.GetType() != value.GetType())
				{
					throw new ArgumentException("The checked flag is not from the same type as the checked variable.");
				}
				if (Convert.ToInt64(variable) < 0)
				{
					return true;
				}
				ulong num = Convert.ToUInt64(value);
				if (num == 0L)
				{
					return false;
				}
				return (Convert.ToUInt64(variable) & num) == num;
			}
			catch (Exception ex)
			{
				Debug.Log("exepcion ahead: uno de estos dos valoes no es un UInt64 valido: " + Convert.ToInt64(value) + " o " + Convert.ToInt64(variable));
				throw ex;
			}
		}

		[Obsolete("", true)]
		public static Array GetEnumValores(this Type enumType)
		{
			throw new NotSupportedException();
		}

		private static Array GetEnumArrayClean(this Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			if (m_valuesClean.TryGetValue(enumType, out var value) && value != null)
			{
				return value;
			}
			if (value == null)
			{
				m_valuesClean.Remove(enumType);
			}
			value = (from int x in Enum.GetValues(enumType)
				where x > 0
				orderby x
				select Enum.ToObject(enumType, x)).ToArray();
			m_valuesClean.Add(enumType, value);
			return value;
		}

		private static Array GetEnumArray(this Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			if (m_values.TryGetValue(enumType, out var value) && value != null)
			{
				return value;
			}
			if (value == null)
			{
				m_values.Remove(enumType);
			}
			value = (from int x in Enum.GetValues(enumType)
				orderby x
				select Enum.ToObject(enumType, x)).ToArray();
			m_values.Add(enumType, value);
			return value;
		}

		public static ICollection GetEnumValoresObject(this Type enumType)
		{
			return enumType.GetEnumArray();
		}

		public static ICollection GetEnumValoresLimpiosObject(this Type enumType)
		{
			return enumType.GetEnumArrayClean();
		}

		public static IReadOnlyCollection<int> GetEnumValoresIntSet(this Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			if (m_valuesIntSet.TryGetValue(enumType, out var value) && value != null)
			{
				return value;
			}
			if (value == null)
			{
				m_valuesIntSet.Remove(enumType);
			}
			value = new HashSet<int>(enumType.GetEnumValoresInt());
			m_valuesIntSet.Add(enumType, value);
			return value;
		}

		public static IReadOnlyList<int> GetEnumValoresInt(this Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			if (m_valuesInt.TryGetValue(enumType, out var value) && value != null)
			{
				return value;
			}
			if (value == null)
			{
				m_valuesInt.Remove(enumType);
			}
			value = (from int x in Enum.GetValues(enumType)
				orderby x
				select x).ToArray();
			m_valuesInt.Add(enumType, value);
			return value;
		}

		public static IReadOnlyList<string> GetEnumValoresNombres(this Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			if (m_valuesNombres.TryGetValue(enumType, out var value) && value != null)
			{
				return value;
			}
			if (value == null)
			{
				m_valuesNombres.Remove(enumType);
			}
			value = Enum.GetNames(enumType);
			m_valuesNombres.Add(enumType, value);
			return value;
		}

		public static int GetEnumCount(this Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			return enumType.GetEnumArray().Length;
		}

		public static int GetEnumRandomValue(this Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			int minInclusive = enumType.MinEnumValue();
			int num = enumType.MaxEnumValue();
			return UnityEngine.Random.Range(minInclusive, num + 1);
		}

		public static int GetEnumRandomIndex(this Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			Array enumArray = enumType.GetEnumArray();
			return UnityEngine.Random.Range(0, enumArray.Length);
		}

		public static int GetEnumRandomIndexIgnorandoPrimero(this Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			Array enumArray = enumType.GetEnumArray();
			return UnityEngine.Random.Range(1, enumArray.Length);
		}

		public static object GetEnumRandom(this Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			Array enumArray = enumType.GetEnumArray();
			int enumRandomIndex = enumType.GetEnumRandomIndex();
			return enumArray.GetValue(enumRandomIndex);
		}

		public static object GetEnumRandomIgnoranzoPrimero(this Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			Array enumArray = enumType.GetEnumArray();
			int enumRandomIndexIgnorandoPrimero = enumType.GetEnumRandomIndexIgnorandoPrimero();
			return enumArray.GetValue(enumRandomIndexIgnorandoPrimero);
		}

		public static int MinEnumValue(this Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			if (m_minValues.TryGetValue(enumType, out var value))
			{
				return value;
			}
			value = enumType.GetEnumValoresInt().Min();
			m_minValues.Add(enumType, value);
			return value;
		}

		public static int MaxEnumValue(this Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			if (m_maxValues.TryGetValue(enumType, out var value))
			{
				return value;
			}
			value = enumType.GetEnumValoresInt().Max();
			m_maxValues.Add(enumType, value);
			return value;
		}

		public static int AllEnumFlagsValue(this Type enumType)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			if (m_allValues.TryGetValue(enumType, out var value))
			{
				return value;
			}
			value = 0;
			IReadOnlyList<int> enumValoresInt = enumType.GetEnumValoresInt();
			for (int i = 0; i < enumValoresInt.Count; i++)
			{
				value |= Convert.ToInt32(enumValoresInt[i]);
			}
			m_allValues.Add(enumType, value);
			return value;
		}

		public static int InvertEnumValue(this Type enumType, int flags)
		{
			if (!enumType.IsEnum)
			{
				throw new InvalidOperationException();
			}
			return enumType.AllEnumFlagsValue() & ~flags;
		}

		public static int MaxEnumValue(this Enum variable)
		{
			Debug.LogWarning("este methodo es cara, crear uno para este tipo de enum especifico");
			return variable.GetType().MaxEnumValue();
		}

		public static float Modificador<T_enum>(this int variable)
		{
			float num = typeof(T_enum).MaxEnumValue();
			return (float)variable / num;
		}

		public static float Porcentaje<T_enum>(this int variable)
		{
			return variable.Modificador<T_enum>() * 100f;
		}

		public static TEnum ToEnum<TEnum>(this string strEnumValue, TEnum defaultValue) where TEnum : struct
		{
			if (string.IsNullOrEmpty(strEnumValue))
			{
				return defaultValue;
			}
			if (strEnumValue.Contains('"'))
			{
				strEnumValue = strEnumValue.Replace("\"", "");
			}
			if (Enum.TryParse<TEnum>(strEnumValue, out var result))
			{
				return result;
			}
			return defaultValue;
		}
	}
}
