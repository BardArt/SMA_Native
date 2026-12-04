using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	public class InputIconsSpriteTagGenerator
	{
		private readonly InputIconsSpriteNameResolver spriteResolver;

		public InputIconsSpriteTagGenerator(InputIconsSpriteNameResolver spriteResolver = null)
		{
			this.spriteResolver = spriteResolver ?? new InputIconsSpriteNameResolver();
		}

		public string GetSpriteTagByBindingIndex(InputAction action, int bindingIndex, bool allowTinting, bool useFontTag, InputIconSetKeyboardSO optionalKeyboardIconSet = null, InputIconSetGamepadSO optionalGamepadIconSet = null)
		{
			if (action == null)
			{
				return "";
			}
			InputIconSetBasicSO inputIconSetBasicSO = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
			string spriteNameOfActionForSpriteDisplayDeviceSpecific = spriteResolver.GetSpriteNameOfActionForSpriteDisplayDeviceSpecific(action, bindingIndex, gamepad: false);
			if (inputIconSetBasicSO is InputIconSetKeyboardSO && optionalKeyboardIconSet != null)
			{
				inputIconSetBasicSO = optionalKeyboardIconSet;
			}
			if (!inputIconSetBasicSO.HasSprite(spriteNameOfActionForSpriteDisplayDeviceSpecific))
			{
				inputIconSetBasicSO = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
				spriteNameOfActionForSpriteDisplayDeviceSpecific = spriteResolver.GetSpriteNameOfActionForSpriteDisplayDeviceSpecific(action, bindingIndex, gamepad: true);
				if (optionalGamepadIconSet != null)
				{
					inputIconSetBasicSO = optionalGamepadIconSet;
				}
			}
			if (!useFontTag)
			{
				return inputIconSetBasicSO.GetSpriteTag(spriteNameOfActionForSpriteDisplayDeviceSpecific, allowTinting);
			}
			return inputIconSetBasicSO.GetFontTag(spriteNameOfActionForSpriteDisplayDeviceSpecific);
		}

		public string GetFontTagDeviceSpecific(bool gamepadStyles)
		{
			string text = "";
			InputIconSetBasicSO inputIconSetBasicSO = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
			if (gamepadStyles)
			{
				inputIconSetBasicSO = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
			}
			if (inputIconSetBasicSO.fontAsset != null)
			{
				text = "<font=\"" + inputIconSetBasicSO.fontAsset.name + "\"";
			}
			else
			{
				text = "<font=\"InputIcons_Keyboard_Font SDF\"";
				if (gamepadStyles)
				{
					text = "<font=\"InputIcons_Gamepad_Font SDF\"";
				}
			}
			return text + ">";
		}

		public string GetFontDisplaySingleInputDeviceSpecific(string bindingName, bool gamepadStyles, int idInBindings = 0)
		{
			string result = "";
			List<InputIconsUtility.InputStyleData> list = (gamepadStyles ? InputIconsManagerSO.Instance.inputStyleGamepadDataList : InputIconsManagerSO.Instance.inputStyleKeyboardDataList);
			string text = bindingName;
			if (idInBindings > 0)
			{
				text = text + "/" + (idInBindings + 1);
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].bindingName == text)
				{
					result = GetFontTagDeviceSpecific(gamepadStyles) + list[i].fontCode_singleInput;
				}
			}
			return result;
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

		public Sprite GetSpriteByBindingIndex(InputAction action, int bindingIndex, InputIconSetKeyboardSO optionalKeyboardIconSet = null, InputIconSetGamepadSO optionalGamepadIconSet = null)
		{
			InputIconSetBasicSO inputIconSetBasicSO = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
			string spriteNameOfActionForSpriteDisplayDeviceSpecific = spriteResolver.GetSpriteNameOfActionForSpriteDisplayDeviceSpecific(action, bindingIndex, gamepad: false);
			if (inputIconSetBasicSO is InputIconSetKeyboardSO && optionalKeyboardIconSet != null)
			{
				inputIconSetBasicSO = optionalKeyboardIconSet;
			}
			if (inputIconSetBasicSO.HasSprite(spriteNameOfActionForSpriteDisplayDeviceSpecific))
			{
				return inputIconSetBasicSO.GetSprite(spriteNameOfActionForSpriteDisplayDeviceSpecific);
			}
			inputIconSetBasicSO = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
			spriteNameOfActionForSpriteDisplayDeviceSpecific = spriteResolver.GetSpriteNameOfActionForSpriteDisplayDeviceSpecific(action, bindingIndex, gamepad: true);
			if (optionalGamepadIconSet != null)
			{
				inputIconSetBasicSO = optionalGamepadIconSet;
			}
			return inputIconSetBasicSO.GetSprite(spriteNameOfActionForSpriteDisplayDeviceSpecific);
		}

		public string CreateSpriteTag(string spriteName, string deviceDisplayName, bool allowTinting = false)
		{
			if (string.IsNullOrEmpty(spriteName) || string.IsNullOrEmpty(deviceDisplayName))
			{
				return "";
			}
			string text = "<sprite=\"" + deviceDisplayName + "\" name=\"" + spriteName.ToUpper() + "\"";
			if (allowTinting && InputIconsManagerSO.Instance.tintingEnabled)
			{
				text += ", tint=1";
			}
			return text + ">";
		}

		public string CreateFontTag(string fontCode, string deviceDisplayName)
		{
			if (string.IsNullOrEmpty(fontCode))
			{
				return "";
			}
			InputIconSetBasicSO iconSet = InputIconSetConfiguratorSO.GetIconSet(deviceDisplayName);
			string text = "";
			text = ((!(iconSet?.fontAsset != null)) ? (InputIconsManagerSO.IsGamepadControlScheme(deviceDisplayName) ? "<font=\"InputIcons_Gamepad_Font SDF\">" : "<font=\"InputIcons_Keyboard_Font SDF\">") : ("<font=\"" + iconSet.fontAsset.name + "\">"));
			return text + "\\u" + fontCode + "</font>";
		}

		public bool ValidateSprite(string spriteName, string deviceDisplayName)
		{
			return InputIconSetConfiguratorSO.GetIconSet(deviceDisplayName)?.HasSprite(spriteName) ?? false;
		}

		public string GetSpriteNameWithFallback(string spriteName, string deviceDisplayName)
		{
			if (ValidateSprite(spriteName, deviceDisplayName))
			{
				return spriteName;
			}
			if (ValidateSprite("FallbackSprite", deviceDisplayName))
			{
				return "FallbackSprite";
			}
			return spriteName;
		}

		public List<string> CreateMultipleSpriteTags(List<string> spriteNames, string deviceDisplayName, bool allowTinting = false)
		{
			List<string> list = new List<string>();
			foreach (string spriteName in spriteNames)
			{
				list.Add(CreateSpriteTag(spriteName, deviceDisplayName, allowTinting));
			}
			return list;
		}

		public List<Sprite> GetMultipleSpritesByBindingIndex(InputAction action, List<int> bindingIndexes, InputIconSetKeyboardSO optionalKeyboardIconSet = null, InputIconSetGamepadSO optionalGamepadIconSet = null)
		{
			List<Sprite> list = new List<Sprite>();
			foreach (int bindingIndex in bindingIndexes)
			{
				list.Add(GetSpriteByBindingIndex(action, bindingIndex, optionalKeyboardIconSet, optionalGamepadIconSet));
			}
			return list;
		}

		public string StripTextMeshProTags(string taggedString)
		{
			if (string.IsNullOrEmpty(taggedString))
			{
				return taggedString;
			}
			return Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(taggedString, "<sprite[^>]*>", ""), "<font[^>]*>", ""), "</font>", ""), "<[^>]*>", "");
		}

		public int CountSpriteTags(string taggedString)
		{
			if (string.IsNullOrEmpty(taggedString))
			{
				return 0;
			}
			return Regex.Matches(taggedString, "<sprite[^>]*>").Count;
		}

		public bool ValidateDependencies()
		{
			if (spriteResolver == null)
			{
				InputIconsLogger.LogError("InputIconsSpriteTagGenerator: spriteResolver is null");
				return false;
			}
			return true;
		}
	}
}
