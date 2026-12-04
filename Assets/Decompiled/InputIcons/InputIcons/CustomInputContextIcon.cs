using System;
using UnityEngine;

namespace InputIcons
{
	[Serializable]
	public class CustomInputContextIcon
	{
		public Sprite customInputContextSprite;

		public string fontCode;

		public string textMeshStyleTag;

		public CustomInputContextIcon(Sprite customInputContextSprite, string fontCode, string textMeshStyleTag)
		{
			this.customInputContextSprite = customInputContextSprite;
			this.fontCode = fontCode;
			this.textMeshStyleTag = textMeshStyleTag;
		}
	}
}
