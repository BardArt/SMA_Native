using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[AddComponentMenu("Dialogue System/UI/Override/Override Display Settings")]
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/override_display_settings.html")]
	public class OverrideDisplaySettings : OverrideUIBase
	{
		[Tooltip("Use these display settings for this GameObject.")]
		public DisplaySettings displaySettings;
	}
}
