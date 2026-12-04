using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace PixelCrushers.DialogueSystem
{
	public class AlertMixerBehaviour : PlayableBehaviour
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
					ScriptPlayable<ShowAlertBehaviour> playable2 = (ScriptPlayable<ShowAlertBehaviour>)playable.GetInput(i);
					ShowAlertBehaviour behaviour = playable2.GetBehaviour();
					string message = behaviour.message;
					float duration = (behaviour.useTextLengthForDuration ? 0f : ((float)playable2.GetDuration()));
					if (Application.isPlaying)
					{
						DialogueManager.ShowAlert(message, duration);
					}
					else
					{
						PreviewUI.ShowMessage(message, duration, -1);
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
