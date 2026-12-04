using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	public class II_LocalMultiplayerSpritePrompt : MonoBehaviour
	{
		public class II_PromptDataLocalMultiplayer
		{
			public enum BindingSearchStrategy
			{
				BindingType,
				BindingIndex
			}

			public InputActionReference actionReference;

			public int playerID;

			public InputIconsUtility.CompositeType compositeTypeKeyboard;

			public InputIconsUtility.BindingType bindingTypeKeyboard;

			public InputIconsUtility.CompositeType compositeTypeGamepad;

			public InputIconsUtility.BindingType bindingTypeGamepad;

			public int controlSchemeIndexKeyboard;

			public int controlSchemeIndexGamepad;

			public int bindingIndexKeyboard;

			public int bindingIndexGamepad;

			public InputIconSetKeyboardSO optionalKeyboardIconSet;

			public InputIconSetGamepadSO optionalGamepadIconSet;

			public II_PromptDataLocalMultiplayer()
			{
			}

			public II_PromptDataLocalMultiplayer(II_PromptDataLocalMultiplayer data)
			{
				if (data != null)
				{
					actionReference = data.actionReference;
					playerID = data.playerID;
					compositeTypeKeyboard = data.compositeTypeKeyboard;
					bindingTypeKeyboard = data.bindingTypeKeyboard;
					compositeTypeGamepad = data.compositeTypeGamepad;
					bindingTypeGamepad = data.bindingTypeGamepad;
					controlSchemeIndexKeyboard = data.controlSchemeIndexKeyboard;
					controlSchemeIndexGamepad = data.controlSchemeIndexGamepad;
					bindingIndexKeyboard = data.bindingIndexKeyboard;
					bindingIndexGamepad = data.bindingIndexGamepad;
					optionalKeyboardIconSet = data.optionalKeyboardIconSet;
					optionalGamepadIconSet = data.optionalGamepadIconSet;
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

			public HashSet<InputIconsUtility.CompositeType> GetAvailableCompositeTypesOfAction(InputAction inputAction, bool gamepad)
			{
				string controlSchemeName = GetControlSchemeNameKeyboard();
				if (gamepad)
				{
					controlSchemeName = GetControlSchemeNameGamepad();
				}
				return InputIconsUtility.GetAvailableCompositeTypesOfAction(inputAction, controlSchemeName);
			}

			public void AutoassignControlSchemeIndexKeyboard()
			{
				foreach (InputBinding binding in actionReference.action.bindings)
				{
					if (InputIconsManagerSO.InputBindingContainsKeyboardControlSchemes(binding))
					{
						controlSchemeIndexKeyboard = InputIconsManagerSO.GetKeyboardControlSchemeID(binding.groups);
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
						controlSchemeIndexGamepad = InputIconsManagerSO.GetGamepadControlSchemeID(binding.groups);
						break;
					}
				}
			}

			public int GetNumberOfAvailableBindingGroupsKeyboard(InputAction inputAction)
			{
				return InputIconsUtility.GetGroupIndexesOfActionDeviceSpecific(inputAction, compositeTypeKeyboard, GetControlSchemeNameKeyboard()).Count;
			}

			public int GetNumberOfAvailableBindingGroupsGamepad(InputAction inputAction)
			{
				return InputIconsUtility.GetGroupIndexesOfActionDeviceSpecific(inputAction, compositeTypeGamepad, GetControlSchemeNameGamepad()).Count;
			}

			public string GetControlSchemeNameKeyboard()
			{
				return InputIconsManagerSO.GetKeyboardControlSchemeName(controlSchemeIndexKeyboard);
			}

			public string GetControlSchemeNameGamepad()
			{
				return InputIconsManagerSO.GetGamepadControlSchemeName(controlSchemeIndexGamepad);
			}

			public int GetNumberOfAvailableBindingGroups(InputAction inputAction, InputIconsUtility.CompositeType compositeType, string controlSchemeName)
			{
				return InputIconsUtility.GetGroupIndexesOfActionDeviceSpecific(inputAction, compositeType, controlSchemeName).Count;
			}

			public string GetKeyNameKeyboard()
			{
				string controlSchemeNameKeyboard = GetControlSchemeNameKeyboard();
				int max = GetNumberOfAvailableBindingGroups(actionReference, compositeTypeKeyboard, GetControlSchemeNameKeyboard()) - 1;
				int bindingIDInList = Mathf.Clamp(bindingIndexKeyboard, 0, max);
				return InputIconsUtility.GetSpriteName(actionReference, compositeTypeKeyboard, bindingTypeKeyboard, controlSchemeNameKeyboard, bindingIDInList);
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

			public string GetKeyNameGamepad()
			{
				string controlSchemeNameGamepad = GetControlSchemeNameGamepad();
				int max = GetNumberOfAvailableBindingGroups(actionReference, compositeTypeGamepad, GetControlSchemeNameGamepad()) - 1;
				int bindingIDInList = Mathf.Clamp(bindingIndexGamepad, 0, max);
				return InputIconsUtility.GetSpriteName(actionReference, compositeTypeGamepad, bindingTypeGamepad, controlSchemeNameGamepad, bindingIDInList);
			}

			public Sprite GetSpriteGamepad()
			{
				string keyNameGamepad = GetKeyNameGamepad();
				InputIconSetBasicSO inputIconSetBasicSO = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
				InputDevice deviceForPlayer = InputIconsManagerSO.localMultiplayerManagement.GetDeviceForPlayer(playerID);
				if (deviceForPlayer != null && deviceForPlayer is Gamepad)
				{
					inputIconSetBasicSO = InputIconSetConfiguratorSO.GetIconSet(deviceForPlayer);
				}
				if (optionalGamepadIconSet != null)
				{
					inputIconSetBasicSO = optionalGamepadIconSet;
				}
				return inputIconSetBasicSO.GetSprite(keyNameGamepad);
			}

			public Sprite GetKeySprite()
			{
				if (actionReference == null)
				{
					return null;
				}
				InputDevice deviceForPlayer = InputIconsManagerSO.localMultiplayerManagement.GetDeviceForPlayer(playerID);
				if (deviceForPlayer == null)
				{
					return InputIconSetConfiguratorSO.Instance.keyboardIconSet.unboundData.sprite;
				}
				InputIconSetBasicSO iconSet = InputIconSetConfiguratorSO.GetIconSet(deviceForPlayer);
				if (iconSet is InputIconSetKeyboardSO && optionalKeyboardIconSet != null)
				{
					iconSet = optionalKeyboardIconSet;
				}
				if (iconSet is InputIconSetGamepadSO && optionalGamepadIconSet != null)
				{
					iconSet = optionalGamepadIconSet;
				}
				string text = InputIconsManagerSO.localMultiplayerManagement.GetControlSchemeForPlayer(playerID);
				if (text == "")
				{
					text = ((!(iconSet is InputIconSetKeyboardSO)) ? GetControlSchemeNameGamepad() : GetControlSchemeNameKeyboard());
				}
				string spriteName = "";
				if (iconSet is InputIconSetKeyboardSO)
				{
					spriteName = InputIconsUtility.GetSpriteName(actionReference, compositeTypeKeyboard, bindingTypeKeyboard, text, bindingIndexKeyboard);
				}
				if (iconSet is InputIconSetGamepadSO)
				{
					spriteName = InputIconsUtility.GetSpriteName(actionReference, compositeTypeGamepad, bindingTypeGamepad, text, bindingIndexGamepad);
				}
				return iconSet.GetSprite(spriteName);
			}
		}

		[Serializable]
		public class SpritePromptData : II_PromptDataLocalMultiplayer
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
					Sprite keySprite = GetKeySprite();
					if (keySprite != null)
					{
						spriteRenderer.sprite = keySprite;
					}
				}
			}
		}

		public List<SpritePromptData> spritePromptDatas = new List<SpritePromptData>();

		private void Awake()
		{
			UpdateDisplayedSprites();
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Combine(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateDisplayedSprites));
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Combine(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(UpdateDisplayedSprites));
			InputIconsManagerSO.onInputUsersChanged = (InputIconsManagerSO.OnInputUsersChanged)Delegate.Combine(InputIconsManagerSO.onInputUsersChanged, new InputIconsManagerSO.OnInputUsersChanged(UpdateDisplayedSprites));
		}

		private void OnDestroy()
		{
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Remove(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateDisplayedSprites));
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Remove(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(UpdateDisplayedSprites));
			InputIconsManagerSO.onInputUsersChanged = (InputIconsManagerSO.OnInputUsersChanged)Delegate.Remove(InputIconsManagerSO.onInputUsersChanged, new InputIconsManagerSO.OnInputUsersChanged(UpdateDisplayedSprites));
		}

		public void SetID(int playerID, int promptIndex)
		{
			spritePromptDatas[promptIndex].playerID = playerID;
			UpdateDisplayedSprites();
		}

		public void SetIDs(int playerID)
		{
			foreach (SpritePromptData spritePromptData in spritePromptDatas)
			{
				if (spritePromptData != null)
				{
					spritePromptData.playerID = playerID;
				}
			}
			UpdateDisplayedSprites();
		}

		public void UpdateDisplayedSprites()
		{
			foreach (SpritePromptData spritePromptData in spritePromptDatas)
			{
				spritePromptData.UpdateDisplayedSprite();
			}
		}

		private void UpdateDisplayedSprites(InputDevice inputDevice)
		{
			UpdateDisplayedSprites();
		}
	}
}
