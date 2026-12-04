using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.Articy
{
	public class ArticyConverter
	{
		public delegate void ProgressCallbackDelegate(string info, float progress);

		private const string ArticyIdFieldTitle = "Articy Id";

		private const string ArticyTechnicalNameFieldTitle = "Technical Name";

		private const string DestinationArticyIdFieldTitle = "destinationArticyId";

		private const int StartEntryID = 0;

		private const int MaxRecursionDepth = 1000;

		private ArticyData articyData;

		private ConverterPrefs prefs;

		private DialogueDatabase database;

		private Template template;

		private int conversationID;

		private int actorID;

		private int itemID;

		private int locationID;

		private static List<string> fullVariableNames = new List<string>();

		private Conversation documentConversation;

		private DialogueEntry lastDocumentEntry;

		private List<string> flowFragmentNameStack = new List<string>();

		private List<Conversation> conversationStack = new List<Conversation>();

		private Dictionary<Conversation, int> conversationLastEntryID = new Dictionary<Conversation, int>();

		private Dictionary<string, List<DialogueEntry>> entriesByArticyId = new Dictionary<string, List<DialogueEntry>>();

		private Dictionary<string, DialogueEntry> entriesByPinID = new Dictionary<string, DialogueEntry>();

		private Dictionary<ArticyData.Jump, DialogueEntry> jumpsToProcess = new Dictionary<ArticyData.Jump, DialogueEntry>();

		private List<DialogueEntry> unusedOutputEntries = new List<DialogueEntry>();

		public static event ProgressCallbackDelegate onProgressCallback;

		static ArticyConverter()
		{
			ArticyConverter.onProgressCallback = delegate
			{
			};
		}

		public static DialogueDatabase ConvertXmlDataToDatabase(string xmlData, ConverterPrefs prefs = null, Template template = null)
		{
			if (prefs == null)
			{
				prefs = new ConverterPrefs();
			}
			if (template == null)
			{
				template = new Template();
			}
			DialogueDatabase result = ScriptableObject.CreateInstance<DialogueDatabase>();
			ArticyData articyData = ArticySchemaTools.LoadArticyDataFromXmlData(xmlData, prefs);
			if (articyData == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning("Dialogue System: Can't convert articy:draft project; unable to import articy:draft data.");
				}
				return null;
			}
			ConvertArticyDataToDatabase(articyData, prefs, template, result);
			return result;
		}

		public static void ConvertArticyDataToDatabase(ArticyData articyData, ConverterPrefs prefs, Template template, DialogueDatabase database)
		{
			ArticyConverter articyConverter = new ArticyConverter();
			articyConverter.Convert(articyData, prefs, template, database);
		}

		private void ResetStacks()
		{
			flowFragmentNameStack.Clear();
			conversationStack.Clear();
			conversationLastEntryID.Clear();
			entriesByPinID.Clear();
			jumpsToProcess.Clear();
			unusedOutputEntries.Clear();
		}

		private void PushFlowFragment(ArticyData.FlowFragment flowFragment)
		{
			if (flowFragment != null)
			{
				flowFragmentNameStack.Add(flowFragment.displayName.DefaultText);
			}
		}

		private void PopFlowFragment()
		{
			if (flowFragmentNameStack.Count >= 1)
			{
				flowFragmentNameStack.RemoveAt(flowFragmentNameStack.Count - 1);
			}
		}

		private void PushConversation(Conversation conversation)
		{
			if (conversation != null)
			{
				conversationStack.Add(conversation);
				string key = conversation.LookupValue("Articy Id");
				ArticyData.Dialogue dialogue = ((!articyData.dialogues.ContainsKey(key)) ? null : articyData.dialogues[key]);
				if (dialogue != null && dialogue.isDocument)
				{
					documentConversation = conversation;
					lastDocumentEntry = conversation.GetFirstDialogueEntry();
				}
			}
		}

		private void PopConversation()
		{
			if (conversationStack.Count >= 1)
			{
				conversationStack.RemoveAt(conversationStack.Count - 1);
				documentConversation = null;
				lastDocumentEntry = null;
			}
		}

		private Conversation GetConversationStackTop()
		{
			return (conversationStack.Count <= 0) ? null : conversationStack[conversationStack.Count - 1];
		}

		private int GetNextConversationEntryID(Conversation conversation)
		{
			if (conversation == null)
			{
				return 0;
			}
			if (!conversationLastEntryID.ContainsKey(conversation))
			{
				conversationLastEntryID.Add(conversation, 0);
				return 0;
			}
			Dictionary<Conversation, int> dictionary2;
			Dictionary<Conversation, int> dictionary = (dictionary2 = conversationLastEntryID);
			Conversation key2;
			Conversation key = (key2 = conversation);
			int num = dictionary2[key2];
			dictionary[key] = num + 1;
			return conversationLastEntryID[conversation];
		}

		private void ResetArticyIdIndex()
		{
			entriesByArticyId.Clear();
		}

		private void IndexDialogueEntryByArticyId(DialogueEntry entry, string articyId)
		{
			if (entriesByArticyId.ContainsKey(articyId))
			{
				if (!entriesByArticyId[articyId].Contains(entry))
				{
					entriesByArticyId[articyId].Add(entry);
				}
			}
			else
			{
				entriesByArticyId.Add(articyId, new List<DialogueEntry>());
				entriesByArticyId[articyId].Add(entry);
			}
		}

		public void Convert(ArticyData articyData, ConverterPrefs prefs, Template template, DialogueDatabase database)
		{
			if (articyData != null)
			{
				ArticyConverter.onProgressCallback("Converting non-dialogue elements", 0.01f);
				Setup(articyData, prefs, template, database);
				ConvertProjectAttributes();
				ConvertEntities();
				ConvertLocations();
				ConvertFlowFragmentsToQuests();
				ConvertVariables();
				ConvertDialogues();
				ResetArticyIdIndex();
			}
		}

		private void Setup(ArticyData articyData, ConverterPrefs prefs, Template template, DialogueDatabase database)
		{
			this.articyData = articyData;
			this.prefs = prefs;
			this.database = database;
			database.actors = new List<Actor>();
			database.items = new List<Item>();
			database.locations = new List<Location>();
			database.variables = new List<Variable>();
			database.conversations = new List<Conversation>();
			conversationID = 0;
			actorID = 0;
			itemID = 0;
			locationID = 0;
			documentConversation = null;
			lastDocumentEntry = null;
			fullVariableNames.Clear();
			ResetArticyIdIndex();
			this.template = template;
		}

		private void ConvertProjectAttributes()
		{
			database.version = articyData.ProjectVersion;
			database.author = articyData.ProjectAuthor;
		}

		private void ConvertEntities()
		{
			foreach (ArticyData.Entity value in articyData.entities.Values)
			{
				ConversionSetting conversionSetting = prefs.ConversionSettings.GetConversionSetting(value.id);
				if (!conversionSetting.Include)
				{
					continue;
				}
				EntityCategory entityCategory = conversionSetting.Category;
				if (HasField(value.features, "IsNPC", mustBeTrue: false))
				{
					entityCategory = EntityCategory.NPC;
				}
				if (HasField(value.features, "IsPlayer", mustBeTrue: true))
				{
					entityCategory = EntityCategory.Player;
				}
				if (HasField(value.features, "IsItem", mustBeTrue: true))
				{
					entityCategory = EntityCategory.Item;
				}
				if (HasField(value.features, "IsQuest", mustBeTrue: true))
				{
					entityCategory = EntityCategory.Quest;
				}
				switch (entityCategory)
				{
				case EntityCategory.NPC:
				case EntityCategory.Player:
				{
					actorID++;
					bool isPlayer = conversionSetting.Category == EntityCategory.Player;
					Actor actor = template.CreateActor(actorID, value.displayName.DefaultText, isPlayer);
					Field.SetValue(actor.fields, "Articy Id", value.id, FieldType.Text);
					Field.SetValue(actor.fields, "Technical Name", value.technicalName, FieldType.Text);
					Field.SetValue(actor.fields, "Description", value.text.DefaultText, FieldType.Text);
					if (!string.IsNullOrEmpty(value.previewImage))
					{
						Field.SetValue(actor.fields, "Pictures", $"[{value.previewImage}]", FieldType.Text);
					}
					SetFeatureFields(actor.fields, value.features);
					ConvertLocalizableText(actor.fields, "Name", value.displayName);
					database.actors.Add(actor);
					break;
				}
				case EntityCategory.Item:
				case EntityCategory.Quest:
				{
					itemID++;
					Item item = template.CreateItem(itemID, value.displayName.DefaultText);
					Field.SetValue(item.fields, "Articy Id", value.id, FieldType.Text);
					Field.SetValue(item.fields, "Technical Name", value.technicalName, FieldType.Text);
					Field.SetValue(item.fields, "Description", value.text.DefaultText, FieldType.Text);
					Field.SetValue(item.fields, "Is Item", (entityCategory != EntityCategory.Item) ? "False" : "True", FieldType.Boolean);
					SetFeatureFields(item.fields, value.features);
					ConvertLocalizableText(item.fields, "Name", value.displayName);
					database.items.Add(item);
					break;
				}
				default:
					Debug.LogError(string.Concat("Dialogue System: Internal error converting entity type '", conversionSetting.Category, "' (Articy ID: ", value.id, ")."));
					break;
				}
			}
			foreach (Actor actor2 in database.actors)
			{
				FindPortraitTextureInResources(actor2);
			}
		}

		private void ConvertLocations()
		{
			foreach (ArticyData.Location value in articyData.locations.Values)
			{
				if (prefs.ConversionSettings.GetConversionSetting(value.id).Include)
				{
					locationID++;
					Location location = template.CreateLocation(locationID, value.displayName.DefaultText);
					Field.SetValue(location.fields, "Articy Id", value.id, FieldType.Text);
					Field.SetValue(location.fields, "Technical Name", value.technicalName, FieldType.Text);
					Field.SetValue(location.fields, "Description", value.text.DefaultText, FieldType.Text);
					SetFeatureFields(location.fields, value.features);
					ConvertLocalizableText(location.fields, "Name", value.displayName);
					database.locations.Add(location);
				}
			}
		}

		private void ConvertFlowFragmentsToQuests()
		{
			if (prefs.FlowFragmentMode != ConverterPrefs.FlowFragmentModes.Quests)
			{
				return;
			}
			foreach (ArticyData.FlowFragment value in articyData.flowFragments.Values)
			{
				if (prefs.ConversionSettings.GetConversionSetting(value.id).Include)
				{
					itemID++;
					Item item = template.CreateItem(itemID, value.displayName.DefaultText);
					Field.SetValue(item.fields, "Articy Id", value.id, FieldType.Text);
					Field.SetValue(item.fields, "Technical Name", value.technicalName, FieldType.Text);
					Field.SetValue(item.fields, "Description", value.text.DefaultText, FieldType.Text);
					Field.SetValue(item.fields, "Success Description", string.Empty, FieldType.Text);
					Field.SetValue(item.fields, "Failure Description", string.Empty, FieldType.Text);
					Field.SetValue(item.fields, "State", "unassigned", FieldType.Text);
					Field.SetValue(item.fields, "Is Item", "False", FieldType.Boolean);
					SetFeatureFields(item.fields, value.features);
					ConvertLocalizableText(item.fields, "Name", value.displayName);
					database.items.Add(item);
				}
			}
		}

		private void SetFeatureFields(List<Field> fields, ArticyData.Features features)
		{
			foreach (ArticyData.Feature feature in features.features)
			{
				foreach (ArticyData.Property property in feature.properties)
				{
					foreach (Field field2 in property.fields)
					{
						if (!string.IsNullOrEmpty(field2.title))
						{
							string title = ConvertSpecialTechnicalNames(field2.title);
							Field field = Field.Lookup(fields, title);
							if (field != null)
							{
								field.value = field2.value;
							}
							else
							{
								fields.Add(new Field(title, field2.value, field2.type));
							}
						}
					}
				}
			}
		}

		private string ConvertSpecialTechnicalNames(string technicalName)
		{
			if (string.Equals(technicalName, "Success_Description") || string.Equals(technicalName, "Failure_Description") || string.Equals(technicalName, "Entry_Count") || Regex.Match(technicalName, "^Entry_[0-9]").Success)
			{
				return technicalName.Replace("_", " ");
			}
			return technicalName;
		}

		public static bool HasField(ArticyData.Features features, string fieldName, bool mustBeTrue)
		{
			foreach (ArticyData.Feature feature in features.features)
			{
				foreach (ArticyData.Property property in feature.properties)
				{
					foreach (Field field in property.fields)
					{
						if (string.Equals(field.title, fieldName))
						{
							return !mustBeTrue || string.Equals(field.value, "True", StringComparison.OrdinalIgnoreCase);
						}
					}
				}
			}
			return false;
		}

		private void ConvertVariables()
		{
			int num = 0;
			foreach (ArticyData.VariableSet value in articyData.variableSets.Values)
			{
				foreach (ArticyData.Variable variable2 in value.variables)
				{
					string text = ArticyData.FullVariableName(value, variable2);
					fullVariableNames.Add(text);
					if (!prefs.ConversionSettings.GetConversionSetting(text).Include)
					{
						continue;
					}
					num++;
					Variable variable = template.CreateVariable(num, text, variable2.defaultValue);
					variable.Type = ((variable2.dataType == ArticyData.VariableDataType.Boolean) ? FieldType.Boolean : ((variable2.dataType == ArticyData.VariableDataType.Integer) ? FieldType.Number : FieldType.Text));
					if (!string.IsNullOrEmpty(variable2.description))
					{
						Field field = Field.Lookup(variable.fields, "Description");
						if (field != null)
						{
							field.value = variable2.description;
						}
						else
						{
							variable.fields.Add(new Field("Description", variable2.description, FieldType.Text));
						}
					}
					database.variables.Add(variable);
				}
			}
		}

		private void ConvertDialogues()
		{
			ResetStacks();
			ArticyConverter.onProgressCallback("Converting dialogues", 0.2f);
			ConvertDialoguesToConversations();
			ArticyConverter.onProgressCallback("Processing hierarchy", 0.3f);
			ProcessHierarchy();
			ArticyConverter.onProgressCallback("Sorting links by position", 0.7f);
			SortAllLinksByPosition();
			SplitPipesIntoEntries();
			ArticyConverter.onProgressCallback("Converting VoiceOver properties", 0.9f);
			ConvertVoiceOverProperties();
		}

		private bool IncludeDialogue(string dialogueId)
		{
			return ((prefs != null) ? prefs.ConversionSettings.GetConversionSetting(dialogueId) : null)?.Include ?? true;
		}

		private void ConvertDialoguesToConversations()
		{
			foreach (ArticyData.Dialogue value in articyData.dialogues.Values)
			{
				if (IncludeDialogue(value.id))
				{
					CreateNewConversation(value);
				}
			}
		}

		private Conversation CreateNewConversation(ArticyData.Dialogue articyDialogue)
		{
			if (articyDialogue == null)
			{
				return null;
			}
			conversationID++;
			string empty = string.Empty;
			empty += articyDialogue.displayName.DefaultText;
			Conversation conversation = template.CreateConversation(conversationID, empty);
			Field.SetValue(conversation.fields, "Articy Id", articyDialogue.id, FieldType.Text);
			Field.SetValue(conversation.fields, "Description", articyDialogue.text.DefaultText, FieldType.Text);
			SetFeatureFields(conversation.fields, articyDialogue.features);
			conversation.ActorID = FindActorIdFromArticyDialogue(articyDialogue, 0);
			conversation.ConversantID = FindActorIdFromArticyDialogue(articyDialogue, 1);
			database.conversations.Add(conversation);
			DialogueEntry dialogueEntry = template.CreateDialogueEntry(GetNextConversationEntryID(conversation), conversationID, "START");
			Field.SetValue(dialogueEntry.fields, "Articy Id", articyDialogue.id, FieldType.Text);
			IndexDialogueEntryByArticyId(dialogueEntry, articyDialogue.id);
			ConvertPinExpressionsToConditionsAndScripts(dialogueEntry, articyDialogue.pins);
			dialogueEntry.outgoingLinks = new List<Link>();
			Field.SetValue(dialogueEntry.fields, "Sequence", "None()", FieldType.Text);
			conversation.dialogueEntries.Add(dialogueEntry);
			for (int i = 0; i < articyDialogue.pins.Count; i++)
			{
				ArticyData.Pin pin = articyDialogue.pins[i];
				if (pin.semantic != ArticyData.SemanticType.Output || prefs.RecursionMode != ConverterPrefs.RecursionModes.Off)
				{
					int nextConversationEntryID = GetNextConversationEntryID(conversation);
					string title = ((pin.semantic != ArticyData.SemanticType.Input) ? "output" : "input");
					DialogueEntry dialogueEntry2 = template.CreateDialogueEntry(nextConversationEntryID, conversationID, title);
					dialogueEntry2.isGroup = true;
					Field.SetValue(dialogueEntry2.fields, "Sequence", "None()", FieldType.Text);
					Field.SetValue(dialogueEntry2.fields, "Articy Id", pin.id, FieldType.Text);
					if (pin.semantic == ArticyData.SemanticType.Input)
					{
						Link link = new Link();
						link.originConversationID = conversationID;
						link.originDialogueID = dialogueEntry.id;
						link.destinationConversationID = conversationID;
						link.destinationDialogueID = dialogueEntry2.id;
						dialogueEntry.outgoingLinks.Add(link);
					}
					else
					{
						unusedOutputEntries.Add(dialogueEntry2);
					}
					IndexDialogueEntryByArticyId(dialogueEntry2, pin.id);
					ConvertPinExpressionsToConditionsAndScripts(dialogueEntry2, articyDialogue.pins);
					dialogueEntry2.outgoingLinks = new List<Link>();
					conversation.dialogueEntries.Add(dialogueEntry2);
					RecordPin(pin, dialogueEntry2);
				}
			}
			return conversation;
		}

		private Conversation FindOrCreateFlowFragmentConversation(ArticyData.FlowFragment articyFlowFragment)
		{
			if (articyFlowFragment == null)
			{
				return null;
			}
			conversationID++;
			string title = articyFlowFragment.displayName.DefaultText + " Conversation";
			Conversation conversation = template.CreateConversation(conversationID, title);
			Field.SetValue(conversation.fields, "Articy Id", articyFlowFragment.id, FieldType.Text);
			Field.SetValue(conversation.fields, "Description", articyFlowFragment.text.DefaultText, FieldType.Text);
			SetFeatureFields(conversation.fields, articyFlowFragment.features);
			Conversation conversationStackTop = GetConversationStackTop();
			conversation.ActorID = conversationStackTop?.ActorID ?? 1;
			conversation.ConversantID = conversationStackTop?.ConversantID ?? 2;
			database.conversations.Add(conversation);
			DialogueEntry dialogueEntry = template.CreateDialogueEntry(GetNextConversationEntryID(conversation), conversationID, "START");
			Field.SetValue(dialogueEntry.fields, "Articy Id", articyFlowFragment.id, FieldType.Text);
			IndexDialogueEntryByArticyId(dialogueEntry, articyFlowFragment.id);
			ConvertPinExpressionsToConditionsAndScripts(dialogueEntry, articyFlowFragment.pins);
			dialogueEntry.outgoingLinks = new List<Link>();
			Field.SetValue(dialogueEntry.fields, "Sequence", "None()", FieldType.Text);
			conversation.dialogueEntries.Add(dialogueEntry);
			for (int i = 0; i < articyFlowFragment.pins.Count; i++)
			{
				ArticyData.Pin pin = articyFlowFragment.pins[i];
				if (pin.semantic != ArticyData.SemanticType.Output || prefs.RecursionMode != ConverterPrefs.RecursionModes.Off)
				{
					int nextConversationEntryID = GetNextConversationEntryID(conversation);
					string title2 = ((pin.semantic != ArticyData.SemanticType.Input) ? "output" : "input");
					DialogueEntry dialogueEntry2 = template.CreateDialogueEntry(nextConversationEntryID, conversationID, title2);
					dialogueEntry2.isGroup = true;
					Field.SetValue(dialogueEntry2.fields, "Sequence", "None()", FieldType.Text);
					Field.SetValue(dialogueEntry2.fields, "Articy Id", pin.id, FieldType.Text);
					if (pin.semantic == ArticyData.SemanticType.Input)
					{
						Link link = new Link();
						link.originConversationID = conversationID;
						link.originDialogueID = dialogueEntry.id;
						link.destinationConversationID = conversationID;
						link.destinationDialogueID = dialogueEntry2.id;
						dialogueEntry.outgoingLinks.Add(link);
					}
					else
					{
						unusedOutputEntries.Add(dialogueEntry2);
					}
					IndexDialogueEntryByArticyId(dialogueEntry2, pin.id);
					ConvertPinExpressionsToConditionsAndScripts(dialogueEntry2, articyFlowFragment.pins);
					dialogueEntry2.outgoingLinks = new List<Link>();
					conversation.dialogueEntries.Add(dialogueEntry2);
					RecordPin(pin, dialogueEntry2);
				}
			}
			return conversation;
		}

		private void ProcessHierarchy()
		{
			ArticyConverter.onProgressCallback("Processing dialogue nodes", 0.4f);
			BuildDialogueEntriesFromNode(articyData.hierarchy.node, 0);
			ArticyConverter.onProgressCallback("Connecting dialogue nodes", 0.5f);
			ProcessConnections();
		}

		private void BuildDialogueEntriesFromNode(ArticyData.Node node, int recursionDepth)
		{
			if (recursionDepth > 1000)
			{
				Debug.LogError("Dialogue System: Internal error - Exceeded max recursion depth " + 1000 + " in ArticyConverter.BuildDialogueEntriesFromNode.");
			}
			else
			{
				if (node.type == ArticyData.NodeType.Dialogue && !IncludeDialogue(node.id))
				{
					return;
				}
				switch (node.type)
				{
				case ArticyData.NodeType.FlowFragment:
				{
					ArticyData.FlowFragment flowFragment = LookupArticyFlowFragment(node.id);
					PushFlowFragment(flowFragment);
					if (GetConversationStackTop() == null)
					{
						break;
					}
					if (prefs.FlowFragmentMode == ConverterPrefs.FlowFragmentModes.NestedConversationGroups && articyData.flowFragments.ContainsKey(node.id))
					{
						Conversation conversation2 = FindOrCreateFlowFragmentConversation(articyData.flowFragments[node.id]);
						if (conversation2 != null)
						{
							PushConversation(conversation2);
						}
					}
					else
					{
						AddFlowFragmentAsDialogueEntry(GetConversationStackTop(), flowFragment);
					}
					break;
				}
				case ArticyData.NodeType.Dialogue:
				{
					Conversation conversation = database.conversations.Find((Conversation x) => string.Equals(x.LookupValue("Articy Id"), node.id));
					PushConversation(conversation);
					PrependFlowStackToConversationTitle(conversation);
					break;
				}
				case ArticyData.NodeType.DialogueFragment:
					BuildDialogueEntryFromDialogueFragment(GetConversationStackTop(), LookupArticyDialogueFragment(node.id));
					break;
				case ArticyData.NodeType.Hub:
					BuildDialogueEntryFromHub(GetConversationStackTop(), LookupArticyHub(node.id));
					break;
				case ArticyData.NodeType.Jump:
					BuildDialogueEntryFromJump(GetConversationStackTop(), LookupArticyJump(node.id));
					break;
				case ArticyData.NodeType.Condition:
					BuildDialogueEntriesFromCondition(GetConversationStackTop(), LookupArticyCondition(node.id));
					break;
				case ArticyData.NodeType.Instruction:
					BuildDialogueEntryFromInstruction(GetConversationStackTop(), LookupArticyInstruction(node.id));
					break;
				}
				foreach (ArticyData.Node node2 in node.nodes)
				{
					BuildDialogueEntriesFromNode(node2, recursionDepth + 1);
				}
				switch (node.type)
				{
				case ArticyData.NodeType.FlowFragment:
					PopFlowFragment();
					if (prefs.FlowFragmentMode == ConverterPrefs.FlowFragmentModes.NestedConversationGroups)
					{
						Conversation conversation3 = database.conversations.Find((Conversation x) => string.Equals(x.LookupValue("Articy Id"), node.id));
						if (conversation3 != null)
						{
							PopConversation();
						}
					}
					break;
				case ArticyData.NodeType.Dialogue:
					PopConversation();
					break;
				}
			}
		}

		private void PrependFlowStackToConversationTitle(Conversation conversation)
		{
			bool flag = prefs.FlowFragmentMode == ConverterPrefs.FlowFragmentModes.ConversationGroups || prefs.FlowFragmentMode == ConverterPrefs.FlowFragmentModes.NestedConversationGroups;
			if (conversation == null || !flag || flowFragmentNameStack.Count <= 0)
			{
				return;
			}
			string text = string.Empty;
			foreach (string item in flowFragmentNameStack)
			{
				text = text + item + "/";
			}
			conversation.Title = text + conversation.Title;
		}

		private void RecordPins(List<ArticyData.Pin> pins, DialogueEntry entry)
		{
			if (pins != null)
			{
				for (int i = 0; i < pins.Count; i++)
				{
					RecordPin(pins[i], entry);
				}
			}
		}

		private void RecordPin(ArticyData.Pin pin, DialogueEntry entry)
		{
			if (pin != null && entry != null && !entriesByPinID.ContainsKey(pin.id))
			{
				entriesByPinID.Add(pin.id, entry);
				Field.SetValue(entry.fields, (pin.semantic != ArticyData.SemanticType.Input) ? "OutputId" : "InputId", pin.id);
			}
		}

		private void ProcessConnections()
		{
			foreach (KeyValuePair<string, ArticyData.Connection> connection in articyData.connections)
			{
				ProcessConnectionNew(connection.Value);
			}
			foreach (KeyValuePair<ArticyData.Jump, DialogueEntry> item in jumpsToProcess)
			{
				ProcessJumpConnection(item.Key, item.Value);
			}
			RemoveUnusedOutputEntries();
		}

		private void ProcessConnectionNew(ArticyData.Connection connection)
		{
			if (connection != null && entriesByPinID.ContainsKey(connection.source.pinRef) && entriesByPinID.ContainsKey(connection.target.pinRef))
			{
				DialogueEntry dialogueEntry = entriesByPinID[connection.source.pinRef];
				DialogueEntry dialogueEntry2 = entriesByPinID[connection.target.pinRef];
				if (dialogueEntry.conversationID != dialogueEntry2.conversationID || dialogueEntry.id != dialogueEntry2.id)
				{
					Link link = new Link();
					link.originConversationID = dialogueEntry.conversationID;
					link.originDialogueID = dialogueEntry.id;
					link.destinationConversationID = dialogueEntry2.conversationID;
					link.destinationDialogueID = dialogueEntry2.id;
					link.isConnector = false;
					link.priority = ArticyData.ColorToPriority(connection.color);
					dialogueEntry.outgoingLinks.Add(link);
				}
				MarkTargetUsed(dialogueEntry2);
			}
		}

		private void ProcessJumpConnection(ArticyData.Jump jump, DialogueEntry jumpEntry)
		{
			if (jump != null && jumpEntry != null && entriesByPinID.ContainsKey(jump.target.pinRef))
			{
				DialogueEntry dialogueEntry = entriesByPinID[jump.target.pinRef];
				Link link = new Link();
				link.originConversationID = jumpEntry.conversationID;
				link.originDialogueID = jumpEntry.id;
				link.destinationConversationID = dialogueEntry.conversationID;
				link.destinationDialogueID = dialogueEntry.id;
				link.isConnector = false;
				jumpEntry.outgoingLinks.Add(link);
				MarkTargetUsed(dialogueEntry);
			}
		}

		private void MarkTargetUsed(DialogueEntry targetEntry)
		{
			unusedOutputEntries.Remove(targetEntry);
		}

		private void RemoveUnusedOutputEntries()
		{
			for (int i = 0; i < unusedOutputEntries.Count; i++)
			{
				DialogueEntry dialogueEntry = unusedOutputEntries[i];
				database.GetConversation(dialogueEntry.conversationID)?.dialogueEntries.Remove(dialogueEntry);
			}
		}

		private ArticyData.DialogueFragment LookupArticyDialogueFragment(string id)
		{
			return (!articyData.dialogueFragments.ContainsKey(id)) ? null : articyData.dialogueFragments[id];
		}

		private ArticyData.Hub LookupArticyHub(string id)
		{
			return (!articyData.hubs.ContainsKey(id)) ? null : articyData.hubs[id];
		}

		private ArticyData.Jump LookupArticyJump(string id)
		{
			return (!articyData.jumps.ContainsKey(id)) ? null : articyData.jumps[id];
		}

		private ArticyData.Condition LookupArticyCondition(string id)
		{
			return (!articyData.conditions.ContainsKey(id)) ? null : articyData.conditions[id];
		}

		private ArticyData.Instruction LookupArticyInstruction(string id)
		{
			return (!articyData.instructions.ContainsKey(id)) ? null : articyData.instructions[id];
		}

		private ArticyData.Connection LookupArticyConnection(string id)
		{
			return (!articyData.connections.ContainsKey(id)) ? null : articyData.connections[id];
		}

		private ArticyData.FlowFragment LookupArticyFlowFragment(string id)
		{
			return (!articyData.flowFragments.ContainsKey(id)) ? null : articyData.flowFragments[id];
		}

		private void BuildDialogueEntryFromDialogueFragment(Conversation conversation, ArticyData.DialogueFragment fragment)
		{
			if (fragment != null && conversation != null)
			{
				DialogueEntry dialogueEntry = CreateNewDialogueEntry(conversation, fragment.displayName.DefaultText, fragment.id);
				dialogueEntry.canvasRect = new Rect(fragment.position.x, fragment.position.y, 160f, 30f);
				ConvertLocalizableText(dialogueEntry, "Dialogue Text", fragment.text);
				ConvertLocalizableText(dialogueEntry, "Menu Text", fragment.menuText);
				ConvertLocalizableText(dialogueEntry, "Title", fragment.displayName);
				if (prefs.StageDirectionsAreSequences)
				{
					ConvertLocalizableText(dialogueEntry, "Sequence", fragment.stageDirections);
				}
				SetFeatureFields(dialogueEntry.fields, fragment.features);
				Field field = Field.Lookup(dialogueEntry.fields, "Script");
				if (field != null)
				{
					dialogueEntry.userScript = AddToUserScript(dialogueEntry.userScript, field.value);
					dialogueEntry.fields.Remove(field);
				}
				dialogueEntry.ActorID = FindActorByArticyId(fragment.speakerIdRef)?.id ?? conversation.ActorID;
				Field field2 = Field.Lookup(dialogueEntry.fields, "ConversantEntity");
				Actor actor = ((field2 == null) ? null : ((prefs.ConvertSlotsAs != ConverterPrefs.ConvertSlotsModes.ID) ? FindActorByDisplayName(field2.value) : FindActorByArticyId(field2.value)));
				if (actor != null)
				{
					dialogueEntry.ConversantID = actor.id;
				}
				else
				{
					dialogueEntry.ConversantID = ((dialogueEntry.ActorID != conversation.ActorID) ? conversation.ActorID : conversation.ConversantID);
				}
				ConvertPinExpressionsToConditionsAndScripts(dialogueEntry, fragment.pins);
				RecordPins(fragment.pins, dialogueEntry);
				if (documentConversation != null && lastDocumentEntry != null)
				{
					Link item = new Link(lastDocumentEntry.conversationID, lastDocumentEntry.id, dialogueEntry.conversationID, dialogueEntry.id);
					lastDocumentEntry.outgoingLinks.Add(item);
					lastDocumentEntry = dialogueEntry;
				}
			}
		}

		private void AddFlowFragmentAsDialogueEntry(Conversation conversation, ArticyData.FlowFragment flowFragment)
		{
			if (flowFragment != null && conversation != null)
			{
				DialogueEntry dialogueEntry = CreateNewDialogueEntry(conversation, flowFragment.displayName.DefaultText, flowFragment.id);
				dialogueEntry.canvasRect = new Rect(flowFragment.position.x, flowFragment.position.y, 160f, 30f);
				ConvertLocalizableText(dialogueEntry, "Title", flowFragment.displayName);
				dialogueEntry.Title = "Flow: " + dialogueEntry.Title;
				SetFeatureFields(dialogueEntry.fields, flowFragment.features);
				Field field = Field.Lookup(dialogueEntry.fields, "Script");
				if (field != null)
				{
					dialogueEntry.userScript = AddToUserScript(dialogueEntry.userScript, field.value);
					dialogueEntry.fields.Remove(field);
				}
				dialogueEntry.ActorID = conversation.ActorID;
				dialogueEntry.ConversantID = ((dialogueEntry.ActorID != conversation.ActorID) ? conversation.ActorID : conversation.ConversantID);
				if (!string.IsNullOrEmpty(prefs.FlowFragmentScript))
				{
					dialogueEntry.userScript = prefs.FlowFragmentScript + "(\"" + flowFragment.displayName.DefaultText.Replace("\"", "'") + "\")";
				}
				dialogueEntry.isGroup = true;
				ConvertPinExpressionsToConditionsAndScripts(dialogueEntry, flowFragment.pins);
				RecordPins(flowFragment.pins, dialogueEntry);
			}
		}

		private void BuildDialogueEntryFromHub(Conversation conversation, ArticyData.Hub hub)
		{
			if (hub != null && conversation != null)
			{
				DialogueEntry dialogueEntry = CreateNewDialogueEntry(conversation, hub.displayName.DefaultText, hub.id);
				dialogueEntry.canvasRect = new Rect(hub.position.x, hub.position.y, 160f, 30f);
				SetFeatureFields(dialogueEntry.fields, hub.features);
				ConvertLocalizableText(dialogueEntry, "Title", hub.displayName);
				dialogueEntry.isGroup = true;
				ConvertPinExpressionsToConditionsAndScripts(dialogueEntry, hub.pins);
				RecordPins(hub.pins, dialogueEntry);
			}
		}

		private void BuildDialogueEntryFromJump(Conversation conversation, ArticyData.Jump jump)
		{
			if (jump != null && conversation != null)
			{
				DialogueEntry dialogueEntry = CreateNewDialogueEntry(conversation, jump.displayName.DefaultText, jump.id);
				dialogueEntry.canvasRect = new Rect(jump.position.x, jump.position.y, 160f, 30f);
				SetFeatureFields(dialogueEntry.fields, jump.features);
				ConvertLocalizableText(dialogueEntry, "Title", jump.displayName);
				dialogueEntry.isGroup = true;
				dialogueEntry.Sequence = "None()";
				ConvertPinExpressionsToConditionsAndScripts(dialogueEntry, jump.pins);
				RecordPins(jump.pins, dialogueEntry);
				jumpsToProcess.Add(jump, dialogueEntry);
				ArticyData.FlowFragment flowFragment = FindFlowFragment(jump.target.idRef);
				if (flowFragment != null)
				{
					DialogueEntry dialogueEntry2 = CreateNewDialogueEntry(conversation, "Flow: " + flowFragment.displayName.DefaultText, flowFragment.id);
					dialogueEntry2.canvasRect = new Rect(jump.position.x, jump.position.y + 32f, 160f, 30f);
					SetFeatureFields(dialogueEntry2.fields, flowFragment.features);
					dialogueEntry2.isGroup = true;
					dialogueEntry2.Sequence = "None()";
					ConvertPinExpressionsToConditionsAndScripts(dialogueEntry2, flowFragment.pins);
					RecordPins(flowFragment.pins, dialogueEntry2);
				}
			}
		}

		private void BuildDialogueEntriesFromCondition(Conversation conversation, ArticyData.Condition condition)
		{
			if (condition == null || conversation == null)
			{
				return;
			}
			DialogueEntry dialogueEntry = CreateNewDialogueEntry(conversation, condition.expression, condition.id);
			dialogueEntry.canvasRect = new Rect(condition.position.x, condition.position.y, 160f, 30f);
			dialogueEntry.ActorID = conversation.ConversantID;
			dialogueEntry.ConversantID = conversation.ActorID;
			dialogueEntry.DialogueText = string.Empty;
			dialogueEntry.MenuText = string.Empty;
			dialogueEntry.Sequence = "None()";
			dialogueEntry.isGroup = true;
			string text = ConvertExpression(condition.expression);
			string text2 = ((!string.IsNullOrEmpty(text)) ? $"({text}) == false" : "false");
			float num = condition.position.y;
			foreach (ArticyData.Pin pin in condition.pins)
			{
				if (pin.semantic == ArticyData.SemanticType.Input)
				{
					RecordPin(pin, dialogueEntry);
					dialogueEntry.conditionsString = AddToConditions(dialogueEntry.conditionsString, ConvertExpression(pin.expression));
				}
				else if (pin.semantic == ArticyData.SemanticType.Output)
				{
					bool flag = pin.index == 0;
					string title = ((!flag) ? $"!({condition.expression})" : condition.expression);
					DialogueEntry dialogueEntry2 = CreateNewDialogueEntry(conversation, title, condition.id);
					dialogueEntry2.canvasRect = new Rect(condition.position.x, num, 160f, 30f);
					num += 2f;
					dialogueEntry2.ActorID = conversation.ConversantID;
					dialogueEntry2.ConversantID = conversation.ActorID;
					dialogueEntry2.DialogueText = string.Empty;
					dialogueEntry2.MenuText = string.Empty;
					dialogueEntry2.Sequence = "None()";
					dialogueEntry2.isGroup = true;
					string moreConditions = ((!flag) ? text2 : text);
					dialogueEntry2.conditionsString = AddToConditions(dialogueEntry2.conditionsString, moreConditions);
					dialogueEntry2.userScript = AddToUserScript(dialogueEntry2.userScript, ConvertExpression(pin.expression));
					Link link = new Link();
					link.originConversationID = dialogueEntry.conversationID;
					link.originDialogueID = dialogueEntry.id;
					link.destinationConversationID = dialogueEntry2.conversationID;
					link.destinationDialogueID = dialogueEntry2.id;
					link.isConnector = false;
					dialogueEntry.outgoingLinks.Add(link);
					RecordPin(pin, dialogueEntry2);
				}
			}
		}

		private void BuildDialogueEntryFromInstruction(Conversation conversation, ArticyData.Instruction instruction)
		{
			if (instruction != null && conversation != null)
			{
				DialogueEntry dialogueEntry = CreateNewDialogueEntry(conversation, instruction.expression, instruction.id);
				dialogueEntry.ActorID = conversation.ConversantID;
				dialogueEntry.ConversantID = conversation.ActorID;
				dialogueEntry.DialogueText = string.Empty;
				dialogueEntry.MenuText = string.Empty;
				dialogueEntry.Sequence = "None()";
				dialogueEntry.isGroup = true;
				dialogueEntry.conditionsString = string.Empty;
				dialogueEntry.userScript = AddToUserScript(dialogueEntry.userScript, ConvertExpression(instruction.expression));
				RecordPins(instruction.pins, dialogueEntry);
			}
		}

		private string AddToConditions(string conditions, string moreConditions)
		{
			return (!string.IsNullOrEmpty(conditions)) ? $"({conditions}) and ({moreConditions})" : moreConditions;
		}

		private string AddToUserScript(string script, string moreScript)
		{
			return (!string.IsNullOrEmpty(script)) ? $"{script}; {moreScript}" : moreScript;
		}

		private DialogueEntry CreateNewDialogueEntry(Conversation conversation, string title, string articyId)
		{
			if (conversation == null)
			{
				Debug.Log("Conversation is null! " + articyId + " / " + title);
				return null;
			}
			DialogueEntry dialogueEntry = template.CreateDialogueEntry(GetNextConversationEntryID(conversation), conversation.id, title);
			Field.SetValue(dialogueEntry.fields, "Articy Id", articyId, FieldType.Text);
			IndexDialogueEntryByArticyId(dialogueEntry, articyId);
			conversation.dialogueEntries.Add(dialogueEntry);
			return dialogueEntry;
		}

		private void ConvertPinExpressionsToConditionsAndScripts(DialogueEntry entry, List<ArticyData.Pin> pins)
		{
			foreach (ArticyData.Pin pin in pins)
			{
				switch (pin.semantic)
				{
				case ArticyData.SemanticType.Input:
					entry.conditionsString = AddToConditions(entry.conditionsString, ConvertExpression(pin.expression));
					continue;
				case ArticyData.SemanticType.Output:
					entry.userScript = AddToUserScript(entry.userScript, ConvertExpression(pin.expression));
					continue;
				}
				Debug.LogWarning(string.Concat("Dialogue System: Unexpected semantic type ", pin.semantic, " for pin ", pin.id, "."));
			}
		}

		public static string ConvertExpression(string expression)
		{
			if (string.IsNullOrEmpty(expression))
			{
				return expression;
			}
			if (expression.Contains("Variable["))
			{
				return expression;
			}
			if (!expression.Contains("\""))
			{
				return ConvertExpressionFragment(expression);
			}
			string[] array = Regex.Split(expression, "(?<=[^\\\\])[\\\"]", RegexOptions.None);
			string text = string.Empty;
			bool flag = false;
			for (int i = 0; i < array.Length; i++)
			{
				text += ((!flag) ? ConvertExpressionFragment(array[i]) : array[i]);
				if (i + 1 < array.Length)
				{
					text += '"';
				}
				flag = !flag;
			}
			return text;
		}

		private static string ConvertExpressionFragment(string expression)
		{
			if (string.IsNullOrEmpty(expression))
			{
				return expression;
			}
			if (expression.Contains("Variable["))
			{
				return expression;
			}
			string text = expression.Trim().Replace("//", "--");
			text = text.Replace("&&", " and ");
			text = text.Replace("||", " or ");
			text = text.Replace("!=", "~=");
			foreach (string fullVariableName in fullVariableNames)
			{
				if (text.Contains(fullVariableName))
				{
					string replacement = $"Variable[\"{fullVariableName}\"]";
					text = Regex.Replace(text, "\\b" + fullVariableName + "\\b", replacement);
				}
			}
			text = text.Replace("!Variable", "false == Variable");
			if (ContainsArithmeticAssignment(text))
			{
				string[] array = text.Split((char[])null);
				for (int i = 1; i < array.Length; i++)
				{
					string text2 = array[i];
					if (ContainsArithmeticAssignment(text2))
					{
						char c = text2[0];
						array[i] = $"= {array[i - 1]} {c}";
					}
				}
				text = string.Join(" ", array);
			}
			return text;
		}

		private static bool ContainsArithmeticAssignment(string s)
		{
			return s != null && (s.Contains("+=") || s.Contains("-="));
		}

		private void ConvertLocalizableText(DialogueEntry entry, string baseFieldTitle, ArticyData.LocalizableText localizableText)
		{
			if (entry == null)
			{
				return;
			}
			foreach (KeyValuePair<string, string> item in localizableText.localizedString)
			{
				if (string.IsNullOrEmpty(item.Key))
				{
					Field.SetValue(entry.fields, baseFieldTitle, RemoveFormattingTags(item.Value), FieldType.Text);
					continue;
				}
				string title = ((!string.Equals("Dialogue Text", baseFieldTitle)) ? $"{baseFieldTitle} {item.Key}" : item.Key);
				Field.SetValue(entry.fields, title, RemoveFormattingTags(item.Value), FieldType.Localization);
			}
		}

		private void ConvertLocalizableText(List<Field> fields, string baseFieldTitle, ArticyData.LocalizableText localizableText)
		{
			foreach (KeyValuePair<string, string> item in localizableText.localizedString)
			{
				if (string.IsNullOrEmpty(item.Key))
				{
					Field.SetValue(fields, baseFieldTitle, RemoveFormattingTags(item.Value), FieldType.Text);
					continue;
				}
				string title = ((!string.Equals("Dialogue Text", baseFieldTitle)) ? $"{baseFieldTitle} {item.Key}" : item.Key);
				Field.SetValue(fields, title, RemoveFormattingTags(item.Value), FieldType.Localization);
			}
		}

		private string RemoveFormattingTags(string s)
		{
			if (!string.IsNullOrEmpty(s) && s.Contains("font-size"))
			{
				Regex regex = new Regex("{font-size:[0-9]+pt;}");
				return regex.Replace(s, string.Empty);
			}
			return s;
		}

		private static void SetConversationStartCutsceneToNone(Conversation conversation)
		{
			DialogueEntry firstDialogueEntry = conversation.GetFirstDialogueEntry();
			if (firstDialogueEntry == null)
			{
				Debug.LogWarning("Dialogue System: Conversation '" + conversation.Title + "' doesn't have a START dialogue entry.");
			}
			else if (string.IsNullOrEmpty(firstDialogueEntry.Sequence))
			{
				firstDialogueEntry.Sequence = "None()";
			}
		}

		private Conversation FindConversationByArticyId(string articyId)
		{
			foreach (Conversation conversation in database.conversations)
			{
				if (string.Equals(Field.LookupValue(conversation.fields, "Articy Id"), articyId))
				{
					return conversation;
				}
			}
			return null;
		}

		private DialogueEntry FindDialogueEntryByArticyId(Conversation conversation, string articyId)
		{
			if (conversation == null)
			{
				return null;
			}
			if (entriesByArticyId.ContainsKey(articyId))
			{
				List<DialogueEntry> list = entriesByArticyId[articyId];
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].conversationID == conversation.id)
					{
						return list[i];
					}
				}
			}
			foreach (DialogueEntry dialogueEntry in conversation.dialogueEntries)
			{
				if (string.Equals(Field.LookupValue(dialogueEntry.fields, "Articy Id"), articyId))
				{
					return dialogueEntry;
				}
			}
			return null;
		}

		private DialogueEntry FindDialogueEntryByArticyId(string articyId)
		{
			if (entriesByArticyId.ContainsKey(articyId))
			{
				List<DialogueEntry> list = entriesByArticyId[articyId];
				if (list.Count > 0)
				{
					return list[0];
				}
			}
			return null;
		}

		private List<DialogueEntry> FindAllDialogueEntriesByArticyId(string articyId)
		{
			if (entriesByArticyId.ContainsKey(articyId))
			{
				return entriesByArticyId[articyId];
			}
			return new List<DialogueEntry>();
		}

		private ArticyData.FlowFragment FindFlowFragment(string articyId)
		{
			foreach (ArticyData.FlowFragment value in articyData.flowFragments.Values)
			{
				if (prefs.ConversionSettings.GetConversionSetting(value.id).Include && string.Equals(value.id, articyId))
				{
					return value;
				}
			}
			return null;
		}

		private Actor FindActorByArticyId(string articyId)
		{
			foreach (Actor actor in database.actors)
			{
				if (string.Equals(actor.LookupValue("Articy Id"), articyId))
				{
					return actor;
				}
			}
			return null;
		}

		private Actor FindActorByDisplayName(string displayName)
		{
			foreach (Actor actor in database.actors)
			{
				if (string.Equals(actor.Name, displayName))
				{
					return actor;
				}
			}
			return null;
		}

		private int FindActorIdFromArticyDialogue(ArticyData.Dialogue articyDialogue, int index)
		{
			Actor actor = null;
			if (index < articyDialogue.references.Count)
			{
				actor = FindActorByArticyId(articyDialogue.references[index]);
			}
			return actor?.id ?? 0;
		}

		private void SplitPipesIntoEntries()
		{
			foreach (Conversation conversation in database.conversations)
			{
				conversation.SplitPipesIntoEntries();
			}
		}

		private void SortAllLinksByPosition()
		{
			foreach (Conversation conversation in database.conversations)
			{
				SortLinksByPosition(conversation);
			}
		}

		private void SortLinksByPosition(Conversation conversation)
		{
			foreach (DialogueEntry entry in conversation.dialogueEntries)
			{
				entry.outgoingLinks.Sort(delegate(Link A, Link B)
				{
					if (A.destinationConversationID != B.destinationConversationID)
					{
						return 0;
					}
					DialogueEntry dialogueEntry = conversation.GetDialogueEntry(A.destinationDialogueID);
					DialogueEntry dialogueEntry2 = conversation.GetDialogueEntry(B.destinationDialogueID);
					if (dialogueEntry == null || dialogueEntry2 == null)
					{
						Debug.LogWarning("Dialogue System: Unexpected error sorting links by position. destA=" + ((dialogueEntry != null) ? dialogueEntry.ToString() : "null") + " (" + A.destinationConversationID + ":" + A.destinationDialogueID + "), destB=" + ((dialogueEntry2 != null) ? dialogueEntry2.ToString() : "null") + " (" + B.destinationConversationID + ":" + B.destinationDialogueID + ") in conversation '" + conversation.Title + "' entry " + entry.id + ".");
					}
					return (dialogueEntry != null && dialogueEntry2 != null) ? dialogueEntry.canvasRect.y.CompareTo(dialogueEntry2.canvasRect.y) : A.destinationDialogueID.CompareTo(B.destinationDialogueID);
				});
			}
			foreach (DialogueEntry dialogueEntry3 in conversation.dialogueEntries)
			{
				dialogueEntry3.canvasRect = new Rect(0f, 0f, 160f, 30f);
			}
		}

		private void RedirectLinkbacksToStartToLinkOutFromStart()
		{
			Conversation conversation;
			foreach (Conversation conversation2 in database.conversations)
			{
				conversation = conversation2;
				DialogueEntry firstDialogueEntry = conversation.GetFirstDialogueEntry();
				if (firstDialogueEntry == null)
				{
					continue;
				}
				Link link = firstDialogueEntry.outgoingLinks.Find((Link x) => x.destinationConversationID != conversation.id);
				if (link != null)
				{
					firstDialogueEntry.outgoingLinks.Remove(link);
				}
				foreach (DialogueEntry dialogueEntry in conversation.dialogueEntries)
				{
					if (dialogueEntry == firstDialogueEntry)
					{
						continue;
					}
					for (int num = dialogueEntry.outgoingLinks.Count - 1; num >= 0; num--)
					{
						Link link2 = dialogueEntry.outgoingLinks[num];
						if (link2.destinationConversationID == conversation.id && link2.destinationDialogueID == firstDialogueEntry.id)
						{
							if (link == null)
							{
								dialogueEntry.outgoingLinks.RemoveAt(num);
							}
							else
							{
								link2.destinationConversationID = link.destinationConversationID;
								link2.destinationDialogueID = link.destinationDialogueID;
							}
						}
					}
				}
			}
		}

		private bool DoesEntryLinkOutsideConversation(DialogueEntry entry)
		{
			if (entry == null)
			{
				return false;
			}
			foreach (Link outgoingLink in entry.outgoingLinks)
			{
				if (outgoingLink.destinationConversationID != entry.conversationID)
				{
					return true;
				}
			}
			return false;
		}

		private void ConvertVoiceOverProperties()
		{
			foreach (Conversation conversation in database.conversations)
			{
				foreach (DialogueEntry dialogueEntry in conversation.dialogueEntries)
				{
					ConvertVoiceOverProperty(dialogueEntry);
				}
			}
		}

		private void ConvertVoiceOverProperty(DialogueEntry entry)
		{
			if (entry == null)
			{
				return;
			}
			Field field = Field.Lookup(entry.fields, prefs.VoiceOverProperty);
			if (field != null)
			{
				string value = field.value;
				ArticyData.Asset asset = ((!articyData.assets.ContainsKey(value)) ? null : articyData.assets[value]);
				if (asset == null)
				{
					Debug.LogWarning("Dialogue System: Can't find voice-over asset with ID " + value + " for dialogue entry [" + entry.conversationID + ":" + entry.id + "]: '" + entry.DialogueText + "'.");
				}
				else
				{
					entry.fields.Remove(field);
					entry.fields.Add(new Field("VoiceOverFile", Path.GetFileNameWithoutExtension(asset.assetFilename), FieldType.Text));
				}
			}
		}

		private void FindPortraitTextureInResources(Actor actor)
		{
			if (actor == null || actor.portrait != null)
			{
				return;
			}
			string textureName = actor.TextureName;
			if (!string.IsNullOrEmpty(textureName))
			{
				string text = Path.GetFileNameWithoutExtension(textureName).Replace('\\', '/');
				if (Application.isPlaying)
				{
					actor.portrait = DialogueManager.LoadAsset(text, typeof(Texture2D)) as Texture2D;
				}
				else
				{
					actor.portrait = Resources.Load(text, typeof(Texture2D)) as Texture2D;
				}
			}
		}
	}
}
