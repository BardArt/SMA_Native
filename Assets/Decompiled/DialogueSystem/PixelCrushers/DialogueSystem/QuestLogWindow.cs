using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public abstract class QuestLogWindow : MonoBehaviour
	{
		public enum QuestHeadingSource
		{
			Name,
			Description
		}

		[Serializable]
		public class QuestInfo
		{
			public string Group { get; set; }

			public string Title { get; set; }

			public FormattedText Heading { get; set; }

			public FormattedText Description { get; set; }

			public FormattedText[] Entries { get; set; }

			public QuestState[] EntryStates { get; set; }

			public bool Trackable { get; set; }

			public bool Track { get; set; }

			public bool Abandonable { get; set; }

			public QuestInfo(string group, string title, FormattedText heading, FormattedText description, FormattedText[] entries, QuestState[] entryStates, bool trackable, bool track, bool abandonable)
			{
				Group = group;
				Title = title;
				Heading = heading;
				Description = description;
				Entries = entries;
				EntryStates = entryStates;
				Trackable = trackable;
				Track = track;
				Abandonable = abandonable;
			}

			public QuestInfo(string title, FormattedText heading, FormattedText description, FormattedText[] entries, QuestState[] entryStates, bool trackable, bool track, bool abandonable)
			{
				Group = string.Empty;
				Title = title;
				Heading = heading;
				Description = description;
				Entries = entries;
				EntryStates = entryStates;
				Trackable = trackable;
				Track = track;
				Abandonable = abandonable;
			}
		}

		public LocalizedTextTable localizedText;

		public QuestHeadingSource questHeadingSource;

		[QuestState]
		public QuestState abandonQuestState = QuestState.Unassigned;

		public bool pauseWhileOpen = true;

		public bool unlockCursorWhileOpen = true;

		public bool useGroups;

		private float previousTimeScale = 1f;

		protected QuestState currentQuestStateMask = QuestState.Active;

		private bool wasCursorActive;

		public bool IsOpen { get; protected set; }

		public QuestInfo[] Quests { get; protected set; }

		public string[] Groups { get; protected set; }

		public string SelectedQuest { get; protected set; }

		public string NoQuestsMessage { get; protected set; }

		public bool IsShowingActiveQuests => currentQuestStateMask == QuestState.Active;

		public virtual void OpenWindow(Action openedWindowHandler)
		{
			openedWindowHandler();
		}

		public virtual void CloseWindow(Action closedWindowHandler)
		{
			closedWindowHandler();
		}

		public virtual void OnQuestListUpdated()
		{
		}

		public virtual void ConfirmAbandonQuest(string title, Action confirmedAbandonQuestHandler)
		{
		}

		public virtual void Awake()
		{
			IsOpen = false;
			Quests = new QuestInfo[0];
			Groups = new string[0];
			SelectedQuest = string.Empty;
			NoQuestsMessage = string.Empty;
		}

		public virtual void Open()
		{
			PauseGameplay();
			OpenWindow(OnOpenedWindow);
		}

		protected virtual void OnOpenedWindow()
		{
			IsOpen = true;
			ShowQuests(QuestState.Active);
		}

		public virtual void Close()
		{
			SelectedQuest = string.Empty;
			CloseWindow(OnClosedWindow);
		}

		protected virtual void OnClosedWindow()
		{
			IsOpen = false;
			ResumeGameplay();
		}

		protected virtual void PauseGameplay()
		{
			if (pauseWhileOpen)
			{
				previousTimeScale = Time.timeScale;
				Time.timeScale = 0f;
			}
			if (unlockCursorWhileOpen)
			{
				wasCursorActive = Tools.IsCursorActive();
				Tools.SetCursorActive(value: true);
			}
		}

		protected virtual void ResumeGameplay()
		{
			if (pauseWhileOpen)
			{
				Time.timeScale = previousTimeScale;
			}
			if (unlockCursorWhileOpen && !wasCursorActive)
			{
				Tools.SetCursorActive(value: false);
			}
		}

		protected virtual void ShowQuests(QuestState questStateMask)
		{
			currentQuestStateMask = questStateMask;
			NoQuestsMessage = GetNoQuestsMessage(questStateMask);
			List<QuestInfo> list = new List<QuestInfo>();
			if (useGroups)
			{
				QuestGroupRecord[] allGroupsAndQuests = QuestLog.GetAllGroupsAndQuests(questStateMask);
				QuestGroupRecord[] array = allGroupsAndQuests;
				foreach (QuestGroupRecord questGroupRecord in array)
				{
					list.Add(GetQuestInfo(questGroupRecord.groupName, questGroupRecord.questTitle));
				}
			}
			else
			{
				string[] allQuests = QuestLog.GetAllQuests(questStateMask, sortByName: true, null);
				string[] array2 = allQuests;
				foreach (string title in array2)
				{
					list.Add(GetQuestInfo(string.Empty, title));
				}
			}
			Quests = list.ToArray();
			OnQuestListUpdated();
		}

		protected virtual QuestInfo GetQuestInfo(string group, string title)
		{
			FormattedText formattedText = FormattedText.Parse(QuestLog.GetQuestDescription(title), DialogueManager.MasterDatabase.emphasisSettings);
			FormattedText formattedText2 = FormattedText.Parse(QuestLog.GetQuestTitle(title), DialogueManager.MasterDatabase.emphasisSettings);
			FormattedText heading = ((questHeadingSource != QuestHeadingSource.Description) ? formattedText2 : formattedText);
			bool abandonable = QuestLog.IsQuestAbandonable(title) && IsShowingActiveQuests;
			bool trackable = QuestLog.IsQuestTrackingAvailable(title) && IsShowingActiveQuests;
			bool track = QuestLog.IsQuestTrackingEnabled(title);
			int questEntryCount = QuestLog.GetQuestEntryCount(title);
			FormattedText[] array = new FormattedText[questEntryCount];
			QuestState[] array2 = new QuestState[questEntryCount];
			for (int i = 0; i < questEntryCount; i++)
			{
				array[i] = FormattedText.Parse(QuestLog.GetQuestEntry(title, i + 1), DialogueManager.MasterDatabase.emphasisSettings);
				array2[i] = QuestLog.GetQuestEntryState(title, i + 1);
			}
			return new QuestInfo(group, title, heading, formattedText, array, array2, trackable, track, abandonable);
		}

		protected virtual string GetNoQuestsMessage(QuestState questStateMask)
		{
			return (questStateMask != QuestState.Active) ? GetLocalizedText("No Completed Quests") : GetLocalizedText("No Active Quests");
		}

		public virtual string GetLocalizedText(string fieldName)
		{
			if (localizedText != null && localizedText.ContainsField(fieldName))
			{
				return localizedText[fieldName];
			}
			return fieldName;
		}

		public virtual bool IsSelectedQuest(QuestInfo questInfo)
		{
			return string.Equals(questInfo.Title, SelectedQuest);
		}

		public void ClickClose(object data)
		{
			Close();
		}

		public virtual void ClickShowActiveQuests(object data)
		{
			ShowQuests(QuestState.Active);
		}

		public virtual void ClickShowCompletedQuests(object data)
		{
			ShowQuests(QuestState.Success | QuestState.Failure);
		}

		public virtual void ClickQuest(object data)
		{
			if (IsString(data))
			{
				string text = (string)data;
				SelectedQuest = ((!string.Equals(SelectedQuest, text)) ? text : string.Empty);
				OnQuestListUpdated();
			}
		}

		public virtual void ClickAbandonQuest(object data)
		{
			if (!string.IsNullOrEmpty(SelectedQuest))
			{
				ConfirmAbandonQuest(SelectedQuest, OnConfirmAbandonQuest);
			}
		}

		protected virtual void OnConfirmAbandonQuest()
		{
			QuestLog.SetQuestState(SelectedQuest, abandonQuestState);
			ShowQuests(currentQuestStateMask);
			DialogueManager.Instance.BroadcastMessage("OnQuestTrackingDisabled", SelectedQuest, SendMessageOptions.DontRequireReceiver);
			string questAbandonSequence = QuestLog.GetQuestAbandonSequence(SelectedQuest);
			if (!string.IsNullOrEmpty(questAbandonSequence))
			{
				DialogueManager.PlaySequence(questAbandonSequence);
			}
		}

		public virtual void ClickTrackQuest(object data)
		{
			if (!string.IsNullOrEmpty(SelectedQuest))
			{
				bool flag = !QuestLog.IsQuestTrackingEnabled(SelectedQuest);
				QuestLog.SetQuestTracking(SelectedQuest, flag);
				DialogueManager.Instance.BroadcastMessage((!flag) ? "OnQuestTrackingDisabled" : "OnQuestTrackingEnabled", SelectedQuest, SendMessageOptions.DontRequireReceiver);
			}
		}

		private bool IsString(object data)
		{
			return data != null && (object)data.GetType() == typeof(string);
		}

		public virtual void ClickShowActiveQuestsButton()
		{
			ClickShowActiveQuests(null);
		}

		public void ClickShowCompletedQuestsButton()
		{
			ClickShowCompletedQuests(null);
		}

		public void ClickCloseButton()
		{
			ClickClose(null);
		}

		public void ClickAbandonQuestButton()
		{
			ClickAbandonQuest(null);
		}

		public void ClickTrackQuestButton()
		{
			ClickTrackQuest(null);
		}

		public void UpdateTracker()
		{
			if (IsOpen)
			{
				ShowQuests(currentQuestStateMask);
			}
		}
	}
}
