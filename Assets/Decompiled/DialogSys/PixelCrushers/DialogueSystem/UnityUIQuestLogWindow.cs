using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/quest_log_window.html#questLogWindowUnityUI")]
	[AddComponentMenu("Dialogue System/UI/Unity UI/Quest/Unity UI Quest Log Window")]
	public class UnityUIQuestLogWindow : QuestLogWindow
	{
		[Serializable]
		public class AnimationTransitions
		{
			public string showTrigger = "Show";

			public string hideTrigger = "Hide";
		}

		public Graphic mainPanel;

		public Button activeQuestsButton;

		public Button completedQuestsButton;

		public Graphic questTable;

		public UnityUIQuestGroupTemplate questGroupTemplate;

		public UnityUIQuestTemplate questTemplate;

		public Graphic abandonPopup;

		public Text abandonQuestTitle;

		[Tooltip("Always keep a control focused; useful for gamepads and keyboard.")]
		public bool autoFocus;

		[Tooltip("If auto focusing, check on this frequency in seconds that the control is focused.")]
		public float autoFocusCheckFrequency = 0.5f;

		public UnityEvent onOpen = new UnityEvent();

		public UnityEvent onClose = new UnityEvent();

		public UnityEvent onContentChanged = new UnityEvent();

		public AnimationTransitions animationTransitions = new AnimationTransitions();

		protected Action confirmAbandonQuestHandler;

		private UIShowHideController m_showHideController;

		protected List<string> collapsedGroups = new List<string>();

		protected List<UnityUIQuestGroupTemplate> groupTemplateInstances = new List<UnityUIQuestGroupTemplate>();

		protected List<UnityUIQuestTemplate> questTemplateInstances = new List<UnityUIQuestTemplate>();

		protected List<UnityUIQuestGroupTemplate> unusedGroupTemplateInstances = new List<UnityUIQuestGroupTemplate>();

		protected List<UnityUIQuestTemplate> unusedQuestTemplateInstances = new List<UnityUIQuestTemplate>();

		protected int siblingIndexCounter;

		private float nextAutoFocusCheckTime;

		protected UIShowHideController showHideController
		{
			get
			{
				if (m_showHideController == null)
				{
					m_showHideController = new UIShowHideController(base.gameObject, mainPanel);
				}
				return m_showHideController;
			}
		}

		public virtual void Start()
		{
			UITools.RequireEventSystem();
			Tools.SetGameObjectActive(mainPanel, value: false);
			Tools.SetGameObjectActive(abandonPopup, value: false);
			Tools.SetGameObjectActive(questGroupTemplate, value: false);
			Tools.SetGameObjectActive(questTemplate, value: false);
			SetStateButtonListeners();
			SetStateToggleButtons();
			if (DialogueDebug.LogWarnings)
			{
				if (mainPanel == null)
				{
					Debug.LogWarning(string.Format("{0}: {1} Main Panel is unassigned", new object[2] { "Dialogue System", base.name }));
				}
				if (questTable == null)
				{
					Debug.LogWarning(string.Format("{0}: {1} Quest Table is unassigned", new object[2] { "Dialogue System", base.name }));
				}
				if (useGroups && (questTemplate == null || !questTemplate.ArePropertiesAssigned))
				{
					Debug.LogWarning(string.Format("{0}: {1} Quest Group Template or one of its properties is unassigned", new object[2] { "Dialogue System", base.name }));
				}
				if (questTemplate == null || !questTemplate.ArePropertiesAssigned)
				{
					Debug.LogWarning(string.Format("{0}: {1} Quest Template or one of its properties is unassigned", new object[2] { "Dialogue System", base.name }));
				}
			}
		}

		public virtual void Update()
		{
			if (autoFocus && base.IsOpen && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null && autoFocusCheckFrequency > 0.001f && Time.realtimeSinceStartup > nextAutoFocusCheckTime)
			{
				nextAutoFocusCheckTime = Time.realtimeSinceStartup + autoFocusCheckFrequency;
				AutoFocus();
			}
		}

		public override void OpenWindow(Action openedWindowHandler)
		{
			showHideController.Show(animationTransitions.showTrigger, pauseWhileOpen, openedWindowHandler, wait: false);
			base.IsOpen = true;
			AutoFocus();
			onOpen.Invoke();
		}

		public void AutoFocus()
		{
			UITools.Select((completedQuestsButton.gameObject.activeSelf ? completedQuestsButton.gameObject : activeQuestsButton.gameObject).GetComponent<Selectable>());
		}

		public override void CloseWindow(Action closedWindowHandler)
		{
			ResumeGameplay();
			showHideController.Hide(animationTransitions.hideTrigger, closedWindowHandler);
			base.IsOpen = false;
			onClose.Invoke();
		}

		public override void OnQuestListUpdated()
		{
			unusedGroupTemplateInstances.AddRange(groupTemplateInstances);
			unusedQuestTemplateInstances.AddRange(questTemplateInstances);
			groupTemplateInstances.Clear();
			questTemplateInstances.Clear();
			siblingIndexCounter = 0;
			if (base.Quests.Length == 0)
			{
				AddQuestToTable(new QuestInfo(string.Empty, new FormattedText(base.NoQuestsMessage), FormattedText.empty, new FormattedText[0], new QuestState[0], trackable: false, track: false, abandonable: false));
			}
			else
			{
				AddQuestsToTable();
			}
			for (int i = 0; i < unusedGroupTemplateInstances.Count; i++)
			{
				UnityEngine.Object.Destroy(unusedGroupTemplateInstances[i].gameObject);
			}
			unusedGroupTemplateInstances.Clear();
			for (int j = 0; j < unusedQuestTemplateInstances.Count; j++)
			{
				UnityEngine.Object.Destroy(unusedQuestTemplateInstances[j].gameObject);
			}
			unusedQuestTemplateInstances.Clear();
			SetStateToggleButtons();
			if (mainPanel != null)
			{
				LayoutRebuilder.MarkLayoutForRebuild(mainPanel.rectTransform);
			}
		}

		protected void SetStateButtonListeners()
		{
			if (activeQuestsButton != null)
			{
				activeQuestsButton.onClick.RemoveListener(delegate
				{
					ClickShowActiveQuestsButton();
				});
				activeQuestsButton.onClick.AddListener(delegate
				{
					ClickShowActiveQuestsButton();
				});
			}
			if (completedQuestsButton != null)
			{
				completedQuestsButton.onClick.RemoveListener(delegate
				{
					ClickShowCompletedQuestsButton();
				});
				completedQuestsButton.onClick.AddListener(delegate
				{
					ClickShowCompletedQuestsButton();
				});
			}
		}

		protected void SetStateToggleButtons()
		{
			if (activeQuestsButton != null)
			{
				activeQuestsButton.interactable = !base.IsShowingActiveQuests;
			}
			if (completedQuestsButton != null)
			{
				completedQuestsButton.interactable = base.IsShowingActiveQuests;
			}
		}

		protected virtual void ClearQuestTable()
		{
			if (questTable == null)
			{
				return;
			}
			foreach (Transform item in questTable.transform)
			{
				if (item.gameObject.activeSelf)
				{
					UnityEngine.Object.Destroy(item.gameObject);
				}
			}
			NotifyContentChanged();
		}

		protected virtual void AddQuestsToTable()
		{
			if (questTable == null)
			{
				return;
			}
			string text = null;
			bool flag = false;
			for (int i = 0; i < base.Quests.Length; i++)
			{
				if (!string.Equals(base.Quests[i].Group, text))
				{
					text = base.Quests[i].Group;
					AddQuestGroupToTable(text);
					flag = collapsedGroups.Contains(text);
				}
				if (!flag)
				{
					AddQuestToTable(base.Quests[i]);
				}
			}
			NotifyContentChanged();
		}

		protected virtual void AddQuestGroupToTable(string group)
		{
			if (string.IsNullOrEmpty(group) || questGroupTemplate == null || !questGroupTemplate.ArePropertiesAssigned)
			{
				return;
			}
			UnityUIQuestGroupTemplate unityUIQuestGroupTemplate = unusedGroupTemplateInstances.Find((UnityUIQuestGroupTemplate x) => string.Equals(x.heading.text, group));
			if (unityUIQuestGroupTemplate != null)
			{
				unusedGroupTemplateInstances.Remove(unityUIQuestGroupTemplate);
				groupTemplateInstances.Add(unityUIQuestGroupTemplate);
				unityUIQuestGroupTemplate.transform.SetSiblingIndex(siblingIndexCounter++);
				return;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(questGroupTemplate.gameObject);
			if (gameObject == null)
			{
				Debug.LogError(string.Format("{0}: {1} couldn't instantiate quest group template", new object[2] { "Dialogue System", base.name }));
				return;
			}
			gameObject.name = group;
			gameObject.transform.SetParent(questTable.transform, worldPositionStays: false);
			gameObject.SetActive(value: true);
			UnityUIQuestGroupTemplate component = gameObject.GetComponent<UnityUIQuestGroupTemplate>();
			if (component == null)
			{
				return;
			}
			groupTemplateInstances.Add(component);
			component.transform.SetSiblingIndex(siblingIndexCounter++);
			component.Initialize();
			component.heading.text = group;
			Button componentInChildren = gameObject.GetComponentInChildren<Button>();
			if (componentInChildren != null)
			{
				componentInChildren.onClick.AddListener(delegate
				{
					ClickQuestGroupFoldout(group);
				});
			}
		}

		protected virtual void AddQuestToTable(QuestInfo questInfo)
		{
			if (questTable == null || questTemplate == null || !questTemplate.ArePropertiesAssigned)
			{
				return;
			}
			UnityUIQuestTemplate unityUIQuestTemplate = unusedQuestTemplateInstances.Find((UnityUIQuestTemplate x) => x.heading.GetComponentInChildren<Text>() != null && string.Equals(x.heading.GetComponentInChildren<Text>().text, questInfo.Heading.text));
			if (unityUIQuestTemplate != null)
			{
				unusedQuestTemplateInstances.Remove(unityUIQuestTemplate);
				questTemplateInstances.Add(unityUIQuestTemplate);
				unityUIQuestTemplate.transform.SetSiblingIndex(siblingIndexCounter++);
				unityUIQuestTemplate.description.text = questInfo.Description.text;
				unityUIQuestTemplate.ClearQuestDetails();
				SetQuestDetails(unityUIQuestTemplate, questInfo);
				return;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(questTemplate.gameObject);
			if (gameObject == null)
			{
				Debug.LogError(string.Format("{0}: {1} couldn't instantiate quest template", new object[2] { "Dialogue System", base.name }));
				return;
			}
			gameObject.name = questInfo.Heading.text;
			gameObject.transform.SetParent(questTable.transform, worldPositionStays: false);
			gameObject.transform.SetSiblingIndex(siblingIndexCounter++);
			gameObject.SetActive(value: true);
			UnityUIQuestTemplate component = gameObject.GetComponent<UnityUIQuestTemplate>();
			if (!(component == null))
			{
				questTemplateInstances.Add(component);
				component.Initialize();
				Button heading = component.heading;
				Text componentInChildren = heading.GetComponentInChildren<Text>();
				if (componentInChildren != null)
				{
					componentInChildren.text = questInfo.Heading.text;
				}
				heading.onClick.AddListener(delegate
				{
					ClickQuestFoldout(questInfo.Title);
				});
				SetQuestDetails(component, questInfo);
			}
		}

		protected virtual void SetQuestDetails(UnityUIQuestTemplate questControl, QuestInfo questInfo)
		{
			if (IsSelectedQuest(questInfo))
			{
				if (questHeadingSource == QuestHeadingSource.Name)
				{
					questControl.description.text = questInfo.Description.text;
					Tools.SetGameObjectActive(questControl.description, value: true);
				}
				if (questInfo.EntryStates.Length != 0)
				{
					for (int i = 0; i < questInfo.Entries.Length; i++)
					{
						questControl.AddEntryDescription(questInfo.Entries[i].text, questInfo.EntryStates[i]);
					}
				}
				if (questControl.trackButton != null)
				{
					questControl.trackButton.gameObject.AddComponent<UnityUIQuestTitle>().questTitle = questInfo.Title;
					questControl.trackButton.onClick.RemoveAllListeners();
					questControl.trackButton.onClick.AddListener(delegate
					{
						ClickTrackQuestButton();
					});
					Tools.SetGameObjectActive(questControl.trackButton, questInfo.Trackable);
				}
				if (questControl.abandonButton != null)
				{
					questControl.abandonButton.gameObject.AddComponent<UnityUIQuestTitle>().questTitle = questInfo.Title;
					questControl.abandonButton.onClick.RemoveAllListeners();
					questControl.abandonButton.onClick.AddListener(delegate
					{
						ClickAbandonQuestButton();
					});
					Tools.SetGameObjectActive(questControl.abandonButton, questInfo.Abandonable);
				}
			}
			else
			{
				Tools.SetGameObjectActive(questControl.description, value: false);
				Tools.SetGameObjectActive(questControl.entryDescription, value: false);
				Tools.SetGameObjectActive(questControl.trackButton, value: false);
				Tools.SetGameObjectActive(questControl.abandonButton, value: false);
			}
		}

		public void NotifyContentChanged()
		{
			onContentChanged.Invoke();
		}

		public void ClickQuestFoldout(string questTitle)
		{
			ClickQuest(questTitle);
		}

		public void ClickQuestGroupFoldout(string group)
		{
			if (collapsedGroups.Contains(group))
			{
				collapsedGroups.Remove(group);
			}
			else
			{
				collapsedGroups.Add(group);
			}
			OnQuestListUpdated();
		}

		protected void OnTrackButtonClicked(GameObject button)
		{
			base.SelectedQuest = button.GetComponent<UnityUIQuestTitle>().questTitle;
			ClickTrackQuest(base.SelectedQuest);
		}

		protected void OnAbandonButtonClicked(GameObject button)
		{
			base.SelectedQuest = button.GetComponent<UnityUIQuestTitle>().questTitle;
			ClickAbandonQuest(base.SelectedQuest);
		}

		public override void ConfirmAbandonQuest(string title, Action confirmAbandonQuestHandler)
		{
			this.confirmAbandonQuestHandler = confirmAbandonQuestHandler;
			OpenAbandonPopup(title);
		}

		protected void OpenAbandonPopup(string title)
		{
			if (!(abandonPopup != null))
			{
				return;
			}
			Tools.SetGameObjectActive(abandonPopup, value: true);
			if (abandonQuestTitle != null)
			{
				abandonQuestTitle.text = title;
			}
			if (autoFocus && EventSystem.current != null)
			{
				Button componentInChildren = abandonPopup.GetComponentInChildren<Button>();
				if (componentInChildren != null)
				{
					EventSystem.current.SetSelectedGameObject(componentInChildren.gameObject);
				}
			}
			else
			{
				confirmAbandonQuestHandler();
			}
		}

		protected void CloseAbandonPopup()
		{
			Tools.SetGameObjectActive(abandonPopup, value: false);
		}

		public void ClickConfirmAbandonQuestButton()
		{
			CloseAbandonPopup();
			confirmAbandonQuestHandler();
		}

		public void ClickCancelAbandonQuestButton()
		{
			CloseAbandonPopup();
		}
	}
}
