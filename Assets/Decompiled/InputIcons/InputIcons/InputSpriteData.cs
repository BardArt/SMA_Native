using System;
using UnityEngine;

namespace InputIcons
{
	[Serializable]
	public class InputSpriteData
	{
		[HideInInspector]
		private string buttonName;

		public string textMeshStyleTag;

		public Sprite sprite;

		public string fontCode;

		public InputSpriteData(string buttonName, Sprite aSprite, string tag, string aFontCode = "")
		{
			this.buttonName = buttonName;
			sprite = aSprite;
			textMeshStyleTag = tag;
			fontCode = aFontCode;
		}

		public void SetFontCode(string code)
		{
			fontCode = code;
		}

		public string GetButtonName()
		{
			if (buttonName == "")
			{
				return textMeshStyleTag;
			}
			return buttonName;
		}
	}
}
