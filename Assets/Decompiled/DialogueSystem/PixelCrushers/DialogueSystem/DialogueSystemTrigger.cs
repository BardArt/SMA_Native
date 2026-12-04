using System;
using System.Collections;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/dialogue_system_trigger.html")]
	[AddComponentMenu("Dialogue System/Trigger/Dialogue System Trigger")]
	public class DialogueSystemTrigger : DialogueEventStarter
	{
		[Serializable]
		public class SendMessageAction
		{
			public GameObject gameObject;

			public string message = "OnUse";

			public string parameter = string.Empty;
		}

		[DialogueTriggerEvent]
		public DialogueTriggerEvent trigger = DialogueTriggerEvent.OnUse;

		public Condition condition;

		[Tooltip("Only trigger if no other conversation is already active.")]
		public bool exclusive;

		[ConversationPopup(false)]
		public string conversation = string.Empty;

		[Tooltip("The other actor (e.g., NPC). If unassigned, this GameObject.")]
		public Transform conversationConversant;

		[Tooltip("The primary actor (e.g., player). If unassigned, the GameObject that triggered the conversation.")]
		public Transform conversationActor;

		[Tooltip("Only trigger if at least one entry's Conditions are currently true.")]
		public bool skipIfNoValidEntries;

		[Tooltip("")]
		public bool stopConversationOnTriggerExit;

		[ConversationPopup(false)]
		public string barkConversation = string.Empty;

		public Transform barker;

		[Tooltip("Target of the bark. Receives OnBark events.")]
		public Transform barkTarget;

		public BarkOrder barkOrder;

		public bool allowBarksDuringConversations;

		[Tooltip("Only trigger if at least one entry's Conditions are currently true.")]
		public bool skipBarkIfNoValidEntries;

		[Tooltip("Cache all lines during first bark. This can reduce stutter when barking on slower mobile devices, but barks' conditions are not reevaluated each time as the state changes, barks use no em formatting codes, and sequences are not played with barks.")]
		public bool cacheBarkLines;

		[TextArea(1, 10)]
		public string sequence = string.Empty;

		public Transform sequenceSpeaker;

		public Transform sequenceListener;

		public bool waitOneFrameOnStartOrEnable = true;

		public bool setQuestState = true;

		[QuestPopup(false)]
		public string questName;

		[QuestState]
		public QuestState questState;

		public bool setQuestEntryState;

		public int questEntryNumber = 1;

		[QuestState]
		public QuestState questEntryState;

		public string luaCode = string.Empty;

		public string alertMessage;

		public LocalizedTextTable localizedTextTable;

		public float alertDuration;

		public SendMessageAction[] sendMessages = new SendMessageAction[0];

		[HideInInspector]
		public bool useConversationTitlePicker = true;

		[HideInInspector]
		public bool useBarkTitlePicker = true;

		[HideInInspector]
		public bool useQuestNamePicker = true;

		[HideInInspector]
		public DialogueDatabase selectedDatabase;

		private BarkHistory barkHistory;

		private ConversationState cachedState;

		private IBarkUI barkUI;

		private bool tryingToStart;

		private bool listenForOnDestroy;

		public Sequencer sequencer { get; private set; }

		public virtual void Awake()
		{
			barkHistory = new BarkHistory(barkOrder);
			sequencer = null;
		}

		public void OnBarkEnd(Transform actor)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnBarkEnd)
			{
				TryStart(actor);
			}
		}

		public void OnConversationEnd(Transform actor)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnConversationEnd)
			{
				TryStart(actor);
			}
		}

		public void OnSequenceEnd(Transform actor)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnSequenceEnd)
			{
				TryStart(actor);
			}
		}

		public void OnUse(Transform actor)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnUse)
			{
				TryStart(actor);
			}
		}

		public void OnUse(string message)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnUse)
			{
				TryStart(null);
			}
		}

		public void OnUse()
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnUse)
			{
				TryStart(null);
			}
		}

		public void OnTriggerEnter(Collider other)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnTriggerEnter)
			{
				TryStart(other.transform);
			}
		}

		public void OnTriggerEnter2D(Collider2D other)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnTriggerEnter)
			{
				TryStart(other.transform);
			}
		}

		public void OnTriggerExit(Collider other)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnTriggerExit)
			{
				TryStart(other.transform);
			}
		}

		public void OnTriggerExit2D(Collider2D other)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnTriggerExit)
			{
				TryStart(other.transform);
			}
		}

		public void OnCollisionEnter(Collision collision)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnCollisionEnter)
			{
				TryStart(collision.collider.transform);
			}
		}

		public void OnCollisionEnter2D(Collision2D collision)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnTriggerEnter)
			{
				TryStart(collision.collider.transform);
			}
		}

		public void OnCollisionExit(Collision collision)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnTriggerExit)
			{
				TryStart(collision.collider.transform);
			}
		}

		public void OnCollisionExit2D(Collision2D collision)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnTriggerExit)
			{
				TryStart(collision.collider.transform);
			}
		}

		public void Start()
		{
			if (trigger == DialogueTriggerEvent.OnStart)
			{
				StartCoroutine(StartAfterOneFrame());
			}
		}

		public void OnEnable()
		{
			PersistentDataManager.RegisterPersistentData(base.gameObject);
			listenForOnDestroy = true;
			if (trigger == DialogueTriggerEvent.OnEnable)
			{
				StartCoroutine(StartAfterOneFrame());
			}
		}

		public void OnDisable()
		{
			PersistentDataManager.UnregisterPersistentData(base.gameObject);
			if (listenForOnDestroy && trigger == DialogueTriggerEvent.OnDisable)
			{
				TryStart(null);
			}
		}

		public void OnLevelWillBeUnloaded()
		{
			listenForOnDestroy = false;
		}

		public void OnApplicationQuit()
		{
			listenForOnDestroy = false;
		}

		public void OnDestroy()
		{
			if (listenForOnDestroy && trigger == DialogueTriggerEvent.OnDestroy)
			{
				TryStart(null);
			}
		}

		private IEnumerator StartAfterOneFrame()
		{
			yield return null;
			TryStart(null);
		}

		public void TryStart(Transform actor)
		{
			TryStart(actor, actor);
		}

		public void TryStart(Transform actor, Transform interactor)
		{
			if (tryingToStart)
			{
				return;
			}
			tryingToStart = true;
			try
			{
				if (condition == null || condition.IsTrue(interactor))
				{
					Fire(actor);
				}
			}
			finally
			{
				tryingToStart = false;
			}
		}

		public void Fire(Transform actor)
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Dialogue System Trigger is firing.", new object[1] { "Dialogue System" }), this);
			}
			if (!string.IsNullOrEmpty(questName))
			{
				if (setQuestState)
				{
					QuestLog.SetQuestState(questName, questState);
				}
				if (setQuestEntryState)
				{
					QuestLog.SetQuestEntryState(questName, questEntryNumber, questEntryState);
				}
			}
			if (!string.IsNullOrEmpty(luaCode))
			{
				Lua.Run(luaCode, DialogueDebug.LogInfo);
			}
			if (!string.IsNullOrEmpty(sequence))
			{
				DialogueManager.PlaySequence(sequence, Tools.Select(sequenceSpeaker, base.transform), Tools.Select(sequenceListener, actor));
			}
			if (!string.IsNullOrEmpty(alertMessage))
			{
				string message = alertMessage;
				if (localizedTextTable != null && localizedTextTable.ContainsField(alertMessage))
				{
					message = localizedTextTable[alertMessage];
				}
				if (Mathf.Approximately(0f, alertDuration))
				{
					DialogueManager.ShowAlert(message);
				}
				else
				{
					DialogueManager.ShowAlert(message, alertDuration);
				}
			}
			SendMessageAction[] array = sendMessages;
			foreach (SendMessageAction sendMessageAction in array)
			{
				if (sendMessageAction.gameObject != null && !string.IsNullOrEmpty(sendMessageAction.message))
				{
					sendMessageAction.gameObject.SendMessage(sendMessageAction.message, sendMessageAction.parameter, SendMessageOptions.DontRequireReceiver);
				}
			}
			if (!string.IsNullOrEmpty(barkConversation))
			{
				if (DialogueManager.IsConversationActive && !allowBarksDuringConversations)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Bark triggered on {1}, but a conversation is already active.", new object[2] { "Dialogue System", base.name }), GetBarker());
					}
				}
				else if (cacheBarkLines)
				{
					BarkCachedLine(GetBarker(), Tools.Select(barkTarget, actor));
				}
				else
				{
					DialogueManager.Bark(barkConversation, GetBarker(), Tools.Select(barkTarget, actor), barkHistory);
					sequencer = BarkController.LastSequencer;
				}
			}
			if (!string.IsNullOrEmpty(conversation))
			{
				bool flag = skipIfNoValidEntries && !DialogueManager.ConversationHasValidEntry(conversation, Tools.Select(conversationActor, actor), Tools.Select(conversationConversant, base.transform));
				if (exclusive && DialogueManager.IsConversationActive)
				{
					flag = true;
				}
				if (flag)
				{
					if (DialogueDebug.LogInfo)
					{
						Debug.Log(string.Format("{0}: Conversation triggered on {1}, but skipping because no entries are currently valid.", new object[2] { "Dialogue System", base.name }));
					}
				}
				else
				{
					DialogueManager.StartConversation(conversation, Tools.Select(conversationActor, actor), Tools.Select(conversationConversant, base.transform));
				}
			}
			DialogueManager.SendUpdateTracker();
			DestroyIfOnce();
		}

		private Transform GetBarker()
		{
			return Tools.Select(barker, base.transform);
		}

		private string GetBarkerName()
		{
			return OverrideActorName.GetActorName(GetBarker());
		}

		private void BarkCachedLine(Transform speaker, Transform listener)
		{
			if (barkUI == null)
			{
				barkUI = speaker.GetComponentInChildren(typeof(IBarkUI)) as IBarkUI;
			}
			if (cachedState == null)
			{
				PopulateCache(speaker, listener);
			}
			BarkNextCachedLine(speaker, listener);
		}

		private void PopulateCache(Transform speaker, Transform listener)
		{
			if (string.IsNullOrEmpty(barkConversation) && DialogueDebug.LogWarnings)
			{
				Debug.Log(string.Format("{0}: Bark (speaker={1}, listener={2}): conversation title is blank", new object[3] { "Dialogue System", speaker, listener }), speaker);
			}
			ConversationModel conversationModel = new ConversationModel(DialogueManager.MasterDatabase, barkConversation, speaker, listener, DialogueManager.AllowLuaExceptions, DialogueManager.IsDialogueEntryValid);
			cachedState = conversationModel.FirstState;
			if (cachedState == null && DialogueDebug.LogWarnings)
			{
				Debug.Log(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' has no START entry", "Dialogue System", speaker, listener, barkConversation), speaker);
			}
			if (!cachedState.HasAnyResponses && DialogueDebug.LogWarnings)
			{
				Debug.Log(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' has no valid bark lines", "Dialogue System", speaker, listener, barkConversation), speaker);
			}
		}

		private void BarkNextCachedLine(Transform speaker, Transform listener)
		{
			if (barkUI == null || cachedState == null || !cachedState.HasAnyResponses)
			{
				return;
			}
			Response[] array = ((!cachedState.HasNPCResponse) ? cachedState.pcResponses : cachedState.npcResponses);
			int nextIndex = (barkHistory ?? new BarkHistory(BarkOrder.Random)).GetNextIndex(array.Length);
			DialogueEntry destinationEntry = array[nextIndex].destinationEntry;
			if (destinationEntry == null && DialogueDebug.LogWarnings)
			{
				Debug.Log(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' bark entry is null", "Dialogue System", speaker, listener, conversation), speaker);
			}
			if (destinationEntry != null)
			{
				Subtitle subtitle = new Subtitle(cachedState.subtitle.listenerInfo, cachedState.subtitle.speakerInfo, new FormattedText(destinationEntry.DialogueText), string.Empty, string.Empty, destinationEntry);
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}'", "Dialogue System", speaker, listener, subtitle.formattedText.text), speaker);
				}
				StartCoroutine(BarkController.Bark(subtitle, speaker, listener, barkUI));
			}
		}

		public void ResetBarkHistory()
		{
			barkHistory.Reset();
		}

		public void OnRecordPersistentData()
		{
			if (base.enabled && !string.IsNullOrEmpty(barkConversation))
			{
				DialogueLua.SetActorField(GetBarkerName(), "Bark_Index", barkHistory.index);
			}
		}

		public void OnApplyPersistentData()
		{
			if (base.enabled && !string.IsNullOrEmpty(barkConversation))
			{
				if (barkHistory == null)
				{
					barkHistory = new BarkHistory(barkOrder);
				}
				barkHistory.index = DialogueLua.GetActorField(GetBarkerName(), "Bark_Index").AsInt;
			}
		}
	}
}
