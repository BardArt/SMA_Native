using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	public class II_ImagePromptBehaviour : MonoBehaviour
	{
		public List<II_ImagePrompt.ImagePromptData> spritePromptDatas = new List<II_ImagePrompt.ImagePromptData>();

		private void Start()
		{
			UpdateDisplayedImages();
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Combine(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateDisplayedImages));
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Combine(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(UpdateDisplayedSprites));
		}

		private void OnDestroy()
		{
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Remove(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateDisplayedImages));
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Remove(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(UpdateDisplayedSprites));
		}

		public void UpdateDisplayedImages()
		{
			foreach (II_ImagePrompt.ImagePromptData spritePromptData in spritePromptDatas)
			{
				spritePromptData.UpdateDisplayedSprite();
			}
		}

		private void UpdateDisplayedSprites(InputDevice inputDevice)
		{
			UpdateDisplayedImages();
		}
	}
}
