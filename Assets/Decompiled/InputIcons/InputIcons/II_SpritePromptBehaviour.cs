using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	public class II_SpritePromptBehaviour : MonoBehaviour
	{
		public List<II_SpritePrompt.SpritePromptData> spritePromptDatas = new List<II_SpritePrompt.SpritePromptData>();

		private void Start()
		{
			UpdateDisplayedSprites();
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Combine(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateDisplayedSprites));
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Combine(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(UpdateDisplayedSprites));
		}

		private void OnDestroy()
		{
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Remove(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateDisplayedSprites));
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Remove(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(UpdateDisplayedSprites));
		}

		public void UpdateDisplayedSprites()
		{
			foreach (II_SpritePrompt.SpritePromptData spritePromptData in spritePromptDatas)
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
