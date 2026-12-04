using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PixelCrushers.DialogueSystem
{
	public static class UITools
	{
		public static Dictionary<Texture2D, Sprite> spriteCache = new Dictionary<Texture2D, Sprite>();

		private static UnityUIDialogueUI dialogueUI = null;

		public static void RequireEventSystem()
		{
			if (Object.FindObjectOfType<EventSystem>() == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning("Dialogue System: The scene is missing an EventSystem. Adding one.");
				}
				new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
			}
		}

		public static int GetAnimatorNameHash(AnimatorStateInfo animatorStateInfo)
		{
			return animatorStateInfo.fullPathHash;
		}

		public static void ClearSpriteCache()
		{
			spriteCache.Clear();
		}

		public static Sprite CreateSprite(Texture2D texture)
		{
			if (texture == null)
			{
				return null;
			}
			if (spriteCache.ContainsKey(texture))
			{
				return spriteCache[texture];
			}
			Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), Vector2.zero);
			spriteCache.Add(texture, sprite);
			return sprite;
		}

		public static string GetUIFormattedText(FormattedText formattedText)
		{
			if (formattedText == null)
			{
				return string.Empty;
			}
			if (formattedText.italic)
			{
				return "<i>" + formattedText.text + "</i>";
			}
			return formattedText.text;
		}

		public static void SendTextChangeMessage(Text text)
		{
			if (!(text == null))
			{
				if (dialogueUI == null)
				{
					dialogueUI = text.GetComponentInParent<UnityUIDialogueUI>();
				}
				if (!(dialogueUI == null))
				{
					dialogueUI.SendMessage("OnTextChange", text, SendMessageOptions.DontRequireReceiver);
				}
			}
		}

		public static void Select(Selectable selectable, bool allowStealFocus = true)
		{
			EventSystem current = EventSystem.current;
			if (!(current == null) && !(selectable == null) && (current.currentSelectedGameObject == null || allowStealFocus))
			{
				current.SetSelectedGameObject(selectable.gameObject);
				selectable.Select();
				selectable.OnSelect(null);
			}
		}
	}
}
