using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[AddComponentMenu("Dialogue System/UI/Override/Override Dialogue UI")]
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/override_dialogue_u_i.html")]
	public class OverrideDialogueUI : OverrideUIBase
	{
		[Tooltip("Use this dialogue UI for this GameObject.")]
		public GameObject ui;
	}
}
