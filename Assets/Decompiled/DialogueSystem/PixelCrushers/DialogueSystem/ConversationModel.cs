using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public class ConversationModel
	{
		private DialogueDatabase database;

		private CharacterInfo actorInfo;

		private CharacterInfo conversantInfo;

		private int currentConversationID = -1;

		private bool allowLuaExceptions;

		private Dictionary<int, CharacterInfo> characterInfoCache = new Dictionary<int, CharacterInfo>();

		private EntrytagFormat entrytagFormat;

		private EmTag emTagForOldResponses;

		private EmTag emTagForInvalidResponses;

		private bool includeInvalidEntries;

		public ConversationState FirstState { get; private set; }

		public CharacterInfo ActorInfo => actorInfo;

		public CharacterInfo ConversantInfo => conversantInfo;

		public bool HasValidEntry => FirstState != null && (FirstState.HasAnyResponses || !IsStartEntryState(FirstState));

		public IsDialogueEntryValidDelegate IsDialogueEntryValid { get; set; }

		public ConversationModel(DialogueDatabase database, string title, Transform actor, Transform conversant, bool allowLuaExceptions, IsDialogueEntryValidDelegate isDialogueEntryValid, int initialDialogueEntryID = -1, bool stopAtFirstValid = false, bool skipExecution = false)
		{
			this.allowLuaExceptions = allowLuaExceptions;
			this.database = database;
			IsDialogueEntryValid = isDialogueEntryValid;
			DisplaySettings displaySettings = DialogueManager.DisplaySettings;
			if (displaySettings != null)
			{
				if (displaySettings.cameraSettings != null)
				{
					entrytagFormat = displaySettings.cameraSettings.entrytagFormat;
				}
				if (displaySettings.inputSettings != null)
				{
					emTagForOldResponses = displaySettings.inputSettings.emTagForOldResponses;
					emTagForInvalidResponses = displaySettings.inputSettings.emTagForInvalidResponses;
					includeInvalidEntries = displaySettings.inputSettings.includeInvalidEntries;
				}
			}
			Conversation conversation = database.GetConversation(title);
			if (conversation != null)
			{
				SetParticipants(conversation, actor, conversant);
				if (initialDialogueEntryID == -1)
				{
					FirstState = GetState(conversation.GetFirstDialogueEntry(), includeLinks: true, stopAtFirstValid, skipExecution);
					FixFirstStateSequence();
				}
				else
				{
					FirstState = GetState(conversation.GetDialogueEntry(initialDialogueEntryID), includeLinks: true, stopAtFirstValid, skipExecution);
				}
				return;
			}
			FirstState = null;
			if (DialogueDebug.LogErrors)
			{
				Debug.LogWarning(string.Format("{0}: Conversation '{1}' not found in database.", new object[2] { "Dialogue System", title }));
			}
		}

		public int GetConversationID(ConversationState state)
		{
			return (state == null || state.subtitle == null || state.subtitle.dialogueEntry == null) ? (-1) : state.subtitle.dialogueEntry.conversationID;
		}

		public ConversationOverrideDisplaySettings GetConversationOverrideSettings(ConversationState state)
		{
			return database.GetConversation(GetConversationID(state))?.overrideSettings;
		}

		private void FixFirstStateSequence()
		{
			if (FirstState != null && FirstState.subtitle != null && string.IsNullOrEmpty(FirstState.subtitle.sequence) && string.IsNullOrEmpty(FirstState.subtitle.formattedText.text))
			{
				FirstState.subtitle.sequence = "None()";
			}
		}

		private bool IsStartEntryState(ConversationState state)
		{
			return state != null && state.subtitle != null && state.subtitle.dialogueEntry != null && state.subtitle.dialogueEntry.id == 0;
		}

		public void InformParticipants(string message, bool informDialogueManager = false)
		{
			Transform transform = ((actorInfo != null) ? actorInfo.transform : null);
			Transform transform2 = ((conversantInfo != null) ? conversantInfo.transform : null);
			Transform transform3 = null;
			if (transform != null)
			{
				transform3 = ((!(transform2 != null)) ? transform : transform2);
				if (transform3 != null)
				{
					transform.BroadcastMessage(message, transform3, SendMessageOptions.DontRequireReceiver);
				}
			}
			if (transform2 != null && transform2 != transform)
			{
				transform3 = ((!(transform != null)) ? transform2 : transform);
				if (transform3 != null)
				{
					transform2.BroadcastMessage(message, transform3, SendMessageOptions.DontRequireReceiver);
				}
			}
			if (!informDialogueManager)
			{
				return;
			}
			Transform transform4 = DialogueManager.Instance.transform;
			if (transform4 != transform && transform4 != transform2)
			{
				transform3 = ((!(transform != null)) ? transform2 : transform);
				if (transform3 == null)
				{
					transform3 = DialogueManager.Instance.transform;
				}
				DialogueManager.Instance.BroadcastMessage(message, transform3, SendMessageOptions.DontRequireReceiver);
			}
		}

		public ConversationState GetState(DialogueEntry entry, bool includeLinks, bool stopAtFirstValid = false, bool skipExecution = false)
		{
			if (entry != null)
			{
				DialogueManager.Instance.SendMessage("OnPrepareConversationLine", entry, SendMessageOptions.DontRequireReceiver);
				DialogueLua.MarkDialogueEntryDisplayed(entry);
				SetDialogTable(entry.conversationID);
				if (!skipExecution)
				{
					Lua.Run(entry.userScript, DialogueDebug.LogInfo, allowLuaExceptions);
					entry.onExecute.Invoke();
				}
				CharacterInfo characterInfo = GetCharacterInfo(entry.ActorID);
				CharacterInfo characterInfo2 = GetCharacterInfo(entry.ConversantID);
				FormattedText formattedText = FormattedText.Parse(entry.SubtitleText, database.emphasisSettings);
				CheckSequenceField(entry);
				string entrytag = database.GetEntrytag(entry.conversationID, entry.id, entrytagFormat);
				Subtitle subtitle = new Subtitle(characterInfo, characterInfo2, formattedText, entry.Sequence, entry.ResponseMenuSequence, entry, entrytag);
				List<Response> list = new List<Response>();
				List<Response> list2 = new List<Response>();
				if (includeLinks)
				{
					EvaluateLinks(entry, list, list2, new List<DialogueEntry>(), stopAtFirstValid);
				}
				return new ConversationState(subtitle, list.ToArray(), list2.ToArray(), entry.isGroup);
			}
			return null;
		}

		public ConversationState GetState(DialogueEntry entry)
		{
			return GetState(entry, includeLinks: true);
		}

		public void UpdateResponses(ConversationState state)
		{
			List<Response> list = new List<Response>();
			List<Response> list2 = new List<Response>();
			EvaluateLinks(state.subtitle.dialogueEntry, list, list2, new List<DialogueEntry>());
			state.npcResponses = list.ToArray();
			state.pcResponses = list2.ToArray();
		}

		private void SetDialogTable(int newConversationID)
		{
			if (currentConversationID != newConversationID)
			{
				currentConversationID = newConversationID;
				Lua.Run($"Dialog = Conversation[{newConversationID}].Dialog");
			}
		}

		private void CheckSequenceField(DialogueEntry entry)
		{
			if (string.IsNullOrEmpty(entry.Sequence) && !string.IsNullOrEmpty(entry.VideoFile) && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Dialogue entry '{1}' Video File field is assigned but Sequence is blank. Cutscenes now use Sequence field.", new object[2] { "Dialogue System", entry.DialogueText }));
			}
		}

		private void EvaluateLinks(DialogueEntry entry, List<Response> npcResponses, List<Response> pcResponses, List<DialogueEntry> visited, bool stopAtFirstValid = false)
		{
			if (entry == null || visited.Contains(entry))
			{
				return;
			}
			visited.Add(entry);
			for (int num = 4; num >= 0; num--)
			{
				EvaluateLinksAtPriority((ConditionPriority)num, entry, npcResponses, pcResponses, visited, stopAtFirstValid);
				if (npcResponses.Count > 0 || pcResponses.Count > 0)
				{
					break;
				}
			}
		}

		private void EvaluateLinksAtPriority(ConditionPriority priority, DialogueEntry entry, List<Response> npcResponses, List<Response> pcResponses, List<DialogueEntry> visited, bool stopAtFirstValid = false)
		{
			if (entry == null)
			{
				return;
			}
			for (int i = 0; i < entry.outgoingLinks.Count; i++)
			{
				Link link = entry.outgoingLinks[i];
				DialogueEntry dialogueEntry = database.GetDialogueEntry(link);
				if (dialogueEntry == null || (dialogueEntry.conditionPriority != priority && link.priority != priority))
				{
					continue;
				}
				CharacterType characterType = database.GetCharacterType(dialogueEntry.ActorID);
				bool flag = Lua.IsTrue(dialogueEntry.conditionsString, DialogueDebug.LogInfo, allowLuaExceptions) && (IsDialogueEntryValid == null || IsDialogueEntryValid(dialogueEntry));
				if (flag || (includeInvalidEntries && characterType == CharacterType.PC))
				{
					if (dialogueEntry.isGroup)
					{
						if (DialogueDebug.LogInfo)
						{
							Debug.Log(string.Format("{0}: Add Group ({1}): ID={2}:{3} '{4}' ({5})", "Dialogue System", GetActorName(database.GetActor(dialogueEntry.ActorID)), link.destinationConversationID, link.destinationDialogueID, dialogueEntry.Title, flag));
						}
						Lua.Run(dialogueEntry.userScript, DialogueDebug.LogInfo, allowLuaExceptions);
						for (int num = 4; num >= 0; num--)
						{
							int num2 = npcResponses.Count + pcResponses.Count;
							EvaluateLinksAtPriority((ConditionPriority)num, dialogueEntry, npcResponses, pcResponses, visited);
							if (npcResponses.Count + pcResponses.Count > num2)
							{
								break;
							}
						}
					}
					else
					{
						if (DialogueDebug.LogInfo)
						{
							Debug.Log(string.Format("{0}: Add Link ({1}): ID={2}:{3} '{4}' ({5})", "Dialogue System", GetActorName(database.GetActor(dialogueEntry.ActorID)), link.destinationConversationID, link.destinationDialogueID, GetLinkText(characterType, dialogueEntry), flag));
						}
						if (characterType == CharacterType.NPC)
						{
							npcResponses.Add(new Response(FormattedText.Parse(dialogueEntry.SubtitleText, database.emphasisSettings), dialogueEntry, flag));
						}
						else
						{
							string text = dialogueEntry.ResponseButtonText;
							if (emTagForOldResponses != EmTag.None)
							{
								string asString = Lua.Run(string.Format("return Conversation[{0}].Dialog[{1}].SimStatus", new object[2] { dialogueEntry.conversationID, dialogueEntry.id })).AsString;
								if (string.Equals(asString, "WasDisplayed"))
								{
									text = string.Format("[em{0}]{1}[/em{0}]", (int)emTagForOldResponses, text);
								}
							}
							if (emTagForInvalidResponses != EmTag.None && !flag)
							{
								text = string.Format("[em{0}]{1}[/em{0}]", (int)emTagForInvalidResponses, text);
							}
							pcResponses.Add(new Response(FormattedText.Parse(text, database.emphasisSettings), dialogueEntry, flag));
							DialogueLua.MarkDialogueEntryOffered(dialogueEntry);
						}
					}
					if (stopAtFirstValid)
					{
						break;
					}
				}
				else if (LinkTools.IsPassthroughOnFalse(dialogueEntry))
				{
					if (DialogueDebug.LogInfo)
					{
						Debug.Log(string.Format("{0}: Passthrough on False Link ({1}): ID={2}:{3} '{4}' Condition='{5}'", "Dialogue System", GetActorName(database.GetActor(dialogueEntry.ActorID)), link.destinationConversationID, link.destinationDialogueID, GetLinkText(characterType, dialogueEntry), dialogueEntry.conditionsString));
					}
					List<Response> list = new List<Response>();
					List<Response> list2 = new List<Response>();
					EvaluateLinks(dialogueEntry, list, list2, visited);
					npcResponses.AddRange(list);
					pcResponses.AddRange(list2);
				}
				else if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Block on False Link ({1}): ID={2}:{3} '{4}' Condition='{5}'", "Dialogue System", GetActorName(database.GetActor(dialogueEntry.ActorID)), link.destinationConversationID, link.destinationDialogueID, GetLinkText(characterType, dialogueEntry), dialogueEntry.conditionsString));
				}
			}
		}

		private string GetActorName(Actor actor)
		{
			return (actor == null) ? "null" : actor.Name;
		}

		private string GetLinkText(CharacterType characterType, DialogueEntry entry)
		{
			return (characterType != CharacterType.NPC) ? entry.ResponseButtonText : entry.SubtitleText;
		}

		private void SetParticipants(Conversation conversation, Transform actor, Transform conversant)
		{
			actorInfo = GetCharacterInfo(conversation.ActorID, actor);
			conversantInfo = GetCharacterInfo(conversation.ConversantID, conversant);
			DialogueLua.SetParticipants(actorInfo.Name, conversantInfo.Name, actorInfo.nameInDatabase, conversantInfo.nameInDatabase);
		}

		public CharacterInfo GetCharacterInfo(int id, Transform character)
		{
			if (!characterInfoCache.ContainsKey(id))
			{
				string actorName = OverrideActorName.GetActorName(character);
				Actor actor = (string.IsNullOrEmpty(actorName) ? null : database.GetActor(actorName));
				if (actor == null)
				{
					actor = database.GetActor(id);
				}
				string nameInDatabase = ((actor == null) ? string.Empty : actor.Name);
				int id2 = actor?.id ?? id;
				CharacterInfo value = new CharacterInfo(id2, nameInDatabase, character, database.GetCharacterType(id), GetPortrait(character, actor));
				characterInfoCache.Add(id, value);
			}
			return characterInfoCache[id];
		}

		public CharacterInfo GetCharacterInfo(int id)
		{
			return GetCharacterInfo(id, GetCharacterTransform(id));
		}

		private Transform GetCharacterTransform(int id)
		{
			if (id == actorInfo.id)
			{
				return actorInfo.transform;
			}
			if (id == conversantInfo.id)
			{
				return conversantInfo.transform;
			}
			return null;
		}

		private Texture2D GetPortrait(Transform character, Actor actor)
		{
			Texture2D texture2D = null;
			if (character != null)
			{
				OverrideActorName overrideActorName = OverrideActorName.GetOverrideActorName(character);
				if (overrideActorName != null)
				{
					texture2D = GetPortraitByActorName(overrideActorName.GetOverrideName());
				}
				if (texture2D == null)
				{
					texture2D = GetPortraitByActorName(character.name);
				}
			}
			if (texture2D == null && actor != null)
			{
				texture2D = GetPortraitByActorName(actor.Name);
				if (texture2D == null)
				{
					texture2D = actor.portrait;
				}
			}
			return texture2D;
		}

		private Texture2D GetPortraitByActorName(string actorName)
		{
			DialogueDebug.DebugLevel level = DialogueDebug.Level;
			DialogueDebug.Level = DialogueDebug.DebugLevel.Warning;
			string asString = DialogueLua.GetActorField(actorName, "Current Portrait").AsString;
			DialogueDebug.Level = level;
			if (string.IsNullOrEmpty(asString))
			{
				return null;
			}
			if (asString.StartsWith("pic="))
			{
				return database.GetActor(actorName)?.GetPortraitTexture(Tools.StringToInt(asString.Substring("pic=".Length)));
			}
			return DialogueManager.LoadAsset(asString) as Texture2D;
		}

		public void SetActorPortraitTexture(string actorName, Texture2D portraitTexture)
		{
			foreach (CharacterInfo value in characterInfoCache.Values)
			{
				if (string.Equals(value.Name, actorName) || string.Equals(value.nameInDatabase, actorName))
				{
					value.portrait = portraitTexture;
				}
			}
		}

		public string GetPCName()
		{
			if (database.IsPlayerID(actorInfo.id))
			{
				return actorInfo.Name;
			}
			if (database.IsPlayerID(conversantInfo.id))
			{
				return conversantInfo.Name;
			}
			return null;
		}

		public Texture2D GetPCTexture()
		{
			if (database.IsPlayerID(actorInfo.id))
			{
				return actorInfo.portrait;
			}
			if (database.IsPlayerID(conversantInfo.id))
			{
				return conversantInfo.portrait;
			}
			return null;
		}
	}
}
