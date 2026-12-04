using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public class ActiveConversationRecord
	{
		public IDialogueUI originalDialogueUI;

		public DisplaySettings originalDisplaySettings;

		public bool isOverrideUIPrefab;

		public Transform Actor { get; set; }

		public Transform Conversant { get; set; }

		public ConversationController ConversationController { get; set; }

		public ConversationModel ConversationModel => (ConversationController == null) ? null : ConversationController.ConversationModel;

		public ConversationView ConversationView => (ConversationController == null) ? null : ConversationController.ConversationView;

		public bool IsConversationActive => ConversationController != null && ConversationController.IsActive;
	}
}
