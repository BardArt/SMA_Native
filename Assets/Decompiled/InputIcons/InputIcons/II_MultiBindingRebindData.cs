using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace InputIcons
{
	[Serializable]
	public class II_MultiBindingRebindData
	{
		[Header("Action Reference")]
		public InputActionReference actionReference;

		[Header("Keyboard Bindings")]
		[Tooltip("Define which bindings to rebind when using keyboard (e.g., W, A, S, D for movement)")]
		public List<II_BindingToRebind> keyboardBindings = new List<II_BindingToRebind>();

		[Header("Gamepad Bindings")]
		[Tooltip("Define which bindings to rebind when using gamepad (often just one composite binding like Left Stick)")]
		public List<II_BindingToRebind> gamepadBindings = new List<II_BindingToRebind>();

		[Header("Display Settings")]
		public InputIconsUtility.DeviceType deviceType;

		[Header("Keyboard Settings")]
		public int keyboardControlSchemeIndex;

		public InputIconSetKeyboardSO optionalKeyboardIconSet;

		[Header("Gamepad Settings")]
		public int gamepadControlSchemeIndex;

		public InputIconSetGamepadSO optionalGamepadIconSet;

		[Header("Rebinding Settings")]
		public bool canBeRebound = true;

		public bool ignoreOtherButtons;

		public string keyboardCancelKey = "<Keyboard>/escape";

		public string gamepadCancelKey = "<Gamepad>/start";

		[Header("UI Display - Action Text")]
		public string actionDisplayName = "";

		public TextMeshProUGUI actionNameDisplayText;

		[Header("UI Display - Binding Images")]
		[Tooltip("List of Image components to display the current bindings")]
		public List<Image> bindingDisplayImages = new List<Image>();

		[Header("UI Display - Buttons")]
		public GameObject rebindButtonObject;

		public GameObject resetButtonObject;

		[Header("UI Display - Listening Text")]
		public GameObject listeningForInputObject;

		public TextMeshProUGUI listeningTextComponent;

		[Tooltip("Use {actionname} for text defined in 'Action Display Name'. Example: 'Press: {actionname}' or 'Rebinding {actionname}'. Composites will replace {actionname} with composite type like Up, Down, Left, Right")]
		public string listeningTextFormat = "Enter: {actionname}";

		[Header("UI Display - Key Already Used")]
		public GameObject keyAlreadyUsedObject;

		public List<II_BindingToRebind> GetActiveBindingsToRebind(bool isKeyboard)
		{
			if (deviceType == InputIconsUtility.DeviceType.KeyboardAndMouse || (deviceType == InputIconsUtility.DeviceType.Auto && isKeyboard))
			{
				return keyboardBindings;
			}
			return gamepadBindings;
		}

		public void UpdateBindingDisplays()
		{
			if (actionReference == null)
			{
				return;
			}
			bool isKeyboard = InputIconsManagerSO.DeviceIsKeyboardOrMouse(InputIconsManagerSO.GetCurrentInputDevice());
			if (deviceType == InputIconsUtility.DeviceType.Gamepad)
			{
				isKeyboard = false;
			}
			if (deviceType == InputIconsUtility.DeviceType.KeyboardAndMouse)
			{
				isKeyboard = true;
			}
			List<II_BindingToRebind> activeBindingsToRebind = GetActiveBindingsToRebind(isKeyboard);
			Dictionary<int, int> dictionary = CreateDisplayOrderMapping(activeBindingsToRebind);
			for (int i = 0; i < bindingDisplayImages.Count; i++)
			{
				if (bindingDisplayImages[i] == null)
				{
					continue;
				}
				int num = (dictionary.ContainsKey(i) ? dictionary[i] : i);
				if (num >= activeBindingsToRebind.Count)
				{
					bindingDisplayImages[i].gameObject.SetActive(value: false);
					continue;
				}
				bindingDisplayImages[i].gameObject.SetActive(value: true);
				II_BindingToRebind binding = activeBindingsToRebind[num];
				Sprite spriteForBinding = GetSpriteForBinding(binding, isKeyboard);
				if (spriteForBinding != null)
				{
					bindingDisplayImages[i].sprite = spriteForBinding;
				}
			}
		}

		private Dictionary<int, int> CreateDisplayOrderMapping(List<II_BindingToRebind> bindings)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int i = 0; i < bindings.Count; i++)
			{
				int displayOrder = bindings[i].displayOrder;
				if (displayOrder >= 0)
				{
					dictionary[displayOrder] = i;
				}
				else
				{
					dictionary[i] = i;
				}
			}
			return dictionary;
		}

		private Sprite GetSpriteForBinding(II_BindingToRebind binding, bool isKeyboard)
		{
			if (actionReference == null)
			{
				return null;
			}
			InputIconSetBasicSO inputIconSetBasicSO = null;
			string text = "";
			if (isKeyboard)
			{
				inputIconSetBasicSO = ((optionalKeyboardIconSet != null) ? optionalKeyboardIconSet : InputIconSetConfiguratorSO.Instance.keyboardIconSet);
				text = InputIconsManagerSO.GetKeyboardControlSchemeName(keyboardControlSchemeIndex);
			}
			else
			{
				inputIconSetBasicSO = ((optionalGamepadIconSet != null) ? optionalGamepadIconSet : InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet());
				text = InputIconsManagerSO.GetGamepadControlSchemeName(gamepadControlSchemeIndex);
			}
			if (inputIconSetBasicSO == null)
			{
				return null;
			}
			string text2 = "";
			if (binding.useBindingIndex)
			{
				int bindingIndex = (isKeyboard ? binding.keyboardBindingIndex : binding.gamepadBindingIndex);
				text2 = InputIconsUtility.GetSpriteName(actionReference, bindingIndex, !isKeyboard);
			}
			else
			{
				text2 = InputIconsUtility.GetSpriteName(actionReference, binding.compositeType, binding.bindingType, text, binding.bindingIDInAvailableList);
			}
			return inputIconSetBasicSO.GetSprite(text2);
		}

		public static II_MultiBindingRebindData Clone(II_MultiBindingRebindData original)
		{
			II_MultiBindingRebindData iI_MultiBindingRebindData = new II_MultiBindingRebindData();
			iI_MultiBindingRebindData.actionReference = original.actionReference;
			iI_MultiBindingRebindData.keyboardBindings = new List<II_BindingToRebind>();
			foreach (II_BindingToRebind keyboardBinding in original.keyboardBindings)
			{
				iI_MultiBindingRebindData.keyboardBindings.Add(II_BindingToRebind.Clone(keyboardBinding));
			}
			iI_MultiBindingRebindData.gamepadBindings = new List<II_BindingToRebind>();
			foreach (II_BindingToRebind gamepadBinding in original.gamepadBindings)
			{
				iI_MultiBindingRebindData.gamepadBindings.Add(II_BindingToRebind.Clone(gamepadBinding));
			}
			iI_MultiBindingRebindData.deviceType = original.deviceType;
			iI_MultiBindingRebindData.keyboardControlSchemeIndex = original.keyboardControlSchemeIndex;
			iI_MultiBindingRebindData.optionalKeyboardIconSet = original.optionalKeyboardIconSet;
			iI_MultiBindingRebindData.gamepadControlSchemeIndex = original.gamepadControlSchemeIndex;
			iI_MultiBindingRebindData.optionalGamepadIconSet = original.optionalGamepadIconSet;
			iI_MultiBindingRebindData.canBeRebound = original.canBeRebound;
			iI_MultiBindingRebindData.ignoreOtherButtons = original.ignoreOtherButtons;
			iI_MultiBindingRebindData.keyboardCancelKey = original.keyboardCancelKey;
			iI_MultiBindingRebindData.gamepadCancelKey = original.gamepadCancelKey;
			iI_MultiBindingRebindData.actionDisplayName = original.actionDisplayName;
			iI_MultiBindingRebindData.actionNameDisplayText = original.actionNameDisplayText;
			iI_MultiBindingRebindData.bindingDisplayImages = new List<Image>(original.bindingDisplayImages);
			iI_MultiBindingRebindData.rebindButtonObject = original.rebindButtonObject;
			iI_MultiBindingRebindData.resetButtonObject = original.resetButtonObject;
			iI_MultiBindingRebindData.listeningForInputObject = original.listeningForInputObject;
			iI_MultiBindingRebindData.listeningTextComponent = original.listeningTextComponent;
			iI_MultiBindingRebindData.listeningTextFormat = original.listeningTextFormat;
			iI_MultiBindingRebindData.keyAlreadyUsedObject = original.keyAlreadyUsedObject;
			return iI_MultiBindingRebindData;
		}
	}
}
