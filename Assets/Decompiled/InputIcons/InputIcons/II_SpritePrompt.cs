using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	public class II_SpritePrompt : MonoBehaviour
	{
		public delegate void OnSpritesUpdated();

		public class II_PromptData
		{
			public enum BindingSearchStrategy
			{
				BindingType,
				BindingIndex
			}

			public InputActionReference actionReference;

			public BindingSearchStrategy bindingSearchStrategy;

			public InputIconsUtility.CompositeType compositeType;

			public InputIconsUtility.BindingType bindingType;

			public InputIconsUtility.DeviceType deviceType;

			public int bindingIndexKeyboard;

			public int bindingIndexGamepad;

			public int keyboardControlSchemeIndex;

			public int gamepadControlSchemeIndex;

			public int bindingIDInAvailableList;

			public bool advancedMode;

			public InputIconsUtility.CompositeType compositeTypeKeyboardAdvanced;

			public InputIconsUtility.CompositeType compositeTypeGamepadAdvanced;

			public InputIconsUtility.BindingType bindingTypeKeyboardAdvanced;

			public InputIconsUtility.BindingType bindingTypeGamepadAdvanced;

			public int keyboardControlSchemeIndexAdvanced;

			public int gamepadControlSchemeIndexAdvanced;

			public int bindingIDInAvailableListKeyboardAdvanced;

			public int bindingIDInAvailableListGamepadAdvanced;

			public InputIconSetKeyboardSO optionalKeyboardIconSet;

			public InputIconSetGamepadSO optionalGamepadIconSet;

			public void ValidatePromptData()
			{
				if (actionReference == null)
				{
					return;
				}
				HashSet<InputIconsUtility.CompositeType> availableCompositeTypesOfActionAdvanced = GetAvailableCompositeTypesOfActionAdvanced(actionReference, gamepad: false);
				if (availableCompositeTypesOfActionAdvanced.Count > 0 && (!availableCompositeTypesOfActionAdvanced.Contains(InputIconsUtility.CompositeType.NonComposite) || !availableCompositeTypesOfActionAdvanced.Contains(InputIconsUtility.CompositeType.Composite)))
				{
					if (availableCompositeTypesOfActionAdvanced.Contains(InputIconsUtility.CompositeType.NonComposite))
					{
						compositeTypeKeyboardAdvanced = InputIconsUtility.CompositeType.NonComposite;
					}
					else if (availableCompositeTypesOfActionAdvanced.Contains(InputIconsUtility.CompositeType.Composite))
					{
						compositeTypeKeyboardAdvanced = InputIconsUtility.CompositeType.Composite;
					}
				}
				availableCompositeTypesOfActionAdvanced = GetAvailableCompositeTypesOfActionAdvanced(actionReference, gamepad: true);
				if (availableCompositeTypesOfActionAdvanced.Count > 0 && (!availableCompositeTypesOfActionAdvanced.Contains(InputIconsUtility.CompositeType.NonComposite) || !availableCompositeTypesOfActionAdvanced.Contains(InputIconsUtility.CompositeType.Composite)))
				{
					if (availableCompositeTypesOfActionAdvanced.Contains(InputIconsUtility.CompositeType.NonComposite))
					{
						compositeTypeGamepadAdvanced = InputIconsUtility.CompositeType.NonComposite;
					}
					else if (availableCompositeTypesOfActionAdvanced.Contains(InputIconsUtility.CompositeType.Composite))
					{
						compositeTypeGamepadAdvanced = InputIconsUtility.CompositeType.Composite;
					}
				}
			}

			public II_PromptData()
			{
			}

			public II_PromptData(II_PromptData data)
			{
				if (data != null)
				{
					actionReference = data.actionReference;
					bindingSearchStrategy = data.bindingSearchStrategy;
					bindingType = data.bindingType;
					deviceType = data.deviceType;
					keyboardControlSchemeIndex = data.keyboardControlSchemeIndex;
					gamepadControlSchemeIndex = data.gamepadControlSchemeIndex;
					bindingIDInAvailableList = data.bindingIDInAvailableList;
					bindingIndexKeyboard = data.bindingIndexKeyboard;
					bindingIndexGamepad = data.bindingIndexGamepad;
					advancedMode = data.advancedMode;
					optionalKeyboardIconSet = data.optionalKeyboardIconSet;
					optionalGamepadIconSet = data.optionalGamepadIconSet;
					compositeTypeKeyboardAdvanced = data.compositeTypeKeyboardAdvanced;
					compositeTypeGamepadAdvanced = data.compositeTypeGamepadAdvanced;
					bindingTypeKeyboardAdvanced = data.bindingTypeKeyboardAdvanced;
					bindingTypeGamepadAdvanced = data.bindingTypeGamepadAdvanced;
					keyboardControlSchemeIndexAdvanced = data.keyboardControlSchemeIndexAdvanced;
					gamepadControlSchemeIndexAdvanced = data.gamepadControlSchemeIndexAdvanced;
					bindingIDInAvailableListKeyboardAdvanced = data.bindingIDInAvailableListKeyboardAdvanced;
					bindingIDInAvailableListGamepadAdvanced = data.bindingIDInAvailableListGamepadAdvanced;
				}
			}

			public int GetRestrictedBindingIDInAvailableList()
			{
				if (actionReference == null)
				{
					return 0;
				}
				int max = Mathf.Max(0, GetNumberOfAvailableBindingGroups(actionReference) - 1);
				return Mathf.Clamp(bindingIDInAvailableList, 0, max);
			}

			public int GetRestrictedBindingIDInAvailableListKeyboardAdvanced()
			{
				if (actionReference == null)
				{
					return 0;
				}
				int max = Mathf.Max(0, GetNumberOfAvailableBindingGroupsKeyboardAdvanced(actionReference) - 1);
				return Mathf.Clamp(bindingIDInAvailableListKeyboardAdvanced, 0, max);
			}

			public int GetRestrictedBindingIDInAvailableListGamepadAdvanced()
			{
				if (actionReference == null)
				{
					return 0;
				}
				int max = Mathf.Max(0, GetNumberOfAvailableBindingGroupsGamepadAdvanced(actionReference) - 1);
				return Mathf.Clamp(bindingIDInAvailableListGamepadAdvanced, 0, max);
			}

			public int GetNumberOfAvailableBindings(InputAction inputAction, bool gamepad)
			{
				if (!gamepad)
				{
					return InputIconsUtility.GetIndexesOfBindingTypeDeviceSpecific(inputAction, compositeType, bindingType, GetControlSchemeNameKeyboard()).Count;
				}
				return InputIconsUtility.GetIndexesOfBindingTypeDeviceSpecific(inputAction, compositeType, bindingType, GetControlSchemeNameGamepad()).Count;
			}

			public int GetNumberOfAvailableBindingGroups(InputAction inputAction)
			{
				return InputIconsUtility.GetGroupIndexesOfActionDeviceSpecific(inputAction, compositeType, GetControlSchemeName()).Count;
			}

			public int GetNumberOfAvailableBindingGroupsKeyboard(InputAction inputAction)
			{
				return InputIconsUtility.GetGroupIndexesOfActionDeviceSpecific(inputAction, compositeType, GetControlSchemeNameKeyboard()).Count;
			}

			public int GetNumberOfAvailableBindingGroupsGamepad(InputAction inputAction)
			{
				return InputIconsUtility.GetGroupIndexesOfActionDeviceSpecific(inputAction, compositeType, GetControlSchemeNameGamepad()).Count;
			}

			public int GetNumberOfAvailableBindingsAdvanced(InputAction inputAction)
			{
				return InputIconsUtility.GetIndexesOfBindingTypeDeviceSpecific(inputAction, compositeTypeKeyboardAdvanced, bindingTypeKeyboardAdvanced, GetControlSchemeNameAdvanced()).Count;
			}

			public int GetNumberOfAvailableBindingGroupsKeyboardAdvanced(InputAction inputAction)
			{
				return InputIconsUtility.GetGroupIndexesOfActionDeviceSpecific(inputAction, compositeTypeKeyboardAdvanced, GetKeyboardControlSchemeNameAdvanced(keyboardControlSchemeIndexAdvanced)).Count;
			}

			public int GetNumberOfAvailableBindingGroupsGamepadAdvanced(InputAction inputAction)
			{
				return InputIconsUtility.GetGroupIndexesOfActionDeviceSpecific(inputAction, compositeTypeGamepadAdvanced, GetGamepadControlSchemeNameAdvanced(gamepadControlSchemeIndexAdvanced)).Count;
			}

			public HashSet<InputIconsUtility.CompositeType> GetAvailableCompositeTypesOfActionAdvanced(InputAction inputAction, bool gamepad)
			{
				string controlSchemeName = GetKeyboardControlSchemeNameAdvanced(keyboardControlSchemeIndexAdvanced);
				if (gamepad)
				{
					controlSchemeName = GetGamepadControlSchemeNameAdvanced(gamepadControlSchemeIndexAdvanced);
				}
				return InputIconsUtility.GetAvailableCompositeTypesOfAction(inputAction, controlSchemeName);
			}

			public HashSet<InputIconsUtility.CompositeType> GetAvailableCompositeTypesOfAction(InputAction inputAction, string controlSchemeName)
			{
				return InputIconsUtility.GetAvailableCompositeTypesOfAction(inputAction, controlSchemeName);
			}

			public void AutoassignControlSchemeIndexKeyboard()
			{
				foreach (InputBinding binding in actionReference.action.bindings)
				{
					if (InputIconsManagerSO.InputBindingContainsKeyboardControlSchemes(binding))
					{
						keyboardControlSchemeIndex = InputIconsManagerSO.GetKeyboardControlSchemeID(binding.groups);
						break;
					}
				}
			}

			public void AutoassignControlSchemeIndexGamepad()
			{
				foreach (InputBinding binding in actionReference.action.bindings)
				{
					if (InputIconsManagerSO.InputBindingContainsGamepadControlSchemes(binding))
					{
						gamepadControlSchemeIndex = InputIconsManagerSO.GetGamepadControlSchemeID(binding.groups);
						break;
					}
				}
			}

			public string GetControlSchemeName()
			{
				string result = "";
				string controlSchemeNameKeyboard = GetControlSchemeNameKeyboard();
				string controlSchemeNameGamepad = GetControlSchemeNameGamepad();
				if (bindingSearchStrategy == BindingSearchStrategy.BindingType)
				{
					if (deviceType == InputIconsUtility.DeviceType.KeyboardAndMouse)
					{
						result = controlSchemeNameKeyboard;
					}
					else if (deviceType == InputIconsUtility.DeviceType.Gamepad)
					{
						result = controlSchemeNameGamepad;
					}
					else
					{
						InputIconSetBasicSO currentIconSet = InputIconSetConfiguratorSO.GetCurrentIconSet();
						result = controlSchemeNameGamepad;
						if (currentIconSet is InputIconSetKeyboardSO)
						{
							result = controlSchemeNameKeyboard;
						}
					}
				}
				return result;
			}

			public string GetControlSchemeNameKeyboard()
			{
				return InputIconsManagerSO.GetKeyboardControlSchemeName(keyboardControlSchemeIndex);
			}

			public string GetControlSchemeNameGamepad()
			{
				return InputIconsManagerSO.GetGamepadControlSchemeName(gamepadControlSchemeIndex);
			}

			private string GetControlSchemeNameAdvanced()
			{
				string result = "";
				string keyboardControlSchemeName = InputIconsManagerSO.GetKeyboardControlSchemeName(keyboardControlSchemeIndexAdvanced);
				string gamepadControlSchemeName = InputIconsManagerSO.GetGamepadControlSchemeName(gamepadControlSchemeIndexAdvanced);
				if (bindingSearchStrategy == BindingSearchStrategy.BindingType)
				{
					if (deviceType == InputIconsUtility.DeviceType.KeyboardAndMouse)
					{
						result = keyboardControlSchemeName;
					}
					else if (deviceType == InputIconsUtility.DeviceType.Gamepad)
					{
						result = gamepadControlSchemeName;
					}
					else
					{
						InputIconSetBasicSO currentIconSet = InputIconSetConfiguratorSO.GetCurrentIconSet();
						result = gamepadControlSchemeName;
						if (currentIconSet is InputIconSetKeyboardSO)
						{
							result = keyboardControlSchemeName;
						}
					}
				}
				return result;
			}

			public static string GetKeyboardControlSchemeNameAdvanced(int id)
			{
				return InputIconsManagerSO.GetKeyboardControlSchemeName(id);
			}

			public static string GetGamepadControlSchemeNameAdvanced(int id)
			{
				return InputIconsManagerSO.GetGamepadControlSchemeName(id);
			}

			public InputIconSetBasicSO GetIconSet()
			{
				InputIconSetBasicSO inputIconSetBasicSO = InputIconSetConfiguratorSO.GetCurrentIconSet();
				if (bindingSearchStrategy == BindingSearchStrategy.BindingType)
				{
					if (deviceType == InputIconsUtility.DeviceType.KeyboardAndMouse)
					{
						inputIconSetBasicSO = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
					}
					else if (deviceType == InputIconsUtility.DeviceType.Gamepad)
					{
						inputIconSetBasicSO = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
					}
				}
				if (optionalKeyboardIconSet != null && inputIconSetBasicSO is InputIconSetKeyboardSO)
				{
					inputIconSetBasicSO = optionalKeyboardIconSet;
				}
				if (optionalGamepadIconSet != null && inputIconSetBasicSO is InputIconSetGamepadSO)
				{
					inputIconSetBasicSO = optionalGamepadIconSet;
				}
				return inputIconSetBasicSO;
			}

			public Sprite GetKeySpriteByBindingIndexKeyboard()
			{
				return InputIconsUtility.GetSpriteByBindingIndex(actionReference.action, bindingIndexKeyboard, optionalKeyboardIconSet, optionalGamepadIconSet);
			}

			public Sprite GetSpriteByBindingIndexGamepad()
			{
				return InputIconsUtility.GetSpriteByBindingIndex(actionReference.action, bindingIndexGamepad, optionalKeyboardIconSet, optionalGamepadIconSet);
			}

			public Sprite GetKeySprite()
			{
				if (actionReference == null)
				{
					return null;
				}
				string spriteName = "";
				InputIconSetBasicSO iconSet = GetIconSet();
				if (iconSet is InputIconSetKeyboardSO && optionalKeyboardIconSet != null)
				{
					iconSet = optionalKeyboardIconSet;
				}
				if (iconSet is InputIconSetGamepadSO && optionalGamepadIconSet != null)
				{
					iconSet = optionalGamepadIconSet;
				}
				if (bindingSearchStrategy == BindingSearchStrategy.BindingType)
				{
					if (!advancedMode)
					{
						if (iconSet is InputIconSetKeyboardSO)
						{
							return GetKeySpriteKeyboard();
						}
						return GetKeySpriteGamepad();
					}
					if (iconSet is InputIconSetKeyboardSO)
					{
						return GetSpriteKeyboardAdvanced();
					}
					return GetSpriteGamepadAdvanced();
				}
				if (bindingSearchStrategy == BindingSearchStrategy.BindingIndex)
				{
					if (deviceType == InputIconsUtility.DeviceType.Gamepad || (deviceType == InputIconsUtility.DeviceType.Auto && iconSet is InputIconSetGamepadSO))
					{
						return GetSpriteByBindingIndexGamepad();
					}
					return GetKeySpriteByBindingIndexKeyboard();
				}
				if (iconSet is InputIconSetGamepadSO && optionalGamepadIconSet != null)
				{
					iconSet = optionalGamepadIconSet;
				}
				if (iconSet is InputIconSetKeyboardSO && optionalKeyboardIconSet != null)
				{
					iconSet = optionalKeyboardIconSet;
				}
				return iconSet.GetSprite(spriteName);
			}

			public string GetKeyNameKeyboard()
			{
				if (InputIconsManagerSO.GetKeyboardControlSchemeCountOfAction(actionReference) == 1)
				{
					AutoassignControlSchemeIndexKeyboard();
				}
				string controlSchemeNameKeyboard = GetControlSchemeNameKeyboard();
				int restrictedBindingIDInAvailableList = GetRestrictedBindingIDInAvailableList();
				return InputIconsUtility.GetSpriteName(actionReference, compositeType, bindingType, controlSchemeNameKeyboard, restrictedBindingIDInAvailableList);
			}

			public string GetKeyNameKeyboardAdvanced()
			{
				if (bindingSearchStrategy == BindingSearchStrategy.BindingType)
				{
					int restrictedBindingIDInAvailableListKeyboardAdvanced = GetRestrictedBindingIDInAvailableListKeyboardAdvanced();
					string keyboardControlSchemeNameAdvanced = GetKeyboardControlSchemeNameAdvanced(keyboardControlSchemeIndexAdvanced);
					return InputIconsUtility.GetSpriteName(actionReference, compositeTypeKeyboardAdvanced, bindingTypeKeyboardAdvanced, keyboardControlSchemeNameAdvanced, restrictedBindingIDInAvailableListKeyboardAdvanced);
				}
				return InputIconsUtility.GetSpriteName(actionReference, bindingIndexKeyboard, gamepad: false);
			}

			public string GetKeyNameGamepad()
			{
				if (bindingSearchStrategy == BindingSearchStrategy.BindingType)
				{
					if (InputIconsManagerSO.GetGamepadControlSchemeCountOfAction(actionReference) == 1)
					{
						AutoassignControlSchemeIndexGamepad();
					}
					string controlSchemeNameGamepad = GetControlSchemeNameGamepad();
					int restrictedBindingIDInAvailableList = GetRestrictedBindingIDInAvailableList();
					return InputIconsUtility.GetSpriteName(actionReference, compositeType, bindingType, controlSchemeNameGamepad, restrictedBindingIDInAvailableList);
				}
				return InputIconsUtility.GetSpriteName(actionReference, bindingIndexKeyboard, gamepad: true);
			}

			public string GetKeyNameGamepadAdvanced()
			{
				if (bindingSearchStrategy == BindingSearchStrategy.BindingType)
				{
					int restrictedBindingIDInAvailableListGamepadAdvanced = GetRestrictedBindingIDInAvailableListGamepadAdvanced();
					string gamepadControlSchemeNameAdvanced = GetGamepadControlSchemeNameAdvanced(gamepadControlSchemeIndexAdvanced);
					return InputIconsUtility.GetSpriteName(actionReference, compositeTypeGamepadAdvanced, bindingTypeGamepadAdvanced, gamepadControlSchemeNameAdvanced, restrictedBindingIDInAvailableListGamepadAdvanced);
				}
				return InputIconsUtility.GetSpriteName(actionReference, bindingIndexGamepad, gamepad: true);
			}

			public Sprite GetKeySpriteKeyboard()
			{
				string keyNameKeyboard = GetKeyNameKeyboard();
				InputIconSetBasicSO keyboardIconSet = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
				if (optionalKeyboardIconSet != null)
				{
					keyboardIconSet = optionalKeyboardIconSet;
				}
				return keyboardIconSet.GetSprite(keyNameKeyboard);
			}

			public Sprite GetKeySpriteGamepad()
			{
				string keyNameGamepad = GetKeyNameGamepad();
				InputIconSetBasicSO lastUsedGamepadIconSet = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
				if (optionalGamepadIconSet != null)
				{
					lastUsedGamepadIconSet = optionalGamepadIconSet;
				}
				return lastUsedGamepadIconSet.GetSprite(keyNameGamepad);
			}

			public Sprite GetSpriteKeyboardAdvanced()
			{
				string keyNameKeyboardAdvanced = GetKeyNameKeyboardAdvanced();
				InputIconSetBasicSO keyboardIconSet = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
				if (optionalKeyboardIconSet != null)
				{
					keyboardIconSet = optionalKeyboardIconSet;
				}
				return keyboardIconSet.GetSprite(keyNameKeyboardAdvanced);
			}

			public Sprite GetSpriteGamepadAdvanced()
			{
				string keyNameGamepadAdvanced = GetKeyNameGamepadAdvanced();
				InputIconSetBasicSO lastUsedGamepadIconSet = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
				if (optionalGamepadIconSet != null)
				{
					lastUsedGamepadIconSet = optionalGamepadIconSet;
				}
				return lastUsedGamepadIconSet.GetSprite(keyNameGamepadAdvanced);
			}
		}

		[Serializable]
		public class SpritePromptData : II_PromptData
		{
			public SpriteRenderer spriteRenderer;

			public SpritePromptData()
			{
			}

			public SpritePromptData(SpritePromptData data)
				: base(data)
			{
				if (data != null)
				{
					spriteRenderer = data.spriteRenderer;
				}
			}

			public static List<SpritePromptData> CloneList(List<SpritePromptData> originalList)
			{
				if (originalList == null)
				{
					return null;
				}
				List<SpritePromptData> list = new List<SpritePromptData>();
				foreach (SpritePromptData original in originalList)
				{
					SpritePromptData item = new SpritePromptData(original);
					list.Add(item);
				}
				return list;
			}

			public void UpdateDisplayedSprite()
			{
				if (actionReference == null)
				{
					if (spriteRenderer != null)
					{
						spriteRenderer.sprite = null;
					}
				}
				else if ((bool)spriteRenderer)
				{
					spriteRenderer.sprite = GetKeySprite();
				}
			}
		}

		public List<SpritePromptData> spritePromptDatas = new List<SpritePromptData>();

		public OnSpritesUpdated onSpritesUpdated;

		private void Start()
		{
			UpdateDisplayedSprites();
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Combine(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateDisplayedSprites));
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Combine(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(UpdateDisplayedSprites));
		}

		private void OnEnable()
		{
			UpdateDisplayedSprites();
		}

		private void OnDestroy()
		{
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Remove(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateDisplayedSprites));
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Remove(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(UpdateDisplayedSprites));
		}

		public void UpdateDisplayedSprites()
		{
			UpdateDisplayedSprites(invokeEvent: true);
		}

		public void UpdateDisplayedSprites(bool invokeEvent = true)
		{
			foreach (SpritePromptData spritePromptData in spritePromptDatas)
			{
				spritePromptData.UpdateDisplayedSprite();
			}
			if (invokeEvent)
			{
				onSpritesUpdated?.Invoke();
			}
		}

		private void UpdateDisplayedSprites(InputDevice inputDevice)
		{
			UpdateDisplayedSprites(invokeEvent: true);
		}
	}
}
