using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Assets
{
	public static class StringExt
	{
		private static Dictionary<string, string> m_MemoryEater_FirstLetterToUpperCaseOthersToLower = new Dictionary<string, string>();

		private static Dictionary<string, string> m_MemoryEater_FirstLetterToUpperCase = new Dictionary<string, string>();

		private static Dictionary<string, string> m_MemoryEater_FirstLetterToLowerCase = new Dictionary<string, string>();

		private static Dictionary<string, string> m_MemoryEater_WhitSpaceBeforeUpperCase = new Dictionary<string, string>();

		private static StringBuilder m_tempBuilder = new StringBuilder();

		private static List<string> TEmp_Filtrado = new List<string>();

		public static string RemoveContextMarkers(this string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			return Regex.Replace(text, "«[^»]*»", "").Trim();
		}

		public static string CreatePrefix(this string text, int maxLength = 10)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				return "";
			}
			text = text.Normalize(NormalizationForm.FormD);
			StringBuilder stringBuilder = new StringBuilder(maxLength);
			string text2 = text;
			foreach (char c in text2)
			{
				if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(c))
				{
					stringBuilder.Append(char.ToLowerInvariant(c));
					if (stringBuilder.Length == maxLength)
					{
						break;
					}
				}
			}
			return stringBuilder.ToString();
		}

		public static uint ToHash(this string text)
		{
			uint num = 2166136261u;
			foreach (char c in text)
			{
				num ^= c;
				num *= 16777619;
			}
			return num;
		}

		public static string ToHashHexa(this string text)
		{
			return text.ToHash().ToString("X8");
		}

		public static bool ContainsAll(this string texto, params string[] palabras)
		{
			return palabras.All((string p) => texto.Contains(p, StringComparison.OrdinalIgnoreCase));
		}

		public static bool ContainsAll(this string texto, string palabra)
		{
			return texto.Contains(palabra, StringComparison.OrdinalIgnoreCase);
		}

		public static bool HasPlaceholder(this string s)
		{
			return Regex.IsMatch(s, "{\\d+}");
		}

		public static string JointUniqueWords(this string s, string other)
		{
			string[] array = s.Split(' ');
			string[] array2 = other.Split(' ');
			HashSet<string> hashSet = new HashSet<string>();
			for (int i = 0; i < array.Length; i++)
			{
				hashSet.Add(array[i]);
			}
			for (int j = 0; j < array2.Length; j++)
			{
				hashSet.Add(array2[j]);
			}
			return string.Join(' ', hashSet);
		}

		public static string WhiteSpaceBeforeUpperCase(this string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				throw new ArgumentException("There is no first characters");
			}
			if (m_MemoryEater_WhitSpaceBeforeUpperCase.TryGetValue(s, out var value))
			{
				return value;
			}
			m_tempBuilder.Clear();
			foreach (char c in s)
			{
				if (char.IsUpper(c))
				{
					m_tempBuilder.Append(' ');
				}
				m_tempBuilder.Append(c);
			}
			value = m_tempBuilder.ToString();
			m_MemoryEater_WhitSpaceBeforeUpperCase.Add(s, value);
			return value;
		}

		public static string FirstLetterOrDefaultToToUpperCase(this string s)
		{
			if (string.IsNullOrWhiteSpace(s) || !char.IsLetter(s[0]))
			{
				return string.Empty;
			}
			return s.FirstLetterToUpperCase();
		}

		public static string FirstLetterToUpperCase(this string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				throw new ArgumentException("There is no first letter");
			}
			if (m_MemoryEater_FirstLetterToUpperCase.TryGetValue(s, out var value))
			{
				return value;
			}
			m_tempBuilder.Clear();
			bool flag = false;
			foreach (char c in s)
			{
				if (!flag && char.IsLetter(c))
				{
					m_tempBuilder.Append(char.ToUpper(c));
					flag = true;
				}
				else
				{
					m_tempBuilder.Append(c);
				}
			}
			value = m_tempBuilder.ToString();
			m_MemoryEater_FirstLetterToUpperCase.Add(s, value);
			return value;
		}

		public static string FirstLetterToLowerCase(this string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				throw new ArgumentException("There is no first letter");
			}
			if (m_MemoryEater_FirstLetterToLowerCase.TryGetValue(s, out var value))
			{
				return value;
			}
			m_tempBuilder.Clear();
			bool flag = false;
			foreach (char c in s)
			{
				if (!flag && char.IsLetter(c))
				{
					m_tempBuilder.Append(char.ToLower(c));
					flag = true;
				}
				else
				{
					m_tempBuilder.Append(c);
				}
			}
			value = m_tempBuilder.ToString();
			m_MemoryEater_FirstLetterToLowerCase.Add(s, value);
			return value;
		}

		public static string FirstLetterOrDefaultToUpperCaseOthersToLower(this string s)
		{
			if (string.IsNullOrWhiteSpace(s) || !char.IsLetter(s[0]))
			{
				return string.Empty;
			}
			return s.FirstLetterToUpperCaseOthersToLower();
		}

		public static string FirstLetterToUpperCaseOthersToLower(this string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				throw new ArgumentException("There is no first letter");
			}
			if (m_MemoryEater_FirstLetterToUpperCaseOthersToLower.TryGetValue(s, out var value))
			{
				return value;
			}
			string text = s.Trim().ToLowerInvariant();
			if (text.Length > 0 && !char.IsLetter(text[0]))
			{
				throw new InvalidOperationException("char " + text[0] + " no es una letra");
			}
			char[] array = text.ToCharArray();
			array[0] = char.ToUpper(array[0]);
			value = new string(array);
			m_MemoryEater_FirstLetterToUpperCaseOthersToLower.Add(s, value);
			return value;
		}

		public static string FirstLetterToUpperCaseOthersToLowerNoOptimizado(this string s)
		{
			string text = s.Trim().ToLowerInvariant();
			if (text.Length > 0 && !char.IsLetter(text[0]))
			{
				throw new InvalidOperationException("char " + text[0] + " no es una letra");
			}
			char[] array = text.ToCharArray();
			array[0] = char.ToUpper(array[0]);
			return new string(array);
		}

		public static string Replace(this string str, string oldValue, string newValue, StringComparison comparisonType)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			if (str.Length == 0)
			{
				return str;
			}
			if (oldValue == null)
			{
				throw new ArgumentNullException("oldValue");
			}
			if (oldValue.Length == 0)
			{
				throw new ArgumentException("String cannot be of zero length.");
			}
			StringBuilder stringBuilder = new StringBuilder(str.Length);
			bool flag = string.IsNullOrEmpty(newValue);
			int num = 0;
			int num2;
			while ((num2 = str.IndexOf(oldValue, num, comparisonType)) != -1)
			{
				int num3 = num2 - num;
				if (num3 != 0)
				{
					stringBuilder.Append(str, num, num3);
				}
				if (!flag)
				{
					stringBuilder.Append(newValue);
				}
				num = num2 + oldValue.Length;
				if (num == str.Length)
				{
					return stringBuilder.ToString();
				}
			}
			int count = str.Length - num;
			stringBuilder.Append(str, num, count);
			return stringBuilder.ToString();
		}

		public static string[] Filtrar(this IList<string> sourceCompleto, string buscando, string insent = null)
		{
			if (buscando == null)
			{
				buscando = string.Empty;
			}
			if (string.IsNullOrWhiteSpace(buscando))
			{
				return sourceCompleto.ToArray();
			}
			try
			{
				if (insent != null)
				{
					TEmp_Filtrado.Add(insent);
				}
				foreach (string item in sourceCompleto)
				{
					if (item.IndexOf(buscando, StringComparison.InvariantCultureIgnoreCase) >= 0)
					{
						TEmp_Filtrado.Add(item);
					}
				}
				return TEmp_Filtrado.ToArray();
			}
			finally
			{
				TEmp_Filtrado.Clear();
			}
		}

		public static void FiltrarInPlace<T>(this IList<T> sourceCompleto, Func<T, string> selector, string buscando)
		{
			if (buscando == null)
			{
				buscando = string.Empty;
			}
			if (string.IsNullOrWhiteSpace(buscando))
			{
				return;
			}
			for (int num = sourceCompleto.Count - 1; num >= 0; num--)
			{
				T arg = sourceCompleto[num];
				if (selector(arg).IndexOf(buscando, StringComparison.InvariantCultureIgnoreCase) == -1)
				{
					sourceCompleto.RemoveAt(num);
				}
			}
		}

		public static void Filtrar<T>(this IList<T> sourceCompleto, Func<T, string> selector, string buscando, IList<T> resultado, Predicate<T> customFiltro = null)
		{
			if (buscando == null)
			{
				buscando = string.Empty;
			}
			resultado.Clear();
			bool flag = !string.IsNullOrWhiteSpace(buscando);
			bool flag2 = customFiltro != null;
			for (int i = 0; i < sourceCompleto.Count; i++)
			{
				T val = sourceCompleto[i];
				string text = selector(val);
				if ((!flag || text.IndexOf(buscando, StringComparison.InvariantCultureIgnoreCase) >= 0) && (!flag2 || customFiltro(val)))
				{
					resultado.Add(val);
				}
			}
		}

		public static void Filtrar<T>(this IEnumerable<T> sourceCompleto, Func<T, string> selector, string buscando, IList<T> resultado, Predicate<T> customFiltro = null)
		{
			if (buscando == null)
			{
				buscando = string.Empty;
			}
			resultado.Clear();
			bool flag = !string.IsNullOrWhiteSpace(buscando);
			bool flag2 = customFiltro != null;
			foreach (T item in sourceCompleto)
			{
				string text = selector(item);
				if ((!flag || text.IndexOf(buscando, StringComparison.InvariantCultureIgnoreCase) >= 0) && (!flag2 || customFiltro(item)))
				{
					resultado.Add(item);
				}
			}
		}

		public static bool Filtrado(this string text, string buscando)
		{
			if (string.IsNullOrWhiteSpace(buscando))
			{
				return false;
			}
			return text.IndexOf(buscando, StringComparison.InvariantCultureIgnoreCase) < 0;
		}

		public static string RemoveSpecialCharacters(this string str)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in str)
			{
				if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '.' || c == '_')
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}
	}
}
