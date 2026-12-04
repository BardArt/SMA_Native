using System.Collections.Generic;
using UnityEngine;

namespace InputIcons
{
	[CreateAssetMenu(fileName = "IconSet", menuName = "Input Icons/Input Icon Set/Keyboard Icon Set", order = 501)]
	public class InputIconSetKeyboardSO : InputIconSetBasicSO
	{
		public InputSpriteData mouse;

		public InputSpriteData mouse_left;

		public InputSpriteData mouse_right;

		public InputSpriteData mouse_middle;

		public List<InputSpriteData> inputKeys = new List<InputSpriteData>();

		private void Awake()
		{
			InitializeMouseButtons();
		}

		public void InitializeMouseButtons()
		{
			mouse = new InputSpriteData("Mouse Simple", mouse.sprite, "Delta", mouse.fontCode);
			mouse_left = new InputSpriteData("Mouse Left", mouse_left.sprite, "LeftButton", mouse_left.fontCode);
			mouse_right = new InputSpriteData("Mouse Right", mouse_right.sprite, "RightButton", mouse_right.fontCode);
			mouse_middle = new InputSpriteData("Mouse Middle", mouse_middle.sprite, "MiddleButton", mouse_middle.fontCode);
		}

		public override List<InputSpriteData> GetAllInputSpriteData()
		{
			List<InputSpriteData> list = new List<InputSpriteData>(inputKeys);
			list.Add(unboundData);
			list.Add(fallbackData);
			list.Add(mouse);
			list.Add(mouse_left);
			list.Add(mouse_right);
			list.Add(mouse_middle);
			for (int i = 0; i < customContextIcons.Count; i++)
			{
				list.Add(new InputSpriteData(customContextIcons[i].textMeshStyleTag, customContextIcons[i].customInputContextSprite, customContextIcons[i].textMeshStyleTag, customContextIcons[i].fontCode));
			}
			return list;
		}

		public override void ApplyFontCodes(List<KeyValuePair<string, string>> fontCodes)
		{
			List<InputSpriteData> allInputSpriteData = GetAllInputSpriteData();
			for (int i = 0; i < fontCodes.Count; i++)
			{
				for (int j = 0; j < allInputSpriteData.Count; j++)
				{
					if (fontCodes[i].Key == allInputSpriteData[j].textMeshStyleTag)
					{
						allInputSpriteData[j].SetFontCode(fontCodes[i].Value);
					}
				}
				for (int k = 0; k < customContextIcons.Count; k++)
				{
					if (fontCodes[i].Key == customContextIcons[k].textMeshStyleTag)
					{
						customContextIcons[k].fontCode = fontCodes[i].Value;
					}
				}
			}
		}

		public override void TryGrabSprites()
		{
		}

		private Sprite GetKeySprite(List<Sprite> sprites, string keyName)
		{
			string text = keyName + "_Key";
			if (keyName.StartsWith("Digit"))
			{
				text = keyName.Substring(5) + "_key";
			}
			if (keyName.Contains("Arrow"))
			{
				string text2 = keyName;
				text2 = text2.Replace("Arrow", "");
				text2 = text2.ToUpper();
				text = "ARROW_" + text2 + "_KEY";
			}
			if (keyName.Contains("Ctrl"))
			{
				text = "ctrl_key";
			}
			if (keyName.Contains("Alt"))
			{
				text = "alt_key";
			}
			if (keyName.Equals("Delete"))
			{
				text = "del_key";
			}
			if (keyName.StartsWith("OEM") || keyName.Contains("Meta") || keyName.Contains("ContextMenu") || keyName.Contains("Windows") || keyName.Contains("Apple") || keyName.Contains("Command"))
			{
				text = "undefined_key";
			}
			text = text.ToUpper();
			for (int i = 0; i < sprites.Count; i++)
			{
				if (sprites[i].name.ToUpper().StartsWith(text))
				{
					return sprites[i];
				}
			}
			return null;
		}
	}
}
