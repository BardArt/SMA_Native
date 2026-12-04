using System;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class QuestCondition
	{
		public string questName = string.Empty;

		[QuestState]
		[BitMask(typeof(QuestState))]
		public QuestState questState;

		public bool IsTrue => string.IsNullOrEmpty(questName) || QuestLog.IsQuestInStateMask(questName, questState);
	}
}
