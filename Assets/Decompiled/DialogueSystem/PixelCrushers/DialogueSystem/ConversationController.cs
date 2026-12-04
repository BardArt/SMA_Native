using System;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public class ConversationController
	{
		public delegate void EndConversationDelegate(ConversationController ConversationController);

		private ConversationModel model;

		private ConversationView view;

		private ConversationState state;

		private bool alwaysForceResponseMenu;

		private int currentConversationID;

		private EndConversationDelegate endConversationHandler;

		public bool IsActive { get; private set; }

		public CharacterInfo ActorInfo => (model == null) ? null : model.ActorInfo;

		public ConversationModel ConversationModel => model;

		public ConversationView ConversationView => view;

		public IsDialogueEntryValidDelegate IsDialogueEntryValid
		{
			get
			{
				return model.IsDialogueEntryValid;
			}
			set
			{
				model.IsDialogueEntryValid = value;
			}
		}

		public CharacterInfo ConversantInfo => (model == null) ? null : model.ConversantInfo;

		public ConversationController(ConversationModel model, ConversationView view, bool alwaysForceResponseMenu, EndConversationDelegate endConversationHandler)
		{
			IsActive = true;
			this.model = model;
			this.view = view;
			this.alwaysForceResponseMenu = alwaysForceResponseMenu;
			this.endConversationHandler = endConversationHandler;
			model.InformParticipants("OnConversationStart");
			view.FinishedSubtitleHandler += OnFinishedSubtitle;
			view.SelectedResponseHandler += OnSelectedResponse;
			currentConversationID = model.GetConversationID(model.FirstState);
			SetConversationOverride(model.FirstState);
			GotoState(model.FirstState);
		}

		public void Close()
		{
			if (IsActive)
			{
				IsActive = false;
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Ending conversation.", new object[1] { "Dialogue System" }));
				}
				view.displaySettings.conversationOverrideSettings = null;
				view.FinishedSubtitleHandler -= OnFinishedSubtitle;
				view.SelectedResponseHandler -= OnSelectedResponse;
				view.Close();
				model.InformParticipants("OnConversationEnd", informDialogueManager: true);
				if (endConversationHandler != null)
				{
					endConversationHandler(this);
				}
				DialogueManager.Instance.CurrentConversationState = null;
			}
		}

		public void GotoState(ConversationState state)
		{
			this.state = state;
			DialogueManager.Instance.CurrentConversationState = state;
			if (state != null)
			{
				int conversationID = model.GetConversationID(state);
				if (conversationID != currentConversationID)
				{
					currentConversationID = conversationID;
					model.InformParticipants("OnLinkedConversationStart", informDialogueManager: true);
					SetConversationOverride(state);
				}
				if (state.IsGroup)
				{
					view.ShowLastNPCSubtitle();
					return;
				}
				bool hasPCAutoResponse = state.HasPCAutoResponse;
				bool isPCResponseMenuNext = state.HasPCResponses && !state.HasNPCResponse;
				if (hasPCAutoResponse && !view.displaySettings.GetAlwaysForceResponseMenu())
				{
					isPCResponseMenuNext = false;
				}
				view.StartSubtitle(state.subtitle, isPCResponseMenuNext, hasPCAutoResponse);
			}
			else
			{
				Close();
			}
		}

		private void SetConversationOverride(ConversationState state)
		{
			view.displaySettings.conversationOverrideSettings = model.GetConversationOverrideSettings(state);
		}

		private void OnFinishedSubtitle(object sender, EventArgs e)
		{
			if (state.HasNPCResponse)
			{
				GotoState(model.GetState(state.FirstNPCResponse.destinationEntry));
			}
			else if (state.HasPCResponses)
			{
				if (state.HasPCAutoResponse && (!alwaysForceResponseMenu || state.pcResponses[0].destinationEntry.isGroup))
				{
					GotoState(model.GetState(state.PCAutoResponse.destinationEntry));
				}
				else
				{
					view.StartResponses(state.subtitle, state.pcResponses);
				}
			}
			else
			{
				Close();
			}
		}

		private void OnSelectedResponse(object sender, SelectedResponseEventArgs e)
		{
			GotoState(model.GetState(e.DestinationEntry));
		}

		public void GotoFirstResponse()
		{
			if (state != null && state.pcResponses.Length > 0)
			{
				view.SelectResponse(new SelectedResponseEventArgs(state.pcResponses[0]));
			}
		}

		public void GotoRandomResponse()
		{
			if (state != null && state.pcResponses.Length > 0)
			{
				view.SelectResponse(new SelectedResponseEventArgs(state.pcResponses[UnityEngine.Random.Range(0, state.pcResponses.Length)]));
			}
		}

		public void UpdateResponses()
		{
			if (state != null)
			{
				model.UpdateResponses(state);
				OnFinishedSubtitle(this, EventArgs.Empty);
			}
		}

		public void SetActorPortraitTexture(string actorName, Texture2D portraitTexture)
		{
			model.SetActorPortraitTexture(actorName, portraitTexture);
			view.SetActorPortraitTexture(actorName, portraitTexture);
		}
	}
}
