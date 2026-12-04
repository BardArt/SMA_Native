using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	public class II_TextPrompt : MonoBehaviour
	{
		public delegate void OnTextUpdated();

		[Serializable]
		public class TextPromptData : II_SpritePrompt.II_PromptData
		{
			public enum ActionDisplayType
			{
				SingleBinding,
				AllMatchingBindingsSingle,
				AllMatchingBindingsWithDelimiters
			}

			public ActionDisplayType actionDisplayType;

			public int bindingIDInAvailableListAllMatchingBindings;

			public int bindingIDInAvailableListAllMatchingBindingsSingleKeyboard;

			public int bindingIDInAvailableListAllMatchingBindingsSingleGamepad;

			public int bindingIDInAvailableListAllMatchingBindingsWidthDelimiterKeyboard;

			public int bindingIDInAvailableListAllMatchingBindingsWidthDelimiterGamepad;

			public string delimiter = " or ";

			public bool allowTinting;

			public bool useSDFFont;

			public bool showAllInfo = true;

			public TextPromptData()
			{
			}

			public TextPromptData(TextPromptData data)
				: base(data)
			{
				if (data != null)
				{
					actionDisplayType = data.actionDisplayType;
					bindingIDInAvailableListAllMatchingBindings = data.bindingIDInAvailableListAllMatchingBindings;
					bindingIDInAvailableListAllMatchingBindingsSingleKeyboard = data.bindingIDInAvailableListAllMatchingBindingsSingleKeyboard;
					bindingIDInAvailableListAllMatchingBindingsSingleGamepad = data.bindingIDInAvailableListAllMatchingBindingsSingleGamepad;
					bindingIDInAvailableListAllMatchingBindingsWidthDelimiterKeyboard = data.bindingIDInAvailableListAllMatchingBindingsWidthDelimiterKeyboard;
					bindingIDInAvailableListAllMatchingBindingsWidthDelimiterGamepad = data.bindingIDInAvailableListAllMatchingBindingsWidthDelimiterGamepad;
					delimiter = data.delimiter;
					allowTinting = data.allowTinting;
					useSDFFont = data.useSDFFont;
					showAllInfo = data.showAllInfo;
				}
			}

			public static List<TextPromptData> CloneList(List<TextPromptData> originalList)
			{
				if (originalList == null)
				{
					return null;
				}
				List<TextPromptData> list = new List<TextPromptData>();
				foreach (TextPromptData original in originalList)
				{
					TextPromptData item = new TextPromptData(original);
					list.Add(item);
				}
				return list;
			}

			public int GetNumberOfAvailableBindingsAllMatchingBindings(InputAction inputAction)
			{
				return InputIconsUtility.GetNumberOfBindingsAllMatchingBindingsDeviceSpecific(inputAction, GetControlSchemeName());
			}

			public string GetSpriteTag()
			{
				if (actionReference == null)
				{
					return InputIconsManagerSO.TEXT_TAG_VALUE;
				}
				string keyName = "";
				InputIconSetBasicSO inputIconSetBasicSO = GetIconSet();
				string controlSchemeName = GetControlSchemeName();
				if (deviceType == InputIconsUtility.DeviceType.Gamepad)
				{
					inputIconSetBasicSO = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
				}
				if (deviceType == InputIconsUtility.DeviceType.KeyboardAndMouse)
				{
					inputIconSetBasicSO = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
				}
				if (inputIconSetBasicSO is InputIconSetKeyboardSO && optionalKeyboardIconSet != null)
				{
					inputIconSetBasicSO = optionalKeyboardIconSet;
				}
				if (inputIconSetBasicSO is InputIconSetGamepadSO && optionalGamepadIconSet != null)
				{
					inputIconSetBasicSO = optionalGamepadIconSet;
				}
				if (advancedMode)
				{
					controlSchemeName = ((!(inputIconSetBasicSO is InputIconSetKeyboardSO)) ? II_SpritePrompt.II_PromptData.GetGamepadControlSchemeNameAdvanced(gamepadControlSchemeIndexAdvanced) : II_SpritePrompt.II_PromptData.GetKeyboardControlSchemeNameAdvanced(keyboardControlSchemeIndexAdvanced));
				}
				else
				{
					if (InputIconsManagerSO.GetKeyboardControlSchemeCountOfAction(actionReference) == 1)
					{
						AutoassignControlSchemeIndexKeyboard();
					}
					if (InputIconsManagerSO.GetGamepadControlSchemeCountOfAction(actionReference) == 1)
					{
						AutoassignControlSchemeIndexGamepad();
					}
					controlSchemeName = ((!(inputIconSetBasicSO is InputIconSetKeyboardSO)) ? GetControlSchemeNameGamepad() : GetControlSchemeNameKeyboard());
				}
				if (actionDisplayType == ActionDisplayType.SingleBinding)
				{
					if (bindingSearchStrategy == BindingSearchStrategy.BindingType)
					{
						keyName = ((!advancedMode) ? InputIconsUtility.GetSpriteName(actionReference, compositeType, bindingType, controlSchemeName, bindingIDInAvailableList) : ((!(inputIconSetBasicSO is InputIconSetKeyboardSO)) ? InputIconsUtility.GetSpriteName(actionReference, compositeTypeGamepadAdvanced, bindingTypeGamepadAdvanced, controlSchemeName, bindingIDInAvailableListGamepadAdvanced) : InputIconsUtility.GetSpriteName(actionReference, compositeTypeKeyboardAdvanced, bindingTypeKeyboardAdvanced, controlSchemeName, bindingIDInAvailableListKeyboardAdvanced)));
					}
					if (bindingSearchStrategy == BindingSearchStrategy.BindingIndex)
					{
						if (deviceType == InputIconsUtility.DeviceType.Gamepad || (deviceType == InputIconsUtility.DeviceType.Auto && inputIconSetBasicSO is InputIconSetGamepadSO))
						{
							return GetSpriteTagByBindingIndexGamepad();
						}
						return GetSpriteTagByBindingIndexKeyboard();
					}
					if (!useSDFFont)
					{
						return inputIconSetBasicSO.GetSpriteTag(keyName, allowTinting);
					}
					return inputIconSetBasicSO.GetFontTag(keyName);
				}
				if (actionDisplayType == ActionDisplayType.AllMatchingBindingsSingle)
				{
					List<string> list = new List<string>();
					list = ((!advancedMode) ? InputIconsUtility.GetSpriteNamesAllSingle(actionReference.action, controlSchemeName, bindingIDInAvailableListAllMatchingBindings) : ((!(inputIconSetBasicSO is InputIconSetKeyboardSO)) ? InputIconsUtility.GetSpriteNamesAllSingle(actionReference.action, controlSchemeName, bindingIDInAvailableListAllMatchingBindingsSingleGamepad) : InputIconsUtility.GetSpriteNamesAllSingle(actionReference.action, controlSchemeName, bindingIDInAvailableListAllMatchingBindingsSingleKeyboard)));
					if (!useSDFFont)
					{
						return inputIconSetBasicSO.GetSpriteTag(list, allowTinting);
					}
					return inputIconSetBasicSO.GetFontTag(list);
				}
				List<List<string>> spriteNamesAll = InputIconsUtility.GetSpriteNamesAll(actionReference.action, controlSchemeName);
				if (!useSDFFont)
				{
					return inputIconSetBasicSO.GetSpriteTag(spriteNamesAll, allowTinting, delimiter);
				}
				return inputIconSetBasicSO.GetFontTag(spriteNamesAll, delimiter);
			}

			public string GetSpriteTagByBindingIndexKeyboard()
			{
				return InputIconsUtility.GetSpriteTagByBindingIndex(actionReference.action, bindingIndexKeyboard, allowTinting, useSDFFont, optionalKeyboardIconSet, optionalGamepadIconSet);
			}

			public string GetSpriteTagByBindingIndexGamepad()
			{
				return InputIconsUtility.GetSpriteTagByBindingIndex(actionReference.action, bindingIndexGamepad, allowTinting, useSDFFont, optionalKeyboardIconSet, optionalGamepadIconSet);
			}

			public int GetGroupCountAllSpritesSingleKeyboard()
			{
				if (actionReference == null)
				{
					return 0;
				}
				string keyboardControlSchemeNameAdvanced = II_SpritePrompt.II_PromptData.GetKeyboardControlSchemeNameAdvanced(keyboardControlSchemeIndexAdvanced);
				return InputIconsUtility.GetGroupIndexesOfActionDeviceSpecific(actionReference.action, keyboardControlSchemeNameAdvanced).Count;
			}

			public int GetGroupCountAllSpritesSingleGamepad()
			{
				if (actionReference == null)
				{
					return 0;
				}
				string gamepadControlSchemeNameAdvanced = II_SpritePrompt.II_PromptData.GetGamepadControlSchemeNameAdvanced(gamepadControlSchemeIndexAdvanced);
				return InputIconsUtility.GetGroupIndexesOfActionDeviceSpecific(actionReference.action, gamepadControlSchemeNameAdvanced).Count;
			}

			public List<Sprite> GetSpritesKeyboardAllMatchingBindingsSingle(bool advanced)
			{
				InputIconSetBasicSO keyboardIconSet = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
				if (optionalKeyboardIconSet != null)
				{
					keyboardIconSet = optionalKeyboardIconSet;
				}
				string controlSchemeName = II_SpritePrompt.II_PromptData.GetKeyboardControlSchemeNameAdvanced(keyboardControlSchemeIndexAdvanced);
				int idInList = bindingIDInAvailableListAllMatchingBindingsSingleKeyboard;
				if (!advanced)
				{
					controlSchemeName = GetControlSchemeNameKeyboard();
					idInList = bindingIDInAvailableListAllMatchingBindings;
				}
				List<string> spriteNamesAllSingle = InputIconsUtility.GetSpriteNamesAllSingle(actionReference.action, controlSchemeName, idInList);
				return keyboardIconSet.GetSprites(spriteNamesAllSingle);
			}

			public List<Sprite> GetSpritesGamepadAllMatchingBindingsSingle(bool advanced)
			{
				InputIconSetBasicSO lastUsedGamepadIconSet = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
				if (optionalGamepadIconSet != null)
				{
					lastUsedGamepadIconSet = optionalGamepadIconSet;
				}
				string controlSchemeName = II_SpritePrompt.II_PromptData.GetGamepadControlSchemeNameAdvanced(gamepadControlSchemeIndexAdvanced);
				int idInList = bindingIDInAvailableListAllMatchingBindingsSingleGamepad;
				if (!advanced)
				{
					controlSchemeName = GetControlSchemeNameGamepad();
					idInList = bindingIDInAvailableListAllMatchingBindings;
				}
				List<string> spriteNamesAllSingle = InputIconsUtility.GetSpriteNamesAllSingle(actionReference.action, controlSchemeName, idInList);
				return lastUsedGamepadIconSet.GetSprites(spriteNamesAllSingle);
			}

			public List<Sprite> GetSpritesKeyboardAllMatchingBindings(bool advanced)
			{
				InputIconSetBasicSO keyboardIconSet = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
				if (optionalKeyboardIconSet != null)
				{
					keyboardIconSet = optionalKeyboardIconSet;
				}
				string controlSchemeName = II_SpritePrompt.II_PromptData.GetKeyboardControlSchemeNameAdvanced(keyboardControlSchemeIndexAdvanced);
				if (!advanced)
				{
					controlSchemeName = GetControlSchemeNameKeyboard();
				}
				List<List<string>> spriteNamesAll = InputIconsUtility.GetSpriteNamesAll(actionReference.action, controlSchemeName);
				return keyboardIconSet.GetSprites(spriteNamesAll);
			}

			public List<Sprite> GetSpritesGamepadAllMatchingBindings(bool advanced)
			{
				InputIconSetBasicSO lastUsedGamepadIconSet = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
				if (optionalGamepadIconSet != null)
				{
					lastUsedGamepadIconSet = optionalGamepadIconSet;
				}
				string controlSchemeName = II_SpritePrompt.II_PromptData.GetGamepadControlSchemeNameAdvanced(gamepadControlSchemeIndexAdvanced);
				if (!advanced)
				{
					controlSchemeName = GetControlSchemeNameGamepad();
				}
				List<List<string>> spriteNamesAll = InputIconsUtility.GetSpriteNamesAll(actionReference.action, controlSchemeName);
				return lastUsedGamepadIconSet.GetSprites(spriteNamesAll);
			}
		}

		public TMP_Text textComponent;

		[TextArea(6, 12)]
		public string originalText = "";

		public List<TextPromptData> textPromptDatas = new List<TextPromptData>();

		public OnTextUpdated onTextUpdated;

		private void Awake()
		{
			if (textComponent == null)
			{
				textComponent = GetComponent<TMP_Text>();
			}
		}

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

		public void SetText(string newText, bool invokeEvent = true)
		{
			originalText = newText;
			UpdateDisplayedSprites(invokeEvent: false);
		}

		public void UpdateDisplayedTextSilent(string newText)
		{
			textComponent.SetText(newText, syncTextInputBox: false);
		}

		public void ClearPromptData()
		{
			textPromptDatas.Clear();
		}

		public void AddPromptData(II_TextPromptDataSO textPromptDataSO)
		{
			textPromptDatas.AddRange(textPromptDataSO.textPromptDatas);
			UpdateDisplayedSprites();
		}

		public void SetTextPromptData(List<TextPromptData> newTextPromptDatas)
		{
			textPromptDatas = newTextPromptDatas;
			UpdateDisplayedSprites();
		}

		public void SetTextPromptData(II_TextPromptDataSO textPromptDataSO)
		{
			SetTextPromptData(textPromptDataSO.textPromptDatas);
		}

		public void UpdateDisplayedSprites()
		{
			UpdateDisplayedSprites(invokeEvent: true);
		}

		public void UpdateDisplayedSprites(bool invokeEvent = true)
		{
			string text = originalText;
			if (text.Length < 1)
			{
				return;
			}
			bool flag = false;
			foreach (TextPromptData textPromptData in textPromptDatas)
			{
				try
				{
					string spriteTag = textPromptData.GetSpriteTag();
					text = ProcessCustomTags(text, spriteTag);
					if (textPromptData.useSDFFont)
					{
						flag = true;
					}
				}
				catch (NoActionReferenceException)
				{
					InputIconsLogger.LogWarning("No action reference on text prompt", base.gameObject);
				}
				catch (NoTextComponentException)
				{
					InputIconsLogger.LogWarning("No text component on text prompt", base.gameObject);
				}
			}
			if (textComponent != null)
			{
				textComponent.text = text;
				TMP_SubMesh[] componentsInChildren = textComponent.GetComponentsInChildren<TMP_SubMesh>();
				foreach (TMP_SubMesh tMP_SubMesh in componentsInChildren)
				{
					if (tMP_SubMesh.gameObject != null)
					{
						UnityEngine.Object.DestroyImmediate(tMP_SubMesh.gameObject);
					}
				}
			}
			if (invokeEvent)
			{
				onTextUpdated?.Invoke();
			}
		}

		private string ProcessCustomTags(string currentText, string spriteTag)
		{
			string text = currentText;
			int num = -1;
			for (int i = 0; i < text.Length; i++)
			{
				if (text.IndexOf(InputIconsManagerSO.TEXT_TAG_VALUE, i) == i)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				text = text.Substring(0, num) + spriteTag + text.Substring(num + InputIconsManagerSO.TEXT_TAG_VALUE.Length);
				currentText = text;
			}
			return currentText;
		}

		public void ApplyTextToPromptDatas()
		{
			if (textComponent != null)
			{
				originalText = textComponent.text;
			}
		}

		private void UpdateDisplayedSprites(InputDevice inputDevice)
		{
			UpdateDisplayedSprites();
		}

		public bool CanMoveUp(int id)
		{
			if (id < 0)
			{
				return false;
			}
			if (id > textPromptDatas.Count - 1)
			{
				return false;
			}
			return true;
		}

		public bool CanMoveDown(int id)
		{
			if (id < 1)
			{
				return false;
			}
			if (id > textPromptDatas.Count - 2)
			{
				return false;
			}
			return true;
		}

		public void MoveDataUp(int id)
		{
			if (CanMoveUp(id) && id > 0)
			{
				TextPromptData value = textPromptDatas[id];
				TextPromptData value2 = textPromptDatas[id - 1];
				textPromptDatas[id - 1] = value;
				textPromptDatas[id] = value2;
			}
		}

		public void MoveDataDown(int id)
		{
			if (CanMoveDown(id) && id < textPromptDatas.Count - 1 && id != -1)
			{
				TextPromptData value = textPromptDatas[id];
				TextPromptData value2 = textPromptDatas[id + 1];
				textPromptDatas[id + 1] = value;
				textPromptDatas[id] = value2;
			}
		}
	}
}
