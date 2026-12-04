using System;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public static class DialogueManager
	{
		private static DialogueSystemController instance;

		public static DialogueSystemController Instance => FindOrCreateInstance();

		public static bool HasInstance => instance != null;

		public static DatabaseManager DatabaseManager => Instance.DatabaseManager;

		public static DialogueDatabase MasterDatabase => Instance.MasterDatabase;

		public static IDialogueUI DialogueUI
		{
			get
			{
				return Instance.DialogueUI;
			}
			set
			{
				Instance.DialogueUI = value;
			}
		}

		public static DisplaySettings DisplaySettings => Instance.displaySettings;

		public static bool IsConversationActive => Instance.IsConversationActive;

		public static bool AllowSimultaneousConversations => Instance.allowSimultaneousConversations;

		public static IsDialogueEntryValidDelegate IsDialogueEntryValid
		{
			get
			{
				return Instance.IsDialogueEntryValid;
			}
			set
			{
				Instance.IsDialogueEntryValid = value;
			}
		}

		public static GetInputButtonDownDelegate GetInputButtonDown
		{
			get
			{
				return Instance.GetInputButtonDown;
			}
			set
			{
				Instance.GetInputButtonDown = value;
			}
		}

		public static Transform CurrentActor => Instance.CurrentActor;

		public static Transform CurrentConversant => Instance.CurrentConversant;

		public static ConversationState CurrentConversationState => Instance.CurrentConversationState;

		public static string LastConversationStarted => Instance.LastConversationStarted;

		public static int LastConversationID => Instance.LastConversationID;

		public static ConversationController ConversationController => Instance.ConversationController;

		public static ConversationModel ConversationModel => Instance.ConversationModel;

		public static ConversationView ConversationView => Instance.ConversationView;

		public static DialogueDebug.DebugLevel DebugLevel
		{
			get
			{
				return Instance.debugLevel;
			}
			set
			{
				Instance.debugLevel = value;
				DialogueDebug.Level = value;
			}
		}

		public static bool AllowLuaExceptions
		{
			get
			{
				return Instance.AllowLuaExceptions;
			}
			set
			{
				Instance.AllowLuaExceptions = value;
			}
		}

		public static void SetLanguage(string language)
		{
			Instance.SetLanguage(language);
		}

		public static void SetDialogueSystemInput(bool value)
		{
			Instance.SetDialogueSystemInput(value);
		}

		public static bool IsDialogueSystemInputDisabled()
		{
			return Instance.IsDialogueSystemInputDisabled();
		}

		public static void AddDatabase(DialogueDatabase database)
		{
			Instance.AddDatabase(database);
		}

		public static void RemoveDatabase(DialogueDatabase database)
		{
			Instance.RemoveDatabase(database);
		}

		public static void ResetDatabase(DatabaseResetOptions databaseResetOptions)
		{
			Instance.ResetDatabase(databaseResetOptions);
		}

		public static void PreloadMasterDatabase()
		{
			Instance.PreloadMasterDatabase();
		}

		public static void PreloadDialogueUI()
		{
			Instance.PreloadDialogueUI();
		}

		public static bool ConversationHasValidEntry(string title, Transform actor, Transform conversant)
		{
			return Instance.ConversationHasValidEntry(title, actor, conversant);
		}

		public static bool ConversationHasValidEntry(string title, Transform actor)
		{
			return Instance.ConversationHasValidEntry(title, actor, null);
		}

		public static bool ConversationHasValidEntry(string title)
		{
			return Instance.ConversationHasValidEntry(title, null, null);
		}

		public static void StartConversation(string title, Transform actor, Transform conversant, int initialDialogueEntryID)
		{
			Instance.StartConversation(title, actor, conversant, initialDialogueEntryID);
		}

		public static void StartConversation(string title, Transform actor, Transform conversant)
		{
			Instance.StartConversation(title, actor, conversant);
		}

		public static void StartConversation(string title, Transform actor)
		{
			Instance.StartConversation(title, actor);
		}

		public static void StartConversation(string title)
		{
			Instance.StartConversation(title, null, null);
		}

		public static void StopConversation()
		{
			Instance.StopConversation();
		}

		public static void UpdateResponses()
		{
			Instance.UpdateResponses();
		}

		public static void Bark(string conversationTitle, Transform speaker, Transform listener, BarkHistory barkHistory)
		{
			Instance.Bark(conversationTitle, speaker, listener, barkHistory);
		}

		public static void Bark(string conversationTitle, Transform speaker, Transform listener)
		{
			Instance.Bark(conversationTitle, speaker, listener);
		}

		public static void Bark(string conversationTitle, Transform speaker)
		{
			Instance.Bark(conversationTitle, speaker);
		}

		public static void Bark(string conversationTitle, Transform speaker, BarkHistory barkHistory)
		{
			Instance.Bark(conversationTitle, speaker, barkHistory);
		}

		public static void BarkString(string barkText, Transform speaker, Transform listener = null, string sequence = null)
		{
			Instance.BarkString(barkText, speaker, listener, sequence);
		}

		public static float GetBarkDuration(string barkText)
		{
			return Instance.GetBarkDuration(barkText);
		}

		public static void ShowAlert(string message, float duration)
		{
			Instance.ShowAlert(message, duration);
		}

		public static void ShowAlert(string message)
		{
			Instance.ShowAlert(message);
		}

		public static void CheckAlerts()
		{
			Instance.CheckAlerts();
		}

		public static string GetLocalizedText(string s)
		{
			return Instance.GetLocalizedText(s);
		}

		public static Sequencer PlaySequence(string sequence, Transform speaker, Transform listener, bool informParticipants, bool destroyWhenDone, string entrytag)
		{
			return Instance.PlaySequence(sequence, speaker, listener, informParticipants, destroyWhenDone, entrytag);
		}

		public static Sequencer PlaySequence(string sequence, Transform speaker, Transform listener, bool informParticipants, bool destroyWhenDone)
		{
			return Instance.PlaySequence(sequence, speaker, listener, informParticipants, destroyWhenDone);
		}

		public static Sequencer PlaySequence(string sequence, Transform speaker, Transform listener, bool informParticipants)
		{
			return Instance.PlaySequence(sequence, speaker, listener, informParticipants);
		}

		public static Sequencer PlaySequence(string sequence, Transform speaker, Transform listener)
		{
			return Instance.PlaySequence(sequence, speaker, listener);
		}

		public static Sequencer PlaySequence(string sequence)
		{
			return Instance.PlaySequence(sequence);
		}

		public static void StopSequence(Sequencer sequencer)
		{
			Instance.StopSequence(sequencer);
		}

		public static void Pause()
		{
			Instance.Pause();
		}

		public static void Unpause()
		{
			Instance.Unpause();
		}

		public static void UseDialogueUI(GameObject gameObject)
		{
			Instance.UseDialogueUI(gameObject);
		}

		public static void SetPortrait(string actorName, string portraitName)
		{
			Instance.SetPortrait(actorName, portraitName);
		}

		public static void AddLuaObserver(string luaExpression, LuaWatchFrequency frequency, LuaChangedDelegate luaChangedHandler)
		{
			Instance.AddLuaObserver(luaExpression, frequency, luaChangedHandler);
		}

		public static void RemoveLuaObserver(string luaExpression, LuaWatchFrequency frequency, LuaChangedDelegate luaChangedHandler)
		{
			Instance.RemoveLuaObserver(luaExpression, frequency, luaChangedHandler);
		}

		public static void RemoveAllObservers(LuaWatchFrequency frequency)
		{
			Instance.RemoveAllObservers(frequency);
		}

		public static void RemoveAllObservers()
		{
			Instance.RemoveAllObservers();
		}

		public static void RegisterAssetBundle(AssetBundle bundle)
		{
			Instance.RegisterAssetBundle(bundle);
		}

		public static void UnregisterAssetBundle(AssetBundle bundle)
		{
			Instance.UnregisterAssetBundle(bundle);
		}

		public static UnityEngine.Object LoadAsset(string name)
		{
			return Instance.LoadAsset(name);
		}

		public static UnityEngine.Object LoadAsset(string name, Type type)
		{
			return Instance.LoadAsset(name, type);
		}

		private static DialogueSystemController FindOrCreateInstance()
		{
			if (instance == null)
			{
				instance = UnityEngine.Object.FindObjectOfType(typeof(DialogueSystemController)) as DialogueSystemController;
				if (instance == null)
				{
					if (DialogueSystemController.applicationIsQuitting)
					{
						instance = null;
					}
					else
					{
						instance = new GameObject("Dialogue Manager").AddComponent<DialogueSystemController>();
					}
				}
			}
			return instance;
		}

		public static void SendUpdateTracker()
		{
			if (Instance != null)
			{
				Instance.BroadcastMessage("UpdateTracker", SendMessageOptions.DontRequireReceiver);
			}
		}
	}
}
