using System;
using System.Collections.Generic;
using System.Text;
using Language.Lua;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public static class DialogueLua
	{
		public static bool includeSimStatus;

		private static Dictionary<string, string> statusTable;

		private static Dictionary<string, float> relationshipTable;

		static DialogueLua()
		{
			includeSimStatus = true;
			statusTable = new Dictionary<string, string>();
			relationshipTable = new Dictionary<string, float>();
			RegisterChatMapperFunctions();
			RegisterDialogueSystemFunctions();
			InitializeChatMapperVariables();
		}

		public static void InitializeChatMapperVariables()
		{
			Lua.Run("Actor = {}; Item = {}; Quest = Item; Location = {}; Conversation = {}; Variable = {}; Variable[\"Alert\"] = \"\"", DialogueDebug.LogInfo);
		}

		public static void AddChatMapperVariables(DialogueDatabase database, List<DialogueDatabase> loadedDatabases)
		{
			if (database != null)
			{
				AddToTable("Actor", database.actors, loadedDatabases);
				AddToTable("Item", database.items, loadedDatabases);
				AddToTable("Location", database.locations, loadedDatabases);
				AddToVariableTable(database.variables, loadedDatabases);
				AddToConversationTable(database.conversations, loadedDatabases);
				if (!string.IsNullOrEmpty(database.globalUserScript))
				{
					Lua.Run(database.globalUserScript, DialogueDebug.LogInfo);
				}
			}
		}

		public static void RemoveChatMapperVariables(DialogueDatabase database, List<DialogueDatabase> loadedDatabases)
		{
			if (database != null)
			{
				RemoveFromTable("Actor", database.actors, loadedDatabases);
				RemoveFromTable("Item", database.items, loadedDatabases);
				RemoveFromTable("Location", database.locations, loadedDatabases);
				RemoveFromTable("Variable", database.variables, loadedDatabases);
				RemoveFromTable("Conversation", database.conversations, loadedDatabases);
			}
		}

		public static void SetParticipants(string actorName, string conversantName, string actorIndex = null, string conversantIndex = null)
		{
			SetVariable("Actor", actorName);
			SetVariable("Conversant", conversantName);
			SetVariable("ActorIndex", StringToTableIndex((!string.IsNullOrEmpty(actorIndex)) ? actorIndex : actorName));
			SetVariable("ConversantIndex", StringToTableIndex((!string.IsNullOrEmpty(conversantIndex)) ? conversantIndex : actorName));
		}

		public static void MarkDialogueEntryUntouched(DialogueEntry dialogueEntry)
		{
			MarkDialogueEntry(dialogueEntry, "Untouched");
		}

		public static void MarkDialogueEntryDisplayed(DialogueEntry dialogueEntry)
		{
			MarkDialogueEntry(dialogueEntry, "WasDisplayed");
		}

		public static void MarkDialogueEntryOffered(DialogueEntry dialogueEntry)
		{
			if (!includeSimStatus || dialogueEntry == null)
			{
				return;
			}
			try
			{
				string asString = Lua.Run(string.Format("return Conversation[{0}].Dialog[{1}].SimStatus", new object[2] { dialogueEntry.conversationID, dialogueEntry.id })).AsString;
				if (!string.Equals(asString, "WasDisplayed"))
				{
					MarkDialogueEntry(dialogueEntry, "WasOffered");
				}
			}
			catch (Exception)
			{
				if (DialogueDebug.LogErrors)
				{
					Debug.LogError(string.Format("{0}: The Lua exception above indicates a dialogue database inconsistency. Is an invalid conversation ID recorded in a dialogue entry? Is the database loaded?", new object[1] { "Dialogue System" }));
				}
			}
		}

		public static void MarkDialogueEntry(DialogueEntry dialogueEntry, string status)
		{
			if (includeSimStatus && dialogueEntry != null)
			{
				bool flag = false;
				try
				{
					Lua.Run(string.Format("Conversation[{0}].Dialog[{1}].SimStatus = \"{2}\"", new object[3] { dialogueEntry.conversationID, dialogueEntry.id, status }), debug: false, allowExceptions: true);
				}
				catch (Exception)
				{
					flag = true;
				}
				if (flag && DialogueDebug.LogErrors)
				{
					Debug.LogError(string.Format("{0}: The Lua exception above indicates a dialogue database inconsistency. Is an invalid conversation ID recorded in a dialogue entry? Is the database loaded?", new object[1] { "Dialogue System" }));
				}
			}
		}

		private static void AddToTable<T>(string arrayName, List<T> assets, List<DialogueDatabase> loadedDatabases) where T : Asset
		{
			for (int i = 0; i < assets.Count; i++)
			{
				T val = assets[i];
				if (!DialogueDatabase.Contains(loadedDatabases, val))
				{
					SetFields(string.Format("{0}[\"{1}\"]", new object[2]
					{
						arrayName,
						StringToTableIndex(val.Name)
					}), val.fields);
				}
			}
		}

		private static void AddToVariableTable(List<Variable> variables, List<DialogueDatabase> loadedDatabases)
		{
			for (int i = 0; i < variables.Count; i++)
			{
				Variable variable = variables[i];
				if (!DialogueDatabase.Contains(loadedDatabases, variable))
				{
					Lua.Run(string.Format("Variable[\"{0}\"] = {1}", new object[2]
					{
						StringToTableIndex(variable.Name),
						ValueAsString(variable.Type, variable.InitialValue)
					}), DialogueDebug.LogInfo);
				}
			}
		}

		public static void AddToConversationTable(List<Conversation> conversations, List<DialogueDatabase> loadedDatabases)
		{
			for (int i = 0; i < conversations.Count; i++)
			{
				Conversation conversation = conversations[i];
				if (!DialogueDatabase.Contains(loadedDatabases, conversation))
				{
					SetFields($"Conversation[{conversation.id}]", conversation.fields, "Dialog = {}");
				}
			}
			if (!includeSimStatus)
			{
				return;
			}
			for (int j = 0; j < conversations.Count; j++)
			{
				Conversation conversation2 = conversations[j];
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("Conversation[{0}].Dialog = {{ ", new object[1] { conversation2.id });
				for (int k = 0; k < conversation2.dialogueEntries.Count; k++)
				{
					DialogueEntry dialogueEntry = conversation2.dialogueEntries[k];
					stringBuilder.AppendFormat("[{0}]={{SimStatus=\"Untouched\"}},", new object[1] { dialogueEntry.id });
				}
				stringBuilder.Append('}');
				bool flag = false;
				try
				{
					Lua.Run(stringBuilder.ToString(), debug: false, allowExceptions: true);
				}
				catch (Exception)
				{
					flag = true;
				}
				if (flag && DialogueDebug.LogErrors)
				{
					Debug.LogError(string.Format("{0}: LuaExceptions above indicate a dialogue database inconsistency. Is an invalid conversation ID recorded in a dialogue entry?", new object[1] { "Dialogue System" }));
				}
			}
		}

		private static void SetFields(string record, List<Field> fields, string extraField = null)
		{
			StringBuilder stringBuilder = new StringBuilder($"{record} = {{ Status = \"\", ", 1024);
			for (int i = 0; i < fields.Count; i++)
			{
				Field field = fields[i];
				if (!string.IsNullOrEmpty(field.title))
				{
					stringBuilder.AppendFormat("{0} = {1}, ", new object[2]
					{
						StringToTableIndex(field.title),
						FieldValueAsString(field)
					});
				}
			}
			if (!string.IsNullOrEmpty(extraField))
			{
				stringBuilder.Append(extraField);
			}
			stringBuilder.Append('}');
			Lua.Run(stringBuilder.ToString(), DialogueDebug.LogInfo);
		}

		public static string FieldValueAsString(Field field)
		{
			return ValueAsString(field.type, field.value);
		}

		public static string ValueAsString(FieldType fieldType, string fieldValue)
		{
			switch (fieldType)
			{
			case FieldType.Number:
			case FieldType.Actor:
			case FieldType.Item:
			case FieldType.Location:
				return (!string.IsNullOrEmpty(fieldValue)) ? fieldValue : "0";
			case FieldType.Boolean:
				return (!string.IsNullOrEmpty(fieldValue)) ? fieldValue.ToLower() : "false";
			default:
				return $"\"{DoubleQuotesToSingle(fieldValue)}\"";
			}
		}

		private static void RemoveFromTable<T>(string arrayName, List<T> assets, List<DialogueDatabase> loadedDatabases) where T : Asset
		{
			for (int i = 0; i < assets.Count; i++)
			{
				T val = assets[i];
				if (!DialogueDatabase.Contains(loadedDatabases, val))
				{
					if (val is Conversation)
					{
						Lua.Run(string.Format("{0}[{1}] = nil", new object[2] { arrayName, val.id }), DialogueDebug.LogInfo);
					}
					else
					{
						Lua.Run(string.Format("{0}[\"{1}\"] = nil", new object[2]
						{
							arrayName,
							StringToTableIndex(val.Name)
						}), DialogueDebug.LogInfo);
					}
				}
			}
		}

		private static void RegisterDialogueSystemFunctions()
		{
			Lua.RegisterFunction("RandomElement", null, SymbolExtensions.GetMethodInfo(() => RandomElement(string.Empty)));
			Lua.RegisterFunction("GetLocalizedText", null, SymbolExtensions.GetMethodInfo(() => GetLocalizedText(string.Empty, string.Empty, string.Empty)));
		}

		public static string RandomElement(string list)
		{
			if (string.IsNullOrEmpty(list))
			{
				return string.Empty;
			}
			string[] array = list.Split(new char[1] { '|' }, StringSplitOptions.None);
			return array[UnityEngine.Random.Range(0, array.Length)];
		}

		public static string GetLocalizedText(string tableName, string elementName, string fieldName)
		{
			return GetLocalizedTableField(tableName, elementName, fieldName).AsString;
		}

		private static void RegisterChatMapperFunctions()
		{
			Lua.RegisterFunction("GetStatus", null, SymbolExtensions.GetMethodInfo(() => GetStatus(null, null)));
			Lua.RegisterFunction("SetStatus", null, SymbolExtensions.GetMethodInfo(() => SetStatus(null, null, null)));
			Lua.RegisterFunction("GetRelationship", null, SymbolExtensions.GetMethodInfo(() => GetRelationship(null, null, null)));
			Lua.RegisterFunction("SetRelationship", null, SymbolExtensions.GetMethodInfo(() => SetRelationship(null, null, null, 0f)));
			Lua.RegisterFunction("IncRelationship", null, SymbolExtensions.GetMethodInfo(() => IncRelationship(null, null, null, 0f)));
			Lua.RegisterFunction("DecRelationship", null, SymbolExtensions.GetMethodInfo(() => DecRelationship(null, null, null, 0f)));
		}

		private static string GetStatusKey(LuaTable asset1, LuaTable asset2)
		{
			if (asset1 == null || asset2 == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning("Dialogue System: Syntax error in status function");
				}
				return "INVALID";
			}
			string text = StringToTableIndex(asset1.GetValue("Name").ToString());
			string text2 = StringToTableIndex(asset2.GetValue("Name").ToString());
			return text + ',' + text2;
		}

		private static string GetRelationshipKey(LuaTable actor1, LuaTable actor2, string relationshipType)
		{
			if (actor1 == null || actor2 == null || relationshipType == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning("Dialogue System: Syntax error in relationship function");
				}
				return "INVALID";
			}
			string text = StringToTableIndex(actor1.GetValue("Name").ToString());
			string text2 = StringToTableIndex(actor2.GetValue("Name").ToString());
			string text3 = SanitizeForStatusTable(relationshipType.ToString());
			return string.Format("{0},{1},'{2}'", new object[3] { text, text2, text3 });
		}

		private static string SanitizeForStatusTable(string s)
		{
			return string.Join("_", s.Split(',', ';', '"', '\''));
		}

		private static float GetLuaFloat(LuaNumber luaNumber)
		{
			return (luaNumber == null) ? 0f : ((float)luaNumber.Number);
		}

		public static string GetStatus(LuaTable asset1, LuaTable asset2)
		{
			string statusKey = GetStatusKey(asset1, asset2);
			return (!statusTable.ContainsKey(statusKey)) ? string.Empty : statusTable[statusKey];
		}

		public static void SetStatus(LuaTable asset1, LuaTable asset2, string statusValue)
		{
			string statusKey = GetStatusKey(asset1, asset2);
			statusTable[statusKey] = statusValue ?? string.Empty;
		}

		public static float GetRelationship(LuaTable actor1, LuaTable actor2, string relationshipType)
		{
			string relationshipKey = GetRelationshipKey(actor1, actor2, relationshipType);
			return (!relationshipTable.ContainsKey(relationshipKey)) ? 0f : relationshipTable[relationshipKey];
		}

		public static void SetRelationship(LuaTable actor1, LuaTable actor2, string relationshipType, float value)
		{
			relationshipTable[GetRelationshipKey(actor1, actor2, relationshipType)] = value;
		}

		public static void IncRelationship(LuaTable actor1, LuaTable actor2, string relationshipType, float incrementAmount)
		{
			string relationshipKey = GetRelationshipKey(actor1, actor2, relationshipType);
			if (relationshipTable.ContainsKey(relationshipKey))
			{
				Dictionary<string, float> dictionary2;
				Dictionary<string, float> dictionary = (dictionary2 = relationshipTable);
				string key2;
				string key = (key2 = relationshipKey);
				float num = dictionary2[key2];
				dictionary[key] = num + incrementAmount;
			}
			else
			{
				relationshipTable.Add(relationshipKey, incrementAmount);
			}
		}

		public static void DecRelationship(LuaTable actor1, LuaTable actor2, string relationshipType, float decrementAmount)
		{
			string relationshipKey = GetRelationshipKey(actor1, actor2, relationshipType);
			if (relationshipTable.ContainsKey(relationshipKey))
			{
				Dictionary<string, float> dictionary2;
				Dictionary<string, float> dictionary = (dictionary2 = relationshipTable);
				string key2;
				string key = (key2 = relationshipKey);
				float num = dictionary2[key2];
				dictionary[key] = num - decrementAmount;
			}
			else
			{
				relationshipTable.Add(relationshipKey, 0f - decrementAmount);
			}
		}

		public static string GetStatusTableAsLua()
		{
			StringBuilder stringBuilder = new StringBuilder(1024, 65536);
			stringBuilder.Append("StatusTable = \"");
			foreach (KeyValuePair<string, string> item in statusTable)
			{
				stringBuilder.AppendFormat("{0},'{1}';", new object[2]
				{
					item.Key,
					SanitizeForStatusTable(item.Value)
				});
			}
			stringBuilder.Append("\"; ");
			return stringBuilder.ToString();
		}

		public static string GetRelationshipTableAsLua()
		{
			StringBuilder stringBuilder = new StringBuilder(1024, 65536);
			stringBuilder.Append("RelationshipTable = \"");
			foreach (KeyValuePair<string, float> item in relationshipTable)
			{
				stringBuilder.AppendFormat("{0},{1};", new object[2] { item.Key, item.Value });
			}
			stringBuilder.Append("\"; ");
			return stringBuilder.ToString();
		}

		public static void RefreshStatusTableFromLua()
		{
			statusTable.Clear();
			string asString = Lua.Run("return StatusTable").AsString;
			char[] separator = new char[1] { ';' };
			char[] separator2 = new char[1] { ',' };
			string[] array = asString.Split(separator);
			foreach (string text in array)
			{
				string[] array2 = text.Split(separator2);
				if (array2.Length > 2)
				{
					string key = array2[0] + ',' + array2[1];
					string value = array2[2].Substring(1, array2[2].Length - 2);
					statusTable[key] = value;
				}
			}
		}

		public static void RefreshRelationshipTableFromLua()
		{
			relationshipTable.Clear();
			string asString = Lua.Run("return RelationshipTable").AsString;
			char[] separator = new char[1] { ';' };
			char[] separator2 = new char[1] { ',' };
			string[] array = asString.Split(separator);
			foreach (string text in array)
			{
				string[] array2 = text.Split(separator2);
				if (array2.Length > 3)
				{
					string key = string.Format("{0},{1},{2}", new string[3]
					{
						array2[0],
						array2[1],
						array2[2]
					});
					float value = Tools.StringToFloat(array2[3]);
					relationshipTable[key] = value;
				}
			}
		}

		public static string DoubleQuotesToSingle(string s)
		{
			return (!string.IsNullOrEmpty(s)) ? s.Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", string.Empty) : string.Empty;
		}

		public static string SpacesToUnderscores(string s)
		{
			return (!string.IsNullOrEmpty(s)) ? s.Replace(' ', '_') : string.Empty;
		}

		public static string StringToTableIndex(string s)
		{
			return (!string.IsNullOrEmpty(s)) ? SpacesToUnderscores(DoubleQuotesToSingle(s.Replace('"', '_'))).Replace('-', '_').Replace('(', '_').Replace(')', '_') : string.Empty;
		}

		public static string StringToLocalizedTableIndex(string s)
		{
			if (Localization.IsDefaultLanguage || string.IsNullOrEmpty(s))
			{
				return StringToTableIndex(s);
			}
			return StringToTableIndex(s + "_" + Localization.Language);
		}

		public static bool DoesTableElementExist(string table, string element)
		{
			return Lua.Environment.GetValue(table) is LuaTable luaTable && luaTable.GetKey(StringToTableIndex(element)) != LuaNil.Nil;
		}

		public static Lua.Result GetTableField(string table, string element, string field)
		{
			if (!(Lua.Environment.GetValue(table) is LuaTable luaTable))
			{
				return Lua.NoResult;
			}
			if (!(luaTable.GetValue(StringToTableIndex(element)) is LuaTable luaTable2))
			{
				return Lua.NoResult;
			}
			LuaValue value = luaTable2.GetValue(StringToTableIndex(field));
			return (value == null || value == LuaNil.Nil) ? Lua.NoResult : new Lua.Result(value);
		}

		public static void SetTableField(string table, string element, string field, object value)
		{
			Lua.WasInvoked = true;
			if (!(Lua.Environment.GetValue(table) is LuaTable luaTable))
			{
				throw new NullReferenceException("Table not found in Lua environment: " + table);
			}
			LuaTable luaTable2 = luaTable.GetValue(StringToTableIndex(element)) as LuaTable;
			if (luaTable2 == null)
			{
				Lua.Run($"{table}[\"{StringToTableIndex(element)}\"] = {{}}");
				luaTable2 = luaTable.GetValue(StringToTableIndex(element)) as LuaTable;
				if (luaTable2 == null)
				{
					throw new NullReferenceException("Unable to find or add element: " + element);
				}
			}
			luaTable2.SetNameValue(StringToTableIndex(field), LuaInterpreterExtensions.ObjectToLuaValue(value));
		}

		public static Lua.Result GetActorField(string actor, string field)
		{
			return GetTableField("Actor", actor, field);
		}

		public static void SetActorField(string actor, string field, object value)
		{
			SetTableField("Actor", actor, field, value);
		}

		public static Lua.Result GetItemField(string item, string field)
		{
			return GetTableField("Item", item, field);
		}

		public static void SetItemField(string item, string field, object value)
		{
			SetTableField("Item", item, field, value);
		}

		public static Lua.Result GetQuestField(string quest, string field)
		{
			return GetTableField("Item", quest, field);
		}

		public static void SetQuestField(string quest, string field, object value)
		{
			SetTableField("Item", quest, field, value);
		}

		public static Lua.Result GetLocationField(string location, string field)
		{
			return GetTableField("Location", location, field);
		}

		public static void SetLocationField(string location, string field, object value)
		{
			SetTableField("Location", location, field, value);
		}

		public static bool DoesVariableExist(string variable)
		{
			return DoesTableElementExist("Variable", variable);
		}

		public static Lua.Result GetVariable(string variable)
		{
			return (!(Lua.Environment.GetValue("Variable") is LuaTable luaTable)) ? Lua.NoResult : new Lua.Result(luaTable.GetValue(StringToTableIndex(variable)));
		}

		public static void SetVariable(string variable, object value)
		{
			Lua.WasInvoked = true;
			if (Lua.Environment.GetValue("Variable") is LuaTable luaTable)
			{
				luaTable.SetNameValue(StringToTableIndex(variable), LuaInterpreterExtensions.ObjectToLuaValue(value));
			}
		}

		public static Lua.Result GetLocalizedTableField(string table, string element, string field)
		{
			Lua.Result tableField = GetTableField(table, element, StringToLocalizedTableIndex(field));
			if (Localization.UseDefaultIfUndefined && (tableField.luaValue == null || tableField.luaValue is LuaNil || (tableField.luaValue is LuaString && string.IsNullOrEmpty((tableField.luaValue as LuaString).Text))))
			{
				return GetTableField(table, element, field);
			}
			return tableField;
		}

		public static void SetLocalizedTableField(string table, string element, string field, object value)
		{
			SetTableField(table, element, StringToLocalizedTableIndex(field), value);
		}

		public static Lua.Result GetLocalizedActorField(string actor, string field)
		{
			return GetLocalizedTableField("Actor", actor, field);
		}

		public static void SetLocalizedActorField(string actor, string field, object value)
		{
			SetActorField(actor, StringToLocalizedTableIndex(field), value);
		}

		public static Lua.Result GetLocalizedItemField(string item, string field)
		{
			return GetLocalizedTableField("Item", item, field);
		}

		public static void SetLocalizedItemField(string item, string field, object value)
		{
			SetItemField(item, StringToLocalizedTableIndex(field), value);
		}

		public static Lua.Result GetLocalizedQuestField(string quest, string field)
		{
			return GetLocalizedItemField(quest, field);
		}

		public static void SetLocalizedQuestField(string quest, string field, object value)
		{
			SetLocalizedItemField(quest, field, value);
		}

		public static Lua.Result GetLocalizedLocationField(string location, string field)
		{
			return GetLocalizedTableField("Location", location, field);
		}

		public static void SetLocalizedLocationField(string location, string field, object value)
		{
			SetLocationField(location, StringToLocalizedTableIndex(field), value);
		}

		public static Lua.Result GetConversationField(int conversationID, string field)
		{
			return Lua.Run(string.Format("return Conversation[{0}].{1}", new object[2]
			{
				conversationID,
				StringToTableIndex(field)
			}), debug: false, allowExceptions: true);
		}

		public static Lua.Result GetLocalizedConversationField(int conversationID, string field)
		{
			return Lua.Run(string.Format("return Conversation[{0}].{1}", new object[2]
			{
				conversationID,
				StringToLocalizedTableIndex(field)
			}), debug: false, allowExceptions: true);
		}
	}
}
