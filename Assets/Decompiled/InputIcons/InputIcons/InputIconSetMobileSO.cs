using System.Collections.Generic;
using UnityEngine;

namespace InputIcons
{
	[CreateAssetMenu(fileName = "IconSet", menuName = "Input Icons/Input Icon Set/Mobile Icon Set", order = 503)]
	public class InputIconSetMobileSO : InputIconSetBasicSO
	{
		public List<InputSpriteData> inputKeys = new List<InputSpriteData>();

		public List<string> GetAvailableTags()
		{
			List<InputSpriteData> allInputSpriteData = GetAllInputSpriteData();
			List<string> list = new List<string>();
			for (int i = 0; i < allInputSpriteData.Count; i++)
			{
				list.Add(allInputSpriteData[i].textMeshStyleTag);
			}
			return list;
		}

		public override List<InputSpriteData> GetAllInputSpriteData()
		{
			List<InputSpriteData> list = new List<InputSpriteData>(inputKeys);
			list.Add(unboundData);
			list.Add(fallbackData);
			for (int i = 0; i < customContextIcons.Count; i++)
			{
				list.Add(new InputSpriteData(customContextIcons[i].textMeshStyleTag, customContextIcons[i].customInputContextSprite, customContextIcons[i].textMeshStyleTag, customContextIcons[i].fontCode));
			}
			return list;
		}

		public override void TryGrabSprites()
		{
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
	}
}
