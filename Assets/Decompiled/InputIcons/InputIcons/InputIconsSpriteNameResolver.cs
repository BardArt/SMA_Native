using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	public class InputIconsSpriteNameResolver
	{
		private readonly InputIconsBindingResolver bindingResolver;

		private readonly InputIconsKeyboardProcessor keyboardProcessor;

		public InputIconsSpriteNameResolver(InputIconsBindingResolver bindingResolver = null, InputIconsKeyboardProcessor keyboardProcessor = null)
		{
			this.bindingResolver = bindingResolver ?? new InputIconsBindingResolver();
			this.keyboardProcessor = keyboardProcessor ?? new InputIconsKeyboardProcessor();
		}

		public string GetSpriteName(InputBinding binding, string controlSchemeName, bool forOpeningTag)
		{
			string keyName = InputControlPath.ToHumanReadableString(binding.effectivePath, InputControlPath.HumanReadableStringOptions.OmitDevice);
			keyName = ((!InputIconsManagerSO.IsKeyboardControlScheme(controlSchemeName)) ? GetCorrectKeyForSpecialCases(keyName) : keyboardProcessor.GetKeyboardString(binding, forOpeningTag));
			if (keyName == InputIconsManagerSO.Instance.textDisplayForUnboundActions)
			{
				keyName = "";
			}
			return keyName;
		}

		public string GetSpriteName(InputBinding binding, bool forOpeningTag, bool gamepad = false)
		{
			string keyName = InputControlPath.ToHumanReadableString(binding.effectivePath, InputControlPath.HumanReadableStringOptions.OmitDevice);
			keyName = (gamepad ? GetCorrectKeyForSpecialCases(keyName) : keyboardProcessor.GetKeyboardString(binding, forOpeningTag));
			if (keyName == InputIconsManagerSO.Instance.textDisplayForUnboundActions)
			{
				keyName = "";
			}
			return keyName;
		}

		public string GetSpriteName(InputAction action, int bindingIndex, bool gamepad)
		{
			if (action == null || bindingIndex < 0)
			{
				return "";
			}
			if (bindingIndex > action.bindings.Count - 1)
			{
				return "";
			}
			string keyName = InputControlPath.ToHumanReadableString(action.bindings[bindingIndex].effectivePath, InputControlPath.HumanReadableStringOptions.OmitDevice);
			keyName = (gamepad ? GetCorrectKeyForSpecialCases(keyName) : keyboardProcessor.GetKeyboardString(action.bindings[bindingIndex], forStyleOpeningTag: true));
			if (keyName == InputIconsManagerSO.Instance.textDisplayForUnboundActions)
			{
				keyName = "";
			}
			return keyName;
		}

		public string GetSpriteName(InputAction action, InputIconsUtility.BindingType bindingType, string controlSchemeName, int bindingIDInList = 0)
		{
			int indexOfBindingType = bindingResolver.GetIndexOfBindingType(action, bindingType, controlSchemeName, bindingIDInList);
			if (indexOfBindingType >= 0)
			{
				string text = GetSpriteName(action.bindings[indexOfBindingType], controlSchemeName, forOpeningTag: true);
				if (text == InputIconsManagerSO.Instance.textDisplayForUnboundActions)
				{
					text = "";
				}
				return text;
			}
			return "";
		}

		public string GetSpriteName(InputAction action, InputIconsUtility.CompositeType compositeType, InputIconsUtility.BindingType bindingType, string controlSchemeName, int bindingIDInList = 0)
		{
			if (action == null)
			{
				return "";
			}
			int indexOfBindingType = bindingResolver.GetIndexOfBindingType(action, compositeType, bindingType, controlSchemeName, bindingIDInList);
			if (indexOfBindingType >= 0)
			{
				string text = GetSpriteName(action.bindings[indexOfBindingType], controlSchemeName, forOpeningTag: true);
				if (text == InputIconsManagerSO.Instance.textDisplayForUnboundActions)
				{
					text = "";
				}
				return text;
			}
			return "";
		}

		public List<string> GetSpriteNamesAllSingle(InputAction action, string controlSchemeName, int idInList)
		{
			List<string> list = new List<string>();
			List<List<int>> groupIndexesOfActionDeviceSpecific = bindingResolver.GetGroupIndexesOfActionDeviceSpecific(action, controlSchemeName);
			bool gamepad = InputIconsManagerSO.IsGamepadControlScheme(controlSchemeName);
			for (int i = 0; i < groupIndexesOfActionDeviceSpecific.Count; i++)
			{
				if (i == idInList)
				{
					for (int j = 0; j < groupIndexesOfActionDeviceSpecific[i].Count; j++)
					{
						list.Add(GetSpriteName(action.bindings[groupIndexesOfActionDeviceSpecific[i][j]], forOpeningTag: true, gamepad));
					}
				}
			}
			return list;
		}

		public List<List<string>> GetSpriteNamesAll(InputAction action, string controlSchemeName)
		{
			List<List<string>> list = new List<List<string>>();
			List<List<int>> groupIndexesOfActionDeviceSpecific = bindingResolver.GetGroupIndexesOfActionDeviceSpecific(action, controlSchemeName);
			bool gamepad = InputIconsManagerSO.IsGamepadControlScheme(controlSchemeName);
			for (int i = 0; i < groupIndexesOfActionDeviceSpecific.Count; i++)
			{
				list.Add(new List<string>());
				for (int j = 0; j < groupIndexesOfActionDeviceSpecific[i].Count; j++)
				{
					list[i].Add(GetSpriteName(action.bindings[groupIndexesOfActionDeviceSpecific[i][j]], forOpeningTag: true, gamepad));
				}
			}
			return list;
		}

		public string GetSpriteNameOfActionForSpriteDisplayDeviceSpecific(InputAction action, int bindingIndex, bool gamepad)
		{
			if (action == null)
			{
				return "";
			}
			string text = GetSpriteName(action.bindings[bindingIndex], forOpeningTag: true, gamepad);
			if (text == InputIconsManagerSO.Instance.textDisplayForUnboundActions)
			{
				text = "";
			}
			return text;
		}

		public string GetCorrectKeyForSpecialCases(string keyName)
		{
			return keyName switch
			{
				"shift" => "leftShift", 
				"alt" => "leftAlt", 
				"ctrl" => "leftCtrl", 
				_ => keyName, 
			};
		}

		public Sprite GetSpriteByBindingIndex(InputAction action, int bindingIndex, InputIconSetKeyboardSO optionalKeyboardIconSet = null, InputIconSetGamepadSO optionalGamepadIconSet = null)
		{
			InputIconSetBasicSO inputIconSetBasicSO = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
			string spriteNameOfActionForSpriteDisplayDeviceSpecific = GetSpriteNameOfActionForSpriteDisplayDeviceSpecific(action, bindingIndex, gamepad: false);
			if (inputIconSetBasicSO is InputIconSetKeyboardSO && optionalKeyboardIconSet != null)
			{
				inputIconSetBasicSO = optionalKeyboardIconSet;
			}
			if (inputIconSetBasicSO.HasSprite(spriteNameOfActionForSpriteDisplayDeviceSpecific))
			{
				return inputIconSetBasicSO.GetSprite(spriteNameOfActionForSpriteDisplayDeviceSpecific);
			}
			inputIconSetBasicSO = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
			spriteNameOfActionForSpriteDisplayDeviceSpecific = GetSpriteNameOfActionForSpriteDisplayDeviceSpecific(action, bindingIndex, gamepad: true);
			if (optionalGamepadIconSet != null)
			{
				inputIconSetBasicSO = optionalGamepadIconSet;
			}
			return inputIconSetBasicSO.GetSprite(spriteNameOfActionForSpriteDisplayDeviceSpecific);
		}

		public string GetStyleName(InputAction action)
		{
			return action.actionMap.name + "/" + action.name;
		}

		public bool ValidateDependencies()
		{
			if (bindingResolver == null)
			{
				InputIconsLogger.LogError("InputIconsSpriteNameResolver: bindingResolver is null");
				return false;
			}
			if (keyboardProcessor == null)
			{
				InputIconsLogger.LogError("InputIconsSpriteNameResolver: keyboardProcessor is null");
				return false;
			}
			return true;
		}
	}
}
