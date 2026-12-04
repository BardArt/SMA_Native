using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace InputIcons
{
	public class II_ImagePrompt : MonoBehaviour
	{
		public delegate void OnImagesUpdated();

		[Serializable]
		public class ImagePromptData : II_SpritePrompt.II_PromptData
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
					image.sprite = GetKeySprite();
				}
			}
		}

		public List<ImagePromptData> spritePromptDatas = new List<ImagePromptData>();

		public OnImagesUpdated onImagesUpdated;

		private void Start()
		{
			UpdateDisplayedImages();
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Combine(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateDisplayedImages));
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Combine(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(UpdateDisplayedSprites));
		}

		private void OnEnable()
		{
			UpdateDisplayedImages();
		}

		private void OnDestroy()
		{
			InputIconsManagerSO.onBindingsChanged = (InputIconsManagerSO.OnBindingsChanged)Delegate.Remove(InputIconsManagerSO.onBindingsChanged, new InputIconsManagerSO.OnBindingsChanged(UpdateDisplayedImages));
			InputIconsManagerSO.onControlsChanged = (InputIconsManagerSO.OnControlsChanged)Delegate.Remove(InputIconsManagerSO.onControlsChanged, new InputIconsManagerSO.OnControlsChanged(UpdateDisplayedSprites));
		}

		public void UpdateDisplayedImages()
		{
			UpdateDisplayedImages(invokeEvent: true);
		}

		public void UpdateDisplayedImages(bool invokeEvent = true)
		{
			foreach (ImagePromptData spritePromptData in spritePromptDatas)
			{
				spritePromptData.UpdateDisplayedSprite();
			}
			if (invokeEvent)
			{
				onImagesUpdated?.Invoke();
			}
		}

		private void UpdateDisplayedSprites(InputDevice inputDevice)
		{
			UpdateDisplayedImages();
		}
	}
}
