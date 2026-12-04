namespace PixelCrushers.DialogueSystem
{
	public class ConversationState
	{
		public Subtitle subtitle;

		public Response[] npcResponses;

		public Response[] pcResponses;

		public bool HasNPCResponse => npcResponses != null && npcResponses.Length > 0;

		public Response FirstNPCResponse => (!HasNPCResponse) ? null : npcResponses[0];

		public bool HasPCResponses => pcResponses != null && pcResponses.Length > 0;

		public bool HasPCAutoResponse => pcResponses != null && pcResponses.Length == 1 && !pcResponses[0].formattedText.forceMenu;

		public Response PCAutoResponse => (!HasPCAutoResponse) ? null : pcResponses[0];

		public bool HasAnyResponses => HasNPCResponse || HasPCResponses;

		public bool IsGroup { get; set; }

		public ConversationState(Subtitle subtitle, Response[] npcResponses, Response[] pcResponses, bool isGroup = false)
		{
			this.subtitle = subtitle;
			this.npcResponses = npcResponses;
			this.pcResponses = pcResponses;
			IsGroup = isGroup;
		}
	}
}
