using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/how_to_set_up_dialogue_manager.html")]
	[AddComponentMenu("Dialogue System/Miscellaneous/Dialogue System Controller")]
	public class DialogueSystemController : MonoBehaviour
	{
		private const string DefaultDialogueUIResourceName = "Default Dialogue UI";

		[Tooltip("This dialogue database is loaded automatically. Use an Extra Databases component to load additional databases.")]
		public DialogueDatabase initialDatabase;

		public DisplaySettings displaySettings = new DisplaySettings();

		public PersistentDataSettings persistentDataSettings = new PersistentDataSettings();

		[Tooltip("Allow more than one conversation to play simultaneously.")]
		public bool allowSimultaneousConversations;

		[Tooltip("Tick if your conversations reference Dialog[x].SimStatus.")]
		public bool includeSimStatus;

		[Tooltip("Preload the dialogue database and dialogue UI at Start. Otherwise they're loaded at first use.")]
		public bool preloadResources;

		[Tooltip("Use a copy of the dialogue database at runtime instead of the asset file directly. This allows you to change the database without affecting the asset.")]
		public bool instantiateDatabase;

		[Tooltip("Retain this GameObject when changing levels.")]
		public bool dontDestroyOnLoad = true;

		[Tooltip("Ensure only one Dialogue Manager in the scene.")]
		public bool allowOnlyOneInstance = true;

		[Tooltip("Set to higher levels for troubleshooting.")]
		public DialogueDebug.DebugLevel debugLevel = DialogueDebug.DebugLevel.Warning;

		private DatabaseManager databaseManager;

		private IDialogueUI currentDialogueUI;

		[HideInInspector]
		private IDialogueUI originalDialogueUI;

		[HideInInspector]
		private DisplaySettings originalDisplaySettings;

		private bool isOverrideUIPrefab;

		private ConversationController conversationController;

		private IsDialogueEntryValidDelegate isDialogueEntryValid;

		private GetInputButtonDownDelegate savedGetInputButtonDownDelegate;

		private LuaWatchers luaWatchers = new LuaWatchers();

		private AssetBundleManager assetBundleManager = new AssetBundleManager();

		private bool hasStarted;

		private DialogueDebug.DebugLevel lastDebugLevelSet;

		private List<ActiveConversationRecord> activeConversations = new List<ActiveConversationRecord>();

		public static bool applicationIsQuitting;

		public static string lastInitialDatabaseName;

		public DatabaseManager DatabaseManager => databaseManager;

		public DialogueDatabase MasterDatabase => databaseManager.MasterDatabase;

		public IDialogueUI DialogueUI
		{
			get
			{
				return GetDialogueUI();
			}
			set
			{
				SetDialogueUI(value);
			}
		}

		public IsDialogueEntryValidDelegate IsDialogueEntryValid
		{
			get
			{
				return isDialogueEntryValid;
			}
			set
			{
				isDialogueEntryValid = value;
				if (conversationController != null)
				{
					conversationController.IsDialogueEntryValid = value;
				}
			}
		}

		public GetInputButtonDownDelegate GetInputButtonDown { get; set; }

		public bool IsConversationActive => conversationController != null && conversationController.IsActive;

		public Transform CurrentActor { get; private set; }

		public Transform CurrentConversant { get; private set; }

		public ConversationState CurrentConversationState { get; set; }

		public string LastConversationStarted { get; private set; }

		public int LastConversationID { get; private set; }

		public ConversationController ConversationController => conversationController;

		public ConversationModel ConversationModel => (conversationController == null) ? null : conversationController.ConversationModel;

		public ConversationView ConversationView => (conversationController == null) ? null : conversationController.ConversationView;

		public List<ActiveConversationRecord> ActiveConversations => activeConversations;

		public bool AllowLuaExceptions { get; set; }

		public bool WarnIfActorAndConversantSame { get; set; }

		public void OnDestroy()
		{
			if (dontDestroyOnLoad && allowOnlyOneInstance)
			{
				applicationIsQuitting = true;
			}
		}

		public void Awake()
		{
			if (allowOnlyOneInstance && UnityEngine.Object.FindObjectsOfType(typeof(DialogueSystemController)).Length > 1)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			GetInputButtonDown = StandardGetInputButtonDown;
			if (instantiateDatabase && initialDatabase != null)
			{
				DialogueDatabase dialogueDatabase = UnityEngine.Object.Instantiate(initialDatabase);
				dialogueDatabase.name = initialDatabase.name;
				initialDatabase = dialogueDatabase;
			}
			bool flag = displaySettings != null && displaySettings.inputSettings != null && displaySettings.inputSettings.emTagForOldResponses != EmTag.None;
			DialogueLua.includeSimStatus = includeSimStatus || flag;
			PersistentDataManager.includeSimStatus = DialogueLua.includeSimStatus;
			PersistentDataManager.includeActorData = persistentDataSettings.includeActorData;
			PersistentDataManager.includeAllItemData = persistentDataSettings.includeAllItemData;
			PersistentDataManager.includeLocationData = persistentDataSettings.includeLocationData;
			PersistentDataManager.includeRelationshipAndStatusData = persistentDataSettings.includeStatusAndRelationshipData;
			PersistentDataManager.includeAllConversationFields = persistentDataSettings.includeAllConversationFields;
			PersistentDataManager.saveConversationSimStatusWithField = persistentDataSettings.saveConversationSimStatusWithField;
			PersistentDataManager.saveDialogueEntrySimStatusWithField = persistentDataSettings.saveDialogueEntrySimStatusWithField;
			PersistentDataManager.recordPersistentDataOn = persistentDataSettings.recordPersistentDataOn;
			PersistentDataManager.asyncGameObjectBatchSize = persistentDataSettings.asyncGameObjectBatchSize;
			PersistentDataManager.asyncDialogueEntryBatchSize = persistentDataSettings.asyncDialogueEntryBatchSize;
			if (dontDestroyOnLoad)
			{
				if (base.transform.parent != null)
				{
					base.transform.SetParent(null, worldPositionStays: false);
				}
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
			AllowLuaExceptions = false;
			WarnIfActorAndConversantSame = false;
			DialogueDebug.Level = debugLevel;
			lastDebugLevelSet = debugLevel;
			LastConversationStarted = string.Empty;
			LastConversationID = -1;
			CurrentActor = null;
			CurrentConversant = null;
			CurrentConversationState = null;
			InitializeDatabase();
			InitializeDisplaySettings();
		}

		public bool StandardGetInputButtonDown(string buttonName)
		{
			return Input.GetButtonDown(buttonName);
		}

		private bool DisabledGetInputButtonDown(string buttonName)
		{
			return false;
		}

		public bool IsDialogueSystemInputDisabled()
		{
			return GetInputButtonDown == new GetInputButtonDownDelegate(DisabledGetInputButtonDown);
		}

		public void SetDialogueSystemInput(bool value)
		{
			if (value)
			{
				if (IsDialogueSystemInputDisabled())
				{
					GetInputButtonDown = savedGetInputButtonDownDelegate ?? new GetInputButtonDownDelegate(StandardGetInputButtonDown);
				}
			}
			else if (!IsDialogueSystemInputDisabled())
			{
				savedGetInputButtonDownDelegate = GetInputButtonDown;
				GetInputButtonDown = DisabledGetInputButtonDown;
			}
		}

		public void Start()
		{
			StartCoroutine(MonitorAlerts());
			hasStarted = true;
			if (preloadResources)
			{
				PreloadResources();
			}
			QuestLog.RegisterQuestLogFunctions();
			RegisterLuaFunctions();
		}

		private void InitializeDisplaySettings()
		{
			if (displaySettings == null)
			{
				displaySettings = new DisplaySettings();
				displaySettings.cameraSettings = new DisplaySettings.CameraSettings();
				displaySettings.inputSettings = new DisplaySettings.InputSettings();
				displaySettings.inputSettings.cancel = new InputTrigger(KeyCode.Escape);
				displaySettings.inputSettings.qteButtons = new string[2] { "Fire1", "Fire2" };
				displaySettings.subtitleSettings = new DisplaySettings.SubtitleSettings();
				displaySettings.localizationSettings = new DisplaySettings.LocalizationSettings();
			}
			if (displaySettings.localizationSettings.useSystemLanguage)
			{
				displaySettings.localizationSettings.language = Localization.GetLanguage(Application.systemLanguage);
			}
			Localization.Language = displaySettings.localizationSettings.language;
		}

		public void SetLanguage(string language)
		{
			displaySettings.localizationSettings.language = language;
			Localization.Language = language;
		}

		private void CheckDebugLevel()
		{
			if (debugLevel != lastDebugLevelSet)
			{
				DialogueDebug.Level = debugLevel;
				lastDebugLevelSet = debugLevel;
			}
		}

		private void InitializeDatabase()
		{
			databaseManager = new DatabaseManager(initialDatabase);
			if (initialDatabase != null && initialDatabase.name == lastInitialDatabaseName)
			{
				databaseManager.Add(initialDatabase);
			}
			else
			{
				databaseManager.Reset(DatabaseResetOptions.KeepAllLoaded);
			}
			if (initialDatabase != null)
			{
				lastInitialDatabaseName = initialDatabase.name;
			}
			if (DialogueDebug.LogWarnings && initialDatabase == null)
			{
				Debug.LogWarning(string.Format("{0}: No dialogue database is assigned.", new object[1] { "Dialogue System" }));
			}
		}

		public void AddDatabase(DialogueDatabase database)
		{
			if (databaseManager != null)
			{
				databaseManager.Add(database);
			}
		}

		public void RemoveDatabase(DialogueDatabase database)
		{
			if (databaseManager != null)
			{
				databaseManager.Remove(database);
			}
		}

		public void ResetDatabase(DatabaseResetOptions databaseResetOptions)
		{
			if (databaseManager != null)
			{
				databaseManager.Reset(databaseResetOptions);
			}
		}

		public void PreloadMasterDatabase()
		{
			DialogueDatabase masterDatabase = MasterDatabase;
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Loaded master database '{1}'", new object[2] { "Dialogue System", masterDatabase.name }));
			}
		}

		public void PreloadDialogueUI()
		{
			IDialogueUI dialogueUI = DialogueUI;
			if (dialogueUI == null && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Unable to load the dialogue UI.", "Dialogue System"));
			}
		}

		public bool ConversationHasValidEntry(string title, Transform actor, Transform conversant)
		{
			if (string.IsNullOrEmpty(title))
			{
				return false;
			}
			ConversationModel conversationModel = new ConversationModel(databaseManager.MasterDatabase, title, actor, conversant, AllowLuaExceptions, IsDialogueEntryValid);
			return conversationModel.HasValidEntry;
		}

		public bool ConversationHasValidEntry(string title, Transform actor)
		{
			return ConversationHasValidEntry(title, actor, null);
		}

		public bool ConversationHasValidEntry(string title)
		{
			return ConversationHasValidEntry(title, null, null);
		}

		public void PreloadResources()
		{
			PreloadMasterDatabase();
			PreloadDialogueUI();
		}

		public void StartConversation(string title, Transform actor, Transform conversant, int initialDialogueEntryID)
		{
			if (IsConversationActive && !allowSimultaneousConversations)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Another conversation is already active. Not starting '{1}'.", new object[2] { "Dialogue System", title }));
				}
				return;
			}
			if (DialogueUI == null)
			{
				if (DialogueDebug.LogErrors)
				{
					Debug.LogError(string.Format("{0}: No Dialogue UI is assigned. Can't start conversation '{1}'.", new object[2] { "Dialogue System", title }));
				}
				return;
			}
			if (actor == null)
			{
				actor = FindActorTransformFromConversation(title, "Actor");
			}
			if (conversant == null)
			{
				conversant = FindActorTransformFromConversation(title, "Conversant");
			}
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Starting conversation '{1}', actor={2}, conversant={3}.", "Dialogue System", title, actor, conversant), actor);
			}
			if (WarnIfActorAndConversantSame && actor != null && actor == conversant && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Actor and conversant are the same GameObject.", new object[1] { "Dialogue System" }));
			}
			CheckDebugLevel();
			CurrentActor = actor;
			CurrentConversant = conversant;
			LastConversationStarted = title;
			SetConversationUI(actor, conversant);
			ConversationModel conversationModel = new ConversationModel(databaseManager.MasterDatabase, title, actor, conversant, AllowLuaExceptions, IsDialogueEntryValid, initialDialogueEntryID);
			if (conversationModel.HasValidEntry)
			{
				if (conversationModel.FirstState != null && conversationModel.FirstState.subtitle != null && conversationModel.FirstState.subtitle.dialogueEntry != null)
				{
					LastConversationID = conversationModel.FirstState.subtitle.dialogueEntry.conversationID;
				}
				ConversationView conversationView = base.gameObject.AddComponent<ConversationView>();
				conversationView.Initialize(DialogueUI, GetNewSequencer(), displaySettings, OnDialogueEntrySpoken);
				conversationView.SetPCPortrait(conversationModel.GetPCTexture(), conversationModel.GetPCName());
				conversationController = new ConversationController(conversationModel, conversationView, displaySettings.inputSettings.alwaysForceResponseMenu, OnEndConversation);
				Transform parameter = ((!(actor != null)) ? base.transform : actor);
				if (actor != base.transform)
				{
					base.gameObject.BroadcastMessage("OnConversationStart", parameter, SendMessageOptions.DontRequireReceiver);
				}
				ActiveConversationRecord activeConversationRecord = new ActiveConversationRecord();
				activeConversationRecord.Actor = actor;
				activeConversationRecord.Conversant = conversant;
				activeConversationRecord.ConversationController = conversationController;
				activeConversationRecord.originalDialogueUI = originalDialogueUI;
				activeConversationRecord.originalDisplaySettings = originalDisplaySettings;
				activeConversationRecord.isOverrideUIPrefab = isOverrideUIPrefab;
				activeConversations.Add(activeConversationRecord);
			}
		}

		public void StartConversation(string title, Transform actor, Transform conversant)
		{
			StartConversation(title, actor, conversant, -1);
		}

		public void StartConversation(string title, Transform actor)
		{
			StartConversation(title, actor, null, -1);
		}

		public void StartConversation(string title)
		{
			StartConversation(title, null, null, -1);
		}

		public void StopConversation()
		{
			if (conversationController != null)
			{
				conversationController.Close();
				conversationController = null;
			}
		}

		public void UpdateResponses()
		{
			if (conversationController != null)
			{
				conversationController.UpdateResponses();
			}
		}

		public Transform FindActorTransformFromConversation(string conversationTitle, string actorField)
		{
			Conversation conversation = MasterDatabase.GetConversation(conversationTitle);
			if (conversation == null)
			{
				return null;
			}
			Actor actor = MasterDatabase.GetActor(conversation.LookupInt(actorField));
			if (actor == null)
			{
				return null;
			}
			GameObject gameObject = SequencerTools.FindSpecifier(actor.Name, onlyActiveInScene: true);
			return (!(gameObject != null)) ? null : gameObject.transform;
		}

		public void SetPortrait(string actorName, string portraitName)
		{
			Actor actor = MasterDatabase.GetActor(actorName);
			if (actor == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: SetPortrait({1}, {2}): actor '{1}' not found.", new object[3] { "Dialogue System", actorName, portraitName }));
				}
				return;
			}
			Texture2D texture2D = null;
			if (string.IsNullOrEmpty(portraitName) || string.Equals(portraitName, "default"))
			{
				DialogueLua.SetActorField(actorName, "Current Portrait", string.Empty);
				texture2D = actor.portrait;
			}
			else
			{
				DialogueLua.SetActorField(actorName, "Current Portrait", portraitName);
				texture2D = ((!portraitName.StartsWith("pic=")) ? (DialogueManager.LoadAsset(portraitName) as Texture2D) : actor.GetPortraitTexture(Tools.StringToInt(portraitName.Substring("pic=".Length))));
			}
			if (DialogueDebug.LogWarnings && texture2D == null)
			{
				Debug.LogWarning(string.Format("{0}: SetPortrait({1}, {2}): portrait texture not found.", new object[3] { "Dialogue System", actorName, portraitName }));
			}
			SetActorPortraitTexture(actorName, texture2D);
		}

		public void SetActorPortraitTexture(string actorName, Texture2D portraitTexture)
		{
			if (IsConversationActive && conversationController != null)
			{
				conversationController.SetActorPortraitTexture(actorName, portraitTexture);
			}
		}

		private void SetConversationUI(Transform actor, Transform conversant)
		{
			OverrideUIBase overrideUIBase = FindHighestPriorityOverrideUI(actor, conversant);
			if (overrideUIBase != null)
			{
				ApplyOverrideUI(overrideUIBase);
			}
			ValidateCurrentDialogueUI();
		}

		private OverrideUIBase FindHighestPriorityOverrideUI(Transform actor, Transform conversant)
		{
			OverrideUIBase overrideUIBase = FindOverrideUI(actor);
			OverrideUIBase overrideUIBase2 = FindOverrideUI(conversant);
			if (overrideUIBase != null)
			{
				if (overrideUIBase2 != null)
				{
					return (overrideUIBase.priority <= overrideUIBase2.priority) ? overrideUIBase2 : overrideUIBase;
				}
				return overrideUIBase;
			}
			return overrideUIBase2;
		}

		private OverrideUIBase FindOverrideUI(Transform character)
		{
			if (character == null)
			{
				return null;
			}
			OverrideUIBase componentInChildren = character.GetComponentInChildren<OverrideUIBase>();
			OverrideDialogueUI overrideDialogueUI = componentInChildren as OverrideDialogueUI;
			OverrideDisplaySettings overrideDisplaySettings = componentInChildren as OverrideDisplaySettings;
			return (!(componentInChildren != null) || !componentInChildren.enabled || ((!(overrideDialogueUI != null) || !(overrideDialogueUI.ui != null)) && !(overrideDisplaySettings != null))) ? null : componentInChildren;
		}

		private void ApplyOverrideUI(OverrideUIBase overrideUI)
		{
			OverrideDialogueUI overrideDialogueUI = overrideUI as OverrideDialogueUI;
			OverrideDisplaySettings overrideDisplaySettings = overrideUI as OverrideDisplaySettings;
			if (overrideDialogueUI != null)
			{
				isOverrideUIPrefab = Tools.IsPrefab(overrideDialogueUI.ui);
				originalDialogueUI = DialogueUI;
				displaySettings.dialogueUI = overrideDialogueUI.ui;
				currentDialogueUI = null;
			}
			else if ((bool)overrideDisplaySettings)
			{
				if (overrideDisplaySettings.displaySettings.dialogueUI != null)
				{
					isOverrideUIPrefab = Tools.IsPrefab(overrideDisplaySettings.displaySettings.dialogueUI);
					originalDialogueUI = DialogueUI;
					currentDialogueUI = null;
				}
				originalDisplaySettings = displaySettings;
				displaySettings = overrideDisplaySettings.displaySettings;
				if (overrideDisplaySettings.displaySettings.dialogueUI == null)
				{
					overrideDisplaySettings.displaySettings.dialogueUI = originalDisplaySettings.dialogueUI;
				}
			}
		}

		private void RestoreOriginalUI()
		{
			if (originalDisplaySettings != null)
			{
				displaySettings = originalDisplaySettings;
			}
			if (originalDialogueUI != null)
			{
				if (isOverrideUIPrefab)
				{
					MonoBehaviour monoBehaviour = currentDialogueUI as MonoBehaviour;
					if (monoBehaviour != null)
					{
						UnityEngine.Object.Destroy(monoBehaviour.gameObject);
					}
				}
				currentDialogueUI = originalDialogueUI;
				displaySettings.dialogueUI = (originalDialogueUI as MonoBehaviour).gameObject;
			}
			isOverrideUIPrefab = false;
			originalDialogueUI = null;
			originalDisplaySettings = null;
		}

		private void OnDialogueEntrySpoken(Subtitle subtitle)
		{
			luaWatchers.NotifyObservers(LuaWatchFrequency.EveryDialogueEntry);
		}

		public void OnEndConversation(ConversationController endingConversationController)
		{
			ActiveConversationRecord activeConversationRecord = activeConversations.Find((ActiveConversationRecord r) => r.ConversationController == endingConversationController);
			activeConversations.Remove(activeConversationRecord);
			if (activeConversations.Count > 0)
			{
				ActiveConversationRecord activeConversationRecord2 = activeConversations[0];
				conversationController = activeConversationRecord2.ConversationController;
				CurrentActor = activeConversationRecord2.Actor;
				CurrentConversant = activeConversationRecord2.Conversant;
			}
			else
			{
				conversationController = null;
				CurrentActor = null;
				CurrentConversant = null;
			}
			originalDialogueUI = activeConversationRecord.originalDialogueUI;
			originalDisplaySettings = activeConversationRecord.originalDisplaySettings;
			isOverrideUIPrefab = activeConversationRecord.isOverrideUIPrefab;
			RestoreOriginalUI();
			luaWatchers.NotifyObservers(LuaWatchFrequency.EndOfConversation);
			CheckAlerts();
		}

		public void OnConversationTimeout()
		{
			if (IsConversationActive)
			{
				switch (displaySettings.inputSettings.responseTimeoutAction)
				{
				case ResponseTimeoutAction.ChooseFirstResponse:
					StartCoroutine(ChooseResponseAfterOneFrame(chooseFirstResponse: true));
					break;
				case ResponseTimeoutAction.ChooseRandomResponse:
					StartCoroutine(ChooseResponseAfterOneFrame(chooseFirstResponse: false));
					break;
				case ResponseTimeoutAction.EndConversation:
					StopConversation();
					break;
				}
			}
		}

		private IEnumerator ChooseResponseAfterOneFrame(bool chooseFirstResponse)
		{
			yield return null;
			if (IsConversationActive)
			{
				if (chooseFirstResponse)
				{
					conversationController.GotoFirstResponse();
				}
				else
				{
					conversationController.GotoRandomResponse();
				}
			}
		}

		public void Bark(string conversationTitle, Transform speaker, Transform listener, BarkHistory barkHistory)
		{
			CheckDebugLevel();
			StartCoroutine(BarkController.Bark(conversationTitle, speaker, listener, barkHistory));
		}

		public void Bark(string conversationTitle, Transform speaker, Transform listener)
		{
			Bark(conversationTitle, speaker, listener, new BarkHistory(BarkOrder.Random));
		}

		public void Bark(string conversationTitle, Transform speaker)
		{
			Bark(conversationTitle, speaker, null, new BarkHistory(BarkOrder.Random));
		}

		public void Bark(string conversationTitle, Transform speaker, BarkHistory barkHistory)
		{
			Bark(conversationTitle, speaker, null, barkHistory);
		}

		public void BarkString(string barkText, Transform speaker, Transform listener = null, string sequence = null)
		{
			if (speaker == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning("Dialogue System: Can't bark '" + barkText + "'. No speaker specified.");
				}
				return;
			}
			CharacterInfo characterInfoFromTransform = GetCharacterInfoFromTransform(speaker);
			CharacterInfo characterInfoFromTransform2 = GetCharacterInfoFromTransform(listener);
			FormattedText formattedText = FormattedText.Parse(barkText, MasterDatabase.emphasisSettings);
			if (sequence == null)
			{
				sequence = string.Empty;
			}
			string empty = string.Empty;
			DialogueEntry dialogueEntry = null;
			Subtitle subtitle = new Subtitle(characterInfoFromTransform, characterInfoFromTransform2, formattedText, sequence, empty, dialogueEntry);
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Concat("Dialogue System: ", speaker, " barking string '", barkText, "'."));
			}
			StartCoroutine(BarkController.Bark(subtitle));
		}

		public float GetBarkDuration(string barkText)
		{
			float num = displaySettings.barkSettings.minBarkSeconds;
			if (Mathf.Approximately(0f, num))
			{
				num = displaySettings.subtitleSettings.minSubtitleSeconds;
			}
			float num2 = displaySettings.barkSettings.barkCharsPerSecond;
			if (Mathf.Approximately(0f, num2))
			{
				num2 = displaySettings.subtitleSettings.subtitleCharsPerSecond;
			}
			return (!string.IsNullOrEmpty(barkText)) ? Mathf.Max(num, (float)barkText.Length / num2) : 0f;
		}

		private CharacterInfo GetCharacterInfoFromTransform(Transform actorTransform)
		{
			string actorName = OverrideActorName.GetActorName(actorTransform);
			Actor actor = MasterDatabase.GetActor(actorName);
			int id = actor?.id ?? 1;
			Texture2D portrait = actor?.portrait;
			return new CharacterInfo(id, actorName, actorTransform, CharacterType.NPC, portrait);
		}

		public void ShowAlert(string message, float duration)
		{
			if (DialogueUI != null)
			{
				DialogueUI.ShowAlert(GetLocalizedText(message), duration);
			}
		}

		public void ShowAlert(string message)
		{
			float num = displaySettings.alertSettings.minAlertSeconds;
			if (Mathf.Approximately(0f, num))
			{
				num = displaySettings.subtitleSettings.minSubtitleSeconds;
			}
			float num2 = displaySettings.alertSettings.alertCharsPerSecond;
			if (Mathf.Approximately(0f, num2))
			{
				num2 = displaySettings.subtitleSettings.subtitleCharsPerSecond;
			}
			float duration = ((!string.IsNullOrEmpty(message)) ? Mathf.Max(num, (float)message.Length / num2) : 0f);
			ShowAlert(message, duration);
		}

		public void CheckAlerts()
		{
			if (displaySettings.alertSettings.allowAlertsDuringConversations || !IsConversationActive)
			{
				string asString = DialogueLua.GetVariable("Alert").AsString;
				if (!string.IsNullOrEmpty(asString))
				{
					Lua.Run("Variable['Alert'] = ''");
					ShowAlert(asString);
				}
			}
		}

		private IEnumerator MonitorAlerts()
		{
			if (displaySettings == null || displaySettings.alertSettings == null || Tools.ApproximatelyZero(displaySettings.alertSettings.alertCheckFrequency))
			{
				yield break;
			}
			float currentFrequency = displaySettings.alertSettings.alertCheckFrequency;
			WaitForSeconds waitForSeconds = new WaitForSeconds(displaySettings.alertSettings.alertCheckFrequency);
			while (true)
			{
				if (currentFrequency != displaySettings.alertSettings.alertCheckFrequency)
				{
					waitForSeconds = new WaitForSeconds(displaySettings.alertSettings.alertCheckFrequency);
				}
				yield return waitForSeconds;
				CheckAlerts();
			}
		}

		public string GetLocalizedText(string s)
		{
			if (displaySettings.localizationSettings.localizedText == null)
			{
				return s;
			}
			string text = displaySettings.localizationSettings.localizedText[s];
			return (!string.IsNullOrEmpty(text)) ? text : s;
		}

		public Sequencer PlaySequence(string sequence, Transform speaker, Transform listener, bool informParticipants, bool destroyWhenDone, string entrytag)
		{
			CheckDebugLevel();
			Sequencer newSequencer = GetNewSequencer();
			newSequencer.Open();
			newSequencer.entrytag = entrytag;
			newSequencer.PlaySequence(sequence, speaker, listener, informParticipants, destroyWhenDone);
			return newSequencer;
		}

		public Sequencer PlaySequence(string sequence, Transform speaker, Transform listener, bool informParticipants, bool destroyWhenDone)
		{
			return PlaySequence(sequence, speaker, listener, informParticipants, destroyWhenDone, string.Empty);
		}

		public Sequencer PlaySequence(string sequence, Transform speaker, Transform listener, bool informParticipants)
		{
			return PlaySequence(sequence, speaker, listener, informParticipants, destroyWhenDone: true, string.Empty);
		}

		public Sequencer PlaySequence(string sequence, Transform speaker, Transform listener)
		{
			return PlaySequence(sequence, speaker, listener, informParticipants: true);
		}

		public Sequencer PlaySequence(string sequence)
		{
			return PlaySequence(sequence, null, null, informParticipants: false);
		}

		public void StopSequence(Sequencer sequencer)
		{
			if (sequencer != null)
			{
				sequencer.Close();
			}
		}

		public void Pause()
		{
			DialogueTime.IsPaused = true;
			BroadcastDialogueSystemMessage("OnDialogueSystemPause");
		}

		public void Unpause()
		{
			DialogueTime.IsPaused = false;
			BroadcastDialogueSystemMessage("OnDialogueSystemUnpause");
		}

		private void BroadcastDialogueSystemMessage(string message)
		{
			BroadcastMessage(message, SendMessageOptions.DontRequireReceiver);
			if (IsConversationActive)
			{
				if (CurrentActor != null)
				{
					CurrentActor.BroadcastMessage(message, SendMessageOptions.DontRequireReceiver);
				}
				if (CurrentConversant != null)
				{
					CurrentConversant.BroadcastMessage(message, SendMessageOptions.DontRequireReceiver);
				}
			}
		}

		public void UseDialogueUI(GameObject gameObject)
		{
			currentDialogueUI = null;
			displaySettings.dialogueUI = gameObject;
			ValidateCurrentDialogueUI();
		}

		private IDialogueUI GetDialogueUI()
		{
			ValidateCurrentDialogueUI();
			return currentDialogueUI;
		}

		private void SetDialogueUI(IDialogueUI ui)
		{
			MonoBehaviour monoBehaviour = ui as MonoBehaviour;
			if (monoBehaviour != null)
			{
				displaySettings.dialogueUI = monoBehaviour.gameObject;
				currentDialogueUI = null;
				ValidateCurrentDialogueUI();
			}
		}

		private void ValidateCurrentDialogueUI()
		{
			if (currentDialogueUI == null)
			{
				GetDialogueUIFromDisplaySettings();
				if (currentDialogueUI == null)
				{
					currentDialogueUI = LoadDefaultDialogueUI();
				}
				MonoBehaviour monoBehaviour = currentDialogueUI as MonoBehaviour;
				if (monoBehaviour != null)
				{
					displaySettings.dialogueUI = monoBehaviour.gameObject;
				}
			}
		}

		private void GetDialogueUIFromDisplaySettings()
		{
			if (displaySettings.dialogueUI != null)
			{
				object obj;
				if (Tools.IsPrefab(displaySettings.dialogueUI))
				{
					IDialogueUI dialogueUI = LoadDialogueUIPrefab(displaySettings.dialogueUI);
					obj = dialogueUI;
				}
				else
				{
					obj = displaySettings.dialogueUI.GetComponentInChildren(typeof(IDialogueUI)) as IDialogueUI;
				}
				currentDialogueUI = (IDialogueUI)obj;
				if (currentDialogueUI == null && DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: No Dialogue UI found on '{1}'. Is the GameObject active and the dialogue UI script enabled? (Will load default UI for now.)", new object[2] { "Dialogue System", displaySettings.dialogueUI }), displaySettings.dialogueUI);
				}
			}
			else
			{
				currentDialogueUI = GetComponentInChildren(typeof(IDialogueUI)) as IDialogueUI;
			}
		}

		private IDialogueUI LoadDefaultDialogueUI()
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Loading default Dialogue UI '{1}'.", new object[2] { "Dialogue System", "Default Dialogue UI" }));
			}
			GameObject gameObject = DialogueManager.LoadAsset("Default Dialogue UI") as GameObject;
			if (gameObject == null)
			{
				Debug.LogError("Dialogue System: Can't load Default Dialogue UI! Did you delete this file from Dialogue System/Prefabs/Legacy Unity GUI Prefabs/Default/Resources? If so, add it back, or assign a dialogue UI to the Dialogue Manager so it doesn't have to try to load the default UI.");
				return null;
			}
			return LoadDialogueUIPrefab(gameObject);
		}

		private IDialogueUI LoadDialogueUIPrefab(GameObject prefab)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
			IDialogueUI dialogueUI = null;
			if (gameObject != null)
			{
				gameObject.transform.SetParent(base.transform, worldPositionStays: false);
				dialogueUI = gameObject.GetComponentInChildren(typeof(IDialogueUI)) as IDialogueUI;
				if (dialogueUI == null)
				{
					if (DialogueDebug.LogErrors)
					{
						Debug.LogError(string.Format("{0}: No Dialogue UI component found on {1}.", new object[2] { "Dialogue System", prefab }));
					}
					UnityEngine.Object.Destroy(gameObject);
				}
			}
			return dialogueUI;
		}

		private Sequencer GetNewSequencer()
		{
			Sequencer sequencer = base.gameObject.AddComponent<Sequencer>();
			if (sequencer != null)
			{
				sequencer.UseCamera(displaySettings.cameraSettings.sequencerCamera, displaySettings.cameraSettings.alternateCameraObject, displaySettings.cameraSettings.cameraAngles);
				sequencer.disableInternalSequencerCommands = displaySettings.cameraSettings.disableInternalSequencerCommands;
			}
			return sequencer;
		}

		private void RegisterLuaFunctions()
		{
			Lua.RegisterFunction("ShowAlert", null, SymbolExtensions.GetMethodInfo(() => LuaShowAlert(string.Empty)));
		}

		public static void LuaShowAlert(string message)
		{
			DialogueManager.ShowAlert(message);
		}

		public void AddLuaObserver(string luaExpression, LuaWatchFrequency frequency, LuaChangedDelegate luaChangedHandler)
		{
			StartCoroutine(AddLuaObserverAfterStart(luaExpression, frequency, luaChangedHandler));
		}

		private IEnumerator AddLuaObserverAfterStart(string luaExpression, LuaWatchFrequency frequency, LuaChangedDelegate luaChangedHandler)
		{
			int MaxFramesToWait = 10;
			int framesWaited = 0;
			while (!hasStarted && framesWaited < MaxFramesToWait)
			{
				framesWaited++;
				yield return null;
			}
			yield return null;
			luaWatchers.AddObserver(luaExpression, frequency, luaChangedHandler);
		}

		public void RemoveLuaObserver(string luaExpression, LuaWatchFrequency frequency, LuaChangedDelegate luaChangedHandler)
		{
			luaWatchers.RemoveObserver(luaExpression, frequency, luaChangedHandler);
		}

		public void RemoveAllObservers(LuaWatchFrequency frequency)
		{
			luaWatchers.RemoveAllObservers(frequency);
		}

		public void RemoveAllObservers()
		{
			luaWatchers.RemoveAllObservers();
		}

		private void Update()
		{
			if (Lua.WasInvoked)
			{
				luaWatchers.NotifyObservers(LuaWatchFrequency.EveryUpdate);
				Lua.WasInvoked = false;
			}
		}

		public void RegisterAssetBundle(AssetBundle bundle)
		{
			assetBundleManager.RegisterAssetBundle(bundle);
		}

		public void UnregisterAssetBundle(AssetBundle bundle)
		{
			assetBundleManager.UnregisterAssetBundle(bundle);
		}

		public UnityEngine.Object LoadAsset(string name)
		{
			return assetBundleManager.Load(name);
		}

		public UnityEngine.Object LoadAsset(string name, Type type)
		{
			return assetBundleManager.Load(name, type);
		}
	}
}
