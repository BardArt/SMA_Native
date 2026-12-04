using System;
using System.Collections.Generic;
using UnityEngine;

namespace InputIcons
{
	[RequireComponent(typeof(II_SpritePrompt))]
	public class II_SpritePromptMobileOverride : MonoBehaviour
	{
		[Serializable]
		public class MobileActionSpriteOverrides
		{
			public SpriteRenderer displayRenderer;

			public string selectedName;
		}

		public bool overrideEverywhere;

		public List<MobileActionSpriteOverrides> spriteOverrides = new List<MobileActionSpriteOverrides>();

		private II_SpritePrompt spritePrompt => GetComponent<II_SpritePrompt>();

		private void OnEnable()
		{
			II_SpritePrompt iI_SpritePrompt = spritePrompt;
			iI_SpritePrompt.onSpritesUpdated = (II_SpritePrompt.OnSpritesUpdated)Delegate.Combine(iI_SpritePrompt.onSpritesUpdated, new II_SpritePrompt.OnSpritesUpdated(UpdateSprites));
			UpdateSprites();
		}

		private void OnDisable()
		{
			II_SpritePrompt iI_SpritePrompt = spritePrompt;
			iI_SpritePrompt.onSpritesUpdated = (II_SpritePrompt.OnSpritesUpdated)Delegate.Remove(iI_SpritePrompt.onSpritesUpdated, new II_SpritePrompt.OnSpritesUpdated(UpdateSprites));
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
				spriteOverrides[i].displayRenderer.sprite = sprite;
			}
		}

		public void ResetToNormal()
		{
			spritePrompt.UpdateDisplayedSprites(invokeEvent: false);
		}
	}
}
