using System;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;

namespace InputIcons
{
	public class TMP_InputStyleHack
	{
		public struct StyleStruct
		{
			public string name;

			public string openingTag;

			public string closingTag;

			public StyleStruct(string name, string openingTag, string closingTag)
			{
				this.name = name;
				this.openingTag = openingTag;
				this.closingTag = closingTag;
			}
		}

		private static MethodInfo m_minfoTMPStyleSheet_LoadStyleDictionaryInternal = typeof(TMP_StyleSheet).GetMethod("LoadStyleDictionaryInternal", BindingFlags.Instance | BindingFlags.NonPublic);

		private static FieldInfo m_finfoTMPStyleSheet_m_StyleList = typeof(TMP_StyleSheet).GetField("m_StyleList", BindingFlags.Instance | BindingFlags.NonPublic);

		private static FieldInfo m_finfoTMPStyle_m_OpeningDefinition = typeof(TMP_Style).GetField("m_OpeningDefinition", BindingFlags.Instance | BindingFlags.NonPublic);

		private static FieldInfo m_finfoTMPStyle_m_ClosingDefinition = typeof(TMP_Style).GetField("m_ClosingDefinition", BindingFlags.Instance | BindingFlags.NonPublic);

		public static void AddOrReplaceStyle(string styleName, string openingTag, string closingTag)
		{
			CreateStyles(new List<StyleStruct>
			{
				new StyleStruct(styleName, openingTag, closingTag)
			});
		}

		public static void PrepareCreateStyles(List<StyleStruct> entries)
		{
			List<TMP_Style> defaultStyleList = GetDefaultStyleList();
			for (int i = 0; i < entries.Count; i++)
			{
				defaultStyleList.Add(null);
			}
			SelectDefaultStyleSheetInHierarchy();
		}

		public static void UpdateStyles(List<StyleStruct> entries)
		{
			List<TMP_Style> defaultStyleList = GetDefaultStyleList();
			for (int i = 0; i < entries.Count; i++)
			{
				int num = 0;
				for (int j = 0; j < defaultStyleList.Count; j++)
				{
					if (defaultStyleList[j] != null && defaultStyleList[j].name == entries[i].name)
					{
						defaultStyleList[j].name = entries[i].name;
						m_finfoTMPStyle_m_OpeningDefinition.SetValue(defaultStyleList[j], entries[i].openingTag);
						m_finfoTMPStyle_m_ClosingDefinition.SetValue(defaultStyleList[j], entries[i].closingTag);
						defaultStyleList[j].RefreshStyle();
						num++;
					}
				}
			}
			try
			{
				TMP_Settings.GetStyleSheet().RefreshStyles();
			}
			catch (Exception)
			{
			}
		}

		public static int CreateStyles(List<StyleStruct> entries)
		{
			List<TMP_Style> defaultStyleList = GetDefaultStyleList();
			int num = 0;
			for (int i = 0; i < entries.Count; i++)
			{
				for (int j = 0; j < defaultStyleList.Count; j++)
				{
					if (defaultStyleList[j].name == "" || defaultStyleList[j].name == entries[i].name)
					{
						defaultStyleList[j].name = entries[i].name;
						m_finfoTMPStyle_m_OpeningDefinition.SetValue(defaultStyleList[j], entries[i].openingTag);
						m_finfoTMPStyle_m_ClosingDefinition.SetValue(defaultStyleList[j], entries[i].closingTag);
						defaultStyleList[j].RefreshStyle();
						num++;
						break;
					}
				}
			}
			try
			{
				TMP_Settings.GetStyleSheet().RefreshStyles();
			}
			catch (Exception)
			{
			}
			SelectDefaultStyleSheetInHierarchy();
			return num;
		}

		public static void RemoveEmptyEntriesInStyleSheet()
		{
			List<TMP_Style> defaultStyleList = GetDefaultStyleList();
			for (int i = 0; i < defaultStyleList.Count; i++)
			{
				if (defaultStyleList[i] == null)
				{
					defaultStyleList.RemoveAt(i);
					i--;
				}
				else if (defaultStyleList[i].name == "")
				{
					defaultStyleList.RemoveAt(i);
					i--;
				}
			}
		}

		public static void RemoveAllEntries()
		{
			typeof(TMP_StyleSheet).GetField("m_StyleList", BindingFlags.Instance | BindingFlags.NonPublic);
			List<string> allBindingNames = InputIconsManagerSO.Instance.GetAllBindingNames();
			List<TMP_Style> defaultStyleList = GetDefaultStyleList();
			for (int num = defaultStyleList.Count - 1; num >= 0; num--)
			{
				if (allBindingNames.Contains(defaultStyleList[num].name))
				{
					defaultStyleList.RemoveAt(num);
				}
			}
			TMP_Settings.GetStyleSheet().RefreshStyles();
			SelectDefaultStyleSheetInHierarchy();
		}

		private static List<TMP_Style> GetDefaultStyleList()
		{
			List<TMP_Style> result = new List<TMP_Style>();
			try
			{
				result = (List<TMP_Style>)m_finfoTMPStyleSheet_m_StyleList.GetValue(TMP_Settings.GetStyleSheet());
			}
			catch (Exception ex)
			{
				Debug.LogError("Input Icons Error: Default style sheet not found. Please import TMP Essentials.If you already have, deleting the style sheet and re-importing the TMP Essentials can solve the issue. Upgrading to Unity 6 might require you to replace the old style sheet. See documentation for more information.\nError Message: " + ex.Message);
			}
			return result;
		}

		private static void SelectDefaultStyleSheetInHierarchy()
		{
		}
	}
}
