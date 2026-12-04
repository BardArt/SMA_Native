using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.DialogueSystem
{
	[AddComponentMenu("Dialogue System/UI/Unity UI/Effects/Unity UI Color Text")]
	public class UnityUIColorText : MonoBehaviour
	{
		public Color color;

		public Text text;

		private Color originalColor;

		private void Awake()
		{
			if (text == null)
			{
				text = GetComponentInChildren<Text>();
			}
			if (text != null)
			{
				originalColor = text.color;
			}
		}

		public void ApplyColor()
		{
			if (text != null)
			{
				originalColor = text.color;
				text.color = color;
			}
		}

		public void UndoColor()
		{
			if (text != null)
			{
				text.color = originalColor;
			}
		}
	}
}
