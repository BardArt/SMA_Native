using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.InputSystem;

namespace InputIcons
{
	public class InputIconsStyleDataGenerator
	{
		private readonly InputIconsBindingResolver bindingResolver;

		private readonly InputIconsSpriteNameResolver spriteResolver;

		private readonly InputIconsKeyboardProcessor keyboardProcessor;

		public InputIconsStyleDataGenerator(InputIconsBindingResolver bindingResolver = null, InputIconsSpriteNameResolver spriteResolver = null, InputIconsKeyboardProcessor keyboardProcessor = null)
		{
			this.bindingResolver = bindingResolver ?? new InputIconsBindingResolver();
			this.keyboardProcessor = keyboardProcessor ?? new InputIconsKeyboardProcessor();
			this.spriteResolver = spriteResolver ?? new InputIconsSpriteNameResolver(this.bindingResolver, this.keyboardProcessor);
		}

		public InputIconsUtility.InputStyleData GetStyleOpeningTag(InputAction action, InputBinding binding, string deviceDisplayName, string controlSchemeName)
		{
			InputIconSetBasicSO inputIconSetBasicSO = InputIconSetConfiguratorSO.GetIconSet(deviceDisplayName);
			if (inputIconSetBasicSO == null)
			{
				InputIconsLogger.LogWarning("Could not find icon set with device display name: " + deviceDisplayName + ". Check your Input Icon Sets in Assets/Input Icons");
				inputIconSetBasicSO = ((!InputIconsManagerSO.IsKeyboardControlScheme(controlSchemeName)) ? InputIconSetConfiguratorSO.Instance.xBoxIconSet : InputIconSetConfiguratorSO.Instance.keyboardIconSet);
			}
			if (binding.isComposite)
			{
				return GetStyleOpeningTagOfComposite(action, binding, deviceDisplayName, controlSchemeName);
			}
			if (binding.groups.Length == 0)
			{
				InputIconsLogger.LogWarning("There is no Control Scheme set for the Action " + action.name + " in the Input Action Asset: " + action.actionMap?.ToString() + "\nPlease make sure to set up control schemes and to assign the proper devices to these control schemes.");
			}
			if (!bindingResolver.BindingGroupContainsControlScheme(binding.groups, controlSchemeName))
			{
				return null;
			}
			string spriteName = spriteResolver.GetSpriteName(binding, controlSchemeName, forOpeningTag: true);
			spriteName = spriteResolver.GetCorrectKeyForSpecialCases(spriteName);
			if (spriteName == InputIconsManagerSO.Instance.textDisplayForUnboundActions)
			{
				spriteName = "";
			}
			else if (InputIconsManagerSO.Instance.displayType == InputIconsManagerSO.DisplayType.Sprites && !inputIconSetBasicSO.HasSprite(spriteName))
			{
				spriteName = "FallbackSprite";
			}
			string text = "<sprite=\"" + deviceDisplayName + "\" name=\"" + spriteName.ToUpper() + "\"";
			if (InputIconsManagerSO.Instance.tintingEnabled)
			{
				text += ", tint=1";
			}
			text += ">";
			string text2 = action.actionMap.name + "/" + action.name;
			if (binding.name != "")
			{
				text2 = text2 + "/" + binding.name.ToLower();
			}
			string tmproText = "<style=" + text2 + ">";
			string fontReference = "<style=font/" + text2 + ">";
			string humanReadableActionName = keyboardProcessor.GetHumanReadableActionName(action, binding, controlSchemeName);
			humanReadableActionName = InputIconsManagerSO.GetActionStringRenaming(humanReadableActionName);
			if (humanReadableActionName == "")
			{
				humanReadableActionName = InputIconsManagerSO.Instance.textDisplayForUnboundActions;
			}
			string fontC = "\\u" + GetFontCodeOfDevice(spriteName, deviceDisplayName);
			return new InputIconsUtility.InputStyleData(text2, binding.isComposite, binding.isPartOfComposite, tmproText, text, humanReadableActionName, fontC, fontReference);
		}

		public InputIconsUtility.InputStyleData GetStyleOpeningTagOfComposite(InputAction action, InputBinding binding, string deviceDisplayName, string controlSchemeName)
		{
			if (!binding.isComposite)
			{
				InputIconsLogger.LogError("composite binding expected, but non composite found");
				return null;
			}
			InputIconsUtility.InputStyleData inputStyleData = new InputIconsUtility.InputStyleData();
			string compositeInputDelimiter = InputIconsManagerSO.Instance.compositeInputDelimiter;
			string text = action.actionMap.name + "/" + action.name;
			inputStyleData.fontReferenceText = "<style=font/" + text + ">";
			bool flag = false;
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (action.bindings[i].isComposite)
				{
					flag = action.bindings[i].name == binding.name;
				}
				if (!(!action.bindings[i].isComposite && flag) || !action.bindings[i].isPartOfComposite)
				{
					continue;
				}
				InputIconsUtility.InputStyleData styleOpeningTag = GetStyleOpeningTag(action, action.bindings[i], deviceDisplayName, controlSchemeName);
				if (styleOpeningTag == null)
				{
					continue;
				}
				if (inputStyleData.bindingName == null)
				{
					string[] array = styleOpeningTag.bindingName.Split('/');
					for (int j = 0; j < array.Length - 1; j++)
					{
						inputStyleData.bindingName += array[j];
						if (j < array.Length - 2)
						{
							inputStyleData.bindingName += "/";
						}
					}
				}
				inputStyleData.isComposite = true;
				inputStyleData.humanReadableString = inputStyleData.humanReadableString + styleOpeningTag.humanReadableString + compositeInputDelimiter;
				inputStyleData.inputStyleString += styleOpeningTag.inputStyleString;
				inputStyleData.tmproReferenceText = inputStyleData.tmproReferenceText + styleOpeningTag.tmproReferenceText + " ";
				inputStyleData.fontCode += styleOpeningTag.fontCode;
			}
			if (inputStyleData.humanReadableString != null && inputStyleData.humanReadableString.Length >= 2 && inputStyleData.humanReadableString.ElementAt(inputStyleData.humanReadableString.Length - 2) == ',')
			{
				inputStyleData.humanReadableString = inputStyleData.humanReadableString.Remove(inputStyleData.humanReadableString.Length - 2);
			}
			return inputStyleData;
		}

		public List<InputIconsUtility.InputStyleData> CreateInputStyleData(List<InputActionAsset> usedActionAssets, string controlSchemeName, string deviceString)
		{
			List<InputIconsUtility.InputStyleData> list = new List<InputIconsUtility.InputStyleData>();
			for (int i = 0; i < usedActionAssets.Count; i++)
			{
				if (usedActionAssets[i] == null)
				{
					continue;
				}
				for (int j = 0; j < usedActionAssets[i].actionMaps.Count; j++)
				{
					for (int k = 0; k < usedActionAssets[i].actionMaps[j].actions.Count; k++)
					{
						for (int l = 0; l < usedActionAssets[i].actionMaps[j].actions[k].bindings.Count; l++)
						{
							InputAction inputAction = usedActionAssets[i].actionMaps[j].actions[k];
							InputBinding binding = inputAction.bindings[l];
							InputIconsUtility.InputStyleData styleOpeningTag = GetStyleOpeningTag(inputAction, binding, deviceString, controlSchemeName);
							if (styleOpeningTag != null)
							{
								list.Add(styleOpeningTag);
							}
						}
					}
				}
			}
			return list;
		}

		public bool InputStyleDataListContainsBinding(List<InputIconsUtility.InputStyleData> list, string bindingName)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].bindingName == bindingName)
				{
					return true;
				}
			}
			return false;
		}

		public string GetStyleName(InputAction action)
		{
			return action.actionMap.name + "/" + action.name;
		}

		public string GetFontCodeOfDevice(string textMeshStyleTag, string deviceDisplayName)
		{
			InputIconSetBasicSO iconSet = InputIconSetConfiguratorSO.GetIconSet(deviceDisplayName);
			if (iconSet == null)
			{
				return "";
			}
			List<InputSpriteData> allInputSpriteData = iconSet.GetAllInputSpriteData();
			for (int i = 0; i < allInputSpriteData.Count; i++)
			{
				if (allInputSpriteData[i].textMeshStyleTag.ToUpper() == textMeshStyleTag.ToUpper())
				{
					return allInputSpriteData[i].fontCode;
				}
			}
			if (textMeshStyleTag != "FallbackSprite")
			{
				return GetFontCodeOfDevice("FallbackSprite", deviceDisplayName);
			}
			return "";
		}

		public List<string> GetCleanedUpStyles(List<List<string>> styles)
		{
			List<string> list = new List<string>();
			int num = 0;
			int num2 = 0;
			string multipleInputsDelimiter = InputIconsManagerSO.Instance.multipleInputsDelimiter;
			for (int i = 0; i < styles.Count; i++)
			{
				string text = "";
				for (int j = 0; j < styles[i].Count; j++)
				{
					text += styles[i][j];
				}
				list.Add(text);
				if (list[i].Contains("\"\""))
				{
					num++;
				}
				if (list[i] == multipleInputsDelimiter)
				{
					num2++;
				}
			}
			if (num > 0)
			{
				string[] separator = new string[1] { "sprite" };
				if (list[0].Split(separator, StringSplitOptions.None).Length <= num2 && list.Count > 0)
				{
					for (int num3 = list.Count - 1; num3 >= 0; num3--)
					{
						if (list[num3].Contains("\"\""))
						{
							list.RemoveAt(num3);
						}
					}
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				for (int num4 = list.Count - 1; num4 >= 0; num4--)
				{
					if (k != num4 && list[k] == list[num4] && list[k] != multipleInputsDelimiter)
					{
						list.RemoveAt(num4);
					}
				}
			}
			bool flag;
			do
			{
				flag = false;
				if (list.Count > 0)
				{
					if (list[list.Count - 1] == multipleInputsDelimiter)
					{
						list.RemoveAt(list.Count - 1);
						flag = true;
					}
					if (list.Count > 0 && list[0] == multipleInputsDelimiter)
					{
						list.RemoveAt(0);
						flag = true;
					}
				}
			}
			while (flag);
			bool flag2 = false;
			for (int num5 = list.Count - 1; num5 >= 0; num5--)
			{
				if (list[num5] == multipleInputsDelimiter)
				{
					if (flag2)
					{
						list.RemoveAt(num5);
					}
					flag2 = true;
				}
				else
				{
					flag2 = false;
				}
			}
			return list;
		}

		public bool ValidateDependencies()
		{
			if (bindingResolver == null)
			{
				InputIconsLogger.LogError("InputIconsStyleDataGenerator: bindingResolver is null");
				return false;
			}
			if (spriteResolver == null)
			{
				InputIconsLogger.LogError("InputIconsStyleDataGenerator: spriteResolver is null");
				return false;
			}
			if (keyboardProcessor == null)
			{
				InputIconsLogger.LogError("InputIconsStyleDataGenerator: keyboardProcessor is null");
				return false;
			}
			return true;
		}
	}
}
