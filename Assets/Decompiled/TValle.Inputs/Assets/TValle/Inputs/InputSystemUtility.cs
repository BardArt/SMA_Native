using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.TValle.Inputs
{
	public static class InputSystemUtility
	{
		private static readonly Dictionary<KeyCode, Key> keyCache = new Dictionary<KeyCode, Key>();

		public static Key ToKey(this KeyCode keyCode)
		{
			if (keyCache.TryGetValue(keyCode, out var value))
			{
				return value;
			}
			value = keyCode switch
			{
				KeyCode.Return => Key.Enter, 
				KeyCode.KeypadEnter => Key.NumpadEnter, 
				_ => ParseKey(keyCode), 
			};
			keyCache[keyCode] = value;
			return value;
		}

		private static Key ParseKey(KeyCode keyCode)
		{
			if (Enum.TryParse<Key>(keyCode.ToString(), out var result))
			{
				return result;
			}
			Debug.LogWarning($"No existe conversión para KeyCode.{keyCode}");
			return Key.None;
		}
	}
}
