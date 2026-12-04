using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace InputIcons
{
	public class InputIconsUtility
	{
		public enum CompositeType
		{
			Composite,
			NonComposite
		}

		public enum BindingType
		{
			Up,
			Down,
			Left,
			Right,
			Forward,
			Backward,
			Modifier,
			Modifier1,
			Modifier2,
			Binding,
			Positive,
			Negative
		}

		public enum DeviceType
		{
			Auto,
			KeyboardAndMouse,
			Gamepad
		}

		[Serializable]
		public class InputStyleData
		{
			public bool isComposite;

			public bool isPartOfComposite;

			public string tmproReferenceText;

			public string bindingName;

			public string inputStyleString;

			public string inputStyleString_singleInput;

			public string humanReadableString;

			public string humanReadableString_singleInput;

			public string fontReferenceText;

			public string fontCode;

			public string fontCode_singleInput;

			public InputStyleData()
			{
			}

			public InputStyleData(string bName, bool isComp, bool isPartOfComp, string tmproText, string style, string humanReadableStr, string fontC, string fontReference)
			{
				tmproReferenceText = tmproText;
				bindingName = bName;
				inputStyleString = style;
				humanReadableString = humanReadableStr;
				isComposite = isComp;
				isPartOfComposite = isPartOfComp;
				fontReferenceText = fontReference;
				fontCode = fontC;
			}
		}

		public struct CompositeBindingInfo
		{
			public bool IsModifierSlot;

			public bool IsBindingSlot;

			public string CompositeTypeName;

			public List<string> ModifierEffectivePaths;
		}

		private static InputIconsBindingResolver _bindingResolver;

		private static InputIconsKeyboardProcessor _keyboardProcessor;

		private static InputIconsSpriteNameResolver _spriteResolver;

		private static InputIconsStyleDataGenerator _styleGenerator;

		private static InputIconsSpriteTagGenerator _spriteTagGenerator;

		private static InputIconsStyleSheetManager _styleSheetManager;

		private static InputIconsDeviceUtility _deviceUtility;

		private static InputIconsBindingResolver BindingResolver
		{
			get
			{
				if (_bindingResolver == null)
				{
					_bindingResolver = new InputIconsBindingResolver();
				}
				return _bindingResolver;
			}
		}

		private static InputIconsKeyboardProcessor KeyboardProcessor
		{
			get
			{
				if (_keyboardProcessor == null)
				{
					_keyboardProcessor = new InputIconsKeyboardProcessor();
				}
				return _keyboardProcessor;
			}
		}

		private static InputIconsSpriteNameResolver SpriteResolver
		{
			get
			{
				if (_spriteResolver == null)
				{
					_spriteResolver = new InputIconsSpriteNameResolver(BindingResolver, KeyboardProcessor);
				}
				return _spriteResolver;
			}
		}

		private static InputIconsStyleDataGenerator StyleGenerator
		{
			get
			{
				if (_styleGenerator == null)
				{
					_styleGenerator = new InputIconsStyleDataGenerator(BindingResolver, SpriteResolver, KeyboardProcessor);
				}
				return _styleGenerator;
			}
		}

		private static InputIconsSpriteTagGenerator SpriteTagGenerator
		{
			get
			{
				if (_spriteTagGenerator == null)
				{
					_spriteTagGenerator = new InputIconsSpriteTagGenerator(SpriteResolver);
				}
				return _spriteTagGenerator;
			}
		}

		private static InputIconsStyleSheetManager StyleSheetManager
		{
			get
			{
				if (_styleSheetManager == null)
				{
					_styleSheetManager = new InputIconsStyleSheetManager(SpriteTagGenerator);
				}
				return _styleSheetManager;
			}
		}

		private static InputIconsDeviceUtility DeviceUtility
		{
			get
			{
				if (_deviceUtility == null)
				{
					_deviceUtility = new InputIconsDeviceUtility(BindingResolver);
				}
				return _deviceUtility;
			}
		}

		public static string GetStyleName(InputAction action)
		{
			return SpriteResolver.GetStyleName(action);
		}

		public static bool IsDifferentBindingGroup(InputAction action, InputBinding binding1, InputBinding binding2, string controlSchemeName)
		{
			return BindingResolver.IsDifferentBindingGroup(action, binding1, binding2, controlSchemeName);
		}

		public static void LogBindingInfo(InputBinding binding)
		{
			BindingResolver.LogBindingInfo(binding);
		}

		public static int GetNumberOfBindingsAllMatchingBindingsDeviceSpecific(InputAction action, string controlSchemeName)
		{
			return DeviceUtility.GetNumberOfBindingsAllMatchingBindingsDeviceSpecific(action, controlSchemeName);
		}

		public static Sprite GetSpriteByBindingIndex(InputAction action, int bindingIndex, InputIconSetKeyboardSO optionalKeyboardIconSet = null, InputIconSetGamepadSO optionalGamepadIconSet = null)
		{
			return SpriteTagGenerator.GetSpriteByBindingIndex(action, bindingIndex, optionalKeyboardIconSet, optionalGamepadIconSet);
		}

		public static List<string> GetSpriteNamesAllSingle(InputAction action, string controlSchemeName, int idInList)
		{
			return SpriteResolver.GetSpriteNamesAllSingle(action, controlSchemeName, idInList);
		}

		public static List<List<string>> GetSpriteNamesAll(InputAction action, string controlSchemeName)
		{
			return SpriteResolver.GetSpriteNamesAll(action, controlSchemeName);
		}

		public static string GetSpriteName(InputBinding binding, string controlSchemeName, bool forOpeningTag)
		{
			return SpriteResolver.GetSpriteName(binding, controlSchemeName, forOpeningTag);
		}

		public static string GetSpriteName(InputBinding binding, bool forOpeningTag, bool gamepad = false)
		{
			return SpriteResolver.GetSpriteName(binding, forOpeningTag, gamepad);
		}

		public static string GetSpriteName(InputAction action, int bindingIndex, bool gamepad)
		{
			return SpriteResolver.GetSpriteName(action, bindingIndex, gamepad);
		}

		public static string GetSpriteName(InputAction action, BindingType bindingType, string controlSchemeName, int bindingIDInList = 0)
		{
			return SpriteResolver.GetSpriteName(action, bindingType, controlSchemeName, bindingIDInList);
		}

		public static string GetSpriteName(InputAction action, CompositeType compositeType, BindingType bindingType, string controlSchemeName, int bindingIDInList = 0)
		{
			return SpriteResolver.GetSpriteName(action, compositeType, bindingType, controlSchemeName, bindingIDInList);
		}

		public static string GetSpriteTagByBindingIndex(InputAction action, int bindingIndex, bool allowTinting, bool useFontTag, InputIconSetKeyboardSO optionalKeyboardIconSet = null, InputIconSetGamepadSO optionalGamepadIconSet = null)
		{
			return SpriteTagGenerator.GetSpriteTagByBindingIndex(action, bindingIndex, allowTinting, useFontTag, optionalKeyboardIconSet, optionalGamepadIconSet);
		}

		public static string GetSpriteNameOfActionForSpriteDisplayDeviceSpecific(InputAction action, int bindingIndex, bool gamepad)
		{
			return SpriteResolver.GetSpriteNameOfActionForSpriteDisplayDeviceSpecific(action, bindingIndex, gamepad);
		}

		public static InputStyleData GetStyleOpeningTagOfComposite(InputAction action, InputBinding binding, string deviceDisplayName, string controlSchemeName)
		{
			return StyleGenerator.GetStyleOpeningTagOfComposite(action, binding, deviceDisplayName, controlSchemeName);
		}

		public static InputStyleData GetStyleOpeningTag(InputAction action, InputBinding binding, string deviceDisplayName, string controlSchemeName)
		{
			return StyleGenerator.GetStyleOpeningTag(action, binding, deviceDisplayName, controlSchemeName);
		}

		public static string GetHumanReadableActionNameOfComposite(InputAction action, InputBinding binding, string controlSchemeName)
		{
			return KeyboardProcessor.GetHumanReadableActionNameOfComposite(action, binding, controlSchemeName);
		}

		public static string GetHumanReadableActionName(InputAction action, InputBinding binding, string controlSchemeName)
		{
			return KeyboardProcessor.GetHumanReadableActionName(action, binding, controlSchemeName);
		}

		public static string GetCorrectKeyForSpecialCases(string keyName)
		{
			return SpriteResolver.GetCorrectKeyForSpecialCases(keyName);
		}

		public static string GetKeyboardString(InputBinding binding, bool forStyleOpeningTag)
		{
			return KeyboardProcessor.GetKeyboardString(binding, forStyleOpeningTag);
		}

		public static int GetIndexOfBindingType(InputAction action, BindingType bindingType, string controlScheme, int bindingNumberInList = 0)
		{
			return BindingResolver.GetIndexOfBindingType(action, bindingType, controlScheme, bindingNumberInList);
		}

		public static int GetIndexOfBindingType(InputAction action, CompositeType compositeType, BindingType bindingType, string controlScheme, int bindingNumberInList = 0)
		{
			return BindingResolver.GetIndexOfBindingType(action, compositeType, bindingType, controlScheme, bindingNumberInList);
		}

		public static List<int> GetIndexesOfBindingType(InputAction action, BindingType bindingType, string controlScheme)
		{
			return BindingResolver.GetIndexesOfBindingType(action, bindingType, controlScheme);
		}

		public static List<List<int>> GetGroupIndexesOfActionDeviceSpecific(InputAction action, string controlScheme)
		{
			return BindingResolver.GetGroupIndexesOfActionDeviceSpecific(action, controlScheme);
		}

		public static List<List<int>> GetGroupIndexesOfActionDeviceSpecific(InputAction action, CompositeType compositeType, string controlScheme)
		{
			return BindingResolver.GetGroupIndexesOfActionDeviceSpecific(action, compositeType, controlScheme);
		}

		public static List<int> GetIndexesOfBindingTypeDeviceSpecific(InputAction action, CompositeType compositeType, BindingType bindingType, string controlScheme)
		{
			return BindingResolver.GetIndexesOfBindingTypeDeviceSpecific(action, compositeType, bindingType, controlScheme);
		}

		public static HashSet<CompositeType> GetAvailableCompositeTypesOfAction(InputAction inputAction, string controlSchemeName)
		{
			return BindingResolver.GetAvailableCompositeTypesOfAction(inputAction, controlSchemeName);
		}

		public static int GetIndexOfInputBinding(InputAction action, InputBinding binding)
		{
			return DeviceUtility.GetIndexOfInputBinding(action, binding);
		}

		public static List<InputBinding> GetBindings(InputAction action, BindingType bindingType, string controlScheme)
		{
			return DeviceUtility.GetBindings(action, bindingType, controlScheme);
		}

		public static int GetNumberOfBindings(InputAction action)
		{
			return DeviceUtility.GetNumberOfBindings(action);
		}

		public static bool BindingGroupContainsControlScheme(string group, string controlScheme)
		{
			return BindingResolver.BindingGroupContainsControlScheme(group, controlScheme);
		}

		public static bool BindingIsComposite(InputBinding binding)
		{
			return BindingResolver.BindingIsComposite(binding);
		}

		public static bool BindingIsComposite(InputBinding binding, string controlSchemeName)
		{
			return BindingResolver.BindingIsComposite(binding, controlSchemeName);
		}

		public static bool ActionIsComposite(InputAction action)
		{
			return BindingResolver.ActionIsComposite(action);
		}

		public static bool ActionIsComposite(InputAction action, string controlSchemeName)
		{
			return BindingResolver.ActionIsComposite(action, controlSchemeName);
		}

		public static string GetFontCodeOfDevice(string textMeshStyleTag, string deviceDisplayName)
		{
			return SpriteTagGenerator.GetFontCodeOfDevice(textMeshStyleTag, deviceDisplayName);
		}

		public static string GetActiveDeviceString()
		{
			return DeviceUtility.GetActiveDeviceString();
		}

		public static List<InputStyleData> CreateInputStyleData(List<InputActionAsset> usedActionAssets, string controlSchemeName, string deviceString)
		{
			return StyleGenerator.CreateInputStyleData(usedActionAssets, controlSchemeName, deviceString);
		}

		public static bool InputStyleDataListContainsBinding(List<InputStyleData> list, string bindingName)
		{
			return StyleGenerator.InputStyleDataListContainsBinding(list, bindingName);
		}

		public static void OverrideStylesInStyleSheetDeviceSpecific(bool gamepadStyles)
		{
			StyleSheetManager.OverrideStylesInStyleSheetDeviceSpecific(gamepadStyles);
		}

		public static List<TMP_InputStyleHack.StyleStruct> GetStyleUpdatesDeviceSpecific(bool gamepadStyles)
		{
			return StyleSheetManager.GetStyleUpdatesDeviceSpecific(gamepadStyles);
		}

		public static string GetFontTagDeviceSpecific(bool gamepadStyles)
		{
			return SpriteTagGenerator.GetFontTagDeviceSpecific(gamepadStyles);
		}

		public static string GetFontDisplaySingleInputDeviceSpecific(string bindingName, bool gamepadStyles, int IdInBindings = 0)
		{
			return SpriteTagGenerator.GetFontDisplaySingleInputDeviceSpecific(bindingName, gamepadStyles, IdInBindings);
		}

		public static void RefreshAllTMProUGUIObjects()
		{
			StyleSheetManager.RefreshAllTMProUGUIObjects();
		}

		public static InputIconsBindingResolver GetBindingResolver()
		{
			return BindingResolver;
		}

		public static InputIconsSpriteNameResolver GetSpriteResolver()
		{
			return SpriteResolver;
		}

		public static InputIconsKeyboardProcessor GetKeyboardProcessor()
		{
			return KeyboardProcessor;
		}

		public static InputIconsStyleDataGenerator GetStyleGenerator()
		{
			return StyleGenerator;
		}

		public static InputIconsSpriteTagGenerator GetSpriteTagGenerator()
		{
			return SpriteTagGenerator;
		}

		public static InputIconsStyleSheetManager GetStyleSheetManager()
		{
			return StyleSheetManager;
		}

		public static InputIconsDeviceUtility GetDeviceUtility()
		{
			return DeviceUtility;
		}

		public static void ClearAllCaches()
		{
			InputIconsKeyboardProcessor.ClearCache();
		}

		public static Dictionary<string, int> GetCacheStatistics()
		{
			return new Dictionary<string, int> { ["KeyboardStringCache"] = InputIconsKeyboardProcessor.GetCacheSize() };
		}

		public static bool ValidateAllComponents()
		{
			return (byte)(1u & (SpriteResolver.ValidateDependencies() ? 1u : 0u) & (StyleGenerator.ValidateDependencies() ? 1u : 0u) & (SpriteTagGenerator.ValidateDependencies() ? 1u : 0u) & (StyleSheetManager.ValidateDependencies() ? 1u : 0u) & (DeviceUtility.ValidateDependencies() ? 1u : 0u)) != 0;
		}

		public static Dictionary<string, object> GetDiagnosticInfo()
		{
			return new Dictionary<string, object>
			{
				["ComponentsValid"] = ValidateAllComponents(),
				["CacheStatistics"] = GetCacheStatistics(),
				["CurrentDeviceType"] = DeviceUtility.GetCurrentDeviceType().ToString(),
				["CurrentDeviceDisplayName"] = DeviceUtility.GetCurrentDeviceDisplayName(),
				["ConnectedDevicesCount"] = DeviceUtility.GetConnectedDevicesInfo().Count
			};
		}

		public static CompositeBindingInfo GetCompositeInfo(InputAction action, InputBinding target)
		{
			CompositeBindingInfo result = new CompositeBindingInfo
			{
				ModifierEffectivePaths = new List<string>()
			};
			if (!target.isPartOfComposite)
			{
				return result;
			}
			string text = target.name?.ToLowerInvariant() ?? "";
			result.IsModifierSlot = text == "modifier" || text == "modifier1" || text == "modifier2";
			result.IsBindingSlot = text == "binding";
			ReadOnlyArray<InputBinding> bindings = action.bindings;
			int num = -1;
			for (int i = 0; i < bindings.Count; i++)
			{
				if (bindings[i].id != target.id)
				{
					continue;
				}
				for (int num2 = i - 1; num2 >= 0; num2--)
				{
					if (bindings[num2].isComposite)
					{
						num = num2;
						break;
					}
				}
				break;
			}
			if (num < 0)
			{
				return result;
			}
			result.CompositeTypeName = bindings[num].path;
			for (int j = num + 1; j < bindings.Count && bindings[j].isPartOfComposite; j++)
			{
				string text2 = bindings[j].name?.ToLowerInvariant() ?? "";
				if ((text2 == "modifier" || text2 == "modifier1" || text2 == "modifier2") && bindings[j].id != target.id)
				{
					result.ModifierEffectivePaths.Add(bindings[j].effectivePath);
				}
			}
			return result;
		}

		public static bool AreTrueBindingDuplicates(InputAction actionA, InputBinding bindingA, InputAction actionB, InputBinding bindingB)
		{
			if (bindingA.effectivePath != bindingB.effectivePath)
			{
				return false;
			}
			if (string.IsNullOrEmpty(bindingA.effectivePath))
			{
				return false;
			}
			if (bindingA.id == bindingB.id)
			{
				return false;
			}
			CompositeBindingInfo compositeInfo = GetCompositeInfo(actionA, bindingA);
			CompositeBindingInfo compositeInfo2 = GetCompositeInfo(actionB, bindingB);
			if (compositeInfo.IsModifierSlot || compositeInfo2.IsModifierSlot)
			{
				return false;
			}
			if (!compositeInfo.IsBindingSlot && !compositeInfo2.IsBindingSlot)
			{
				return true;
			}
			if (compositeInfo.IsBindingSlot != compositeInfo2.IsBindingSlot)
			{
				return false;
			}
			if (compositeInfo.CompositeTypeName != compositeInfo2.CompositeTypeName)
			{
				return false;
			}
			if (compositeInfo.ModifierEffectivePaths.Count != compositeInfo2.ModifierEffectivePaths.Count)
			{
				return false;
			}
			List<string> list = new List<string>(compositeInfo.ModifierEffectivePaths);
			list.Sort();
			List<string> list2 = new List<string>(compositeInfo2.ModifierEffectivePaths);
			list2.Sort();
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != list2[i])
				{
					return false;
				}
			}
			return true;
		}

		public static InputBinding FindDuplicateBinding(InputAction action, int bindingIndex, bool checkAllActionMaps = false)
		{
			if (checkAllActionMaps && action.actionMap.asset != null)
			{
				foreach (InputActionMap actionMap in action.actionMap.asset.actionMaps)
				{
					InputBinding result = FindDuplicateBindingInMap(action, bindingIndex, actionMap);
					if (!string.IsNullOrEmpty(result.path))
					{
						return result;
					}
				}
				return new InputBinding("");
			}
			return FindDuplicateBindingInMap(action, bindingIndex, action.actionMap);
		}

		private static Guid GetCompositeParentId(InputAction action, InputBinding member)
		{
			ReadOnlyArray<InputBinding> bindings = action.bindings;
			for (int i = 0; i < bindings.Count; i++)
			{
				if (bindings[i].id != member.id)
				{
					continue;
				}
				for (int num = i - 1; num >= 0; num--)
				{
					if (bindings[num].isComposite)
					{
						return bindings[num].id;
					}
				}
				break;
			}
			return Guid.Empty;
		}

		private static Dictionary<string, string> GetFullComboSlots(InputAction action, InputBinding member)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			ReadOnlyArray<InputBinding> bindings = action.bindings;
			int num = -1;
			for (int i = 0; i < bindings.Count; i++)
			{
				if (bindings[i].id != member.id)
				{
					continue;
				}
				for (int num2 = i - 1; num2 >= 0; num2--)
				{
					if (bindings[num2].isComposite)
					{
						num = num2;
						break;
					}
				}
				break;
			}
			if (num < 0)
			{
				return dictionary;
			}
			for (int j = num + 1; j < bindings.Count && bindings[j].isPartOfComposite; j++)
			{
				string text = bindings[j].name?.ToLowerInvariant() ?? "";
				if (!string.IsNullOrEmpty(text))
				{
					dictionary[text] = bindings[j].effectivePath;
				}
			}
			return dictionary;
		}

		public static bool AreFullCombosDuplicates(InputAction actionA, InputBinding memberA, InputAction actionB, InputBinding memberB)
		{
			if (!memberA.isPartOfComposite || !memberB.isPartOfComposite)
			{
				return false;
			}
			Guid compositeParentId = GetCompositeParentId(actionA, memberA);
			Guid compositeParentId2 = GetCompositeParentId(actionB, memberB);
			if (compositeParentId != Guid.Empty && compositeParentId == compositeParentId2)
			{
				return false;
			}
			CompositeBindingInfo compositeInfo = GetCompositeInfo(actionA, memberA);
			CompositeBindingInfo compositeInfo2 = GetCompositeInfo(actionB, memberB);
			if (compositeInfo.CompositeTypeName != compositeInfo2.CompositeTypeName)
			{
				return false;
			}
			Dictionary<string, string> fullComboSlots = GetFullComboSlots(actionA, memberA);
			Dictionary<string, string> fullComboSlots2 = GetFullComboSlots(actionB, memberB);
			if (fullComboSlots.Count != fullComboSlots2.Count)
			{
				return false;
			}
			foreach (KeyValuePair<string, string> item in fullComboSlots)
			{
				if (!fullComboSlots2.TryGetValue(item.Key, out var value))
				{
					return false;
				}
				if (string.IsNullOrEmpty(item.Value) || string.IsNullOrEmpty(value))
				{
					return false;
				}
				if (item.Value != value)
				{
					return false;
				}
			}
			return true;
		}

		private static InputBinding FindDuplicateBindingInMap(InputAction action, int bindingIndex, InputActionMap actionMap)
		{
			InputBinding inputBinding = action.bindings[bindingIndex];
			if (string.IsNullOrEmpty(inputBinding.effectivePath))
			{
				return new InputBinding("");
			}
			foreach (InputAction action2 in actionMap.actions)
			{
				foreach (InputBinding binding in action2.bindings)
				{
					if (AreTrueBindingDuplicates(action, inputBinding, action2, binding))
					{
						return binding;
					}
					if (inputBinding.isPartOfComposite && binding.isPartOfComposite && AreFullCombosDuplicates(action, inputBinding, action2, binding))
					{
						return binding;
					}
				}
			}
			return new InputBinding("");
		}

		public static void RemoveDuplicateBindingsFromOtherActions(InputAction action, int bindingIndex)
		{
			InputBinding inputBinding = action.bindings[bindingIndex];
			foreach (InputAction action2 in action.actionMap.actions)
			{
				if (action2 == action)
				{
					continue;
				}
				for (int i = 0; i < action2.bindings.Count; i++)
				{
					bool flag = AreTrueBindingDuplicates(action, inputBinding, action2, action2.bindings[i]);
					if (!flag && inputBinding.isPartOfComposite && action2.bindings[i].isPartOfComposite)
					{
						flag = AreFullCombosDuplicates(action, inputBinding, action2, action2.bindings[i]);
					}
					if (flag)
					{
						action2.RemoveBindingOverride(i);
						InputIconsLogger.Log("Removed duplicate binding from action: " + action2.name);
					}
				}
			}
		}
	}
}
