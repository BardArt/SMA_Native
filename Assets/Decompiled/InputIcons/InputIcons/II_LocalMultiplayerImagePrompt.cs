using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace InputIcons
{
	public class II_LocalMultiplayerImagePrompt : MonoBehaviour
	{
		[Serializable]
		public class ImagePromptData : II_LocalMultiplayerSpritePrompt.II_PromptDataLocalMultiplayer
		{
			public Image image;

			public ImagePromptData()
			{
			}

			public ImagePromptData(ImagePromptData data)
				: base(data)
			{
				if (data != null)
				{
					image = data.image;
				}
			}

			public static List<ImagePromptData> CloneList(List<ImagePromptData> originalList)
			{
				if (originalList == null)
				{
					return null;
				}
				List<ImagePromptData> list = new List<ImagePromptData>();
				foreach (ImagePromptData original in originalList)
				{
					ImagePromptData item = new ImagePromptData(original);
					list.Add(item);
				}
				return list;
			}

			public void UpdateDisplayedSprite()
			{
				if (actionReference == null)
				{
					if (image != null)
					{
						image.sprite = null;
					}
				}
				else if ((bool)image)
				{
					Sprite keySprite = GetKeySprite();
					if (keySprite != null)
					{
						image.sprite = keySprite;
					}
				}
			}
		}

		public List<ImagePromptData> spritePromptDatas = new List<ImagePromptData>();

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
			foreach (ImagePromptData spritePromptData in spritePromptDatas)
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
			foreach (ImagePromptData spritePromptData in spritePromptDatas)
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
