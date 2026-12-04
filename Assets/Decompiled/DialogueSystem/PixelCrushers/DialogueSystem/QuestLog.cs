using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public static class QuestLog
	{
		public class QuestWatchItem
		{
			private string questName;

			private int entryNumber;

			private LuaWatchFrequency frequency;

			private string luaExpression;

			private QuestChangedDelegate questChangedHandler;

			public QuestWatchItem(string questName, LuaWatchFrequency frequency, QuestChangedDelegate questChangedHandler)
			{
				this.questName = questName;
				entryNumber = 0;
				this.frequency = frequency;
				luaExpression = $"return Item[\"{DialogueLua.StringToTableIndex(questName)}\"].State";
				this.questChangedHandler = questChangedHandler;
				DialogueManager.AddLuaObserver(luaExpression, frequency, OnLuaChanged);
			}

			public QuestWatchItem(string questName, int entryNumber, LuaWatchFrequency frequency, QuestChangedDelegate questChangedHandler)
			{
				this.questName = questName;
				this.entryNumber = entryNumber;
				this.frequency = frequency;
				luaExpression = string.Format("return Item[\"{0}\"].Entry_{1}_State", new object[2]
				{
					DialogueLua.StringToTableIndex(questName),
					entryNumber
				});
				this.questChangedHandler = questChangedHandler;
				DialogueManager.AddLuaObserver(luaExpression, frequency, OnLuaChanged);
			}

			public bool Matches(string questName, LuaWatchFrequency frequency, QuestChangedDelegate questChangedHandler)
			{
				return string.Equals(questName, this.questName) && frequency == this.frequency && questChangedHandler == this.questChangedHandler;
			}

			public bool Matches(string questName, int entryNumber, LuaWatchFrequency frequency, QuestChangedDelegate questChangedHandler)
			{
				return string.Equals(questName, this.questName) && entryNumber == this.entryNumber && frequency == this.frequency && questChangedHandler == this.questChangedHandler;
			}

			public void StopObserving()
			{
				DialogueManager.RemoveLuaObserver(luaExpression, frequency, OnLuaChanged);
			}

			private void OnLuaChanged(LuaWatchItem luaWatchItem, Lua.Result newResult)
			{
				if (string.Equals(luaWatchItem.LuaExpression, luaExpression) && questChangedHandler != null)
				{
					questChangedHandler(questName, StringToState(newResult.AsString));
				}
			}
		}

		public delegate void QuestChangedDelegate(string questName, QuestState newState);

		public const string UnassignedStateString = "unassigned";

		public const string ActiveStateString = "active";

		public const string SuccessStateString = "success";

		public const string FailureStateString = "failure";

		public const string AbandonedStateString = "abandoned";

		public const string DoneStateString = "done";

		public static StringToQuestStateDelegate StringToState = DefaultStringToState;

		public static CurrentQuestStateDelegate CurrentQuestStateOverride = null;

		public static SetQuestStateDelegate SetQuestStateOverride = null;

		public static CurrentQuestEntryStateDelegate CurrentQuestEntryStateOverride = null;

		public static SetQuestEntryStateDelegate SetQuestEntryStateOverride = null;

		private static readonly List<QuestWatchItem> questWatchList = new List<QuestWatchItem>();

		public static void RegisterQuestLogFunctions()
		{
			Lua.RegisterFunction("CurrentQuestState", null, SymbolExtensions.GetMethodInfo(() => CurrentQuestState(string.Empty)));
			Lua.RegisterFunction("CurrentQuestEntryState", null, SymbolExtensions.GetMethodInfo(() => CurrentQuestEntryState(string.Empty, 0.0)));
			Lua.RegisterFunction("SetQuestState", null, SymbolExtensions.GetMethodInfo(() => SetQuestState(string.Empty, string.Empty)));
			Lua.RegisterFunction("SetQuestEntryState", null, SymbolExtensions.GetMethodInfo(() => SetQuestEntryState(string.Empty, 0.0, string.Empty)));
		}

		public static void AddQuest(string questName, string description, string successDescription, string failureDescription, QuestState state)
		{
			if (!string.IsNullOrEmpty(questName))
			{
				Lua.Run($"Item[\"{DialogueLua.StringToTableIndex(questName)}\"] = {{ Name = \"{DialogueLua.DoubleQuotesToSingle(questName)}\", Description = \"{DialogueLua.DoubleQuotesToSingle(description)}\", Success_Description = \"{DialogueLua.DoubleQuotesToSingle(successDescription)}\", Failure_Description = \"{DialogueLua.DoubleQuotesToSingle(failureDescription)}\", State = \"{StateToString(state)}\" }}", DialogueDebug.LogInfo);
			}
		}

		public static void AddQuest(string questName, string description, QuestState state)
		{
			if (!string.IsNullOrEmpty(questName))
			{
				Lua.Run($"Item[\"{DialogueLua.StringToTableIndex(questName)}\"] = {{ Name = \"{DialogueLua.DoubleQuotesToSingle(questName)}\", Description = \"{DialogueLua.DoubleQuotesToSingle(description)}\", State = \"{StateToString(state)}\" }}", DialogueDebug.LogInfo);
			}
		}

		public static void AddQuest(string questName, string description)
		{
			AddQuest(questName, description, QuestState.Unassigned);
		}

		public static void DeleteQuest(string questName)
		{
			if (!string.IsNullOrEmpty(questName))
			{
				Lua.Run($"Item[\"{DialogueLua.StringToTableIndex(questName)}\"] = nil", DialogueDebug.LogInfo);
			}
		}

		public static QuestState GetQuestState(string questName)
		{
			return StringToState(CurrentQuestState(questName));
		}

		public static string CurrentQuestState(string questName)
		{
			if (CurrentQuestStateOverride != null)
			{
				return CurrentQuestStateOverride(questName);
			}
			return DefaultCurrentQuestState(questName);
		}

		public static string DefaultCurrentQuestState(string questName)
		{
			return DialogueLua.GetQuestField(questName, "State").AsString;
		}

		public static void SetQuestState(string questName, QuestState state)
		{
			SetQuestState(questName, StateToString(state));
		}

		public static void SetQuestState(string questName, string state)
		{
			if (SetQuestStateOverride != null)
			{
				SetQuestStateOverride(questName, state);
			}
			else
			{
				DefaultSetQuestState(questName, state);
			}
		}

		public static void DefaultSetQuestState(string questName, string state)
		{
			if (DialogueLua.DoesTableElementExist("Quest", questName))
			{
				DialogueLua.SetQuestField(questName, "State", state);
				SendUpdateTracker();
				InformQuestStateChange(questName);
			}
			else if (DialogueDebug.LogWarnings)
			{
				Debug.LogWarning("Dialogue System: Quest '" + questName + "' doesn't exist. Can't set state to " + state);
			}
		}

		private static void SendUpdateTracker()
		{
			DialogueManager.SendUpdateTracker();
		}

		public static void InformQuestStateChange(string questName)
		{
			DialogueManager.Instance.BroadcastMessage("OnQuestStateChange", questName, SendMessageOptions.DontRequireReceiver);
		}

		public static void InformQuestEntryStateChange(string questName, int entryNumber)
		{
			DialogueManager.Instance.BroadcastMessage("OnQuestEntryStateChange", new QuestEntryArgs(questName, entryNumber), SendMessageOptions.DontRequireReceiver);
		}

		public static bool IsQuestUnassigned(string questName)
		{
			return GetQuestState(questName) == QuestState.Unassigned;
		}

		public static bool IsQuestActive(string questName)
		{
			return GetQuestState(questName) == QuestState.Active;
		}

		public static bool IsQuestSuccessful(string questName)
		{
			return GetQuestState(questName) == QuestState.Success;
		}

		public static bool IsQuestFailed(string questName)
		{
			return GetQuestState(questName) == QuestState.Failure;
		}

		public static bool IsQuestAbandoned(string questName)
		{
			return GetQuestState(questName) == QuestState.Abandoned;
		}

		public static bool IsQuestDone(string questName)
		{
			QuestState questState = GetQuestState(questName);
			return questState == QuestState.Success || questState == QuestState.Failure;
		}

		public static bool IsQuestInStateMask(string questName, QuestState stateMask)
		{
			QuestState questState = GetQuestState(questName);
			return (stateMask & questState) == questState;
		}

		public static void StartQuest(string questName)
		{
			SetQuestState(questName, QuestState.Active);
		}

		public static void CompleteQuest(string questName)
		{
			SetQuestState(questName, QuestState.Success);
		}

		public static void FailQuest(string questName)
		{
			SetQuestState(questName, QuestState.Failure);
		}

		public static void AbandonQuest(string questName)
		{
			SetQuestState(questName, QuestState.Abandoned);
		}

		public static QuestState DefaultStringToState(string s)
		{
			if (string.Equals(s, "active"))
			{
				return QuestState.Active;
			}
			if (string.Equals(s, "success") || string.Equals(s, "done"))
			{
				return QuestState.Success;
			}
			if (string.Equals(s, "failure"))
			{
				return QuestState.Failure;
			}
			if (string.Equals(s, "abandoned"))
			{
				return QuestState.Abandoned;
			}
			return QuestState.Unassigned;
		}

		public static string StateToString(QuestState state)
		{
			return state switch
			{
				QuestState.Unassigned => "unassigned", 
				QuestState.Active => "active", 
				QuestState.Success => "success", 
				QuestState.Failure => "failure", 
				QuestState.Abandoned => "abandoned", 
				_ => "unassigned", 
			};
		}

		public static string GetQuestTitle(string questName)
		{
			string asString = DialogueLua.GetLocalizedQuestField(questName, "Display Name").AsString;
			if (string.IsNullOrEmpty(asString))
			{
				asString = DialogueLua.GetLocalizedQuestField(questName, "Name").AsString;
			}
			return asString;
		}

		public static string GetQuestDescription(string questName)
		{
			return GetQuestState(questName) switch
			{
				QuestState.Success => GetQuestDescription(questName, QuestState.Success) ?? GetQuestDescription(questName, QuestState.Active), 
				QuestState.Failure => GetQuestDescription(questName, QuestState.Failure) ?? GetQuestDescription(questName, QuestState.Active), 
				_ => GetQuestDescription(questName, QuestState.Active), 
			};
		}

		public static string GetQuestDescription(string questName, QuestState state)
		{
			string defaultDescriptionFieldForState = GetDefaultDescriptionFieldForState(state);
			string asString = DialogueLua.GetLocalizedQuestField(questName, defaultDescriptionFieldForState).AsString;
			return (!string.Equals(asString, "nil") && !string.IsNullOrEmpty(asString)) ? asString : null;
		}

		private static string GetDefaultDescriptionFieldForState(QuestState state)
		{
			return state switch
			{
				QuestState.Success => "Success_Description", 
				QuestState.Failure => "Failure_Description", 
				_ => "Description", 
			};
		}

		public static void SetQuestDescription(string questName, QuestState state, string description)
		{
			DialogueLua.SetQuestField(questName, GetDefaultDescriptionFieldForState(state), description);
		}

		public static string GetQuestAbandonSequence(string questName)
		{
			return DialogueLua.GetLocalizedQuestField(questName, "Abandon Sequence").AsString;
		}

		public static void SetQuestAbandonSequence(string questName, string sequence)
		{
			DialogueLua.SetLocalizedQuestField(questName, "Abandon Sequence", sequence);
		}

		public static int GetQuestEntryCount(string questName)
		{
			return DialogueLua.GetQuestField(questName, "Entry_Count").AsInt;
		}

		public static void AddQuestEntry(string questName, string description)
		{
			int questEntryCount = GetQuestEntryCount(questName);
			questEntryCount++;
			DialogueLua.SetQuestField(questName, "Entry_Count", questEntryCount);
			string entryFieldName = GetEntryFieldName(questEntryCount);
			DialogueLua.SetQuestField(questName, entryFieldName, DialogueLua.DoubleQuotesToSingle(description));
			string entryStateFieldName = GetEntryStateFieldName(questEntryCount);
			DialogueLua.SetQuestField(questName, entryStateFieldName, "unassigned");
		}

		public static string GetQuestEntry(string questName, int entryNumber)
		{
			string entryFieldName = GetEntryFieldName(entryNumber);
			return DialogueLua.GetLocalizedQuestField(questName, entryFieldName).AsString;
		}

		public static void SetQuestEntry(string questName, int entryNumber, string description)
		{
			string entryFieldName = GetEntryFieldName(entryNumber);
			DialogueLua.SetLocalizedQuestField(questName, entryFieldName, DialogueLua.DoubleQuotesToSingle(description));
		}

		public static QuestState GetQuestEntryState(string questName, int entryNumber)
		{
			return StringToState(CurrentQuestEntryState(questName, entryNumber));
		}

		public static string CurrentQuestEntryState(string questName, double entryNumber)
		{
			if (CurrentQuestEntryStateOverride != null)
			{
				return CurrentQuestEntryStateOverride(questName, (int)entryNumber);
			}
			return DefaultCurrentQuestEntryState(questName, (int)entryNumber);
		}

		public static string DefaultCurrentQuestEntryState(string questName, int entryNumber)
		{
			return DialogueLua.GetQuestField(questName, GetEntryStateFieldName(entryNumber)).AsString;
		}

		public static void SetQuestEntryState(string questName, int entryNumber, QuestState state)
		{
			SetQuestEntryState(questName, entryNumber, StateToString(state));
		}

		public static void SetQuestEntryState(string questName, double entryNumber, string state)
		{
			if (SetQuestEntryStateOverride != null)
			{
				SetQuestEntryStateOverride(questName, (int)entryNumber, state);
			}
			else
			{
				DefaultSetQuestEntryState(questName, (int)entryNumber, state);
			}
		}

		public static void DefaultSetQuestEntryState(string questName, int entryNumber, string state)
		{
			if (DialogueLua.DoesTableElementExist("Quest", questName))
			{
				DialogueLua.SetQuestField(questName, GetEntryStateFieldName(entryNumber), state);
				InformQuestStateChange(questName);
				InformQuestEntryStateChange(questName, entryNumber);
				SendUpdateTracker();
			}
			else if (DialogueDebug.LogWarnings)
			{
				Debug.LogWarning("Dialogue System: Quest '" + questName + "' doesn't exist. Can't set entry " + entryNumber + " state to " + state);
			}
		}

		private static string GetEntryFieldName(int entryNumber)
		{
			return $"Entry_{entryNumber}";
		}

		private static string GetEntryStateFieldName(int entryNumber)
		{
			return $"Entry_{entryNumber}_State";
		}

		public static bool IsQuestTrackingAvailable(string questName)
		{
			return DialogueLua.GetQuestField(questName, "Trackable").AsBool;
		}

		public static void SetQuestTrackingAvailable(string questName, bool value)
		{
			DialogueLua.SetQuestField(questName, "Trackable", value);
			SendUpdateTracker();
		}

		public static bool IsQuestTrackingEnabled(string questName)
		{
			return IsQuestTrackingAvailable(questName) && DialogueLua.GetQuestField(questName, "Track").AsBool;
		}

		public static void SetQuestTracking(string questName, bool value)
		{
			if (value && !IsQuestTrackingAvailable(questName))
			{
				SetQuestTrackingAvailable(questName, value: true);
			}
			DialogueLua.SetQuestField(questName, "Track", value);
			SendUpdateTracker();
		}

		public static bool IsQuestAbandonable(string questName)
		{
			return DialogueLua.GetQuestField(questName, "Abandonable").AsBool;
		}

		public static string GetQuestGroup(string questName)
		{
			return DialogueLua.GetLocalizedQuestField(questName, "Group").AsString;
		}

		public static string[] GetAllGroups()
		{
			return GetAllGroups(QuestState.Active, sortByGroupName: true);
		}

		public static string[] GetAllGroups(QuestState flags)
		{
			return GetAllGroups(flags, sortByGroupName: true);
		}

		public static string[] GetAllGroups(QuestState flags, bool sortByGroupName)
		{
			List<string> list = new List<string>();
			LuaTableWrapper asTable = Lua.Run("return Item").AsTable;
			if (!asTable.IsValid)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Quest Log couldn't access Lua Item[] table. Has the Dialogue Manager loaded a database yet?", new object[1] { "Dialogue System" }));
				}
				return list.ToArray();
			}
			foreach (object value in asTable.Values)
			{
				if (!(value is LuaTableWrapper luaTableWrapper))
				{
					continue;
				}
				string questName = null;
				string item = null;
				bool flag = false;
				try
				{
					object obj = luaTableWrapper["Name"];
					questName = ((obj == null) ? string.Empty : obj.ToString());
					object obj2 = luaTableWrapper["Group"];
					item = ((obj2 == null) ? string.Empty : obj2.ToString());
					flag = false;
					object obj3 = luaTableWrapper["Is_Item"];
					if (obj3 != null)
					{
						flag = (((object)obj3.GetType() != typeof(bool)) ? Tools.StringToBool(obj3.ToString()) : ((bool)obj3));
					}
				}
				catch
				{
				}
				if (!flag && !list.Contains(item) && IsQuestInStateMask(questName, flags))
				{
					list.Add(item);
				}
			}
			if (sortByGroupName)
			{
				list.Sort();
			}
			return list.ToArray();
		}

		public static string[] GetAllQuests()
		{
			return GetAllQuests(QuestState.Active, sortByName: true, null);
		}

		public static string[] GetAllQuests(QuestState flags)
		{
			return GetAllQuests(flags, sortByName: true, null);
		}

		public static string[] GetAllQuests(QuestState flags, bool sortByName)
		{
			return GetAllQuests(flags, sortByName, null);
		}

		public static string[] GetAllQuests(QuestState flags, bool sortByName, string group)
		{
			List<string> list = new List<string>();
			LuaTableWrapper asTable = Lua.Run("return Item").AsTable;
			if (!asTable.IsValid)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Quest Log couldn't access Lua Item[] table. Has the Dialogue Manager loaded a database yet?", new object[1] { "Dialogue System" }));
				}
				return list.ToArray();
			}
			bool flag = group != null;
			foreach (object value in asTable.Values)
			{
				if (!(value is LuaTableWrapper luaTableWrapper))
				{
					continue;
				}
				string text = null;
				string b = null;
				bool flag2 = false;
				try
				{
					object obj = luaTableWrapper["Name"];
					text = ((obj == null) ? string.Empty : obj.ToString());
					if (flag)
					{
						object obj2 = luaTableWrapper["Group"];
						b = ((obj2 == null) ? string.Empty : obj2.ToString());
					}
					flag2 = false;
					object obj3 = luaTableWrapper["Is_Item"];
					if (obj3 != null)
					{
						flag2 = (((object)obj3.GetType() != typeof(bool)) ? Tools.StringToBool(obj3.ToString()) : ((bool)obj3));
					}
				}
				catch
				{
				}
				if (flag2)
				{
					continue;
				}
				if (string.IsNullOrEmpty(text))
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: A quest name (item name in Item[] table) is null or empty", new object[1] { "Dialogue System" }));
					}
				}
				else if ((!flag || string.Equals(group, b)) && IsQuestInStateMask(text, flags))
				{
					list.Add(text);
				}
			}
			if (sortByName)
			{
				list.Sort();
			}
			return list.ToArray();
		}

		public static QuestGroupRecord[] GetAllGroupsAndQuests(QuestState flags, bool sort = true)
		{
			List<QuestGroupRecord> list = new List<QuestGroupRecord>();
			LuaTableWrapper asTable = Lua.Run("return Item").AsTable;
			if (!asTable.IsValid)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Quest Log couldn't access Lua Item[] table. Has the Dialogue Manager loaded a database yet?", new object[1] { "Dialogue System" }));
				}
				return list.ToArray();
			}
			foreach (object value in asTable.Values)
			{
				if (!(value is LuaTableWrapper luaTableWrapper))
				{
					continue;
				}
				string text = null;
				string groupName = null;
				bool flag = false;
				try
				{
					object obj = luaTableWrapper["Name"];
					text = ((obj == null) ? string.Empty : obj.ToString());
					object obj2 = luaTableWrapper["Group"];
					groupName = ((obj2 == null) ? string.Empty : obj2.ToString());
					flag = false;
					object obj3 = luaTableWrapper["Is_Item"];
					if (obj3 != null)
					{
						flag = (((object)obj3.GetType() != typeof(bool)) ? Tools.StringToBool(obj3.ToString()) : ((bool)obj3));
					}
				}
				catch
				{
				}
				if (flag)
				{
					continue;
				}
				if (string.IsNullOrEmpty(text))
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: A quest name (item name in Item[] table) is null or empty", new object[1] { "Dialogue System" }));
					}
				}
				else if (IsQuestInStateMask(text, flags))
				{
					list.Add(new QuestGroupRecord(groupName, text));
				}
			}
			if (sort)
			{
				list.Sort();
			}
			return list.ToArray();
		}

		public static void AddQuestStateObserver(string questName, LuaWatchFrequency frequency, QuestChangedDelegate questChangedHandler)
		{
			questWatchList.Add(new QuestWatchItem(questName, frequency, questChangedHandler));
		}

		public static void AddQuestStateObserver(string questName, int entryNumber, LuaWatchFrequency frequency, QuestChangedDelegate questChangedHandler)
		{
			questWatchList.Add(new QuestWatchItem(questName, entryNumber, frequency, questChangedHandler));
		}

		public static void RemoveQuestStateObserver(string questName, LuaWatchFrequency frequency, QuestChangedDelegate questChangedHandler)
		{
			foreach (QuestWatchItem questWatch in questWatchList)
			{
				if (questWatch.Matches(questName, frequency, questChangedHandler))
				{
					questWatch.StopObserving();
				}
			}
			questWatchList.RemoveAll((QuestWatchItem questWatchItem) => questWatchItem.Matches(questName, frequency, questChangedHandler));
		}

		public static void RemoveQuestStateObserver(string questName, int entryNumber, LuaWatchFrequency frequency, QuestChangedDelegate questChangedHandler)
		{
			foreach (QuestWatchItem questWatch in questWatchList)
			{
				if (questWatch.Matches(questName, entryNumber, frequency, questChangedHandler))
				{
					questWatch.StopObserving();
				}
			}
			questWatchList.RemoveAll((QuestWatchItem questWatchItem) => questWatchItem.Matches(questName, entryNumber, frequency, questChangedHandler));
		}

		public static void RemoveAllQuestStateObservers()
		{
			foreach (QuestWatchItem questWatch in questWatchList)
			{
				questWatch.StopObserving();
			}
			questWatchList.Clear();
		}
	}
}
