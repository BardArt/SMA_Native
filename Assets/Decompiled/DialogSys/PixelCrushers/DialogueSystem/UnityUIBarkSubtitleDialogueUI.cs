using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[AddComponentMenu("Dialogue System/UI/Unity UI/Dialogue/Bark Subtitle Dialogue UI")]
	public class UnityUIBarkSubtitleDialogueUI : UnityUIDialogueUI
	{
		public override void ShowSubtitle(Subtitle subtitle)
		{
			UnityUIBarkUI componentInChildren = subtitle.speakerInfo.transform.GetComponentInChildren<UnityUIBarkUI>();
			if (componentInChildren == null)
			{
				Debug.Log("Null bark UI: " + subtitle.formattedText.text);
			}
			else
			{
				componentInChildren.Bark(subtitle);
			}
			HideResponses();
		}
	}
}
