using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public class DialogueDatabase : ScriptableObject
	{
		[Serializable]
		public class SyncInfo
		{
			public bool syncActors;

			public bool syncItems;

			public bool syncLocations;

			public bool syncVariables;

			public DialogueDatabase syncActorsDatabase;

			public DialogueDatabase syncItemsDatabase;

			public DialogueDatabase syncLocationsDatabase;

			public DialogueDatabase syncVariablesDatabase;
		}

		public const int NumEmphasisSettings = 4;

		public const string InvalidEntrytag = "invalid_entrytag";

		public const string VoiceOverFileFieldName = "VoiceOverFile";

		public string version;

		public string author;

		public string description;

		public string globalUserScript;

		public EmphasisSetting[] emphasisSettings = new EmphasisSetting[4];

		public List<Actor> actors = new List<Actor>();

		public List<Item> items = new List<Item>();

		public List<Location> locations = new List<Location>();

		public List<Variable> variables = new List<Variable>();

		public List<Conversation> conversations = new List<Conversation>();

		public SyncInfo syncInfo = new SyncInfo();

		public int playerID => actors.Find((Actor a) => a.IsPlayer)?.id ?? 0;

		public void ResetEmphasisSettings()
		{
			emphasisSettings[0] = new EmphasisSetting(Color.white, bold: false, italic: false, underline: false);
			emphasisSettings[1] = new EmphasisSetting(Color.red, bold: false, italic: false, underline: false);
			emphasisSettings[2] = new EmphasisSetting(Color.green, bold: false, italic: false, underline: false);
			emphasisSettings[3] = new EmphasisSetting(Color.blue, bold: false, italic: false, underline: false);
		}

		public bool IsPlayerID(int actorID)
		{
			return actors.Find((Actor a) => a.id == actorID)?.IsPlayer ?? false;
		}

		public bool IsPlayer(string actorName)
		{
			return GetActor(actorName)?.IsPlayer ?? false;
		}

		public CharacterType GetCharacterType(int actorID)
		{
			return (!IsPlayerID(actorID)) ? CharacterType.NPC : CharacterType.PC;
		}

		public Actor GetActor(string actorName)
		{
			return actors.Find((Actor a) => string.Equals(a.Name, actorName));
		}

		public Actor GetActor(int id)
		{
			return actors.Find((Actor a) => a.id == id);
		}

		public Item GetItem(string itemName)
		{
			return items.Find((Item i) => string.Equals(i.Name, itemName));
		}

		public Item GetItem(int id)
		{
			return items.Find((Item i) => i.id == id);
		}

		public Location GetLocation(string locationName)
		{
			return locations.Find((Location l) => string.Equals(l.Name, locationName));
		}

		public Location GetLocation(int id)
		{
			return locations.Find((Location l) => l.id == id);
		}

		public Variable GetVariable(string variableName)
		{
			return variables.Find((Variable v) => string.Equals(v.Name, variableName));
		}

		public Variable GetVariable(int id)
		{
			return variables.Find((Variable v) => v.id == id);
		}

		public void AddConversation(Conversation conversation)
		{
			conversations.Add(conversation);
			LinkTools.SortOutgoingLinks(this, conversation);
		}

		public Conversation GetConversation(string conversationTitle)
		{
			return conversations.Find((Conversation c) => string.Equals(c.Title, conversationTitle));
		}

		public Conversation GetConversation(int conversationID)
		{
			return conversations.Find((Conversation c) => c.id == conversationID);
		}

		public DialogueEntry GetDialogueEntry(int conversationID, int dialogueEntryID)
		{
			return GetConversation(conversationID)?.GetDialogueEntry(dialogueEntryID);
		}

		public DialogueEntry GetDialogueEntry(Link link)
		{
			if (link != null)
			{
				Conversation conversation = GetConversation(link.destinationConversationID);
				if (conversation != null && conversation.dialogueEntries != null)
				{
					return conversation.dialogueEntries.Find((DialogueEntry e) => e.id == link.destinationDialogueID);
				}
			}
			return null;
		}

		public string GetLinkText(Link link)
		{
			DialogueEntry dialogueEntry = GetDialogueEntry(link);
			return (dialogueEntry != null) ? dialogueEntry.ResponseButtonText : string.Empty;
		}

		public void Add(DialogueDatabase database)
		{
			if (!(database != null))
			{
				return;
			}
			AddEmphasisSettings(database.emphasisSettings);
			AddGlobalUserScript(database);
			foreach (Actor actor in database.actors)
			{
				if (!Contains(this, actor))
				{
					actors.Add(actor);
				}
			}
			foreach (Item item in database.items)
			{
				if (!Contains(this, item))
				{
					items.Add(item);
				}
			}
			foreach (Location location in database.locations)
			{
				if (!Contains(this, location))
				{
					locations.Add(location);
				}
			}
			foreach (Variable variable in database.variables)
			{
				if (!Contains(this, variable))
				{
					variables.Add(variable);
				}
			}
			foreach (Conversation conversation in database.conversations)
			{
				if (!Contains(this, conversation))
				{
					conversations.Add(conversation);
				}
			}
		}

		private void AddEmphasisSettings(EmphasisSetting[] newEmphasisSettings)
		{
			if (emphasisSettings == null || emphasisSettings.Length < 4)
			{
				emphasisSettings = newEmphasisSettings;
				return;
			}
			for (int i = 0; i < 4; i++)
			{
				if (emphasisSettings[i] == null || emphasisSettings[i].IsEmpty)
				{
					emphasisSettings[i] = newEmphasisSettings[i];
				}
			}
		}

		private void AddGlobalUserScript(DialogueDatabase database)
		{
			if (!string.IsNullOrEmpty(globalUserScript))
			{
				if (!string.IsNullOrEmpty(database.globalUserScript))
				{
					globalUserScript = string.Format("{0}; {1}", new object[2] { globalUserScript, database.globalUserScript });
				}
			}
			else if (!string.IsNullOrEmpty(database.globalUserScript))
			{
				globalUserScript = database.globalUserScript;
			}
		}

		public void Remove(DialogueDatabase database)
		{
			if (database != null)
			{
				actors.RemoveAll((Actor x) => database.actors.Contains(x));
				items.RemoveAll((Item x) => database.items.Contains(x));
				locations.RemoveAll((Location x) => database.locations.Contains(x));
				variables.RemoveAll((Variable x) => database.variables.Contains(x));
				conversations.RemoveAll((Conversation x) => database.conversations.Contains(x));
			}
		}

		public void Remove(DialogueDatabase database, List<DialogueDatabase> keep)
		{
			if (database != null)
			{
				actors.RemoveAll((Actor x) => database.actors.Contains(x) && !Contains(keep, x));
				items.RemoveAll((Item x) => database.items.Contains(x) && !Contains(keep, x));
				locations.RemoveAll((Location x) => database.locations.Contains(x) && !Contains(keep, x));
				variables.RemoveAll((Variable x) => database.variables.Contains(x) && !Contains(keep, x));
				conversations.RemoveAll((Conversation x) => database.conversations.Contains(x) && !Contains(keep, x));
			}
		}

		public void Clear()
		{
			actors.Clear();
			items.Clear();
			locations.Clear();
			variables.Clear();
			conversations.Clear();
		}

		public void SyncAll()
		{
			SyncActors();
			SyncItems();
			SyncLocations();
			SyncVariables();
		}

		public void SyncActors()
		{
			if (!syncInfo.syncActors || syncInfo.syncActorsDatabase == null)
			{
				return;
			}
			actors.RemoveAll((Actor x) => syncInfo.syncActorsDatabase.GetActor(x.id) != null);
			foreach (Actor actor in syncInfo.syncActorsDatabase.actors)
			{
				actors.Add(new Actor(actor));
			}
		}

		public void SyncItems()
		{
			if (!syncInfo.syncItems || syncInfo.syncItemsDatabase == null)
			{
				return;
			}
			items.RemoveAll((Item x) => syncInfo.syncItemsDatabase.GetItem(x.id) != null);
			foreach (Item item in syncInfo.syncItemsDatabase.items)
			{
				items.Add(new Item(item));
			}
		}

		public void SyncLocations()
		{
			if (!syncInfo.syncLocations || syncInfo.syncLocationsDatabase == null)
			{
				return;
			}
			locations.RemoveAll((Location x) => syncInfo.syncLocationsDatabase.GetLocation(x.id) != null);
			foreach (Location location in syncInfo.syncLocationsDatabase.locations)
			{
				locations.Add(new Location(location));
			}
		}

		public void SyncVariables()
		{
			if (!syncInfo.syncVariables || syncInfo.syncVariablesDatabase == null)
			{
				return;
			}
			variables.RemoveAll((Variable x) => syncInfo.syncVariablesDatabase.GetVariable(x.id) != null);
			foreach (Variable variable in syncInfo.syncVariablesDatabase.variables)
			{
				variables.Add(new Variable(variable));
			}
		}

		public static bool ContainsName<T>(List<T> assetList, string assetName) where T : Asset
		{
			return assetList != null && assetList.Find((T x) => string.Equals(x.Name, assetName)) != null;
		}

		public static bool ContainsID<T>(List<T> assetList, int assetID) where T : Asset
		{
			return assetList != null && assetList.Find((T x) => x.id == assetID) != null;
		}

		public static bool ContainsTitle(List<Conversation> conversations, string title)
		{
			return conversations != null && conversations.Find((Conversation x) => string.Equals(x.Title, title)) != null;
		}

		public static bool Contains(DialogueDatabase database, Asset asset)
		{
			if (asset == null)
			{
				return false;
			}
			if (asset is Actor)
			{
				return ContainsName(database.actors, asset.Name);
			}
			if (asset is Item)
			{
				return ContainsName(database.items, asset.Name);
			}
			if (asset is Location)
			{
				return ContainsName(database.locations, asset.Name);
			}
			if (asset is Variable)
			{
				return ContainsName(database.variables, asset.Name);
			}
			if (asset is Conversation)
			{
				return ContainsTitle(database.conversations, (asset as Conversation).Title);
			}
			Debug.LogError(string.Format("{0}: Unexpected asset type {1}", new object[2]
			{
				"Dialogue System",
				asset.GetType().Name
			}));
			return false;
		}

		public static bool Contains(List<DialogueDatabase> databaseList, Asset asset)
		{
			foreach (DialogueDatabase database in databaseList)
			{
				if (Contains(database, asset))
				{
					return true;
				}
			}
			return false;
		}

		public string GetEntrytag(Conversation conversation, DialogueEntry entry, EntrytagFormat entrytagFormat)
		{
			if (conversation == null || entry == null)
			{
				return "invalid_entrytag";
			}
			Actor actor = null;
			Regex regex = new Regex("[;:,!'\"\t\r\n\\/\\?\\[\\] ]");
			switch (entrytagFormat)
			{
			case EntrytagFormat.ActorName_ConversationID_EntryID:
				actor = GetActor(entry.ActorID);
				if (actor == null)
				{
					return "invalid_entrytag";
				}
				return string.Format("{0}_{1}_{2}", regex.Replace(actor.Name, "_"), conversation.id, entry.id);
			case EntrytagFormat.ConversationTitle_EntryID:
				return string.Format("{0}_{1}", regex.Replace(conversation.Title, "_"), entry.id);
			case EntrytagFormat.ActorNameLineNumber:
			{
				actor = GetActor(entry.ActorID);
				if (actor == null)
				{
					return "invalid_entrytag";
				}
				int num = conversation.id * 500 + entry.id;
				return string.Format("{0}{1}", new Regex("[,\"\t\r\n\\/<>?]").Replace(actor.Name, "_"), num);
			}
			case EntrytagFormat.ConversationID_ActorName_EntryID:
				actor = GetActor(entry.ActorID);
				if (actor == null)
				{
					return "invalid_entrytag";
				}
				return string.Format("{0}_{1}_{2}", conversation.id, regex.Replace(actor.Name, "_"), entry.id);
			case EntrytagFormat.ActorName_ConversationTitle_EntryDescriptor:
			{
				actor = GetActor(entry.ActorID);
				if (actor == null)
				{
					return "invalid_entrytag";
				}
				string input = ((!string.IsNullOrEmpty(entry.Title)) ? entry.Title : (string.IsNullOrEmpty(entry.MenuText) ? entry.id.ToString() : entry.MenuText));
				return string.Format("{0}_{1}_{2}", regex.Replace(actor.Name, "_"), regex.Replace(conversation.Title, "_"), regex.Replace(input, "_"));
			}
			case EntrytagFormat.VoiceOverFile:
				return (entry != null) ? Field.LookupValue(entry.fields, "VoiceOverFile") : "invalid_entrytag";
			default:
				return "invalid_entrytag";
			}
		}

		public string GetEntrytag(int conversationID, int dialogueEntryID, EntrytagFormat entrytagFormat)
		{
			Conversation conversation = GetConversation(conversationID);
			DialogueEntry entry = conversation?.GetDialogueEntry(dialogueEntryID);
			return GetEntrytag(conversation, entry, entrytagFormat);
		}
	}
}
