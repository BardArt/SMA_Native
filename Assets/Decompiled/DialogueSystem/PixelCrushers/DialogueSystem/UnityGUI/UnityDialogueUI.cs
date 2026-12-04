using UnityEngine;

namespace PixelCrushers.DialogueSystem.UnityGUI
{
	[AddComponentMenu("Dialogue System/UI/Unity GUI/Dialogue/Unity Dialogue UI (Legacy Unity GUI)")]
	public class UnityDialogueUI : AbstractDialogueUI
	{
		public GUIRoot guiRoot;

		public UnityDialogueControls dialogue;

		public GUIControl[] qteIndicators;

		public UnityAlertControls alert;

		private UnityUIRoot unityUIRoot;

		private UnityQTEControls unityQTEControls;

		public override AbstractUIRoot UIRoot => unityUIRoot;

		public override AbstractDialogueUIControls Dialogue => dialogue;

		public override AbstractUIQTEControls QTEs => unityQTEControls;

		public override AbstractUIAlertControls Alert => alert;

		public override void Awake()
		{
			base.Awake();
			FindControls();
		}

		private void FindControls()
		{
			if (guiRoot == null)
			{
				guiRoot = GetComponentInChildren<GUIRoot>();
			}
			unityUIRoot = new UnityUIRoot(guiRoot);
			unityQTEControls = new UnityQTEControls(qteIndicators);
			SetupContinueButton(dialogue.npcSubtitle.continueButton);
			SetupContinueButton(dialogue.pcSubtitle.continueButton);
			SetupContinueButton(alert.continueButton);
			if (!DialogueDebug.LogErrors)
			{
				return;
			}
			if (guiRoot == null)
			{
				Debug.LogError(string.Format("{0}: UnityDialogueUI can't find GUIRoot and won't be able to display dialogue.", new object[1] { "Dialogue System" }));
			}
			if (DialogueDebug.LogWarnings)
			{
				if (dialogue.npcSubtitle.line == null)
				{
					Debug.LogWarning(string.Format("{0}: UnityDialogueUI NPC Subtitle Line needs to be assigned.", new object[1] { "Dialogue System" }));
				}
				if (dialogue.pcSubtitle.line == null)
				{
					Debug.LogWarning(string.Format("{0}: UnityDialogueUI PC Subtitle Line needs to be assigned.", new object[1] { "Dialogue System" }));
				}
				if (dialogue.responseMenu.buttons.Length == 0)
				{
					Debug.LogWarning(string.Format("{0}: UnityDialogueUI Response buttons need to be assigned.", new object[1] { "Dialogue System" }));
				}
				if (alert.line == null)
				{
					Debug.LogWarning(string.Format("{0}: UnityDialogueUI Alert Line needs to be assigned.", new object[1] { "Dialogue System" }));
				}
			}
		}

		private void SetupContinueButton(GUIButton continueButton)
		{
			if (continueButton != null)
			{
				if (string.IsNullOrEmpty(continueButton.message) || string.Equals(continueButton.message, "OnClick"))
				{
					continueButton.message = "OnContinue";
				}
				if (continueButton.target == null)
				{
					continueButton.target = base.transform;
				}
			}
		}
	}
}
