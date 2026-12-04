using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class DiccionarioDeNombresDeAlteradores<TDic> : DiccionarioDeStrings<TDic> where TDic : DiccionarioDeNombresDeAlteradores<TDic>, new()
	{
		public delegate bool CustomParHandler(string alteradorNombre, out string alteradorNombrePar);

		protected static CustomParHandler customParHandler;

		private static string FindParDe(string n)
		{
			string value = n.Remove(n.Length - 2);
			string[] array = DiccionarioDeStrings<TDic>.nombres;
			foreach (string text in array)
			{
				if (text.StartsWith(value) && n != text && n.Length == text.Length)
				{
					return text;
				}
			}
			return null;
		}

		public static string ParDe(string alteradorNombre)
		{
			string[] array = DiccionarioDeStrings<TDic>.nombres;
			if (DiccionarioDeStrings<TDic>.instance.m_ParDe == null || DiccionarioDeStrings<TDic>.instance.m_ParDe.Count == 0 || DiccionarioDeStrings<TDic>.instance.m_ParDe.Count != array.Length)
			{
				if (DiccionarioDeStrings<TDic>.instance.m_ParDe == null)
				{
					DiccionarioDeStrings<TDic>.instance.m_ParDe = new Dictionary<string, string>();
				}
				if (customParHandler != null)
				{
					Debug.Log(typeof(TDic)?.ToString() + " Implementing custom Par Getter");
				}
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (customParHandler != null && customParHandler(text, out var alteradorNombrePar))
					{
						if (!string.IsNullOrEmpty(alteradorNombrePar))
						{
							DiccionarioDeStrings<TDic>.instance.m_ParDe.Add(text, alteradorNombrePar);
						}
					}
					else if (text.EndsWith("_R", StringComparison.InvariantCultureIgnoreCase) || text.EndsWith("_L", StringComparison.InvariantCultureIgnoreCase))
					{
						string value = FindParDe(text);
						if (string.IsNullOrEmpty(value))
						{
							Debug.LogError("No se encontro par de " + text + ". corregir los nombres.");
						}
						else
						{
							DiccionarioDeStrings<TDic>.instance.m_ParDe.Add(text, value);
						}
					}
					else
					{
						DiccionarioDeStrings<TDic>.instance.m_ParDe.Add(text, null);
					}
				}
			}
			if (DiccionarioDeStrings<TDic>.instance.m_ParDe.TryGetValue(alteradorNombre, out var value2))
			{
				return value2;
			}
			return null;
		}
	}
}
