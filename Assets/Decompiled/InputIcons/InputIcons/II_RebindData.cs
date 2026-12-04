using System;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace InputIcons
{
	[Serializable]
	public class II_RebindData
	{
		public enum BindingSearchStrategy
		{
			BindingType,
			BindingIndex
		}

		public delegate void OnRebindOperationCompleted(II_UIRebindInputActionImageBehaviour rebindBehaviour);

		[Tooltip("Reference to action that is to be rebound from the UI.")]
		public InputActionReference actionReference;

		public InputIconsUtility.DeviceType deviceType;

		public BindingSearchStrategy bindingSearchStrategy;

		public int bindingIndexKeyboard;

		public InputIconsUtility.CompositeType compositeTypeKeyboard;

		public InputIconsUtility.BindingType bindingTypeKeyboard;

		public int controlSchemeIndexKeyboard;

		public int bindingIDInAvailableListKeyboard;

		public InputIconSetKeyboardSO optionalKeyboardIconSet;

		public int bindingIndexGamepad;

		public InputIconsUtility.CompositeType compositeTypeGamepad;

		public InputIconsUtility.BindingType bindingTypeGamepad;

		public int controlSchemeIndexGamepad;

		public int bindingIDInAvailableListGamepad;

		public InputIconSetGamepadSO optionalGamepadIconSet;

		[SerializeField]
		public InputBindingComposite part;

		public static OnRebindOperationCompleted onRebindOperationCompleted;

		public static UnityEvent<InputBinding> duplicateBindingFoundOnRebindOperation;

		public bool canBeRebound = true;

		public bool ignoreOtherButtons;

		[Header("UI Display - Action Text")]
		public TextMeshProUGUI actionNameDisplayText;

		public string actionDisplayName;

		[Header("UI Display - Binding Image")]
		public Image bindingDisplayImage;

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

		public string keyboardCancelKey = "<Keyboard>/escape";

		public string gamepadCancelKey = "<Gamepad>/start";

		public static II_RebindData Clone(II_RebindData original)
		{
			FieldInfo[] fields = original.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
			II_RebindData iI_RebindData = new II_RebindData();
			FieldInfo[] array = fields;
			foreach (FieldInfo obj in array)
			{
				object value = obj.GetValue(original);
				obj.SetValue(iI_RebindData, value);
			}
			return iI_RebindData;
		}

		public string GetBindingOverride()
		{
			return actionReference.action.bindings[GetMyBindingIndex()].overridePath;
		}

		public int GetMyBindingIndex()
		{
			InputIconSetBasicSO currentIconSet = InputIconSetConfiguratorSO.GetCurrentIconSet();
			InputDevice currentInputDevice = InputIconsManagerSO.GetCurrentInputDevice();
			if (bindingSearchStrategy == BindingSearchStrategy.BindingType)
			{
				string controlScheme = InputIconsUtility.GetActiveDeviceString();
				InputIconsUtility.BindingType bindingType = bindingTypeKeyboard;
				int bindingNumberInList = bindingIDInAvailableListKeyboard;
				InputIconsUtility.CompositeType compositeType = compositeTypeKeyboard;
				if (deviceType == InputIconsUtility.DeviceType.KeyboardAndMouse || (deviceType == InputIconsUtility.DeviceType.Auto && currentInputDevice is Keyboard))
				{
					controlScheme = InputIconsManagerSO.GetKeyboardControlSchemeName(controlSchemeIndexKeyboard);
				}
				if (deviceType == InputIconsUtility.DeviceType.Gamepad || (deviceType == InputIconsUtility.DeviceType.Auto && currentInputDevice is Gamepad))
				{
					controlScheme = InputIconsManagerSO.GetGamepadControlSchemeName(controlSchemeIndexGamepad);
					bindingType = bindingTypeGamepad;
					bindingNumberInList = bindingIDInAvailableListGamepad;
					compositeType = compositeTypeGamepad;
				}
				return InputIconsUtility.GetIndexOfBindingType(actionReference.action, compositeType, bindingType, controlScheme, bindingNumberInList);
			}
			if (deviceType == InputIconsUtility.DeviceType.Gamepad || (deviceType == InputIconsUtility.DeviceType.Auto && currentIconSet is InputIconSetGamepadSO))
			{
				return bindingIndexGamepad;
			}
			return bindingIndexKeyboard;
		}

		public int GetNumberOfAvailableBindings()
		{
			string controlScheme = InputIconsManagerSO.GetKeyboardControlSchemeName(controlSchemeIndexKeyboard);
			if (deviceType == InputIconsUtility.DeviceType.Gamepad)
			{
				controlScheme = InputIconsManagerSO.GetGamepadControlSchemeName(controlSchemeIndexGamepad);
			}
			if (deviceType == InputIconsUtility.DeviceType.Auto && !InputIconsManagerSO.DeviceIsKeyboardOrMouse(InputIconsManagerSO.GetCurrentInputDevice()))
			{
				controlScheme = InputIconsManagerSO.GetGamepadControlSchemeName(controlSchemeIndexGamepad);
			}
			InputIconsUtility.CompositeType compositeType = InputIconsUtility.CompositeType.NonComposite;
			if (InputIconsUtility.ActionIsComposite(actionReference))
			{
				compositeType = InputIconsUtility.CompositeType.Composite;
			}
			return InputIconsUtility.GetIndexesOfBindingTypeDeviceSpecific(actionReference, compositeType, bindingTypeKeyboard, controlScheme).Count - 1;
		}

		public HashSet<InputIconsUtility.CompositeType> GetAvailableCompositeTypesOfAction(InputAction inputAction, bool gamepad)
		{
			string controlSchemeName = II_SpritePrompt.II_PromptData.GetKeyboardControlSchemeNameAdvanced(controlSchemeIndexKeyboard);
			if (gamepad)
			{
				controlSchemeName = II_SpritePrompt.II_PromptData.GetGamepadControlSchemeNameAdvanced(controlSchemeIndexGamepad);
			}
			return InputIconsUtility.GetAvailableCompositeTypesOfAction(inputAction, controlSchemeName);
		}

		public string GetControlSchemeNameKeyboard()
		{
			return InputIconsManagerSO.GetKeyboardControlSchemeName(controlSchemeIndexKeyboard).ToString();
		}

		public string GetControlSchemeNameGamepad()
		{
			return InputIconsManagerSO.GetGamepadControlSchemeName(controlSchemeIndexGamepad).ToString();
		}

		public int GetNumberOfAvailableBindingGroupsKeyboard(InputAction inputAction)
		{
			return InputIconsUtility.GetGroupIndexesOfActionDeviceSpecific(inputAction, compositeTypeKeyboard, GetControlSchemeNameKeyboard()).Count;
		}

		public int GetNumberOfAvailableBindingGroupsGamepad(InputAction inputAction)
		{
			return InputIconsUtility.GetGroupIndexesOfActionDeviceSpecific(inputAction, compositeTypeGamepad, GetControlSchemeNameGamepad()).Count;
		}

		private int GetRestrictedBindingIDInAvailableListKeyboard()
		{
			if (actionReference == null)
			{
				return 0;
			}
			int max = Mathf.Max(0, GetNumberOfAvailableBindingGroupsKeyboard(actionReference) - 1);
			return Mathf.Clamp(bindingIDInAvailableListKeyboard, 0, max);
		}

		private int GetRestrictedBindingIDInAvailableListGamepad()
		{
			if (actionReference == null)
			{
				return 0;
			}
			int max = Mathf.Max(0, GetNumberOfAvailableBindingGroupsGamepad(actionReference) - 1);
			return Mathf.Clamp(bindingIDInAvailableListGamepad, 0, max);
		}

		public string GetKeyNameKeyboard()
		{
			if (bindingSearchStrategy == BindingSearchStrategy.BindingType)
			{
				int restrictedBindingIDInAvailableListKeyboard = GetRestrictedBindingIDInAvailableListKeyboard();
				string keyboardControlSchemeName = InputIconsManagerSO.GetKeyboardControlSchemeName(controlSchemeIndexKeyboard);
				return InputIconsUtility.GetSpriteName(actionReference, compositeTypeKeyboard, bindingTypeKeyboard, keyboardControlSchemeName, restrictedBindingIDInAvailableListKeyboard);
			}
			return InputIconsUtility.GetSpriteName(actionReference, bindingIndexKeyboard, gamepad: false);
		}

		public string GetKeyNameGamepad()
		{
			if (bindingSearchStrategy == BindingSearchStrategy.BindingType)
			{
				int restrictedBindingIDInAvailableListGamepad = GetRestrictedBindingIDInAvailableListGamepad();
				string gamepadControlSchemeName = InputIconsManagerSO.GetGamepadControlSchemeName(controlSchemeIndexGamepad);
				return InputIconsUtility.GetSpriteName(actionReference, compositeTypeGamepad, bindingTypeGamepad, gamepadControlSchemeName, restrictedBindingIDInAvailableListGamepad);
			}
			return InputIconsUtility.GetSpriteName(actionReference, bindingIndexGamepad, gamepad: true);
		}

		public Sprite GetKeySpriteByBindingIndexKeyboard()
		{
			return InputIconsUtility.GetSpriteByBindingIndex(actionReference.action, bindingIndexKeyboard);
		}

		public Sprite GetKeySpriteByBindingIndexGamepad()
		{
			return InputIconsUtility.GetSpriteByBindingIndex(actionReference.action, bindingIndexGamepad);
		}

		public Sprite GetSpriteKeyboard()
		{
			string keyNameKeyboard = GetKeyNameKeyboard();
			InputIconSetBasicSO keyboardIconSet = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
			if (optionalKeyboardIconSet != null)
			{
				keyboardIconSet = optionalKeyboardIconSet;
			}
			return keyboardIconSet.GetSprite(keyNameKeyboard);
		}

		public Sprite GetSpriteGamepad()
		{
			string keyNameGamepad = GetKeyNameGamepad();
			InputIconSetBasicSO lastUsedGamepadIconSet = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
			if (optionalGamepadIconSet != null)
			{
				lastUsedGamepadIconSet = optionalGamepadIconSet;
			}
			return lastUsedGamepadIconSet.GetSprite(keyNameGamepad);
		}
	}
}
