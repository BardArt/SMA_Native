using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace InputIcons
{
	[RequireComponent(typeof(II_ImagePrompt))]
	public class II_ImagePromptMobileOverride : MonoBehaviour
	{
		[Serializable]
		public class MobileActionSpriteOverrides
		{
			public Image displayImage;

			public string selectedName;
		}

		public bool overrideEverywhere;

		public List<MobileActionSpriteOverrides> spriteOverrides = new List<MobileActionSpriteOverrides>();

		private II_ImagePrompt imagePrompt => GetComponent<II_ImagePrompt>();

		private void OnEnable()
		{
			II_ImagePrompt iI_ImagePrompt = imagePrompt;
			iI_ImagePrompt.onImagesUpdated = (II_ImagePrompt.OnImagesUpdated)Delegate.Combine(iI_ImagePrompt.onImagesUpdated, new II_ImagePrompt.OnImagesUpdated(UpdateSprites));
			UpdateSprites();
		}

		private void OnDisable()
		{
			II_ImagePrompt iI_ImagePrompt = imagePrompt;
			iI_ImagePrompt.onImagesUpdated = (II_ImagePrompt.OnImagesUpdated)Delegate.Remove(iI_ImagePrompt.onImagesUpdated, new II_ImagePrompt.OnImagesUpdated(UpdateSprites));
		}

		public void UpdateSprites()
		{
			if (overrideEverywhere)
			{
				OverrideSprites();
			}
		}

		public void OverrideSprites()
		{
			InputIconSetMobileSO inputIconSetMobileSO = InputIconSetConfiguratorSO.Instance.mobileIconSet as InputIconSetMobileSO;
			for (int i = 0; i < spriteOverrides.Count; i++)
			{
				Sprite sprite = inputIconSetMobileSO.GetSprite(spriteOverrides[i].selectedName);
				spriteOverrides[i].displayImage.sprite = sprite;
			}
		}

		public void ResetToNormal()
		{
			imagePrompt.UpdateDisplayedImages(invokeEvent: false);
		}
	}
}
