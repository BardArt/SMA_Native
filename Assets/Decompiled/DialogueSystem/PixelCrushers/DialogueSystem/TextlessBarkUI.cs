using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[AddComponentMenu("Dialogue System/UI/Miscellaneous/Textless Bark UI")]
	public class TextlessBarkUI : MonoBehaviour, IBarkUI
	{
		public bool IsPlaying => false;

		public void Bark(Subtitle subtitle)
		{
		}

		public void Hide()
		{
		}
	}
}
