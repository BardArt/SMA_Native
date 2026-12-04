using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace PixelCrushers.DialogueSystem
{
	public class BarkMixerBehaviour : PlayableBehaviour
	{
		private HashSet<int> played = new HashSet<int>();

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			GameObject gameObject = playerData as GameObject;
			if (!gameObject)
			{
				return;
			}
			int inputCount = playable.GetInputCount();
			for (int i = 0; i < inputCount; i++)
			{
				float inputWeight = playable.GetInputWeight(i);
				if (inputWeight > 0.001f && !played.Contains(i))
				{
					played.Add(i);
					BarkBehaviour behaviour = ((ScriptPlayable<BarkBehaviour>)playable.GetInput(i)).GetBehaviour();
					if (Application.isPlaying)
					{
						if (behaviour.useConversation)
						{
							DialogueManager.Bark(behaviour.conversation, gameObject.transform, behaviour.listener);
						}
						else
						{
							DialogueManager.BarkString(behaviour.text, gameObject.transform, behaviour.listener);
						}
					}
					else
					{
						PreviewUI.ShowMessage(OverrideActorName.GetActorName(gameObject.transform) + " bark: " + behaviour.GetEditorBarkText(), 2f, 1);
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
