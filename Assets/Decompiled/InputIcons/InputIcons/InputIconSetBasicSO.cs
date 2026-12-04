using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace InputIcons
{
	public abstract class InputIconSetBasicSO : ScriptableObject
	{
		protected enum SearchPattern
		{
			One,
			All
		}

		public string iconSetName;

		public Color deviceDisplayColor;

		public TMP_FontAsset fontAsset;

		public InputSpriteData unboundData = new InputSpriteData("Unbound Sprite", null, "");

		public InputSpriteData fallbackData = new InputSpriteData("Fallback Sprite", null, "FallbackSprite");

		public List<CustomInputContextIcon> customContextIcons = new List<CustomInputContextIcon>();

		public bool HasSprite(string spriteName)
		{
			spriteName = InputIconsUtility.GetCorrectKeyForSpecialCases(spriteName);
			if (this is InputIconSetKeyboardSO)
			{
				spriteName = spriteName.Replace(" ", "");
			}
			List<InputSpriteData> allInputSpriteData = GetAllInputSpriteData();
			for (int i = 0; i < allInputSpriteData.Count; i++)
			{
				if (allInputSpriteData[i].textMeshStyleTag.ToUpper() == spriteName.ToUpper())
				{
					if (allInputSpriteData[i].sprite == null)
					{
						return false;
					}
					return true;
				}
			}
			return false;
		}

		public virtual Sprite GetSprite(string spriteName)
		{
			spriteName = InputIconsUtility.GetCorrectKeyForSpecialCases(spriteName);
			if (this is InputIconSetKeyboardSO)
			{
				spriteName = spriteName.Replace(" ", "");
			}
			List<InputSpriteData> allInputSpriteData = GetAllInputSpriteData();
			for (int i = 0; i < allInputSpriteData.Count; i++)
			{
				if (allInputSpriteData[i].textMeshStyleTag.ToUpper() == spriteName.ToUpper())
				{
					if (allInputSpriteData[i].sprite != null)
					{
						return allInputSpriteData[i].sprite;
					}
					return fallbackData.sprite;
				}
			}
			return unboundData.sprite;
		}

		public virtual List<Sprite> GetSprites(List<string> spriteNames)
		{
			List<Sprite> list = new List<Sprite>();
			GetAllInputSpriteData();
			foreach (string spriteName in spriteNames)
			{
				list.Add(GetSprite(spriteName));
			}
			return list;
		}

		public virtual List<Sprite> GetSprites(List<List<string>> spriteNameGroups)
		{
			List<Sprite> list = new List<Sprite>();
			GetAllInputSpriteData();
			foreach (List<string> spriteNameGroup in spriteNameGroups)
			{
				foreach (string item in spriteNameGroup)
				{
					list.Add(GetSprite(item));
				}
			}
			return list;
		}

		public virtual string GetSpriteTag(List<string> spriteNames, bool allowTinting)
		{
			string text = "";
			for (int i = 0; i < spriteNames.Count; i++)
			{
				text += GetSpriteTag(spriteNames[i], allowTinting);
			}
			return text;
		}

		public virtual string GetSpriteTag(List<List<string>> spriteNameGroups, bool allowTinting, string delimiter)
		{
			string text = "";
			for (int i = 0; i < spriteNameGroups.Count; i++)
			{
				if (i > 0)
				{
					text += delimiter;
				}
				for (int j = 0; j < spriteNameGroups[i].Count; j++)
				{
					text += GetSpriteTag(spriteNameGroups[i][j], allowTinting);
				}
			}
			return text;
		}

		public string GetSpriteTag(string keyName, bool allowTinting = false)
		{
			keyName = InputIconsUtility.GetCorrectKeyForSpecialCases(keyName);
			if (!HasSprite(keyName))
			{
				keyName = unboundData.textMeshStyleTag;
			}
			string text = InputIconsManagerSO.TEXT_OPENING_TAG_VALUE + "<sprite=\"" + iconSetName + "\" name=\"" + keyName.ToUpper() + "\"";
			if (allowTinting)
			{
				text += ", tint";
			}
			text += ">";
			return text + InputIconsManagerSO.TEXT_CLOSING_TAG_VALUE;
		}

		public string GetFontTag(string keyName)
		{
			keyName = InputIconsUtility.GetCorrectKeyForSpecialCases(keyName);
			if (!HasSprite(keyName))
			{
				keyName = unboundData.textMeshStyleTag;
			}
			string text = "";
			text = ((!(fontAsset != null)) ? "<font=\"InputIcons_Keyboard_Font SDF\"" : ("<font=\"" + fontAsset.name + "\""));
			text += ">";
			text = text + "\\u" + GetFontCode(keyName);
			return text + "</font>";
		}

		public string GetFontTag(List<string> keyNames)
		{
			string text = ((!(fontAsset != null)) ? "<font=\"InputIcons_Keyboard_Font SDF\">" : ("<font=\"" + fontAsset.name + "\">"));
			for (int i = 0; i < keyNames.Count; i++)
			{
				text = text + "\\u" + GetFontCode(keyNames[i]);
			}
			return text + "</font>";
		}

		public string GetFontTag(List<List<string>> spriteNameGroups, string delimiter)
		{
			string text = ((!(fontAsset != null)) ? "<font=\"InputIcons_Keyboard_Font SDF\">" : ("<font=\"" + fontAsset.name + "\">"));
			for (int i = 0; i < spriteNameGroups.Count; i++)
			{
				if (i > 0)
				{
					text += delimiter;
				}
				for (int j = 0; j < spriteNameGroups[i].Count; j++)
				{
					text = text + "\\u" + GetFontCode(spriteNameGroups[i][j]);
				}
			}
			return text;
		}

		public virtual string GetFontCode(string keyName)
		{
			keyName = InputIconsUtility.GetCorrectKeyForSpecialCases(keyName);
			List<InputSpriteData> allInputSpriteData = GetAllInputSpriteData();
			for (int i = 0; i < allInputSpriteData.Count; i++)
			{
				if (allInputSpriteData[i].textMeshStyleTag.ToUpper() == keyName.ToUpper())
				{
					return allInputSpriteData[i].fontCode;
				}
			}
			return unboundData.fontCode;
		}

		public abstract void TryGrabSprites();

		public abstract List<InputSpriteData> GetAllInputSpriteData();

		public abstract void ApplyFontCodes(List<KeyValuePair<string, string>> fontCodes);

		protected Sprite GetSpriteFromList(List<Sprite> spriteList, string[] spriteTags, SearchPattern pattern)
		{
			for (int i = 0; i < spriteList.Count; i++)
			{
				int num = 0;
				for (int j = 0; j < spriteTags.Length; j++)
				{
					if (spriteList[i].name.ToUpper().Contains(spriteTags[j].ToUpper()))
					{
						num++;
						if (pattern == SearchPattern.One)
						{
							return spriteList[i];
						}
					}
				}
				if (pattern == SearchPattern.All && num >= spriteTags.Length)
				{
					return spriteList[i];
				}
			}
			string text = "";
			for (int k = 0; k < spriteTags.Length; k++)
			{
				text = text + spriteTags[k].ToString() + " ";
			}
			return null;
		}

		protected List<Sprite> GetSpritesAtPath(string path)
		{
			return new List<Sprite>();
		}
	}
}
