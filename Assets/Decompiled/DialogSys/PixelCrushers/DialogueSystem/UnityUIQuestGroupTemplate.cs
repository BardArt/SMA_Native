using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/quest_log_window.html#questLogWindowUnityUI")]
	[AddComponentMenu("Dialogue System/UI/Unity UI/Quest/Unity UI Quest Group Template")]
	public class UnityUIQuestGroupTemplate : MonoBehaviour
	{
		[Header("Quest Group Heading")]
		[Tooltip("The quest group name")]
		public Text heading;

		public bool ArePropertiesAssigned => heading != null;

		public void Initialize()
		{
		}
	}
}
