using System;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public class ConversationView : MonoBehaviour
	{
		private delegate bool IsCancelKeyDownDelegate();

		private IDialogueUI ui;

		private Sequencer sequencer;

		private DisplaySettings settings;

		private Subtitle lastNPCSubtitle;

		private Subtitle lastPCSubtitle;

		private Subtitle lastSubtitle;

		private IsCancelKeyDownDelegate IsCancelKeyDown;

		private Action CancelledHandler;

		private DialogueEntrySpokenDelegate dialogueEntrySpokenHandler;

		private bool waitForContinue;

		private bool isPlayingResponseMenuSequence;

		private Subtitle _subtitle;

		private bool _isPCResponseMenuNext;

		private bool _isPCAutoResponseNext;

		private bool _lastModeWasResponseMenu;

		public DisplaySettings displaySettings => settings;

		public bool isWaitingForContinue => waitForContinue;

		public event EventHandler FinishedSubtitleHandler;

		public event EventHandler<SelectedResponseEventArgs> SelectedResponseHandler;

		public void Initialize(IDialogueUI ui, Sequencer sequencer, DisplaySettings displaySettings, DialogueEntrySpokenDelegate dialogueEntrySpokenHandler)
		{
			this.ui = ui;
			this.sequencer = sequencer;
			settings = displaySettings;
			this.dialogueEntrySpokenHandler = dialogueEntrySpokenHandler;
			ui.Open();
			sequencer.Open();
			ui.SelectedResponseHandler += OnSelectedResponse;
			sequencer.FinishedSequenceHandler += OnFinishedSubtitle;
		}

		public void Close()
		{
			ui.SelectedResponseHandler -= OnSelectedResponse;
			sequencer.FinishedSequenceHandler -= OnFinishedSubtitle;
			ui.Close();
			sequencer.Close();
			UnityEngine.Object.Destroy(this);
		}

		public void Update()
		{
			if (Cancelled() && CancelledHandler != null)
			{
				CancelledHandler();
			}
		}

		private bool Cancelled()
		{
			return IsCancelKeyDown != null && IsCancelKeyDown();
		}

		private bool IsSubtitleCancelKeyDown()
		{
			return settings.inputSettings.cancel.IsDown;
		}

		private bool IsConversationCancelKeyDown()
		{
			return settings.inputSettings.cancelConversation.IsDown;
		}

		public void StartSubtitle(Subtitle subtitle, bool isPCResponseMenuNext, bool isPCAutoResponseNext)
		{
			if (subtitle != null)
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: {1} says '{2}'", new object[3]
					{
						"Dialogue System",
						Tools.GetGameObjectName(subtitle.speakerInfo.transform),
						subtitle.formattedText.text
					}));
				}
				NotifyParticipantsOnConversationLine(subtitle);
				if (ShouldShowSubtitle(subtitle))
				{
					ui.ShowSubtitle(subtitle);
					_subtitle = subtitle;
					_isPCResponseMenuNext = isPCResponseMenuNext;
					_isPCAutoResponseNext = isPCAutoResponseNext;
					SetupContinueButton(subtitle, isPCResponseMenuNext, isPCAutoResponseNext);
				}
				else
				{
					waitForContinue = false;
				}
				sequencer.SetParticipants(subtitle.speakerInfo.transform, subtitle.listenerInfo.transform);
				sequencer.entrytag = subtitle.entrytag;
				sequencer.SubtitleEndTime = GetDefaultSubtitleDuration(subtitle.formattedText.text);
				if (!string.IsNullOrEmpty(subtitle.sequence) && subtitle.sequence.Contains("{{defaultsequence}}"))
				{
					subtitle.sequence = subtitle.sequence.Replace("{{defaultsequence}}", GetDefaultSequence(subtitle));
				}
				sequencer.PlaySequence((!string.IsNullOrEmpty(subtitle.sequence)) ? PreprocessSequence(subtitle) : GetDefaultSequence(subtitle), settings.subtitleSettings.informSequenceStartAndEnd, destroyWhenDone: false);
				if (subtitle.speakerInfo.IsNPC)
				{
					lastNPCSubtitle = subtitle;
				}
				else
				{
					lastPCSubtitle = subtitle;
				}
				lastSubtitle = subtitle;
				if (dialogueEntrySpokenHandler != null)
				{
					dialogueEntrySpokenHandler(subtitle);
				}
			}
			else
			{
				FinishSubtitle();
			}
			IsCancelKeyDown = IsSubtitleCancelKeyDown;
			CancelledHandler = OnCancelSubtitle;
			_lastModeWasResponseMenu = false;
		}

		public void SetupContinueButton()
		{
			SetupContinueButton(_subtitle, _isPCResponseMenuNext, _isPCAutoResponseNext);
		}

		private void SetupContinueButton(Subtitle subtitle, bool isPCResponseMenuNext, bool isPCAutoResponseNext)
		{
			if (subtitle == null)
			{
				return;
			}
			bool isPCLine = subtitle.speakerInfo.characterType == CharacterType.PC;
			waitForContinue = ShouldWaitForContinueButton(isPCLine, isPCResponseMenuNext, isPCAutoResponseNext);
			bool flag = ShouldShowContinueButton(isPCLine, isPCResponseMenuNext, isPCAutoResponseNext);
			if (waitForContinue && string.IsNullOrEmpty(subtitle.formattedText.text) && subtitle.dialogueEntry.id == 0)
			{
				waitForContinue = false;
			}
			AbstractDialogueUI abstractDialogueUI = ui as AbstractDialogueUI;
			if (abstractDialogueUI != null)
			{
				if (flag)
				{
					abstractDialogueUI.ShowContinueButton(subtitle);
				}
				else
				{
					abstractDialogueUI.HideContinueButton(subtitle);
				}
			}
		}

		private bool ShouldWaitForContinueButton(bool isPCLine, bool isPCResponseMenuNext, bool isPCAutoResponseNext)
		{
			return settings.GetContinueButtonMode() switch
			{
				DisplaySettings.SubtitleSettings.ContinueButtonMode.Always => true, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.Never => false, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.Optional => false, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.OptionalBeforeResponseMenu => !isPCResponseMenuNext, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.NotBeforeResponseMenu => !isPCResponseMenuNext, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.OptionalBeforePCAutoresponseOrMenu => !isPCResponseMenuNext && !isPCAutoResponseNext, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.NotBeforePCAutoresponseOrMenu => !isPCResponseMenuNext && !isPCAutoResponseNext, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.OptionalForPC => !isPCLine, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.NotForPC => !isPCLine, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.OptionalForPCOrBeforeResponseMenu => !isPCLine && !isPCResponseMenuNext, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.NotForPCOrBeforeResponseMenu => !isPCLine && !isPCResponseMenuNext, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.OptionalForPCOrBeforePCAutoresponseOrMenu => !isPCLine && !isPCResponseMenuNext && !isPCAutoResponseNext, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.NotForPCOrBeforePCAutoresponseOrMenu => !isPCLine && !isPCResponseMenuNext && !isPCAutoResponseNext, 
				_ => false, 
			};
		}

		private bool ShouldShowContinueButton(bool isPCLine, bool isPCResponseMenuNext, bool isPCAutoResponseNext)
		{
			return settings.GetContinueButtonMode() switch
			{
				DisplaySettings.SubtitleSettings.ContinueButtonMode.Always => true, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.Never => false, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.Optional => true, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.OptionalBeforeResponseMenu => true, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.NotBeforeResponseMenu => !isPCResponseMenuNext, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.OptionalBeforePCAutoresponseOrMenu => true, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.NotBeforePCAutoresponseOrMenu => !isPCResponseMenuNext && !isPCAutoResponseNext, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.OptionalForPC => true, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.NotForPC => !isPCLine, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.OptionalForPCOrBeforeResponseMenu => true, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.NotForPCOrBeforeResponseMenu => !isPCLine && !isPCResponseMenuNext, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.OptionalForPCOrBeforePCAutoresponseOrMenu => true, 
				DisplaySettings.SubtitleSettings.ContinueButtonMode.NotForPCOrBeforePCAutoresponseOrMenu => !isPCLine && !isPCResponseMenuNext && !isPCAutoResponseNext, 
				_ => false, 
			};
		}

		public void ShowLastNPCSubtitle()
		{
			if (ShouldShowLastNPCSubtitle())
			{
				ui.ShowSubtitle(lastNPCSubtitle);
			}
			FinishSubtitle();
		}

		private bool ShouldShowLastNPCSubtitle()
		{
			return settings != null && settings.GetShowNPCSubtitlesWithResponses() && lastNPCSubtitle != null && lastNPCSubtitle.speakerInfo.characterType == CharacterType.NPC;
		}

		private bool ShouldShowLastPCSubtitle()
		{
			return settings != null && settings.GetShowNPCSubtitlesWithResponses() && settings.subtitleSettings.allowPCSubtitleReminders && lastPCSubtitle != null && lastSubtitle == lastPCSubtitle && lastPCSubtitle.speakerInfo.characterType == CharacterType.PC;
		}

		private bool ShouldShowSubtitle(Subtitle subtitle)
		{
			if (subtitle != null && settings != null && settings.subtitleSettings != null)
			{
				if (subtitle.speakerInfo.characterType == CharacterType.NPC && settings.GetShowNPCSubtitlesDuringLine())
				{
					return true;
				}
				if (subtitle.speakerInfo.characterType == CharacterType.PC && settings.GetShowPCSubtitlesDuringLine())
				{
					return !_lastModeWasResponseMenu || !settings.GetSkipPCSubtitleAfterResponseMenu();
				}
			}
			return false;
		}

		public void OnConversationContinue(IDialogueUI dialogueUI)
		{
			if (dialogueUI == ui)
			{
				HandleContinueButtonClick();
			}
		}

		public void OnConversationContinueAll()
		{
			HandleContinueButtonClick();
		}

		private void HandleContinueButtonClick()
		{
			waitForContinue = false;
			FinishSubtitle();
		}

		private void OnCancelSubtitle()
		{
			BroadcastMessage("OnConversationLineCancelled", lastNPCSubtitle, SendMessageOptions.DontRequireReceiver);
			waitForContinue = false;
			FinishSubtitle();
		}

		private void FinishSubtitle()
		{
			if (!waitForContinue)
			{
				if (sequencer != null)
				{
					sequencer.Stop();
				}
				if (lastNPCSubtitle != null)
				{
					ui.HideSubtitle(lastNPCSubtitle);
				}
				if (lastPCSubtitle != null)
				{
					ui.HideSubtitle(lastPCSubtitle);
				}
				if (_subtitle != null)
				{
					NotifyParticipantsOnConversationLineEnd(lastSubtitle);
				}
				if (this.FinishedSubtitleHandler != null)
				{
					this.FinishedSubtitleHandler(this, EventArgs.Empty);
				}
			}
		}

		private void OnFinishedSubtitle()
		{
			FinishSubtitle();
		}

		public void StartResponses(Subtitle subtitle, Response[] responses)
		{
			PlayResponseMenuSequence(subtitle.responseMenuSequence);
			Subtitle subtitle2 = (ShouldShowLastPCSubtitle() ? lastPCSubtitle : ((!ShouldShowLastNPCSubtitle()) ? null : lastNPCSubtitle));
			NotifyOnResponseMenu(responses);
			ui.ShowResponses(subtitle2, responses, settings.GetResponseTimeout());
			IsCancelKeyDown = IsConversationCancelKeyDown;
			CancelledHandler = OnCancelResponseMenu;
			_lastModeWasResponseMenu = true;
		}

		private void PlayResponseMenuSequence(string responseMenuSequence)
		{
			if (string.IsNullOrEmpty(responseMenuSequence) && !string.IsNullOrEmpty(settings.GetDefaultResponseMenuSequence()))
			{
				responseMenuSequence = settings.GetDefaultResponseMenuSequence();
			}
			if (!string.IsNullOrEmpty(responseMenuSequence))
			{
				sequencer.FinishedSequenceHandler -= OnFinishedSubtitle;
				sequencer.Stop();
				sequencer.PlaySequence(responseMenuSequence);
				isPlayingResponseMenuSequence = true;
			}
		}

		private void StopResponseMenuSequence()
		{
			if (isPlayingResponseMenuSequence)
			{
				isPlayingResponseMenuSequence = false;
				sequencer.Stop();
				sequencer.StopAllCoroutines();
				sequencer.FinishedSequenceHandler += OnFinishedSubtitle;
			}
		}

		private void OnCancelResponseMenu()
		{
			BroadcastMessage("OnConversationCancelled", sequencer.Speaker, SendMessageOptions.DontRequireReceiver);
			SelectResponse(new SelectedResponseEventArgs(null));
		}

		private void OnSelectedResponse(object sender, SelectedResponseEventArgs e)
		{
			SelectResponse(e);
		}

		public void SelectResponse(SelectedResponseEventArgs e)
		{
			StopResponseMenuSequence();
			ui.HideResponses();
			if (this.SelectedResponseHandler != null)
			{
				this.SelectedResponseHandler(this, e);
			}
		}

		public string GetDefaultSequence(Subtitle subtitle)
		{
			bool flag = subtitle.speakerInfo.characterType == CharacterType.PC;
			if (flag && !settings.GetShowPCSubtitlesDuringLine())
			{
				return settings.GetDefaultPlayerSequence();
			}
			float subtitleEndTime = sequencer.SubtitleEndTime;
			string text = settings.GetDefaultSequence();
			if (flag && !string.IsNullOrEmpty(settings.GetDefaultPlayerSequence()))
			{
				text = settings.GetDefaultPlayerSequence();
			}
			if (string.IsNullOrEmpty(text))
			{
				return $"Delay({subtitleEndTime})";
			}
			return text.Replace("{{end}}", subtitleEndTime.ToString());
		}

		private float GetDefaultSubtitleDuration(string text)
		{
			int num = ((!string.IsNullOrEmpty(text)) ? Tools.StripRichTextCodes(text).Length : 0);
			return Mathf.Max(settings.GetMinSubtitleSeconds(), (float)num / Mathf.Max(1f, settings.GetSubtitleCharsPerSecond()));
		}

		private string PreprocessSequence(Subtitle subtitle)
		{
			if (subtitle == null || string.IsNullOrEmpty(subtitle.sequence))
			{
				return string.Empty;
			}
			if (!subtitle.sequence.Contains("{{end}}"))
			{
				return subtitle.sequence;
			}
			float subtitleEndTime = sequencer.SubtitleEndTime;
			return subtitle.sequence.Replace("{{end}}", subtitleEndTime.ToString());
		}

		private void NotifyParticipantsOnConversationLine(Subtitle subtitle)
		{
			NotifyParticipants("OnConversationLine", subtitle);
		}

		private void NotifyParticipantsOnConversationLineEnd(Subtitle subtitle)
		{
			NotifyParticipants("OnConversationLineEnd", subtitle);
		}

		private void NotifyParticipants(string message, Subtitle subtitle)
		{
			if (subtitle != null)
			{
				bool flag = CharacterInfoHasValidTransform(subtitle.speakerInfo);
				bool flag2 = CharacterInfoHasValidTransform(subtitle.listenerInfo);
				bool flag3 = flag && flag2 && subtitle.speakerInfo.transform == subtitle.listenerInfo.transform;
				if (flag)
				{
					subtitle.speakerInfo.transform.BroadcastMessage(message, subtitle, SendMessageOptions.DontRequireReceiver);
				}
				if (flag2 && !flag3)
				{
					subtitle.listenerInfo.transform.BroadcastMessage(message, subtitle, SendMessageOptions.DontRequireReceiver);
				}
				DialogueManager.Instance.BroadcastMessage(message, subtitle, SendMessageOptions.DontRequireReceiver);
			}
		}

		private void NotifyOnResponseMenu(Response[] responses)
		{
			if (responses != null)
			{
				DialogueManager.Instance.BroadcastMessage("OnConversationResponseMenu", responses, SendMessageOptions.DontRequireReceiver);
			}
		}

		private bool CharacterInfoHasValidTransform(CharacterInfo characterInfo)
		{
			return characterInfo != null && characterInfo.transform != null;
		}

		public void SetPCPortrait(Texture2D pcTexture, string pcName)
		{
			AbstractDialogueUI abstractDialogueUI = DialogueManager.DialogueUI as AbstractDialogueUI;
			if (!(abstractDialogueUI == null))
			{
				abstractDialogueUI.SetPCPortrait(pcTexture, pcName);
			}
		}

		public void SetActorPortraitTexture(string actorName, Texture2D portraitTexture)
		{
			AbstractDialogueUI abstractDialogueUI = DialogueManager.DialogueUI as AbstractDialogueUI;
			if (!(abstractDialogueUI == null))
			{
				abstractDialogueUI.SetActorPortraitTexture(actorName, portraitTexture);
			}
		}
	}
}
