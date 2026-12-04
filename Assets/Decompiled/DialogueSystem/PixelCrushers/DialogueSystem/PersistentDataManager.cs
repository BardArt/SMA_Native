using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Language.Lua;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public static class PersistentDataManager
	{
		public enum RecordPersistentDataOn
		{
			AllGameObjects,
			OnlyRegisteredGameObjects,
			NoGameObjects
		}

		public class AsyncSaveOperation
		{
			public bool isDone;

			public string content = string.Empty;
		}

		public static bool includeActorData = true;

		public static bool includeAllItemData = false;

		public static bool includeLocationData = false;

		public static bool includeAllConversationFields = false;

		public static bool includeSimStatus = false;

		public static string saveConversationSimStatusWithField = string.Empty;

		public static string saveDialogueEntrySimStatusWithField = string.Empty;

		public static bool includeRelationshipAndStatusData = true;

		public static GetCustomSaveDataDelegate GetCustomSaveData = null;

		public static RecordPersistentDataOn recordPersistentDataOn = RecordPersistentDataOn.AllGameObjects;

		private static HashSet<GameObject> listeners = new HashSet<GameObject>();

		private static Regex matchValidVarName = new Regex("^[a-zA-Z_][a-zA-Z0-9_]*$");

		public static int asyncGameObjectBatchSize = 1000;

		public static int asyncDialogueEntryBatchSize = 100;

		public static void RegisterPersistentData(GameObject go)
		{
			if (!(go == null) && Application.isPlaying)
			{
				listeners.Add(go);
			}
		}

		public static void UnregisterPersistentData(GameObject go)
		{
			if (Application.isPlaying)
			{
				listeners.Remove(go);
			}
		}

		public static void Reset(DatabaseResetOptions databaseResetOptions)
		{
			DialogueManager.ResetDatabase(databaseResetOptions);
		}

		public static void Reset()
		{
			Reset(DatabaseResetOptions.KeepAllLoaded);
		}

		public static void Record()
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Recording persistent data to Lua environment.", new object[1] { "Dialogue System" }));
			}
			SendPersistentDataMessage("OnRecordPersistentData");
		}

		public static void Apply()
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Applying persistent data from Lua environment.", new object[1] { "Dialogue System" }));
			}
			SendPersistentDataMessage("OnApplyPersistentData");
		}

		private static void SendPersistentDataMessage(string message)
		{
			switch (recordPersistentDataOn)
			{
			case RecordPersistentDataOn.AllGameObjects:
				Tools.SendMessageToEveryone(message);
				break;
			case RecordPersistentDataOn.OnlyRegisteredGameObjects:
			{
				foreach (GameObject listener in listeners)
				{
					if (listener != null)
					{
						listener.SendMessage(message, SendMessageOptions.DontRequireReceiver);
					}
				}
				break;
			}
			}
		}

		public static void LevelWillBeUnloaded()
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Broadcasting that level will be unloaded.", new object[1] { "Dialogue System" }));
			}
			SendPersistentDataMessage("OnLevelWillBeUnloaded");
		}

		public static void ApplySaveData(string saveData, DatabaseResetOptions databaseResetOptions = DatabaseResetOptions.KeepAllLoaded)
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Resetting Lua environment.", new object[1] { "Dialogue System" }));
			}
			DialogueManager.ResetDatabase(databaseResetOptions);
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Updating Lua environment with saved data.", new object[1] { "Dialogue System" }));
			}
			Lua.Run(saveData, DialogueDebug.LogInfo);
			ExpandCompressedSimStatusData();
			RefreshRelationshipAndStatusTablesFromLua();
			Apply();
		}

		public static string GetSaveData()
		{
			Record();
			StringBuilder stringBuilder = new StringBuilder();
			AppendDialogueSystemData(stringBuilder);
			string text = stringBuilder.ToString();
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Saved data: {1}", new object[2] { "Dialogue System", text }));
			}
			return text;
		}

		public static void AppendDialogueSystemData(StringBuilder sb)
		{
			if (sb != null)
			{
				AppendVariableData(sb);
				AppendItemData(sb);
				AppendLocationData(sb);
				if (includeActorData)
				{
					AppendActorData(sb);
				}
				AppendConversationData(sb);
				if (includeRelationshipAndStatusData)
				{
					AppendRelationshipAndStatusTables(sb);
				}
				if (GetCustomSaveData != null)
				{
					sb.Append(GetCustomSaveData());
				}
			}
		}

		public static void AppendVariableData(StringBuilder sb)
		{
			try
			{
				LuaTableWrapper asTable = Lua.Run("return Variable").AsTable;
				if (asTable == null)
				{
					if (DialogueDebug.LogErrors)
					{
						Debug.LogError(string.Format("{0}: Persistent Data Manager couldn't access Lua Variable[] table", new object[1] { "Dialogue System" }));
					}
					return;
				}
				sb.Append("Variable={");
				bool flag = true;
				foreach (string key in asTable.Keys)
				{
					if (!flag)
					{
						sb.Append(", ");
					}
					flag = false;
					object o = asTable[key.ToString()];
					sb.AppendFormat("{0}={1}", new object[2]
					{
						GetFieldKeyString(key),
						GetFieldValueString(o)
					});
				}
				sb.Append("}; ");
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("{0}: GetSaveData() failed to get variable data: {1}", new object[2] { "Dialogue System", ex.Message }));
			}
		}

		public static void AppendItemData(StringBuilder sb)
		{
			try
			{
				LuaTableWrapper asTable = Lua.Run("return Item").AsTable;
				if (asTable == null)
				{
					if (DialogueDebug.LogErrors)
					{
						Debug.LogError(string.Format("{0}: Persistent Data Manager couldn't access Lua Item[] table", new object[1] { "Dialogue System" }));
					}
					return;
				}
				string title;
				foreach (string key in asTable.Keys)
				{
					title = key;
					LuaTableWrapper luaTableWrapper = asTable[title.ToString()] as LuaTableWrapper;
					bool flag = !includeAllItemData && DialogueManager.MasterDatabase.items.Find((Item i) => string.Equals(DialogueLua.StringToTableIndex(i.Name), title)) != null;
					if (luaTableWrapper == null)
					{
						continue;
					}
					if (flag)
					{
						foreach (string key2 in luaTableWrapper.Keys)
						{
							string text = key2.ToString();
							if (text.EndsWith("State"))
							{
								sb.AppendFormat("Item[\"{0}\"].{1}=\"{2}\"; ", new object[3]
								{
									DialogueLua.StringToTableIndex(title),
									text,
									luaTableWrapper[text]
								});
							}
							else if (string.Equals(text, "Track"))
							{
								sb.AppendFormat("Item[\"{0}\"].Track={1}; ", new object[2]
								{
									DialogueLua.StringToTableIndex(title),
									luaTableWrapper[text].ToString().ToLower()
								});
							}
						}
					}
					else
					{
						sb.AppendFormat("Item[\"{0}\"]=", new object[1] { DialogueLua.StringToTableIndex(title) });
						AppendFields(sb, luaTableWrapper);
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("{0}: GetSaveData() failed to get item data: {1}", new object[2] { "Dialogue System", ex.Message }));
			}
		}

		private static void AppendFields(StringBuilder sb, LuaTableWrapper fields)
		{
			sb.Append("{");
			try
			{
				if (fields == null)
				{
					return;
				}
				foreach (string key in fields.Keys)
				{
					object o = fields[key.ToString()];
					sb.AppendFormat("{0}={1}, ", new object[2]
					{
						GetFieldKeyString(key),
						GetFieldValueString(o)
					});
				}
			}
			finally
			{
				sb.Append("}; ");
			}
		}

		private static string GetFieldKeyString(string key)
		{
			key = DialogueLua.StringToTableIndex(key);
			return (!matchValidVarName.IsMatch(key)) ? ("[\"" + key + "\"]") : key;
		}

		private static string GetFieldValueString(object o)
		{
			if (o == null)
			{
				return "nil";
			}
			Type type = o.GetType();
			if ((object)type == typeof(string))
			{
				return string.Format("\"{0}\"", new object[1] { DialogueLua.DoubleQuotesToSingle(o.ToString().Replace("\n", "\\n")) });
			}
			if ((object)type == typeof(bool))
			{
				return o.ToString().ToLower();
			}
			return o.ToString();
		}

		public static void AppendLocationData(StringBuilder sb)
		{
			if (!includeLocationData)
			{
				return;
			}
			try
			{
				LuaTableWrapper asTable = Lua.Run("return Location").AsTable;
				if (asTable == null)
				{
					if (DialogueDebug.LogErrors)
					{
						Debug.LogError(string.Format("{0}: Persistent Data Manager couldn't access Lua Location[] table", new object[1] { "Dialogue System" }));
					}
					return;
				}
				sb.Append("Location={");
				bool flag = true;
				foreach (string key in asTable.Keys)
				{
					LuaTableWrapper fields = asTable[key.ToString()] as LuaTableWrapper;
					if (!flag)
					{
						sb.Append(", ");
					}
					flag = false;
					sb.Append(GetFieldKeyString(key));
					sb.Append("={");
					try
					{
						AppendAssetFieldData(sb, fields);
					}
					finally
					{
						sb.Append("}");
					}
				}
				sb.Append("}; ");
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("{0}: GetSaveData() failed to get location data: {1}", new object[2] { "Dialogue System", ex.Message }));
			}
		}

		public static void AppendActorData(StringBuilder sb)
		{
			try
			{
				LuaTableWrapper asTable = Lua.Run("return Actor").AsTable;
				if (asTable == null)
				{
					if (DialogueDebug.LogErrors)
					{
						Debug.LogError(string.Format("{0}: Persistent Data Manager couldn't access Lua Actor[] table", new object[1] { "Dialogue System" }));
					}
					return;
				}
				sb.Append("Actor={");
				bool flag = true;
				foreach (string key in asTable.Keys)
				{
					LuaTableWrapper fields = asTable[key.ToString()] as LuaTableWrapper;
					if (!flag)
					{
						sb.Append(", ");
					}
					flag = false;
					sb.Append(GetFieldKeyString(key));
					sb.Append("={");
					try
					{
						AppendAssetFieldData(sb, fields);
					}
					finally
					{
						sb.Append("}");
					}
				}
				sb.Append("}; ");
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("{0}: GetSaveData() failed to get actor data: {1}", new object[2] { "Dialogue System", ex.Message }));
			}
		}

		private static void AppendAssetFieldData(StringBuilder sb, LuaTableWrapper fields)
		{
			if (fields == null)
			{
				return;
			}
			bool flag = true;
			foreach (string key in fields.Keys)
			{
				if (!flag)
				{
					sb.Append(", ");
				}
				flag = false;
				object o = fields[key.ToString()];
				sb.AppendFormat("{0}={1}", new object[2]
				{
					GetFieldKeyString(key),
					GetFieldValueString(o)
				});
			}
		}

		public static void AppendConversationData(StringBuilder sb)
		{
			if (includeAllConversationFields || DialogueManager.Instance.persistentDataSettings.includeAllConversationFields)
			{
				AppendAllConversationFields(sb);
			}
			if (!includeSimStatus || !DialogueManager.Instance.includeSimStatus)
			{
				return;
			}
			try
			{
				bool flag = string.IsNullOrEmpty(saveConversationSimStatusWithField);
				bool flag2 = string.IsNullOrEmpty(saveDialogueEntrySimStatusWithField);
				foreach (Conversation conversation in DialogueManager.MasterDatabase.conversations)
				{
					if (flag)
					{
						sb.AppendFormat("Conversation[{0}].SimX=\"", conversation.id);
					}
					else
					{
						sb.AppendFormat("Variable[\"Conversation_SimX_{0}\"]=\"", DialogueLua.StringToTableIndex(conversation.LookupValue(saveConversationSimStatusWithField)));
					}
					LuaTableWrapper asTable = Lua.Run("return Conversation[" + conversation.id + "]").AsTable;
					LuaTable luaTable = asTable.luaTable.GetValue("Dialog") as LuaTable;
					bool flag3 = true;
					for (int i = 0; i < conversation.dialogueEntries.Count; i++)
					{
						DialogueEntry dialogueEntry = conversation.dialogueEntries[i];
						int id = dialogueEntry.id;
						if (luaTable.GetValue(id) is LuaTable luaTable2)
						{
							if (!flag3)
							{
								sb.Append(";");
							}
							flag3 = false;
							sb.Append((!flag2) ? Field.LookupValue(dialogueEntry.fields, saveDialogueEntrySimStatusWithField) : id.ToString());
							sb.Append(";");
							string simStatus = luaTable2.GetValue("SimStatus").ToString();
							sb.Append(SimStatusToChar(simStatus));
						}
					}
					sb.Append("\"; ");
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("{0}: GetSaveData() failed to get conversation data: {1}", new object[2] { "Dialogue System", ex.Message }));
			}
		}

		private static void AppendAllConversationFields(StringBuilder sb)
		{
			try
			{
				LuaTableWrapper asTable = Lua.Run("return Conversation").AsTable;
				if (asTable == null)
				{
					if (DialogueDebug.LogErrors)
					{
						Debug.LogError(string.Format("{0}: Persistent Data Manager couldn't access Lua Conversation[] table", new object[1] { "Dialogue System" }));
					}
					return;
				}
				foreach (string key in asTable.Keys)
				{
					LuaTableWrapper asTable2 = Lua.Run("return Conversation[" + key + "]").AsTable;
					if (asTable2 == null)
					{
						continue;
					}
					sb.Append("Conversation[" + key + "]={");
					try
					{
						bool flag = true;
						foreach (string key2 in asTable2.Keys)
						{
							if (!string.Equals(key2, "Dialog"))
							{
								if (!flag)
								{
									sb.Append(", ");
								}
								flag = false;
								object o = asTable2[key2.ToString()];
								sb.AppendFormat("{0}={1}", new object[2]
								{
									GetFieldKeyString(key2),
									GetFieldValueString(o)
								});
							}
						}
					}
					finally
					{
						sb.Append("}; ");
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("{0}: GetSaveData() failed to get conversation data: {1}", new object[2] { "Dialogue System", ex.Message }));
			}
		}

		private static void ExpandCompressedSimStatusData()
		{
			if (!includeSimStatus || !DialogueManager.Instance.includeSimStatus)
			{
				return;
			}
			try
			{
				bool flag = string.IsNullOrEmpty(saveConversationSimStatusWithField);
				bool flag2 = string.IsNullOrEmpty(saveDialogueEntrySimStatusWithField);
				Dictionary<string, DialogueEntry> dictionary = new Dictionary<string, DialogueEntry>();
				foreach (Conversation conversation in DialogueManager.MasterDatabase.conversations)
				{
					if (!flag2)
					{
						dictionary.Clear();
						for (int i = 0; i < conversation.dialogueEntries.Count; i++)
						{
							DialogueEntry dialogueEntry = conversation.dialogueEntries[i];
							string key = Field.LookupValue(dialogueEntry.fields, saveDialogueEntrySimStatusWithField);
							if (!dictionary.ContainsKey(key))
							{
								dictionary.Add(key, dialogueEntry);
							}
						}
					}
					StringBuilder stringBuilder = new StringBuilder();
					string asString;
					if (flag)
					{
						asString = Lua.Run("return Conversation[" + conversation.id + "].SimX").AsString;
					}
					else
					{
						string text = DialogueLua.StringToTableIndex(conversation.LookupValue(saveConversationSimStatusWithField));
						if (string.IsNullOrEmpty(text))
						{
							text = conversation.id.ToString();
						}
						asString = Lua.Run("return Variable[\"Conversation_SimX_" + text + "\"]").AsString;
					}
					if (!string.IsNullOrEmpty(asString) && !string.Equals(asString, "nil"))
					{
						string value = ((!flag) ? ("Variable[\"Conversation_SimX_" + DialogueLua.StringToTableIndex(conversation.LookupValue(saveConversationSimStatusWithField)) + "\"]=nil;") : ("Conversation[" + conversation.id + "].SimX=nil;"));
						stringBuilder.Append("Conversation[");
						stringBuilder.Append(conversation.id);
						stringBuilder.Append("].Dialog={}; ");
						string[] array = asString.Split(new char[1] { ';' });
						int num = array.Length / 2;
						for (int j = 0; j < num; j++)
						{
							string text2 = array[2 * j];
							string value2 = ((!flag2) ? ((!dictionary.ContainsKey(text2)) ? "-1" : dictionary[text2].id.ToString()) : text2);
							string value3 = CharToSimStatus(array[2 * j + 1][0]);
							stringBuilder.Append("Conversation[");
							stringBuilder.Append(conversation.id);
							stringBuilder.Append("].Dialog[");
							stringBuilder.Append(value2);
							stringBuilder.Append("]={SimStatus='");
							stringBuilder.Append(value3);
							stringBuilder.Append("'}; ");
						}
						stringBuilder.Append(value);
						Lua.Run(stringBuilder.ToString());
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("{0}: ApplySaveData() failed to re-expand compressed SimStatus data: {1}", new object[2] { "Dialogue System", ex.Message }));
			}
		}

		private static char SimStatusToChar(string simStatus)
		{
			return simStatus switch
			{
				"Untouched" => 'u', 
				"WasDisplayed" => 'd', 
				"WasOffered" => 'o', 
				_ => 'X', 
			};
		}

		private static string CharToSimStatus(char c)
		{
			return c switch
			{
				'u' => "Untouched", 
				'd' => "WasDisplayed", 
				'o' => "WasOffered", 
				_ => "ERROR", 
			};
		}

		public static void AppendRelationshipAndStatusTables(StringBuilder sb)
		{
			try
			{
				sb.Append(DialogueLua.GetStatusTableAsLua());
				sb.Append(DialogueLua.GetRelationshipTableAsLua());
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("{0}: GetSaveData() failed to get relationship and status data: {1}", new object[2] { "Dialogue System", ex.Message }));
			}
		}

		public static void RefreshRelationshipAndStatusTablesFromLua()
		{
			DialogueLua.RefreshStatusTableFromLua();
			DialogueLua.RefreshRelationshipTableFromLua();
		}

		public static AsyncSaveOperation GetSaveDataAsync()
		{
			AsyncSaveOperation asyncSaveOperation = new AsyncSaveOperation();
			DialogueManager.Instance.StartCoroutine(GetSaveDataAsyncCoroutine(asyncSaveOperation));
			return asyncSaveOperation;
		}

		private static IEnumerator GetSaveDataAsyncCoroutine(AsyncSaveOperation asyncOp)
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Saving data asynchronously...", new object[2] { "Dialogue System", asyncGameObjectBatchSize }));
			}
			switch (recordPersistentDataOn)
			{
			case RecordPersistentDataOn.AllGameObjects:
				yield return DialogueManager.Instance.StartCoroutine(Tools.SendMessageToEveryoneAsync("OnRecordPersistentData", asyncGameObjectBatchSize));
				break;
			case RecordPersistentDataOn.OnlyRegisteredGameObjects:
			{
				int count = 0;
				foreach (GameObject go in listeners)
				{
					if (go != null)
					{
						go.SendMessage("OnRecordPersistentData", SendMessageOptions.DontRequireReceiver);
						count++;
						if (count > asyncGameObjectBatchSize)
						{
							count = 0;
							yield return null;
						}
					}
				}
				break;
			}
			}
			StringBuilder sb = new StringBuilder();
			AppendVariableData(sb);
			yield return null;
			AppendItemData(sb);
			yield return null;
			AppendLocationData(sb);
			yield return null;
			if (includeActorData)
			{
				AppendActorData(sb);
			}
			yield return null;
			yield return DialogueManager.Instance.StartCoroutine(AppendConversationDataAsync(sb));
			yield return null;
			if (includeRelationshipAndStatusData)
			{
				AppendRelationshipAndStatusTables(sb);
			}
			if (GetCustomSaveData != null)
			{
				sb.Append(GetCustomSaveData());
			}
			string saveData = sb.ToString();
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Saved data asynchronously: {1}", new object[2] { "Dialogue System", saveData }));
			}
			asyncOp.content = saveData;
			asyncOp.isDone = true;
		}

		public static void RecordAsync()
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Recording persistent data to Lua environment in batches of {1} GameObjects.", new object[2] { "Dialogue System", asyncGameObjectBatchSize }));
			}
			DialogueManager.Instance.StartCoroutine(Tools.SendMessageToEveryoneAsync("OnRecordPersistentData", asyncGameObjectBatchSize));
		}

		private static IEnumerator AppendConversationDataAsync(StringBuilder sb)
		{
			if (includeAllConversationFields || DialogueManager.Instance.persistentDataSettings.includeAllConversationFields)
			{
				AppendAllConversationFields(sb);
			}
			if (!includeSimStatus || !DialogueManager.Instance.includeSimStatus)
			{
				yield break;
			}
			int count = 0;
			bool useConversationID = string.IsNullOrEmpty(saveConversationSimStatusWithField);
			bool useEntryID = string.IsNullOrEmpty(saveDialogueEntrySimStatusWithField);
			foreach (Conversation conversation in DialogueManager.MasterDatabase.conversations)
			{
				if (useConversationID)
				{
					sb.AppendFormat("Conversation[{0}].SimX=\"", conversation.id);
				}
				else
				{
					sb.AppendFormat("Variable[\"Conversation_SimX_{0}\"]=\"", DialogueLua.StringToTableIndex(conversation.LookupValue(saveConversationSimStatusWithField)));
				}
				LuaTableWrapper conversationTable = Lua.Run("return Conversation[" + conversation.id + "]").AsTable;
				LuaTable dialogTable = conversationTable.luaTable.GetValue("Dialog") as LuaTable;
				bool first = true;
				for (int i = 0; i < conversation.dialogueEntries.Count; i++)
				{
					try
					{
						DialogueEntry entry = conversation.dialogueEntries[i];
						int entryID = entry.id;
						if (dialogTable.GetValue(entryID) is LuaTable dialogFields)
						{
							if (!first)
							{
								sb.Append(";");
							}
							first = false;
							sb.Append((!useEntryID) ? Field.LookupValue(entry.fields, saveDialogueEntrySimStatusWithField) : entryID.ToString());
							sb.Append(";");
							string simStatus = dialogFields.GetValue("SimStatus").ToString();
							sb.Append(SimStatusToChar(simStatus));
						}
					}
					catch (Exception ex)
					{
						Debug.LogError(string.Format("{0}: GetSaveData() failed to get conversation data: {1}", new object[2] { "Dialogue System", ex.Message }));
					}
					count++;
					if (count >= asyncDialogueEntryBatchSize)
					{
						count = 0;
						yield return null;
					}
				}
				sb.Append("\"; ");
			}
		}
	}
}
