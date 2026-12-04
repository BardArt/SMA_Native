using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace InputIcons
{
	public class InputIconsKeyboardProcessor
	{
		private static readonly Dictionary<InputBinding, string> cachedKeyboardStrings = new Dictionary<InputBinding, string>();

		private static string lastKnownLayoutType = "";

		private static bool isHandlingLayoutChange = false;

		private static readonly HashSet<string> SpecialCharacterKeys = new HashSet<string>
		{
			"minus", "equals", "leftbracket", "rightbracket", "backslash", "semicolon", "quote", "comma", "period", "slash",
			"grave", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"0"
		};

		private static string DetectLayoutType()
		{
			if (Keyboard.current == null)
			{
				return "QWERTY";
			}
			string text = Keyboard.current.aKey.displayName.ToLower();
			string text2 = Keyboard.current.zKey.displayName.ToLower();
			if (text.Length != 1 || text[0] < 'a' || text[0] > 'z')
			{
				return "UNSUPPORTED";
			}
			if (text == "q")
			{
				return "AZERTY";
			}
			if (text2 == "y")
			{
				return "QWERTZ";
			}
			return "QWERTY";
		}

		public static bool IsCurrentLayoutSupported()
		{
			if (Keyboard.current == null)
			{
				return false;
			}
			string text = DetectLayoutType();
			if (!(text == "QWERTY") && !(text == "AZERTY"))
			{
				return text == "QWERTZ";
			}
			return true;
		}

		public static void CheckForLayoutChange(bool forceLayoutChange)
		{
			if ((forceLayoutChange || !isHandlingLayoutChange) && (forceLayoutChange || Keyboard.current != null))
			{
				string text = DetectLayoutType();
				string text2 = ((InputIconsManagerSO.Instance.textDisplayLanguage == InputIconsManagerSO.TextDisplayLanguage.EnglishOnly) ? "QWERTY" : text);
				if (forceLayoutChange || (!string.IsNullOrEmpty(lastKnownLayoutType) && lastKnownLayoutType != text2))
				{
					new InputIconsKeyboardProcessor().HandleKeyboardLayoutChangeStatic(text2);
				}
				lastKnownLayoutType = text2;
			}
		}

		private void HandleKeyboardLayoutChangeStatic(string newLayoutType)
		{
			HandleKeyboardLayoutChange(newLayoutType);
		}

		public string GetKeyboardString(InputBinding binding, bool forStyleOpeningTag)
		{
			bool flag = Keyboard.current != null;
			string text = "";
			if (flag && !isHandlingLayoutChange)
			{
				text = DetectLayoutType();
				if (!string.IsNullOrEmpty(lastKnownLayoutType) && lastKnownLayoutType != text)
				{
					HandleKeyboardLayoutChange(text);
				}
				lastKnownLayoutType = text;
			}
			if (flag && cachedKeyboardStrings.TryGetValue(binding, out var value))
			{
				return value;
			}
			string effectivePath = binding.effectivePath;
			if (string.IsNullOrEmpty(effectivePath))
			{
				return InputIconsManagerSO.Instance.textDisplayForUnboundActions;
			}
			string text2 = GetTextAfterSlash(effectivePath);
			if (flag)
			{
				text = DetectLayoutType();
			}
			KeyControl keyControl = InputSystem.FindControl(effectivePath) as KeyControl;
			if (!forStyleOpeningTag && keyControl != null)
			{
				if (IsSpecialCharacterKey(text2))
				{
					string englishLayoutKeyName = GetEnglishLayoutKeyName(text2);
					if (flag)
					{
						cachedKeyboardStrings[binding] = englishLayoutKeyName;
					}
					return englishLayoutKeyName;
				}
				if (InputIconsManagerSO.Instance.textDisplayLanguage == InputIconsManagerSO.TextDisplayLanguage.SystemLanguage && IsCurrentLayoutSupported())
				{
					string displayName = keyControl.displayName;
					if (flag)
					{
						cachedKeyboardStrings[binding] = displayName;
					}
					return displayName;
				}
				string text3 = binding.ToDisplayString();
				if (flag)
				{
					cachedKeyboardStrings[binding] = text3;
				}
				return text3;
			}
			if (keyControl != null)
			{
				if (IsSpecialCharacterKey(text2))
				{
					text2 = GetEnglishLayoutKeyName(text2);
				}
				else
				{
					bool flag2 = InputIconsManagerSO.Instance.textDisplayLanguage == InputIconsManagerSO.TextDisplayLanguage.SystemLanguage && IsCurrentLayoutSupported();
					if (text2.Length == 1)
					{
						if (char.IsDigit(text2[0]))
						{
							text2 = GetEnglishLayoutKeyName(text2);
						}
						else if (char.IsLetter(text2[0]) && flag2)
						{
							text2 = keyControl.displayName;
						}
					}
					else if (keyControl.displayName.Length == 1 && char.IsLetter(keyControl.displayName[0]) && flag2)
					{
						text2 = keyControl.displayName;
					}
				}
			}
			string keyName = text2.Replace(" ", "");
			keyName = GetCorrectKeyForSpecialCases(keyName);
			if (flag)
			{
				cachedKeyboardStrings[binding] = keyName;
			}
			return keyName;
		}

		private void HandleKeyboardLayoutChange(string newLayoutType)
		{
			isHandlingLayoutChange = true;
			try
			{
				ClearCache();
				InputIconsManagerSO.Instance.UpdateInputStyleData();
				InputIconsManagerSO.RefreshCurrentInputDeviceSprites();
				if (Keyboard.current != null)
				{
					InputIconsManagerSO.onControlsChanged?.Invoke(Keyboard.current);
				}
			}
			finally
			{
				isHandlingLayoutChange = false;
			}
		}

		private bool IsSpecialCharacterKey(string keyName)
		{
			return SpecialCharacterKeys.Contains(keyName.ToLower());
		}

		private string GetEnglishLayoutKeyName(string keyName)
		{
			return keyName.ToLower() switch
			{
				"minus" => "Minus", 
				"equals" => "Equals", 
				"leftbracket" => "LeftBracket", 
				"rightbracket" => "RightBracket", 
				"backslash" => "Backslash", 
				"semicolon" => "Semicolon", 
				"quote" => "Quote", 
				"comma" => "Comma", 
				"period" => "Period", 
				"slash" => "Slash", 
				"grave" => "Backquote", 
				"1" => "Digit1", 
				"2" => "Digit2", 
				"3" => "Digit3", 
				"4" => "Digit4", 
				"5" => "Digit5", 
				"6" => "Digit6", 
				"7" => "Digit7", 
				"8" => "Digit8", 
				"9" => "Digit9", 
				"0" => "Digit0", 
				_ => keyName, 
			};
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

		public string GetHumanReadableActionName(InputAction action, InputBinding binding, string controlSchemeName)
		{
			if (action == null)
			{
				return "";
			}
			if (binding.isComposite)
			{
				return GetHumanReadableActionNameOfComposite(action, binding, controlSchemeName);
			}
			bool forStyleOpeningTag = false;
			return GetKeyboardString(binding, forStyleOpeningTag);
		}

		public string GetHumanReadableActionNameOfComposite(InputAction action, InputBinding binding, string controlSchemeName)
		{
			if (action == null)
			{
				return "";
			}
			string text = "";
			bool flag = false;
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (flag)
				{
					break;
				}
				if (!(action.bindings[i] == binding) || !binding.isComposite)
				{
					continue;
				}
				flag = true;
				bool flag2 = true;
				for (int j = i; j < action.bindings.Count; j++)
				{
					if (action.bindings[j].isComposite)
					{
						flag2 = true;
						continue;
					}
					if (BindingGroupContainsControlScheme(action.bindings[j].groups, controlSchemeName))
					{
						if (text.Length > 0)
						{
							text = ((!flag2) ? (text + ", ") : (text + InputIconsManagerSO.Instance.multipleInputsDelimiter));
						}
						text += GetHumanReadableActionName(action, action.bindings[j], controlSchemeName);
					}
					flag2 = false;
				}
			}
			return text;
		}

		private string GetTextAfterSlash(string input)
		{
			int num = input.IndexOf(">/");
			if (num != -1)
			{
				return input.Substring(num + 2);
			}
			return input;
		}

		private bool IsNumber(char c)
		{
			int num = Convert.ToInt32(c);
			if (num >= 48)
			{
				return num <= 57;
			}
			return false;
		}

		private bool IsLetter(char c)
		{
			int num = Convert.ToInt32(c);
			if (num < 65 || num > 90)
			{
				if (num >= 97)
				{
					return num <= 122;
				}
				return false;
			}
			return true;
		}

		private bool BindingGroupContainsControlScheme(string group, string controlScheme)
		{
			string[] array = group.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Trim().ToUpper() == controlScheme.Trim().ToUpper())
				{
					return true;
				}
			}
			return false;
		}

		public static void ClearCache()
		{
			cachedKeyboardStrings.Clear();
		}

		public static int GetCacheSize()
		{
			return cachedKeyboardStrings.Count;
		}

		public static bool IsBindingCached(InputBinding binding)
		{
			return cachedKeyboardStrings.ContainsKey(binding);
		}

		public static void ResetLayoutTracking()
		{
			lastKnownLayoutType = "";
			InputIconsLogger.Log("Keyboard layout tracking reset");
		}

		public static string GetCurrentKeyboardLayoutType()
		{
			return DetectLayoutType();
		}

		public static string GetLastKnownKeyboardLayoutType()
		{
			return lastKnownLayoutType;
		}
	}
}
