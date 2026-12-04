using System;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class InputTrigger
	{
		[Tooltip("This key fires the trigger.")]
		public KeyCode key;

		[Tooltip("This button fires the trigger. The button name must be defined in your project's Input Settings.")]
		public string buttonName = string.Empty;

		public bool IsDown
		{
			get
			{
				if (DialogueManager.IsDialogueSystemInputDisabled())
				{
					return false;
				}
				return Input.GetKeyDown(key) || (!string.IsNullOrEmpty(buttonName) && DialogueManager.GetInputButtonDown(buttonName));
			}
		}

		public InputTrigger()
		{
		}

		public InputTrigger(KeyCode key)
		{
			this.key = key;
		}

		public InputTrigger(string buttonName)
		{
			this.buttonName = buttonName;
		}

		public InputTrigger(KeyCode key, string buttonName)
		{
			this.key = key;
			this.buttonName = buttonName;
		}
	}
}
