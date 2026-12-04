using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	public class II_LocalMultiplayerTextPrompt : MonoBehaviour
	{
		[Serializable]
		public class TextPromptData : II_LocalMultiplayerSpritePrompt.II_PromptDataLocalMultiplayer
		{
			public enum ActionDisplayType
			{
				SingleBinding,
				AllMatchingBindingsSingle,
				AllMatchingBindingsWithDelimiters
			}

			public ActionDisplayType actionDisplayType;

			public int bindingIDInAvailableListAllMatchingBindingsSingleKeyboard;

			public int bindingIDInAvailableListAllMatchingBindingsSingleGamepad;

			public int bindingIDInAvailableListAllMatchingBindingsWitdhDelimiterKeyboard;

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
					bindingIDInAvailableListAllMatchingBindingsSingleKeyboard = data.bindingIDInAvailableListAllMatchingBindingsSingleKeyboard;
					bindingIDInAvailableListAllMatchingBindingsSingleGamepad = data.bindingIDInAvailableListAllMatchingBindingsSingleGamepad;
					bindingIDInAvailableListAllMatchingBindingsWitdhDelimiterKeyboard = data.bindingIDInAvailableListAllMatchingBindingsWitdhDelimiterKeyboard;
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

			public InputIconSetBasicSO GetMyIconSet()
			{
				InputDevice deviceForPlayer = InputIconsManagerSO.localMultiplayerManagement.GetDeviceForPlayer(playerID);
				if (deviceForPlayer == null)
				{
					return InputIconSetConfiguratorSO.Instance.keyboardIconSet;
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
				return iconSet;
			}

			public new string GetControlSchemeNameKeyboard()
			{
				string text = InputIconsManagerSO.localMultiplayerManagement.GetControlSchemeForPlayer(playerID);
				if (text == "" || !Application.isPlaying)
				{
					text = InputIconsManagerSO.GetKeyboardControlSchemeName(controlSchemeIndexKeyboard);
				}
				return text;
			}

			public new string GetControlSchemeNameGamepad()
			{
				string text = InputIconsManagerSO.localMultiplayerManagement.GetControlSchemeForPlayer(playerID);
				if (text == "" || !Application.isPlaying)
				{
					text = InputIconsManagerSO.GetGamepadControlSchemeName(controlSchemeIndexGamepad);
				}
				return text;
			}

			public int GetGroupCountAllSpritesSingleKeyboard()
			{
				if (actionReference == null)
				{
					return 0;
				}
				string controlSchemeNameKeyboard = base.GetControlSchemeNameKeyboard();
				return InputIconsUtility.GetGroupIndexesOfActionDeviceSpecific(actionReference.action, controlSchemeNameKeyboard).Count;
			}

			public int GetGroupCountAllSpritesSingleGamepad()
			{
				if (actionReference == null)
				{
					return 0;
				}
				string controlSchemeNameGamepad = GetControlSchemeNameGamepad();
				return InputIconsUtility.GetGroupIndexesOfActionDeviceSpecific(actionReference.action, controlSchemeNameGamepad).Count;
			}

			public int GetNumberOfAvailableBindingsAllMatchingBindings(InputAction inputAction)
			{
				return InputIconsUtility.GetNumberOfBindingsAllMatchingBindingsDeviceSpecific(inputAction, GetControlSchemeNameKeyboard());
			}

			public int GetRestrictedBindingIDInAvailableListKeyboard()
			{
				if (actionReference == null)
				{
					return 0;
				}
				int num = bindingIndexKeyboard;
				Debug.Log("output: " + num);
				int num2 = GetNumberOfAvailableBindingsKeyboard(actionReference) - 1;
				if (num > num2)
				{
					num = num2;
				}
				if (num < 0)
				{
					num = 0;
				}
				return num;
			}

			public int GetRestrictedBindingIDInAvailableListGamepad()
			{
				if (actionReference == null)
				{
					return 0;
				}
				int num = bindingIndexGamepad;
				int num2 = GetNumberOfAvailableBindingsGamepad(actionReference) - 1;
				if (num > num2)
				{
					num = num2;
				}
				if (num < 0)
				{
					num = 0;
				}
				return num;
			}

			public int GetNumberOfAvailableBindingsKeyboard(InputAction inputAction)
			{
				return InputIconsUtility.GetIndexesOfBindingTypeDeviceSpecific(inputAction, compositeTypeKeyboard, bindingTypeKeyboard, GetControlSchemeNameKeyboard()).Count;
			}

			public int GetNumberOfAvailableBindingsGamepad(InputAction inputAction)
			{
				return InputIconsUtility.GetIndexesOfBindingTypeDeviceSpecific(inputAction, compositeTypeGamepad, bindingTypeGamepad, GetControlSchemeNameGamepad()).Count;
			}

			public List<Sprite> GetSpritesKeyboardAllMatchingBindingsSingle()
			{
				InputIconSetBasicSO keyboardIconSet = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
				if (optionalKeyboardIconSet != null)
				{
					keyboardIconSet = optionalKeyboardIconSet;
				}
				string controlSchemeNameKeyboard = base.GetControlSchemeNameKeyboard();
				int idInList = bindingIDInAvailableListAllMatchingBindingsSingleKeyboard;
				List<string> spriteNamesAllSingle = InputIconsUtility.GetSpriteNamesAllSingle(actionReference.action, controlSchemeNameKeyboard, idInList);
				return keyboardIconSet.GetSprites(spriteNamesAllSingle);
			}

			public List<Sprite> GetSpritesGamepadAllMatchingBindingsSingle()
			{
				InputIconSetBasicSO lastUsedGamepadIconSet = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
				if (optionalGamepadIconSet != null)
				{
					lastUsedGamepadIconSet = optionalGamepadIconSet;
				}
				string controlSchemeNameGamepad = GetControlSchemeNameGamepad();
				int idInList = bindingIDInAvailableListAllMatchingBindingsSingleGamepad;
				List<string> spriteNamesAllSingle = InputIconsUtility.GetSpriteNamesAllSingle(actionReference.action, controlSchemeNameGamepad, idInList);
				return lastUsedGamepadIconSet.GetSprites(spriteNamesAllSingle);
			}

			public List<Sprite> GetSpritesKeyboardAllMatchingBindings()
			{
				InputIconSetBasicSO keyboardIconSet = InputIconSetConfiguratorSO.Instance.keyboardIconSet;
				if (optionalKeyboardIconSet != null)
				{
					keyboardIconSet = optionalKeyboardIconSet;
				}
				string controlSchemeNameKeyboard = GetControlSchemeNameKeyboard();
				List<List<string>> spriteNamesAll = InputIconsUtility.GetSpriteNamesAll(actionReference.action, controlSchemeNameKeyboard);
				return keyboardIconSet.GetSprites(spriteNamesAll);
			}

			public List<Sprite> GetSpritesGamepadAllMatchingBindings()
			{
				InputIconSetBasicSO lastUsedGamepadIconSet = InputIconSetConfiguratorSO.GetLastUsedGamepadIconSet();
				if (optionalGamepadIconSet != null)
				{
					lastUsedGamepadIconSet = optionalGamepadIconSet;
				}
				string controlSchemeNameGamepad = GetControlSchemeNameGamepad();
				List<List<string>> spriteNamesAll = InputIconsUtility.GetSpriteNamesAll(actionReference.action, controlSchemeNameGamepad);
				return lastUsedGamepadIconSet.GetSprites(spriteNamesAll);
			}

			public string GetSpriteTag()
			{
				if (actionReference == null)
				{
					return InputIconsManagerSO.TEXT_TAG_VALUE;
				}
				string text = "";
				InputIconSetBasicSO myIconSet = GetMyIconSet();
				string controlSchemeNameKeyboard = GetControlSchemeNameKeyboard();
				if (myIconSet is InputIconSetKeyboardSO && optionalKeyboardIconSet != null)
				{
					myIconSet = optionalKeyboardIconSet;
				}
				if (myIconSet is InputIconSetGamepadSO && optionalGamepadIconSet != null)
				{
					myIconSet = optionalGamepadIconSet;
				}
				controlSchemeNameKeyboard = ((!(myIconSet is InputIconSetKeyboardSO)) ? GetControlSchemeNameGamepad() : GetControlSchemeNameKeyboard());
				if (actionDisplayType == ActionDisplayType.SingleBinding)
				{
					text = ((!(myIconSet is InputIconSetKeyboardSO)) ? InputIconsUtility.GetSpriteName(actionReference, compositeTypeGamepad, bindingTypeGamepad, controlSchemeNameKeyboard, bindingIndexGamepad) : InputIconsUtility.GetSpriteName(actionReference, compositeTypeKeyboard, bindingTypeKeyboard, controlSchemeNameKeyboard, bindingIndexKeyboard));
					if (!useSDFFont)
					{
						return myIconSet.GetSpriteTag(text, allowTinting);
					}
					return myIconSet.GetFontTag(text);
				}
				if (actionDisplayType == ActionDisplayType.AllMatchingBindingsSingle)
				{
					List<string> list = new List<string>();
					list = ((!(myIconSet is InputIconSetKeyboardSO)) ? InputIconsUtility.GetSpriteNamesAllSingle(actionReference.action, controlSchemeNameKeyboard, bindingIDInAvailableListAllMatchingBindingsSingleGamepad) : InputIconsUtility.GetSpriteNamesAllSingle(actionReference.action, controlSchemeNameKeyboard, bindingIDInAvailableListAllMatchingBindingsSingleKeyboard));
					if (!useSDFFont)
					{
						return myIconSet.GetSpriteTag(list, allowTinting);
					}
					return myIconSet.GetFontTag(list);
				}
				List<List<string>> spriteNamesAll = InputIconsUtility.GetSpriteNamesAll(actionReference.action, controlSchemeNameKeyboard);
				if (!useSDFFont)
				{
					return myIconSet.GetSpriteTag(spriteNamesAll, allowTinting, delimiter);
				}
				return myIconSet.GetFontTag(spriteNamesAll, delimiter);
			}
		}

		public TMP_Text textComponent;

		[TextArea(6, 12)]
		public string originalText = "";

		public List<TextPromptData> textPromptDatas = new List<TextPromptData>();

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
			textPromptDatas[promptIndex].playerID = playerID;
			UpdateDisplayedSprites();
		}

		public void SetIDs(int playerID)
		{
			foreach (TextPromptData textPromptData in textPromptDatas)
			{
				if (textPromptData != null)
				{
					textPromptData.playerID = playerID;
				}
			}
			UpdateDisplayedSprites();
		}

		public void SetText(string newText)
		{
			originalText = newText;
			UpdateDisplayedSprites();
		}

		public void ClearPromptData()
		{
			textPromptDatas.Clear();
		}

		public void AddPromptData(II_LocalMultiplayerTextPromptDataSO textPromptDataSO)
		{
			textPromptDatas.AddRange(textPromptDataSO.textPromptDatas);
			UpdateDisplayedSprites();
		}

		public void SetTextPromptData(List<TextPromptData> newTextPromptDatas)
		{
			textPromptDatas = newTextPromptDatas;
			UpdateDisplayedSprites();
		}

		public void SetTextPromptData(II_LocalMultiplayerTextPromptDataSO textPromptDataSO)
		{
			SetTextPromptData(textPromptDataSO.textPromptDatas);
		}

		public void UpdateDisplayedSprites()
		{
			string text = originalText;
			if (text.Length < 3)
			{
				return;
			}
			foreach (TextPromptData textPromptData in textPromptDatas)
			{
				try
				{
					string spriteTag = textPromptData.GetSpriteTag();
					text = ProcessCustomTags(text, spriteTag);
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
			if (!(textComponent != null))
			{
				return;
			}
			textComponent.text = text;
			TMP_SubMesh[] componentsInChildren = textComponent.GetComponentsInChildren<TMP_SubMesh>();
			foreach (TMP_SubMesh tMP_SubMesh in componentsInChildren)
			{
				if (tMP_SubMesh.gameObject != null)
				{
					UnityEngine.Object.DestroyImmediate(tMP_SubMesh.gameObject);
				}
			}
			textComponent.ForceMeshUpdate();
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
