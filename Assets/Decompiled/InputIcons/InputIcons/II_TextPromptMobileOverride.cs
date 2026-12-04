using System;
using System.Collections.Generic;
using UnityEngine;

namespace InputIcons
{
	[RequireComponent(typeof(II_TextPrompt))]
	public class II_TextPromptMobileOverride : MonoBehaviour
	{
		[Serializable]
		public class MobileActionTagOverrides
		{
			public bool allowSpriteTinting;

			public List<string> selectedNames = new List<string>();
		}

		public bool overrideEverywhere;

		public List<MobileActionTagOverrides> spriteNames = new List<MobileActionTagOverrides>();

		private II_TextPrompt textPrompt => GetComponent<II_TextPrompt>();

		private void OnEnable()
		{
			II_TextPrompt iI_TextPrompt = textPrompt;
			iI_TextPrompt.onTextUpdated = (II_TextPrompt.OnTextUpdated)Delegate.Combine(iI_TextPrompt.onTextUpdated, new II_TextPrompt.OnTextUpdated(UpdateText));
			UpdateText();
		}

		private void OnDisable()
		{
			II_TextPrompt iI_TextPrompt = textPrompt;
			iI_TextPrompt.onTextUpdated = (II_TextPrompt.OnTextUpdated)Delegate.Remove(iI_TextPrompt.onTextUpdated, new II_TextPrompt.OnTextUpdated(UpdateText));
		}

		public void UpdateText()
		{
			if (overrideEverywhere)
			{
				OverrideSprites();
			}
		}

		public void OverrideSprites()
		{
			InputIconSetMobileSO inputIconSetMobileSO = InputIconSetConfiguratorSO.Instance.mobileIconSet as InputIconSetMobileSO;
			string text = textPrompt.originalText;
			for (int i = 0; i < spriteNames.Count; i++)
			{
				string text2 = "";
				for (int j = 0; j < spriteNames[i].selectedNames.Count; j++)
				{
					text2 += inputIconSetMobileSO.GetSpriteTag(spriteNames[i].selectedNames[j], spriteNames[i].allowSpriteTinting);
				}
				text = ProcessCustomTags(text, text2);
			}
			textPrompt.UpdateDisplayedTextSilent(text);
		}

		private string ProcessCustomTags(string currentText, string spriteTag)
		{
			string text = currentText;
			int num = -1;
			for (int i = 0; i < text.Length; i++)
			{
				if (text.IndexOf(InputIconsManagerSO.TEXT_TAG_VALUE, i) == i)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				text = text.Substring(0, num) + spriteTag + text.Substring(num + InputIconsManagerSO.TEXT_TAG_VALUE.Length);
				currentText = text;
			}
			return currentText;
		}

		public void ResetToNormalText()
		{
			textPrompt.SetText(textPrompt.originalText, invokeEvent: false);
		}
	}
}
