using System;
using UnityEngine;
using UnityEngine.Playables;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class BarkBehaviour : PlayableBehaviour
	{
		[Tooltip("Get bark text from a conversation.")]
		public bool useConversation = true;

		[Tooltip("Get the bark text from this conversation.")]
		[ConversationPopup(false)]
		public string conversation;

		[Tooltip("Bark this text.")]
		public string text;

		[Tooltip("(Optional) Barker is barking to this listener.")]
		public Transform listener;

		public string GetEditorBarkText()
		{
			if (!useConversation)
			{
				return text;
			}
			return "(From " + conversation + ")";
		}
	}
}
