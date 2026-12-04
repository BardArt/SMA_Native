using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[AddComponentMenu("Dialogue System/UI/Unity UI/Dialogue/Override/Override Unity UI Dialogue Controls")]
	public class OverrideUnityUIDialogueControls : MonoBehaviour
	{
		[Tooltip("Use these controls when playing subtitles through this actor")]
		public UnityUISubtitleControls subtitle;

		[Tooltip("Use these controls when showing subtitle reminders for actor")]
		public UnityUISubtitleControls subtitleReminder;

		[Tooltip("Use these controls when showing a response menu involving this actor")]
		public UnityUIResponseMenuControls responseMenu;

		private bool checkedContinueButton;

		public virtual void Start()
		{
			if (subtitle != null)
			{
				subtitle.SetActive(value: false);
			}
			if (subtitleReminder != null)
			{
				subtitleReminder.SetActive(value: false);
			}
			if (responseMenu != null)
			{
				responseMenu.SetActive(value: false);
			}
		}

		public virtual void ApplyToDialogueUI(UnityUIDialogueUI ui)
		{
			if (checkedContinueButton)
			{
				return;
			}
			if (subtitle != null && subtitle.continueButton != null)
			{
				if (subtitle.continueButton.onClick.GetPersistentEventCount() == 0 || subtitle.continueButton.onClick.GetPersistentTarget(0) == null)
				{
					subtitle.continueButton.onClick.AddListener(ui.OnContinue);
				}
				UnityUIContinueButtonFastForward component = subtitle.continueButton.GetComponent<UnityUIContinueButtonFastForward>();
				if (component != null && component.dialogueUI == null)
				{
					component.dialogueUI = ui;
				}
			}
			checkedContinueButton = true;
		}
	}
}
