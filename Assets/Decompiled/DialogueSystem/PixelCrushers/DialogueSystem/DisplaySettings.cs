using System;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class DisplaySettings
	{
		[Serializable]
		public class LocalizationSettings
		{
			[Tooltip("Current language, or blank to use the default language.")]
			public string language = string.Empty;

			[Tooltip("Use the system language at startup.")]
			public bool useSystemLanguage;

			[Tooltip("Optional localized text for alerts and other general text.")]
			public LocalizedTextTable localizedText;
		}

		[Serializable]
		public class SubtitleSettings
		{
			public enum ContinueButtonMode
			{
				Never,
				Always,
				Optional,
				OptionalBeforeResponseMenu,
				NotBeforeResponseMenu,
				OptionalBeforePCAutoresponseOrMenu,
				NotBeforePCAutoresponseOrMenu,
				OptionalForPC,
				NotForPC,
				OptionalForPCOrBeforeResponseMenu,
				NotForPCOrBeforeResponseMenu,
				OptionalForPCOrBeforePCAutoresponseOrMenu,
				NotForPCOrBeforePCAutoresponseOrMenu
			}

			[Tooltip("Show NPC subtitle text while NPC speaks a line of dialogue.")]
			public bool showNPCSubtitlesDuringLine = true;

			[Tooltip("Show NPC subtitle reminder text while showing the player response menu.")]
			public bool showNPCSubtitlesWithResponses = true;

			[Tooltip("Show PC subtitle text while PC speaks a line of dialogue.")]
			public bool showPCSubtitlesDuringLine;

			[Tooltip("Allow PC subtitles to be used for reminder text while showing the response menu.")]
			public bool allowPCSubtitleReminders;

			[Tooltip("If the PC's subtitle came from a response menu selection, don't show the subtitle even if Show PC Subtitles During Line is ticked.")]
			public bool skipPCSubtitleAfterResponseMenu;

			[Tooltip("Used to compute default duration to display subtitle. Typewriter effects have their own separate setting.")]
			public float subtitleCharsPerSecond = 30f;

			[Tooltip("Minimum default duration to display subtitle.")]
			public float minSubtitleSeconds = 2f;

			public ContinueButtonMode continueButton;

			[Tooltip("Convert [em#] tags to rich text codes.")]
			public bool richTextEmphases;

			[Tooltip("Send OnSequenceStart and OnSequenceEnd messages with every dialogue entry's sequence.")]
			public bool informSequenceStartAndEnd;
		}

		[Serializable]
		public class CameraSettings
		{
			[Tooltip("Camera or prefab to use for sequences. If unassigned, sequences use the current main camera.")]
			public Camera sequencerCamera;

			[Tooltip("If assigned, use instead of Sequencer Camera -- for example, Oculus VR GameObject. Can't be a prefab.")]
			public GameObject alternateCameraObject;

			[Tooltip("Camera angle object or prefab. If unassigned, uses default camera angle definitions.")]
			public GameObject cameraAngles;

			[Tooltip("Used when a dialogue entry doesn't define its own Sequence. Set to Delay({{end}}) to leave the camera untouched.")]
			public string defaultSequence = "Delay({{end}})";

			[Tooltip("If defined, overrides Default Sequence for player (PC) lines only.")]
			public string defaultPlayerSequence = string.Empty;

			[Tooltip("Used when a dialogue entry doesn't define its own Response Menu Sequence.")]
			public string defaultResponseMenuSequence = string.Empty;

			[Tooltip("Format to use for the 'entrytag' keyword.")]
			public EntrytagFormat entrytagFormat;

			[HideInInspector]
			public bool disableInternalSequencerCommands;
		}

		[Serializable]
		public class InputSettings
		{
			[Tooltip("Show the response menu even if there's only one response.")]
			public bool alwaysForceResponseMenu = true;

			[Tooltip("Include responses whose Conditions are false. typically shown in a disabled state.")]
			public bool includeInvalidEntries;

			[Tooltip("If nonzero, the duration in seconds until the response menu times out.")]
			public float responseTimeout;

			[Tooltip("What to do if the response menu times out.")]
			public ResponseTimeoutAction responseTimeoutAction;

			[Tooltip("The [em#] tag to wrap around responses that have been previously chosen.")]
			public EmTag emTagForOldResponses;

			[Tooltip("The [em#] tag to wrap around invalid responses. These responses are only shown if Include Invalid Entries is ticked.")]
			public EmTag emTagForInvalidResponses;

			public string[] qteButtons = new string[2] { "Fire1", "Fire2" };

			[Tooltip("Cancels subtitle sequences.")]
			public InputTrigger cancel = new InputTrigger(KeyCode.Escape);

			[Tooltip("Cancels the active conversation.")]
			public InputTrigger cancelConversation = new InputTrigger(KeyCode.Escape);
		}

		[Serializable]
		public class BarkSettings
		{
			[Tooltip("Allow barks to play during conversations.")]
			public bool allowBarksDuringConversations = true;

			[Tooltip("Show barks for this many characters per second. If zero, use Subtitle Settings > Subtitle Chars Per Second.")]
			public float barkCharsPerSecond;

			[Tooltip("Show barks  for at least this many seconds. If zero, use Subtitle Settings > Min Subtitle Seconds.")]
			public float minBarkSeconds;
		}

		[Serializable]
		public class AlertSettings
		{
			[Tooltip("Allow the dialogue UI to show alerts during conversations.")]
			public bool allowAlertsDuringConversations;

			[Tooltip("If nonzero, check Variable['Alert'] at this frequency to show alert messages.")]
			public float alertCheckFrequency;

			[Tooltip("Show alerts for this many characters per second. If zero, use Subtitle Settings > Subtitle Chars Per Second.")]
			public float alertCharsPerSecond;

			[Tooltip("Show alerts for at least this many seconds. If zero, use Subtitle Settings > Min Subtitle Seconds.")]
			public float minAlertSeconds;
		}

		[HideInInspector]
		public ConversationOverrideDisplaySettings conversationOverrideSettings;

		[Tooltip("Assign a GameObject that contains an active dialogue UI component.")]
		public GameObject dialogueUI;

		public LocalizationSettings localizationSettings = new LocalizationSettings();

		public SubtitleSettings subtitleSettings = new SubtitleSettings();

		public CameraSettings cameraSettings = new CameraSettings();

		public InputSettings inputSettings = new InputSettings();

		public BarkSettings barkSettings = new BarkSettings();

		public AlertSettings alertSettings = new AlertSettings();

		public bool ShouldUseOverrides()
		{
			return conversationOverrideSettings != null && conversationOverrideSettings.useOverrides;
		}

		public bool ShouldUseSubtitleOverrides()
		{
			return ShouldUseOverrides() && conversationOverrideSettings.overrideSubtitleSettings;
		}

		public bool GetShowNPCSubtitlesDuringLine()
		{
			return ShouldUseSubtitleOverrides() ? conversationOverrideSettings.showNPCSubtitlesDuringLine : (subtitleSettings == null || subtitleSettings.showNPCSubtitlesDuringLine);
		}

		public bool GetShowNPCSubtitlesWithResponses()
		{
			return ShouldUseSubtitleOverrides() ? conversationOverrideSettings.showNPCSubtitlesWithResponses : (subtitleSettings == null || subtitleSettings.showNPCSubtitlesWithResponses);
		}

		public bool GetShowPCSubtitlesDuringLine()
		{
			return ShouldUseSubtitleOverrides() ? conversationOverrideSettings.showPCSubtitlesDuringLine : (subtitleSettings == null || subtitleSettings.showPCSubtitlesDuringLine);
		}

		public bool GetSkipPCSubtitleAfterResponseMenu()
		{
			return ShouldUseSubtitleOverrides() ? conversationOverrideSettings.skipPCSubtitleAfterResponseMenu : (subtitleSettings == null || subtitleSettings.skipPCSubtitleAfterResponseMenu);
		}

		public float GetSubtitleCharsPerSecond()
		{
			return ShouldUseSubtitleOverrides() ? conversationOverrideSettings.subtitleCharsPerSecond : ((subtitleSettings == null) ? 30f : subtitleSettings.subtitleCharsPerSecond);
		}

		public float GetMinSubtitleSeconds()
		{
			return ShouldUseSubtitleOverrides() ? conversationOverrideSettings.minSubtitleSeconds : ((subtitleSettings == null) ? 2f : subtitleSettings.minSubtitleSeconds);
		}

		public SubtitleSettings.ContinueButtonMode GetContinueButtonMode()
		{
			return ShouldUseSubtitleOverrides() ? conversationOverrideSettings.continueButton : ((subtitleSettings != null) ? subtitleSettings.continueButton : SubtitleSettings.ContinueButtonMode.Never);
		}

		public bool ShouldUseSequenceOverrides()
		{
			return ShouldUseOverrides() && conversationOverrideSettings.overrideSequenceSettings;
		}

		public string GetDefaultSequence()
		{
			return (ShouldUseSequenceOverrides() && !string.IsNullOrEmpty(conversationOverrideSettings.defaultSequence)) ? conversationOverrideSettings.defaultSequence : ((cameraSettings == null) ? string.Empty : cameraSettings.defaultSequence);
		}

		public string GetDefaultPlayerSequence()
		{
			return (ShouldUseSequenceOverrides() && !string.IsNullOrEmpty(conversationOverrideSettings.defaultPlayerSequence)) ? conversationOverrideSettings.defaultPlayerSequence : ((cameraSettings == null) ? string.Empty : cameraSettings.defaultPlayerSequence);
		}

		public string GetDefaultResponseMenuSequence()
		{
			return (ShouldUseSequenceOverrides() && !string.IsNullOrEmpty(conversationOverrideSettings.defaultResponseMenuSequence)) ? conversationOverrideSettings.defaultResponseMenuSequence : ((cameraSettings == null) ? string.Empty : cameraSettings.defaultResponseMenuSequence);
		}

		public bool ShouldUseInputOverrides()
		{
			return ShouldUseOverrides() && conversationOverrideSettings.overrideInputSettings;
		}

		public bool GetAlwaysForceResponseMenu()
		{
			return ShouldUseInputOverrides() ? conversationOverrideSettings.alwaysForceResponseMenu : (inputSettings == null || inputSettings.alwaysForceResponseMenu);
		}

		public float GetResponseTimeout()
		{
			return ShouldUseInputOverrides() ? conversationOverrideSettings.responseTimeout : ((inputSettings == null) ? 0f : inputSettings.responseTimeout);
		}
	}
}
