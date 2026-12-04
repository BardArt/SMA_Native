using System;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class ConversationOverrideDisplaySettings
	{
		public bool useOverrides;

		public bool overrideSubtitleSettings;

		public bool showNPCSubtitlesDuringLine = true;

		public bool showNPCSubtitlesWithResponses = true;

		public bool showPCSubtitlesDuringLine;

		public bool skipPCSubtitleAfterResponseMenu;

		public float subtitleCharsPerSecond = 30f;

		public float minSubtitleSeconds = 2f;

		public DisplaySettings.SubtitleSettings.ContinueButtonMode continueButton;

		public bool overrideSequenceSettings;

		public string defaultSequence;

		public string defaultPlayerSequence;

		public string defaultResponseMenuSequence;

		public bool overrideInputSettings;

		public bool alwaysForceResponseMenu = true;

		public float responseTimeout;
	}
}
