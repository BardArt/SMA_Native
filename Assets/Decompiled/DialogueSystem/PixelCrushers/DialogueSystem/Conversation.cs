using System;
using System.Collections.Generic;
using PixelCrushers.DialogueSystem.ChatMapper;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class Conversation : Asset
	{
		public ConversationOverrideDisplaySettings overrideSettings = new ConversationOverrideDisplaySettings();

		public string nodeColor;

		public List<DialogueEntry> dialogueEntries = new List<DialogueEntry>();

		[HideInInspector]
		public Vector2 canvasScrollPosition = Vector2.zero;

		[HideInInspector]
		public float canvasZoom = 1f;

		public string Title
		{
			get
			{
				return LookupValue("Title");
			}
			set
			{
				Field.SetValue(fields, "Title", value);
			}
		}

		public string Description
		{
			get
			{
				return LookupValue("Description");
			}
			set
			{
				Field.SetValue(fields, "Description", value);
			}
		}

		public int ActorID
		{
			get
			{
				return LookupInt("Actor");
			}
			set
			{
				Field.SetValue(fields, "Actor", value.ToString(), FieldType.Actor);
			}
		}

		public int ConversantID
		{
			get
			{
				return LookupInt("Conversant");
			}
			set
			{
				Field.SetValue(fields, "Conversant", value.ToString(), FieldType.Actor);
			}
		}

		public Conversation()
		{
		}

		public Conversation(Conversation sourceConversation)
			: base(sourceConversation)
		{
			nodeColor = sourceConversation.nodeColor;
			dialogueEntries = CopyDialogueEntries(sourceConversation.dialogueEntries);
		}

		public Conversation(PixelCrushers.DialogueSystem.ChatMapper.Conversation chatMapperConversation, bool putEndSequenceOnLastSplit = true)
		{
			Assign(chatMapperConversation, putEndSequenceOnLastSplit);
		}

		public void Assign(PixelCrushers.DialogueSystem.ChatMapper.Conversation chatMapperConversation, bool putEndSequenceOnLastSplit = true)
		{
			if (chatMapperConversation == null)
			{
				return;
			}
			Assign(chatMapperConversation.ID, chatMapperConversation.Fields);
			nodeColor = chatMapperConversation.NodeColor;
			foreach (DialogEntry dialogEntry in chatMapperConversation.DialogEntries)
			{
				AddConversationDialogueEntry(dialogEntry);
			}
			SplitPipesIntoEntries(putEndSequenceOnLastSplit);
		}

		private void AddConversationDialogueEntry(DialogEntry chatMapperEntry)
		{
			DialogueEntry dialogueEntry = new DialogueEntry(chatMapperEntry);
			dialogueEntry.conversationID = id;
			dialogueEntries.Add(dialogueEntry);
		}

		public DialogueEntry GetDialogueEntry(string title)
		{
			return dialogueEntries.Find((DialogueEntry e) => string.Equals(e.Title, title));
		}

		public DialogueEntry GetDialogueEntry(int dialogueEntryID)
		{
			return dialogueEntries.Find((DialogueEntry e) => object.Equals(e.id, dialogueEntryID));
		}

		public DialogueEntry GetFirstDialogueEntry()
		{
			return dialogueEntries.Find((DialogueEntry e) => string.Equals(e.Title, "START"));
		}

		public void SplitPipesIntoEntries(bool putEndSequenceOnLastSplit = true)
		{
			if (dialogueEntries == null)
			{
				return;
			}
			int count = dialogueEntries.Count;
			for (int i = 0; i < count; i++)
			{
				string defaultDialogueText = dialogueEntries[i].DefaultDialogueText;
				if (!string.IsNullOrEmpty(defaultDialogueText) && defaultDialogueText.Contains("|"))
				{
					SplitEntryAtPipes(i, defaultDialogueText, putEndSequenceOnLastSplit);
				}
			}
		}

		private void SplitEntryAtPipes(int originalEntryIndex, string dialogueText, bool putEndSequenceOnLastSplit)
		{
			string[] array = dialogueText.Split(new char[1] { '|' });
			DialogueEntry dialogueEntry = dialogueEntries[originalEntryIndex];
			dialogueEntry.DefaultDialogueText = array[0];
			List<Link> outgoingLinks = dialogueEntry.outgoingLinks;
			ConditionPriority priority = ((outgoingLinks == null || outgoingLinks.Count <= 0) ? ConditionPriority.Normal : outgoingLinks[0].priority);
			DialogueEntry dialogueEntry2 = dialogueEntry;
			List<DialogueEntry> list = new List<DialogueEntry>();
			list.Add(dialogueEntry2);
			string text = ((dialogueEntry == null || dialogueEntry.DefaultMenuText == null) ? string.Empty : dialogueEntry.DefaultMenuText);
			string[] array2 = text.Split(new char[1] { '|' });
			string audioFiles = dialogueEntry.AudioFiles;
			audioFiles = ((audioFiles == null || audioFiles.Length < 2) ? string.Empty : audioFiles.Substring(1, audioFiles.Length - 2));
			string[] array3 = audioFiles.Split(new char[1] { ';' });
			dialogueEntry2.AudioFiles = $"[{((array3.Length <= 0) ? string.Empty : array3[0])}]";
			for (int i = 1; i < array.Length; i++)
			{
				DialogueEntry dialogueEntry3 = AddNewDialogueEntry(dialogueEntry, array[i], i);
				dialogueEntry3.canvasRect = new Rect(dialogueEntry.canvasRect.x + (float)(i * 20), dialogueEntry.canvasRect.y + (float)(i * 10), dialogueEntry.canvasRect.width, dialogueEntry.canvasRect.height);
				dialogueEntry3.MenuText = ((i >= array2.Length) ? string.Empty : array2[i]);
				dialogueEntry3.AudioFiles = $"[{((i >= array3.Length) ? string.Empty : array3[i])}]";
				dialogueEntry2.outgoingLinks = new List<Link> { NewLink(dialogueEntry2, dialogueEntry3, priority) };
				dialogueEntry2 = dialogueEntry3;
				list.Add(dialogueEntry3);
			}
			dialogueEntry2.outgoingLinks = outgoingLinks;
			foreach (Field field in dialogueEntry.fields)
			{
				if (string.IsNullOrEmpty(field.title))
				{
					continue;
				}
				string text2 = ((field.value == null) ? string.Empty : field.value);
				bool flag = field.title.StartsWith("Sequence");
				bool flag2 = field.type == FieldType.Localization;
				bool flag3 = text2.Contains("|");
				if ((flag || flag2) && !string.IsNullOrEmpty(field.value) && flag3)
				{
					array = field.value.Split(new char[1] { '|' });
					if (array.Length > 1)
					{
						text2 = array[0];
						field.value = text2;
					}
				}
				else if (flag && putEndSequenceOnLastSplit && !flag3 && field.value.Contains("{{end}}"))
				{
					PutEndSequenceOnLastSplit(list, field);
				}
			}
		}

		private void PutEndSequenceOnLastSplit(List<DialogueEntry> entries, Field field)
		{
			string[] array = field.value.Split(new char[1] { ';' });
			for (int i = 0; i < entries.Count; i++)
			{
				DialogueEntry dialogueEntry = entries[i];
				Field field2 = Field.Lookup(dialogueEntry.fields, field.title);
				field2.value = string.Empty;
				if (i == 0)
				{
					string[] array2 = array;
					foreach (string text in array2)
					{
						if (!text.Contains("{{end}}"))
						{
							field2.value = field2.value + text.Trim() + "; ";
						}
					}
					field2.value += "Delay({{end}})";
				}
				else if (i == entries.Count - 1)
				{
					string[] array3 = array;
					foreach (string text2 in array3)
					{
						if (text2.Contains("{{end}}"))
						{
							field2.value = field2.value + text2.Trim() + "; ";
						}
					}
				}
				else
				{
					field2.value = "Delay({{end}})";
				}
			}
		}

		private DialogueEntry AddNewDialogueEntry(DialogueEntry originalEntry, string dialogueText, int partNum)
		{
			DialogueEntry dialogueEntry = new DialogueEntry();
			dialogueEntry.id = GetHighestDialogueEntryID() + 1;
			dialogueEntry.conversationID = originalEntry.conversationID;
			dialogueEntry.isRoot = originalEntry.isRoot;
			dialogueEntry.isGroup = originalEntry.isGroup;
			dialogueEntry.nodeColor = originalEntry.nodeColor;
			dialogueEntry.delaySimStatus = originalEntry.delaySimStatus;
			dialogueEntry.falseConditionAction = originalEntry.falseConditionAction;
			dialogueEntry.conditionsString = ((!string.Equals(originalEntry.falseConditionAction, "Passthrough")) ? string.Empty : originalEntry.conditionsString);
			dialogueEntry.userScript = string.Empty;
			dialogueEntry.fields = new List<Field>();
			foreach (Field field in originalEntry.fields)
			{
				if (string.IsNullOrEmpty(field.title))
				{
					continue;
				}
				string value = field.value;
				if ((field.title.StartsWith("Sequence") || field.type == FieldType.Localization) && !string.IsNullOrEmpty(field.value) && field.value.Contains("|"))
				{
					string[] array = field.value.Split(new char[1] { '|' });
					if (partNum < array.Length)
					{
						value = array[partNum];
					}
				}
				dialogueEntry.fields.Add(new Field(field.title, value, field.type));
			}
			dialogueEntry.DefaultDialogueText = dialogueText;
			dialogueEntries.Add(dialogueEntry);
			return dialogueEntry;
		}

		private int GetHighestDialogueEntryID()
		{
			int num = 0;
			foreach (DialogueEntry dialogueEntry in dialogueEntries)
			{
				num = Mathf.Max(dialogueEntry.id, num);
			}
			return num;
		}

		private Link NewLink(DialogueEntry origin, DialogueEntry destination, ConditionPriority priority = ConditionPriority.Normal)
		{
			Link link = new Link();
			link.originConversationID = origin.conversationID;
			link.originDialogueID = origin.id;
			link.destinationConversationID = destination.conversationID;
			link.destinationDialogueID = destination.id;
			link.isConnector = origin.conversationID != destination.conversationID;
			link.priority = priority;
			return link;
		}

		private List<DialogueEntry> CopyDialogueEntries(List<DialogueEntry> sourceEntries)
		{
			List<DialogueEntry> list = new List<DialogueEntry>();
			foreach (DialogueEntry sourceEntry in sourceEntries)
			{
				list.Add(new DialogueEntry(sourceEntry));
			}
			return list;
		}
	}
}
