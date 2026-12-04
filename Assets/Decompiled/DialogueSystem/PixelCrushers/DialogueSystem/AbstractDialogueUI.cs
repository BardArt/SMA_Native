using System;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public abstract class AbstractDialogueUI : MonoBehaviour, IDialogueUI
	{
		private bool hasOpenedBefore;

		public abstract AbstractUIRoot UIRoot { get; }

		public abstract AbstractDialogueUIControls Dialogue { get; }

		public abstract AbstractUIQTEControls QTEs { get; }

		public abstract AbstractUIAlertControls Alert { get; }

		public bool IsOpen { get; set; }

		protected virtual bool AreNonDialogueControlsVisible => Alert.IsVisible || QTEs.AreVisible;

		public event EventHandler<SelectedResponseEventArgs> SelectedResponseHandler;

		public virtual void Awake()
		{
			IsOpen = false;
			this.SelectedResponseHandler = null;
		}

		public virtual void Start()
		{
			if (UIRoot == null || Dialogue == null || QTEs == null || Alert == null)
			{
				base.enabled = false;
				return;
			}
			UIRoot.Show();
			Dialogue.Hide();
			QTEs.Hide();
			if (!Alert.IsVisible)
			{
				Alert.Hide();
			}
			if (IsOpen)
			{
				Open();
			}
			if (!Alert.IsVisible && !IsOpen)
			{
				UIRoot.Hide();
			}
		}

		public virtual void Open()
		{
			hasOpenedBefore = true;
			Dialogue.ShowPanel();
			UIRoot.Show();
			IsOpen = true;
		}

		public virtual void Close()
		{
			Dialogue.Hide();
			if (!AreNonDialogueControlsVisible)
			{
				UIRoot.Hide();
			}
			IsOpen = false;
		}

		public virtual void ShowAlert(string message, float duration)
		{
			if (!IsOpen)
			{
				if (!hasOpenedBefore)
				{
					Dialogue.Hide();
				}
				UIRoot.Show();
			}
			Alert.ShowMessage(message, duration);
		}

		public virtual void HideAlert()
		{
			if (Alert.IsVisible)
			{
				Alert.Hide();
				if (!IsOpen && !QTEs.AreVisible)
				{
					UIRoot.Hide();
				}
			}
		}

		public virtual void Update()
		{
			if (Alert.IsVisible && Alert.IsDone)
			{
				Alert.Hide();
			}
		}

		public virtual void ShowSubtitle(Subtitle subtitle)
		{
			SetSubtitle(subtitle, value: true);
		}

		public virtual void HideSubtitle(Subtitle subtitle)
		{
			SetSubtitle(subtitle, value: false);
		}

		public virtual void ShowContinueButton(Subtitle subtitle)
		{
			GetSubtitleControls(subtitle)?.ShowContinueButton();
		}

		public virtual void HideContinueButton(Subtitle subtitle)
		{
			GetSubtitleControls(subtitle)?.HideContinueButton();
		}

		protected virtual void SetSubtitle(Subtitle subtitle, bool value)
		{
			AbstractUISubtitleControls subtitleControls = GetSubtitleControls(subtitle);
			if (subtitleControls != null)
			{
				if (value)
				{
					subtitleControls.ShowSubtitle(subtitle);
				}
				else
				{
					subtitleControls.Hide();
				}
			}
		}

		private AbstractUISubtitleControls GetSubtitleControls(Subtitle subtitle)
		{
			return (subtitle == null) ? null : ((subtitle.speakerInfo.characterType != CharacterType.NPC) ? Dialogue.PCSubtitle : Dialogue.NPCSubtitle);
		}

		public virtual void ShowResponses(Subtitle subtitle, Response[] responses, float timeout)
		{
			try
			{
				if (Dialogue == null)
				{
					Debug.LogError("Dialogue System: In ShowResponses(): The dialogue UI's main dialogue controls field is not set.", this);
					return;
				}
				if (Dialogue.ResponseMenu == null)
				{
					Debug.LogError("Dialogue System: In ShowResponses(): The dialogue UI's response menu controls field is not set.", this);
					return;
				}
				if (base.transform == null)
				{
					Debug.LogError("Dialogue System: In ShowResponses(): The dialogue UI's transform is null.", this);
					return;
				}
				Dialogue.ResponseMenu.ShowResponses(subtitle, responses, base.transform);
				if (timeout > 0f)
				{
					Dialogue.ResponseMenu.StartTimer(timeout);
				}
			}
			catch (NullReferenceException ex)
			{
				Debug.LogError("Dialogue System: In ShowResponses(): " + ex.Message);
			}
		}

		public virtual void HideResponses()
		{
			Dialogue.ResponseMenu.Hide();
		}

		public virtual void ShowQTEIndicator(int index)
		{
			QTEs.ShowIndicator(index);
		}

		public virtual void HideQTEIndicator(int index)
		{
			QTEs.HideIndicator(index);
		}

		public virtual void OnClick(object data)
		{
			if (this.SelectedResponseHandler != null)
			{
				this.SelectedResponseHandler(this, new SelectedResponseEventArgs(data as Response));
			}
		}

		public virtual void OnContinue()
		{
			OnContinueAlert();
			OnContinueConversation();
		}

		public virtual void OnContinueAlert()
		{
			if (Alert.IsVisible)
			{
				HideAlert();
			}
		}

		public virtual void OnContinueConversation()
		{
			if (IsOpen)
			{
				DialogueManager.Instance.SendMessage("OnConversationContinue", this, SendMessageOptions.DontRequireReceiver);
			}
		}

		public virtual void SetPCPortrait(Texture2D portraitTexture, string portraitName)
		{
			Dialogue.ResponseMenu.SetPCPortrait(portraitTexture, portraitName);
		}

		public virtual void SetActorPortraitTexture(string actorName, Texture2D portraitTexture)
		{
			Dialogue.NPCSubtitle.SetActorPortraitTexture(actorName, portraitTexture);
			Dialogue.PCSubtitle.SetActorPortraitTexture(actorName, portraitTexture);
			Dialogue.ResponseMenu.SetActorPortraitTexture(actorName, portraitTexture);
		}

		public static Texture2D GetValidPortraitTexture(string actorName, Texture2D portraitTexture)
		{
			if (portraitTexture != null)
			{
				return portraitTexture;
			}
			return DialogueManager.MasterDatabase.GetActor(actorName)?.portrait;
		}
	}
}
