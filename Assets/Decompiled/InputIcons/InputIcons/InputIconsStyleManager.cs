using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace InputIcons
{
	internal class InputIconsStyleManager
	{
		private readonly InputIconsManagerSO settings;

		private string lastKeyboardLayout = "";

		private InputIconSetBasicSO lastGamepadIconSet;

		public event Action OnStylesPrepared;

		public event Action OnStylesAddedToStyleSheet;

		public event Action OnBeforeStyleSheetUpdated;

		public event Action OnStyleSheetsUpdated;

		public InputIconsStyleManager(InputIconsManagerSO settings)
		{
			this.settings = settings;
		}

		public void Initialize()
		{
		}

		public void Cleanup()
		{
		}

		public void CreateInputStyleData(bool updateStyleSheet = true)
		{
			if (InputIconSetConfiguratorSO.Instance == null)
			{
				InputIconsLogger.LogWarning("InputIconSetConfigurator Instance was null, please try again.");
				return;
			}
			CreateKeyboardInputStyleData(InputIconSetConfiguratorSO.Instance.keyboardIconSet.iconSetName);
			settings.inputStyleKeyboardDataList = GetCleanedUpStyleList(settings.inputStyleKeyboardDataList);
			InputIconSetBasicSO currentIconSet = InputIconSetConfiguratorSO.GetCurrentIconSet();
			InputIconSetBasicSO inputIconSetBasicSO = lastGamepadIconSet;
			if (currentIconSet != null && currentIconSet.GetType() == typeof(InputIconSetGamepadSO))
			{
				inputIconSetBasicSO = currentIconSet;
			}
			if (inputIconSetBasicSO == null)
			{
				inputIconSetBasicSO = InputIconSetConfiguratorSO.Instance.fallbackGamepadIconSet;
			}
			CreateGamepadInputStyleData(inputIconSetBasicSO.iconSetName);
			settings.inputStyleGamepadDataList = GetCleanedUpStyleList(settings.inputStyleGamepadDataList);
			if (updateStyleSheet)
			{
				UpdateTMProStyleSheetWithUsedPlayerInputs();
			}
		}

		public void UpdateInputStyleData()
		{
			InputIconSetBasicSO currentIconSet = InputIconSetConfiguratorSO.GetCurrentIconSet();
			if (currentIconSet.GetType() == typeof(InputIconSetKeyboardSO))
			{
				if (Keyboard.current == null)
				{
					CreateKeyboardInputStyleData(currentIconSet.iconSetName);
					settings.inputStyleKeyboardDataList = GetCleanedUpStyleList(settings.inputStyleKeyboardDataList);
				}
				else if (Keyboard.current.keyboardLayout != lastKeyboardLayout)
				{
					CreateKeyboardInputStyleData(currentIconSet.iconSetName);
					settings.inputStyleKeyboardDataList = GetCleanedUpStyleList(settings.inputStyleKeyboardDataList);
				}
			}
			if (currentIconSet.GetType() == typeof(InputIconSetGamepadSO) && currentIconSet != lastGamepadIconSet)
			{
				CreateGamepadInputStyleData(currentIconSet.iconSetName);
				settings.inputStyleGamepadDataList = GetCleanedUpStyleList(settings.inputStyleGamepadDataList);
			}
			this.OnBeforeStyleSheetUpdated?.Invoke();
			UpdateTMProStyleSheetWithUsedPlayerInputs();
		}

		public void ForceUpdateStyleData()
		{
			InputIconSetBasicSO keyboardIconSet = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
			CreateKeyboardInputStyleData(keyboardIconSet.iconSetName);
			settings.inputStyleKeyboardDataList = GetCleanedUpStyleList(settings.inputStyleKeyboardDataList);
			InputIconSetBasicSO lastUsedGamepadIconSet = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
			CreateGamepadInputStyleData(lastUsedGamepadIconSet.iconSetName);
			settings.inputStyleGamepadDataList = GetCleanedUpStyleList(settings.inputStyleGamepadDataList);
		}

		public void ClearStyleLists()
		{
			settings.inputStyleKeyboardDataList.Clear();
			settings.inputStyleGamepadDataList.Clear();
		}

		public void CreateKeyboardInputStyleData(string deviceDisplayName)
		{
			if (Keyboard.current != null)
			{
				lastKeyboardLayout = Keyboard.current.keyboardLayout;
			}
			settings.inputStyleKeyboardDataList = new List<InputIconsUtility.InputStyleData>();
			for (int i = 0; i < settings.controlSchemeNames_Keyboard.Count; i++)
			{
				settings.inputStyleKeyboardDataList.AddRange(InputIconsUtility.CreateInputStyleData(settings.usedActionAssets, settings.controlSchemeNames_Keyboard[i], deviceDisplayName));
			}
		}

		public void CreateGamepadInputStyleData(string deviceDisplayName)
		{
			lastGamepadIconSet = InputIconSetConfiguratorSO.GetIconSet(deviceDisplayName);
			settings.inputStyleGamepadDataList = new List<InputIconsUtility.InputStyleData>();
			for (int i = 0; i < settings.controlSchemeNames_Gamepad.Count; i++)
			{
				settings.inputStyleGamepadDataList.AddRange(InputIconsUtility.CreateInputStyleData(settings.usedActionAssets, settings.controlSchemeNames_Gamepad[i], deviceDisplayName));
			}
		}

		public InputIconsUtility.InputStyleData GetCleanedUpStyle(InputIconsUtility.InputStyleData style, int index, List<InputIconsUtility.InputStyleData> styleList)
		{
			style.inputStyleString_singleInput = style.inputStyleString;
			style.humanReadableString = style.humanReadableString.ToUpper();
			style.humanReadableString_singleInput = style.humanReadableString;
			style.fontCode_singleInput = style.fontCode;
			List<string> list = new List<string>();
			bool flag = false;
			for (int i = 0; i < styleList.Count; i++)
			{
				if (styleList[i] != style)
				{
					if (style.bindingName == styleList[i].bindingName && (style.isComposite || style.isPartOfComposite || styleList[i].isComposite || styleList[i].isPartOfComposite))
					{
						style.inputStyleString = style.inputStyleString + settings.multipleInputsDelimiter + styleList[i].inputStyleString;
						style.humanReadableString = style.humanReadableString + settings.multipleInputsDelimiter + styleList[i].humanReadableString;
						style.fontCode = style.fontCode + settings.multipleInputsDelimiter + styleList[i].fontCode;
					}
					else if (!style.isComposite && !style.isPartOfComposite && styleList[i].bindingName == style.bindingName && !list.Contains(style.bindingName))
					{
						style.inputStyleString = style.inputStyleString + settings.multipleInputsDelimiter + styleList[i].inputStyleString;
						style.humanReadableString = style.humanReadableString + settings.multipleInputsDelimiter + styleList[i].humanReadableString;
						style.fontCode = style.fontCode + settings.multipleInputsDelimiter + styleList[i].fontCode;
						flag = true;
					}
				}
			}
			if (flag)
			{
				list.Add(style.bindingName);
			}
			int num = 2;
			for (int j = 0; j < styleList.Count; j++)
			{
				if (index < j && style.bindingName == styleList[j].bindingName)
				{
					InputIconsUtility.InputStyleData inputStyleData = styleList[j];
					inputStyleData.bindingName = inputStyleData.bindingName + "/" + num;
					num++;
				}
				styleList[j].tmproReferenceText = "<style=" + styleList[j].bindingName + ">";
				styleList[j].fontReferenceText = "<style=font/" + styleList[j].bindingName + ">";
			}
			return style;
		}

		private List<InputIconsUtility.InputStyleData> GetCleanedUpStyleList(List<InputIconsUtility.InputStyleData> styleList)
		{
			for (int num = styleList.Count - 1; num >= 0; num--)
			{
				if (styleList[num].bindingName == null)
				{
					styleList.RemoveAt(num);
				}
			}
			for (int i = 0; i < styleList.Count; i++)
			{
				styleList[i] = GetCleanedUpStyle(styleList[i], i, styleList);
			}
			return styleList;
		}

		public string GetCustomStyleTag(InputIconsUtility.InputStyleData styleData)
		{
			if (settings.showAllInputOptionsInStyles)
			{
				switch (settings.displayType)
				{
				case InputIconsManagerSO.DisplayType.Sprites:
					return styleData.inputStyleString;
				case InputIconsManagerSO.DisplayType.Text:
					return styleData.humanReadableString;
				case InputIconsManagerSO.DisplayType.TextInBrackets:
					return "[" + styleData.humanReadableString + "]";
				}
			}
			else
			{
				switch (settings.displayType)
				{
				case InputIconsManagerSO.DisplayType.Sprites:
					return styleData.inputStyleString_singleInput;
				case InputIconsManagerSO.DisplayType.Text:
					return styleData.humanReadableString_singleInput;
				case InputIconsManagerSO.DisplayType.TextInBrackets:
					return "[" + styleData.humanReadableString_singleInput + "]";
				}
			}
			return "";
		}

		public InputIconsUtility.InputStyleData GetInputStyleData(string bindingName, int IdInBindings = 0)
		{
			List<InputIconsUtility.InputStyleData> list = settings.inputStyleKeyboardDataList;
			InputIconSetBasicSO currentIconSet = InputIconSetConfiguratorSO.GetCurrentIconSet();
			if (currentIconSet != null && currentIconSet.GetType() == typeof(InputIconSetGamepadSO))
			{
				list = settings.inputStyleGamepadDataList;
			}
			string text = bindingName;
			if (IdInBindings > 0)
			{
				text = text + "/" + (IdInBindings + 1);
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].bindingName == text)
				{
					return list[i];
				}
			}
			return null;
		}

		public InputIconsUtility.InputStyleData GetInputStyleDataSpecific(string bindingName, bool gamepad, int IdInBindings = 0)
		{
			List<InputIconsUtility.InputStyleData> list = ((!gamepad) ? settings.inputStyleKeyboardDataList : settings.inputStyleGamepadDataList);
			string text = bindingName;
			if (IdInBindings > 0)
			{
				text = text + "/" + (IdInBindings + 1);
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].bindingName == text)
				{
					return list[i];
				}
			}
			return null;
		}

		public List<string> GetAllBindingNames()
		{
			List<string> list = new List<string>();
			for (int i = 0; i < settings.inputStyleKeyboardDataList.Count; i++)
			{
				list.Add(settings.inputStyleKeyboardDataList[i].bindingName);
				list.Add("Font/" + settings.inputStyleKeyboardDataList[i].bindingName);
			}
			for (int j = 0; j < settings.inputStyleGamepadDataList.Count; j++)
			{
				if (!list.Contains(settings.inputStyleGamepadDataList[j].bindingName))
				{
					list.Add(settings.inputStyleGamepadDataList[j].bindingName);
					list.Add("Font/" + settings.inputStyleGamepadDataList[j].bindingName);
				}
			}
			return list;
		}

		public void UpdateTMProStyleSheetWithUsedPlayerInputs()
		{
			InputIconSetBasicSO currentIconSet = InputIconSetConfiguratorSO.GetCurrentIconSet();
			if (!(currentIconSet == null))
			{
				if (currentIconSet is InputIconSetKeyboardSO)
				{
					InputIconsUtility.OverrideStylesInStyleSheetDeviceSpecific(gamepadStyles: false);
				}
				else
				{
					InputIconsUtility.OverrideStylesInStyleSheetDeviceSpecific(gamepadStyles: true);
				}
				this.OnStyleSheetsUpdated?.Invoke();
			}
		}

		public int PrepareAddingInputStyles(List<InputIconsUtility.InputStyleData> inputStyles)
		{
			List<TMP_InputStyleHack.StyleStruct> list = new List<TMP_InputStyleHack.StyleStruct>();
			int num = 0;
			for (int i = 0; i < inputStyles.Count * 2; i++)
			{
				list.Add(new TMP_InputStyleHack.StyleStruct("", "", ""));
				num++;
			}
			TMP_InputStyleHack.PrepareCreateStyles(list);
			this.OnStylesPrepared?.Invoke();
			return num;
		}

		public int AddInputStyles(List<InputIconsUtility.InputStyleData> inputStyles)
		{
			List<TMP_InputStyleHack.StyleStruct> list = new List<TMP_InputStyleHack.StyleStruct>();
			for (int i = 0; i < inputStyles.Count; i++)
			{
				list.Add(new TMP_InputStyleHack.StyleStruct(inputStyles[i].bindingName, inputStyles[i].inputStyleString, ""));
			}
			if (settings.isUsingFonts)
			{
				for (int j = 0; j < inputStyles.Count; j++)
				{
					list.Add(new TMP_InputStyleHack.StyleStruct("Font/" + inputStyles[j].bindingName, inputStyles[j].inputStyleString, ""));
				}
			}
			int result = TMP_InputStyleHack.CreateStyles(list);
			Action action = this.OnStylesAddedToStyleSheet;
			if (action != null)
			{
				action();
				return result;
			}
			return result;
		}

		public void RemoveAllStyleSheetEntries()
		{
			TMP_InputStyleHack.RemoveAllEntries();
		}
	}
}
