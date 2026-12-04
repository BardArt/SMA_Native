using UnityEngine;

namespace PixelCrushers.DialogueSystem.UnityGUI
{
	public static class UnityGUITools
	{
		public static void DrawText(Rect rect, string text, GUIStyle guiStyle, TextStyle textStyle = TextStyle.None)
		{
			if (textStyle == TextStyle.Outline || textStyle == TextStyle.Shadow)
			{
				Color textColor = guiStyle.normal.textColor;
				guiStyle.normal.textColor = new Color(0f, 0f, 0f, guiStyle.normal.textColor.a);
				GUI.Label(new Rect(rect.x + 1f, rect.y + 1f, rect.width, rect.height), text, guiStyle);
				if (textStyle == TextStyle.Outline)
				{
					GUI.Label(new Rect(rect.x + 1f, rect.y - 1f, rect.width, rect.height), text, guiStyle);
					GUI.Label(new Rect(rect.x - 1f, rect.y + 1f, rect.width, rect.height), text, guiStyle);
					GUI.Label(new Rect(rect.x - 1f, rect.y - 1f, rect.width, rect.height), text, guiStyle);
				}
				guiStyle.normal.textColor = textColor;
			}
			GUI.Label(rect, text, guiStyle);
		}

		public static void DrawText(Rect rect, string text, GUIStyle guiStyle, TextStyle textStyle, Color textStyleColor)
		{
			if (textStyle == TextStyle.Outline || textStyle == TextStyle.Shadow)
			{
				Color textColor = guiStyle.normal.textColor;
				guiStyle.normal.textColor = new Color(textStyleColor.r, textStyleColor.g, textStyleColor.b, guiStyle.normal.textColor.a);
				GUI.Label(new Rect(rect.x + 1f, rect.y + 1f, rect.width, rect.height), text, guiStyle);
				if (textStyle == TextStyle.Outline)
				{
					GUI.Label(new Rect(rect.x + 1f, rect.y - 1f, rect.width, rect.height), text, guiStyle);
					GUI.Label(new Rect(rect.x - 1f, rect.y + 1f, rect.width, rect.height), text, guiStyle);
					GUI.Label(new Rect(rect.x - 1f, rect.y - 1f, rect.width, rect.height), text, guiStyle);
				}
				guiStyle.normal.textColor = textColor;
			}
			GUI.Label(rect, text, guiStyle);
		}

		public static GUISkin GetValidGUISkin(GUISkin guiSkin)
		{
			return (!(guiSkin != null)) ? GetDialogueManagerGUISkin() : guiSkin;
		}

		public static GUISkin GetDialogueManagerGUISkin()
		{
			UnityDialogueUI unityDialogueUI = DialogueManager.DialogueUI as UnityDialogueUI;
			return (!(unityDialogueUI != null) || !(unityDialogueUI.guiRoot != null) || !(unityDialogueUI.guiRoot.guiSkin != null)) ? GUI.skin : unityDialogueUI.guiRoot.guiSkin;
		}

		public static GUIStyle GetGUIStyle(string guiStyleName, GUIStyle defaultGUIStyle)
		{
			GUIStyle gUIStyle = ((!string.IsNullOrEmpty(guiStyleName)) ? GUI.skin.FindStyle(guiStyleName) : null);
			return new GUIStyle(gUIStyle ?? defaultGUIStyle);
		}

		public static Color ColorWithAlpha(Color color, float alpha)
		{
			return new Color(color.r, color.g, color.b, alpha);
		}

		public static FontStyle ApplyBold(FontStyle fontStyle)
		{
			return (fontStyle != FontStyle.Italic) ? FontStyle.Bold : FontStyle.BoldAndItalic;
		}

		public static FontStyle ApplyItalic(FontStyle fontStyle)
		{
			return (fontStyle != FontStyle.Bold) ? FontStyle.Italic : FontStyle.BoldAndItalic;
		}

		public static GUIStyle ApplyFormatting(FormattedText formattingToApply, GUIStyle guiStyle)
		{
			if (guiStyle != null && formattingToApply != null)
			{
				if (formattingToApply.italic)
				{
					guiStyle.fontStyle = ApplyItalic(guiStyle.fontStyle);
				}
				if (formattingToApply.emphases != null && formattingToApply.emphases.Length > 0)
				{
					guiStyle.normal.textColor = formattingToApply.emphases[0].color;
					if (formattingToApply.emphases[0].bold)
					{
						guiStyle.fontStyle = ApplyBold(guiStyle.fontStyle);
					}
					if (formattingToApply.emphases[0].italic)
					{
						guiStyle.fontStyle = ApplyItalic(guiStyle.fontStyle);
					}
				}
			}
			return guiStyle;
		}
	}
}
