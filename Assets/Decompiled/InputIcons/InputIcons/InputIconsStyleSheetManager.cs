using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace InputIcons
{
	public class InputIconsStyleSheetManager
	{
		private readonly InputIconsSpriteTagGenerator spriteTagGenerator;

		public InputIconsStyleSheetManager(InputIconsSpriteTagGenerator spriteTagGenerator = null)
		{
			this.spriteTagGenerator = spriteTagGenerator ?? new InputIconsSpriteTagGenerator();
		}

		public void OverrideStylesInStyleSheetDeviceSpecific(bool gamepadStyles)
		{
			TMP_InputStyleHack.UpdateStyles(GetStyleUpdatesDeviceSpecific(gamepadStyles));
		}

		public List<TMP_InputStyleHack.StyleStruct> GetStyleUpdatesDeviceSpecific(bool gamepadStyles)
		{
			List<TMP_InputStyleHack.StyleStruct> list = new List<TMP_InputStyleHack.StyleStruct>();
			string openingTag = InputIconsManagerSO.Instance.openingTag;
			string closingTag = InputIconsManagerSO.Instance.closingTag;
			List<InputIconsUtility.InputStyleData> list2 = (gamepadStyles ? InputIconsManagerSO.Instance.inputStyleGamepadDataList : InputIconsManagerSO.Instance.inputStyleKeyboardDataList);
			for (int i = 0; i < list2.Count; i++)
			{
				if (list2[i] != null)
				{
					string customStyleTag = InputIconsManagerSO.Instance.GetCustomStyleTag(list2[i]);
					customStyleTag = openingTag + customStyleTag + closingTag;
					list.Add(new TMP_InputStyleHack.StyleStruct(list2[i].bindingName, customStyleTag, ""));
					if (InputIconsManagerSO.Instance.isUsingFonts)
					{
						customStyleTag = spriteTagGenerator.GetFontTagDeviceSpecific(gamepadStyles);
						customStyleTag = ((!InputIconsManagerSO.Instance.showAllInputOptionsInStyles) ? (customStyleTag + list2[i].fontCode_singleInput) : (customStyleTag + list2[i].fontCode));
						string text = "</font>";
						list.Add(new TMP_InputStyleHack.StyleStruct("Font/" + list2[i].bindingName, customStyleTag + text, ""));
					}
				}
			}
			return list;
		}

		public void RefreshAllTMProUGUIObjects()
		{
			if (InputIconsManagerSO.Instance.textUpdateOptions == InputIconsManagerSO.TextUpdateOptions.SearchAndUpdate)
			{
				RefreshAllTMProObjectsInScene();
			}
			else if (InputIconsManagerSO.Instance.textUpdateOptions == InputIconsManagerSO.TextUpdateOptions.ViaInputIconsTextComponents)
			{
				RefreshInputIconsTextComponents();
			}
		}

		private void RefreshAllTMProObjectsInScene()
		{
			for (int i = 0; i < SceneManager.sceneCount; i++)
			{
				Scene sceneAt = SceneManager.GetSceneAt(i);
				if (sceneAt.isLoaded)
				{
					GameObject[] rootGameObjects = sceneAt.GetRootGameObjects();
					foreach (GameObject gameObject in rootGameObjects)
					{
						RefreshTMProUGUIInGameObject(gameObject);
						RefreshTMProInGameObject(gameObject);
					}
				}
			}
		}

		private void RefreshTMProUGUIInGameObject(GameObject gameObject)
		{
			TextMeshProUGUI[] componentsInChildren = gameObject.GetComponentsInChildren<TextMeshProUGUI>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].SetAllDirty();
			}
		}

		private void RefreshTMProInGameObject(GameObject gameObject)
		{
			TextMeshPro[] componentsInChildren = gameObject.GetComponentsInChildren<TextMeshPro>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].SetAllDirty();
			}
		}

		private void RefreshInputIconsTextComponents()
		{
			InputIconsManagerSO.RefreshInputIconsTexts();
		}

		public void RefreshSpecificTMProComponents(List<TextMeshProUGUI> textComponents)
		{
			foreach (TextMeshProUGUI textComponent in textComponents)
			{
				if (textComponent != null)
				{
					textComponent.SetAllDirty();
				}
			}
		}

		public void RefreshSpecificTMPro3DComponents(List<TextMeshPro> textComponents)
		{
			foreach (TextMeshPro textComponent in textComponents)
			{
				if (textComponent != null)
				{
					textComponent.SetAllDirty();
				}
			}
		}

		public List<TextMeshProUGUI> FindTMProComponentsWithInputIcons()
		{
			List<TextMeshProUGUI> list = new List<TextMeshProUGUI>();
			GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				TextMeshProUGUI[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<TextMeshProUGUI>();
				foreach (TextMeshProUGUI textMeshProUGUI in componentsInChildren)
				{
					if (ContainsInputIconTags(textMeshProUGUI.text))
					{
						list.Add(textMeshProUGUI);
					}
				}
			}
			return list;
		}

		public List<TextMeshPro> FindTMPro3DComponentsWithInputIcons()
		{
			List<TextMeshPro> list = new List<TextMeshPro>();
			GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				TextMeshPro[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<TextMeshPro>();
				foreach (TextMeshPro textMeshPro in componentsInChildren)
				{
					if (ContainsInputIconTags(textMeshPro.text))
					{
						list.Add(textMeshPro);
					}
				}
			}
			return list;
		}

		public void RemoveAllStyleSheetEntries()
		{
			TMP_InputStyleHack.RemoveAllEntries();
		}

		public int PrepareAddingInputStyles(List<InputIconsUtility.InputStyleData> inputStyles)
		{
			if (inputStyles == null || inputStyles.Count == 0)
			{
				return 0;
			}
			List<TMP_InputStyleHack.StyleStruct> list = new List<TMP_InputStyleHack.StyleStruct>();
			foreach (InputIconsUtility.InputStyleData inputStyle in inputStyles)
			{
				if (inputStyle != null)
				{
					string customStyleTag = InputIconsManagerSO.Instance.GetCustomStyleTag(inputStyle);
					string openingTag = InputIconsManagerSO.Instance.openingTag;
					string closingTag = InputIconsManagerSO.Instance.closingTag;
					list.Add(new TMP_InputStyleHack.StyleStruct(inputStyle.bindingName, openingTag + customStyleTag + closingTag, ""));
				}
			}
			return list.Count;
		}

		public int AddInputStyles(List<InputIconsUtility.InputStyleData> inputStyles)
		{
			if (inputStyles == null || inputStyles.Count == 0)
			{
				return 0;
			}
			List<TMP_InputStyleHack.StyleStruct> list = new List<TMP_InputStyleHack.StyleStruct>();
			foreach (InputIconsUtility.InputStyleData inputStyle in inputStyles)
			{
				if (inputStyle != null)
				{
					string customStyleTag = InputIconsManagerSO.Instance.GetCustomStyleTag(inputStyle);
					string openingTag = InputIconsManagerSO.Instance.openingTag;
					string closingTag = InputIconsManagerSO.Instance.closingTag;
					list.Add(new TMP_InputStyleHack.StyleStruct(inputStyle.bindingName, openingTag + customStyleTag + closingTag, ""));
					if (InputIconsManagerSO.Instance.isUsingFonts)
					{
						bool gamepadStyles = InputIconsManagerSO.IsGamepadControlScheme(inputStyle.bindingName);
						string fontTagDeviceSpecific = spriteTagGenerator.GetFontTagDeviceSpecific(gamepadStyles);
						fontTagDeviceSpecific = ((!InputIconsManagerSO.Instance.showAllInputOptionsInStyles) ? (fontTagDeviceSpecific + inputStyle.fontCode_singleInput) : (fontTagDeviceSpecific + inputStyle.fontCode));
						fontTagDeviceSpecific += "</font>";
						list.Add(new TMP_InputStyleHack.StyleStruct("Font/" + inputStyle.bindingName, fontTagDeviceSpecific, ""));
					}
				}
			}
			TMP_InputStyleHack.UpdateStyles(list);
			return list.Count;
		}

		private bool ContainsInputIconTags(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			if (text.Contains("<style=") && text.Contains("</style>"))
			{
				return true;
			}
			if (text.Contains("<sprite=") && text.Contains("name="))
			{
				return true;
			}
			if (text.Contains("<font=") && text.Contains("InputIcons"))
			{
				return true;
			}
			if (text.Contains(InputIconsManagerSO.TEXT_TAG_VALUE))
			{
				return true;
			}
			return false;
		}

		public List<string> GetStyleNamesFromText(string text)
		{
			List<string> list = new List<string>();
			if (string.IsNullOrEmpty(text))
			{
				return list;
			}
			foreach (Match item in Regex.Matches(text, "<style=([^>]*)>"))
			{
				if (item.Groups.Count > 1)
				{
					string value = item.Groups[1].Value;
					if (!list.Contains(value))
					{
						list.Add(value);
					}
				}
			}
			return list;
		}

		public void RefreshOnlyDirtyComponents()
		{
			List<TextMeshProUGUI> textComponents = FindTMProComponentsWithInputIcons();
			RefreshSpecificTMProComponents(textComponents);
			List<TextMeshPro> textComponents2 = FindTMPro3DComponentsWithInputIcons();
			RefreshSpecificTMPro3DComponents(textComponents2);
		}

		public void RefreshComponentsInScene(Scene scene)
		{
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				RefreshTMProUGUIInGameObject(gameObject);
				RefreshTMProInGameObject(gameObject);
			}
		}

		public Dictionary<string, int> GetTextComponentStatistics()
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			GameObject[] array = rootGameObjects;
			foreach (GameObject obj in array)
			{
				TextMeshProUGUI[] componentsInChildren = obj.GetComponentsInChildren<TextMeshProUGUI>();
				TextMeshPro[] componentsInChildren2 = obj.GetComponentsInChildren<TextMeshPro>();
				num += componentsInChildren.Length;
				num2 += componentsInChildren2.Length;
				TextMeshProUGUI[] array2 = componentsInChildren;
				foreach (TextMeshProUGUI textMeshProUGUI in array2)
				{
					if (ContainsInputIconTags(textMeshProUGUI.text))
					{
						num3++;
					}
				}
				TextMeshPro[] array3 = componentsInChildren2;
				foreach (TextMeshPro textMeshPro in array3)
				{
					if (ContainsInputIconTags(textMeshPro.text))
					{
						num3++;
					}
				}
			}
			dictionary["TotalTMProUGUI"] = num;
			dictionary["TotalTMPro3D"] = num2;
			dictionary["WithInputIcons"] = num3;
			dictionary["Total"] = num + num2;
			return dictionary;
		}

		public void LogComponentStatistics()
		{
			Dictionary<string, int> textComponentStatistics = GetTextComponentStatistics();
			InputIconsLogger.Log("TextMeshPro Component Statistics:");
			InputIconsLogger.Log(string.Format("  Total UGUI Components: {0}", textComponentStatistics["TotalTMProUGUI"]));
			InputIconsLogger.Log(string.Format("  Total 3D Components: {0}", textComponentStatistics["TotalTMPro3D"]));
			InputIconsLogger.Log(string.Format("  Components with Input Icons: {0}", textComponentStatistics["WithInputIcons"]));
			InputIconsLogger.Log(string.Format("  Total Components: {0}", textComponentStatistics["Total"]));
		}

		public bool ValidateDependencies()
		{
			if (spriteTagGenerator == null)
			{
				InputIconsLogger.LogError("InputIconsStyleSheetManager: spriteTagGenerator is null");
				return false;
			}
			return true;
		}
	}
}
