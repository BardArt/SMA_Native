using System;
using System.Collections.Generic;
using System.Linq;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public static class LuaListUtility
	{
		private const char Separator = '|';

		public static bool IsLuaNullOrEmpty(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				return value == "nil";
			}
			return true;
		}

		public static List<string> GetList(string variableName)
		{
			try
			{
				string asString = DialogueLua.GetVariable(variableName).AsString;
				if (IsLuaNullOrEmpty(asString))
				{
					return new List<string>();
				}
				return (from x in asString.Split('|')
					where !string.IsNullOrWhiteSpace(x)
					select x).ToList();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				return new List<string>();
			}
		}

		public static void SetList(string variableName, IEnumerable<string> values)
		{
			try
			{
				string value = string.Join('|'.ToString(), values.Where((string x) => !string.IsNullOrWhiteSpace(x)));
				DialogueLua.SetVariable(variableName, value);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		public static bool AddUnique(string variableName, string value)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					return false;
				}
				List<string> list = GetList(variableName);
				if (list.Contains(value))
				{
					return false;
				}
				list.Add(value);
				SetList(variableName, list);
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				return false;
			}
		}

		public static bool AddUniqueWithLimit(string variableName, string value, int max)
		{
			try
			{
				List<string> list = GetList(variableName);
				if (list.Count >= max)
				{
					return false;
				}
				if (list.Contains(value))
				{
					return false;
				}
				list.Add(value);
				SetList(variableName, list);
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				return false;
			}
		}

		public static bool Contains(string variableName, string value)
		{
			return GetList(variableName).Contains(value);
		}

		public static bool CanAdd(string variableName, string value, int max)
		{
			List<string> list = GetList(variableName);
			if (list.Count < max)
			{
				return !list.Contains(value);
			}
			return false;
		}

		public static bool Remove(string variableName, string value)
		{
			try
			{
				List<string> list = GetList(variableName);
				bool num = list.Remove(value);
				if (num)
				{
					SetList(variableName, list);
				}
				return num;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				return false;
			}
		}

		public static void Clear(string variableName)
		{
			try
			{
				DialogueLua.SetVariable(variableName, string.Empty);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		public static int Count(string variableName)
		{
			return GetList(variableName).Count;
		}
	}
}
