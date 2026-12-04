using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public static class BarkController
	{
		private static Dictionary<Transform, int> currentBarkPriority;

		public static Sequencer LastSequencer { get; private set; }

		static BarkController()
		{
			currentBarkPriority = new Dictionary<Transform, int>();
			LastSequencer = null;
		}

		private static int GetSpeakerCurrentBarkPriority(Transform speaker)
		{
			return currentBarkPriority.ContainsKey(speaker) ? currentBarkPriority[speaker] : 0;
		}

		private static void SetSpeakerCurrentBarkPriority(Transform speaker, int priority)
		{
			if (currentBarkPriority.ContainsKey(speaker))
			{
				currentBarkPriority[speaker] = priority;
			}
			else
			{
				currentBarkPriority.Add(speaker, priority);
			}
		}

		private static int GetEntryBarkPriority(DialogueEntry entry)
		{
			return (entry != null) ? Field.LookupInt(entry.fields, "Priority") : 0;
		}

		public static IEnumerator Bark(string conversationTitle, Transform speaker, Transform listener, BarkHistory barkHistory, DialogueDatabase database = null, bool stopAtFirstValid = false)
		{
			if (CheckDontBarkDuringConversation())
			{
				yield break;
			}
			bool barked = false;
			if (string.IsNullOrEmpty(conversationTitle) && DialogueDebug.LogWarnings)
			{
				Debug.Log(string.Format("{0}: Bark (speaker={1}, listener={2}): conversation title is blank", new object[3] { "Dialogue System", speaker, listener }), speaker);
			}
			if (speaker == null)
			{
				speaker = DialogueManager.Instance.FindActorTransformFromConversation(conversationTitle, "Actor");
			}
			if (speaker == null && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' speaker is null", "Dialogue System", speaker, listener, conversationTitle));
			}
			if (string.IsNullOrEmpty(conversationTitle) || speaker == null)
			{
				yield break;
			}
			IBarkUI barkUI = speaker.GetComponentInChildren(typeof(IBarkUI)) as IBarkUI;
			if (barkUI == null && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' speaker has no bark UI", "Dialogue System", speaker, listener, conversationTitle), speaker);
			}
			ConversationModel conversationModel = new ConversationModel(stopAtFirstValid: stopAtFirstValid || (barkHistory != null && barkHistory.order == BarkOrder.FirstValid), database: database ?? DialogueManager.MasterDatabase, title: conversationTitle, actor: speaker, conversant: listener, allowLuaExceptions: DialogueManager.AllowLuaExceptions, isDialogueEntryValid: DialogueManager.IsDialogueEntryValid);
			ConversationState firstState = conversationModel.FirstState;
			if (firstState == null && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' has no START entry", "Dialogue System", speaker, listener, conversationTitle), speaker);
			}
			if (firstState != null && !firstState.HasAnyResponses && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' has no valid bark at this time", "Dialogue System", speaker, listener, conversationTitle), speaker);
			}
			if (firstState == null || !firstState.HasAnyResponses)
			{
				yield break;
			}
			try
			{
				Response[] responses = ((!firstState.HasNPCResponse) ? firstState.pcResponses : firstState.npcResponses);
				int index = (barkHistory ?? new BarkHistory(BarkOrder.Random)).GetNextIndex(responses.Length);
				DialogueEntry barkEntry = responses[index].destinationEntry;
				if (barkEntry == null && DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' bark entry is null", "Dialogue System", speaker, listener, conversationTitle), speaker);
				}
				if (barkEntry == null)
				{
					yield break;
				}
				int priority = GetEntryBarkPriority(barkEntry);
				if (priority < GetSpeakerCurrentBarkPriority(speaker))
				{
					if (DialogueDebug.LogInfo)
					{
						Debug.Log(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' currently barking a higher priority bark", "Dialogue System", speaker, listener, conversationTitle), speaker);
					}
					yield break;
				}
				SetSpeakerCurrentBarkPriority(speaker, priority);
				barked = true;
				InformParticipants("OnBarkStart", speaker, listener);
				ConversationState barkState = conversationModel.GetState(barkEntry, includeLinks: false);
				if (barkState == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' can't find a valid dialogue entry", "Dialogue System", speaker, listener, conversationTitle), speaker);
					}
					yield break;
				}
				if (firstState.HasNPCResponse)
				{
					CharacterInfo tempInfo = barkState.subtitle.speakerInfo;
					barkState.subtitle.speakerInfo = barkState.subtitle.listenerInfo;
					barkState.subtitle.listenerInfo = tempInfo;
				}
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}'", "Dialogue System", speaker, listener, barkState.subtitle.formattedText.text), speaker);
				}
				InformParticipantsLine("OnBarkLine", speaker, barkState.subtitle);
				if ((barkUI == null || !(barkUI as MonoBehaviour).enabled) && DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' bark UI is null or disabled", "Dialogue System", speaker, listener, barkState.subtitle.formattedText.text), speaker);
				}
				if (barkUI != null && (barkUI as MonoBehaviour).enabled)
				{
					barkUI.Bark(barkState.subtitle);
				}
				Sequencer sequencer = (LastSequencer = PlayBarkSequence(barkState.subtitle, speaker, listener));
				while ((sequencer != null && sequencer.IsPlaying) || (barkUI != null && barkUI.IsPlaying))
				{
					yield return null;
				}
				if (sequencer != null)
				{
					Object.Destroy(sequencer);
				}
			}
			finally
			{
				if (barked)
				{
					InformParticipants("OnBarkEnd", speaker, listener);
					SetSpeakerCurrentBarkPriority(speaker, 0);
				}
			}
		}

		private static Sequencer PlayBarkSequence(Subtitle subtitle, Transform speaker, Transform listener)
		{
			if (!string.IsNullOrEmpty(subtitle.sequence))
			{
				string text = subtitle.sequence;
				if (text.Contains("{{end}}"))
				{
					string text2 = subtitle.formattedText.text;
					int num = ((!string.IsNullOrEmpty(text2)) ? Tools.StripRichTextCodes(text2).Length : 0);
					text = text.Replace("{{end}}", Mathf.Max(DialogueManager.DisplaySettings.GetMinSubtitleSeconds(), (float)num / Mathf.Max(1f, DialogueManager.DisplaySettings.GetSubtitleCharsPerSecond())).ToString());
				}
				return DialogueManager.PlaySequence(text, speaker, listener, informParticipants: false, destroyWhenDone: false, subtitle.entrytag);
			}
			return null;
		}

		public static IEnumerator Bark(Subtitle subtitle, Transform speaker, Transform listener, IBarkUI barkUI)
		{
			if (CheckDontBarkDuringConversation() || subtitle == null || subtitle.speakerInfo == null)
			{
				yield break;
			}
			int priority = GetEntryBarkPriority(subtitle.dialogueEntry);
			if (priority < GetSpeakerCurrentBarkPriority(speaker))
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' currently barking a higher priority bark", "Dialogue System", speaker, listener, subtitle.formattedText.text), speaker);
				}
				yield break;
			}
			SetSpeakerCurrentBarkPriority(speaker, priority);
			InformParticipants("OnBarkStart", speaker, listener);
			InformParticipantsLine("OnBarkLine", speaker, subtitle);
			if (barkUI == null && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' speaker has no bark UI", "Dialogue System", speaker, listener, subtitle.formattedText.text), speaker);
			}
			if ((barkUI == null || !(barkUI as MonoBehaviour).enabled) && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' bark UI is null or disabled", "Dialogue System", speaker, listener, subtitle.formattedText.text), speaker);
			}
			if (barkUI != null && (barkUI as MonoBehaviour).enabled)
			{
				barkUI.Bark(subtitle);
			}
			Sequencer sequencer = (LastSequencer = PlayBarkSequence(subtitle, speaker, listener));
			while ((sequencer != null && sequencer.IsPlaying) || (barkUI != null && barkUI.IsPlaying))
			{
				yield return null;
			}
			if (sequencer != null)
			{
				Object.Destroy(sequencer);
			}
			InformParticipants("OnBarkEnd", speaker, listener);
			SetSpeakerCurrentBarkPriority(speaker, 0);
		}

		public static IEnumerator Bark(Subtitle subtitle, bool skipSequence = false)
		{
			if (CheckDontBarkDuringConversation() || subtitle == null || subtitle.speakerInfo == null)
			{
				yield break;
			}
			Transform speaker = subtitle.speakerInfo.transform;
			Transform listener = ((subtitle.listenerInfo == null) ? null : subtitle.listenerInfo.transform);
			int priority = GetEntryBarkPriority(subtitle.dialogueEntry);
			if (priority < GetSpeakerCurrentBarkPriority(speaker))
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' currently barking a higher priority bark", "Dialogue System", speaker, listener, subtitle.formattedText.text), speaker);
				}
				yield break;
			}
			SetSpeakerCurrentBarkPriority(speaker, priority);
			InformParticipants("OnBarkStart", speaker, listener);
			InformParticipantsLine("OnBarkLine", speaker, subtitle);
			IBarkUI barkUI = speaker.GetComponentInChildren(typeof(IBarkUI)) as IBarkUI;
			if (barkUI == null && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' speaker has no bark UI", "Dialogue System", speaker, listener, subtitle.formattedText.text), speaker);
			}
			if ((barkUI == null || !(barkUI as MonoBehaviour).enabled) && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Bark (speaker={1}, listener={2}): '{3}' bark UI is null or disabled", "Dialogue System", speaker, listener, subtitle.formattedText.text), speaker);
			}
			if (barkUI != null && (barkUI as MonoBehaviour).enabled)
			{
				barkUI.Bark(subtitle);
			}
			Sequencer sequencer = null;
			if (!skipSequence && !string.IsNullOrEmpty(subtitle.sequence))
			{
				sequencer = DialogueManager.PlaySequence(subtitle.sequence, speaker, listener, informParticipants: false, destroyWhenDone: false, subtitle.entrytag);
			}
			LastSequencer = sequencer;
			while ((sequencer != null && sequencer.IsPlaying) || (barkUI != null && barkUI.IsPlaying))
			{
				yield return null;
			}
			if (sequencer != null)
			{
				Object.Destroy(sequencer);
			}
			InformParticipants("OnBarkEnd", speaker, listener);
			SetSpeakerCurrentBarkPriority(speaker, 0);
		}

		private static bool CheckDontBarkDuringConversation()
		{
			return DialogueManager.IsConversationActive && DialogueManager.DisplaySettings != null && DialogueManager.DisplaySettings.barkSettings != null && !DialogueManager.DisplaySettings.barkSettings.allowBarksDuringConversations;
		}

		private static void InformParticipants(string message, Transform speaker, Transform listener)
		{
			if (speaker != null)
			{
				speaker.BroadcastMessage(message, speaker, SendMessageOptions.DontRequireReceiver);
				if (listener != null && listener != speaker)
				{
					listener.BroadcastMessage(message, speaker, SendMessageOptions.DontRequireReceiver);
				}
			}
			Transform transform = DialogueManager.Instance.transform;
			if (transform != speaker && transform != listener)
			{
				DialogueManager.Instance.BroadcastMessage(message, speaker, SendMessageOptions.DontRequireReceiver);
			}
		}

		private static void InformParticipantsLine(string message, Transform speaker, Subtitle subtitle)
		{
			if (speaker != null)
			{
				speaker.BroadcastMessage(message, subtitle, SendMessageOptions.DontRequireReceiver);
			}
			Transform transform = DialogueManager.Instance.transform;
			if (transform != speaker)
			{
				DialogueManager.Instance.BroadcastMessage(message, subtitle, SendMessageOptions.DontRequireReceiver);
			}
		}
	}
}
