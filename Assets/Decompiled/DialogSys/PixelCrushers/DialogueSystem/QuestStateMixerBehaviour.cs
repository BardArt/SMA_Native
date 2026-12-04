using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace PixelCrushers.DialogueSystem
{
	public class QuestStateMixerBehaviour : PlayableBehaviour
	{
		private HashSet<int> played = new HashSet<int>();

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			int inputCount = playable.GetInputCount();
			for (int i = 0; i < inputCount; i++)
			{
				float inputWeight = playable.GetInputWeight(i);
				if (inputWeight > 0.001f && !played.Contains(i))
				{
					played.Add(i);
					SetQuestStateBehaviour behaviour = ((ScriptPlayable<SetQuestStateBehaviour>)playable.GetInput(i)).GetBehaviour();
					if (Application.isPlaying)
					{
						if (behaviour.setQuestState)
						{
							QuestLog.SetQuestState(behaviour.quest, behaviour.questState);
						}
						if (behaviour.setQuestEntryState)
						{
							QuestLog.SetQuestEntryState(behaviour.quest, behaviour.questEntryNumber, behaviour.questEntryState);
						}
						continue;
					}
					string text = string.Empty;
					if (behaviour.setQuestState)
					{
						text = "Set quest " + behaviour.quest + " to " + behaviour.questState;
						if (behaviour.setQuestEntryState)
						{
							text = text + " and entry #" + behaviour.questEntryNumber + " to " + behaviour.questEntryState;
						}
					}
					else if (behaviour.setQuestEntryState)
					{
						text = "Set quest " + behaviour.quest + " entry #" + behaviour.questEntryNumber + " to " + behaviour.questEntryState;
					}
					if (!string.IsNullOrEmpty(text))
					{
						PreviewUI.ShowMessage(text, 2f, -2);
					}
				}
				else if (inputWeight <= 0.001f && played.Contains(i))
				{
					played.Remove(i);
				}
			}
		}

		public override void OnGraphStart(Playable playable)
		{
			base.OnGraphStart(playable);
			played.Clear();
		}

		public override void OnGraphStop(Playable playable)
		{
			base.OnGraphStop(playable);
			played.Clear();
		}
	}
}
