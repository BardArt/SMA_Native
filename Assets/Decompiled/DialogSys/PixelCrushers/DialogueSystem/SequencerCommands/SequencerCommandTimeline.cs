using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandTimeline : SequencerCommand
	{
		private PlayableDirector playableDirector;

		private TimelineAsset timelineAsset;

		private bool nostop;

		private bool mustDestroyPlayableDirector;

		public IEnumerator Start()
		{
			string text = GetParameter(0).ToLower();
			Transform subject = GetSubject(1, base.Sequencer.Speaker);
			bool flag = string.Equals(GetParameter(2), "nowait", StringComparison.OrdinalIgnoreCase) || string.Equals(GetParameter(3), "nowait", StringComparison.OrdinalIgnoreCase);
			nostop = string.Equals(GetParameter(2), "nostop", StringComparison.OrdinalIgnoreCase) || string.Equals(GetParameter(3), "nostop", StringComparison.OrdinalIgnoreCase);
			playableDirector = ((subject != null) ? subject.GetComponent<PlayableDirector>() : null);
			this.timelineAsset = DialogueManager.LoadAsset(GetParameter(1), typeof(TimelineAsset)) as TimelineAsset;
			if (this.timelineAsset != null)
			{
				playableDirector = new GameObject(GetParameter(1), typeof(PlayableDirector)).GetComponent<PlayableDirector>();
				playableDirector.playableAsset = this.timelineAsset;
				mustDestroyPlayableDirector = true;
			}
			if (playableDirector == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning("Dialogue System: Sequencer: Timeline(" + GetParameters() + "): Can't find playable director '" + GetParameter(0) + "'.");
				}
			}
			else if (playableDirector.playableAsset == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning("Dialogue System: Sequencer: Timeline(" + GetParameters() + "): No timeline asset is assigned to the Playable Director.", playableDirector);
				}
			}
			else
			{
				int num;
				switch (text)
				{
				default:
					num = ((text == "stop") ? 1 : 0);
					break;
				case "play":
				case "pause":
				case "resume":
					num = 1;
					break;
				}
				if (num == 0)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning("Dialogue System: Sequencer: Timeline(" + GetParameters() + "): Invalid mode '" + text + "'. Expected 'play', 'pause', 'resume', or 'stop'.");
					}
				}
				else
				{
					if (DialogueDebug.LogInfo)
					{
						Debug.Log("Dialogue System: Sequencer: Timeline(" + GetParameters() + ")");
					}
					TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
					if (timelineAsset != null)
					{
						for (int i = 2; i < base.Parameters.Length; i++)
						{
							string parameter = GetParameter(i);
							if (parameter.Contains(":"))
							{
								int num2 = parameter.IndexOf(":");
								int index = Tools.StringToInt(parameter.Substring(0, num2));
								string str = parameter.Substring(num2 + 1);
								TrackAsset outputTrack = timelineAsset.GetOutputTrack(index);
								if (outputTrack != null)
								{
									playableDirector.SetGenericBinding(outputTrack, Tools.GameObjectHardFind(str));
								}
							}
						}
					}
					switch (text)
					{
					case "play":
					{
						playableDirector.Play();
						double endTime = (flag ? 0.0 : ((double)DialogueTime.time + playableDirector.playableAsset.duration));
						while ((double)DialogueTime.time < endTime)
						{
							yield return null;
						}
						break;
					}
					case "pause":
						playableDirector.Pause();
						nostop = true;
						break;
					case "resume":
					{
						playableDirector.Resume();
						double resumedEndTime = (flag ? 0.0 : ((double)DialogueTime.time + playableDirector.playableAsset.duration - playableDirector.time));
						while ((double)DialogueTime.time < resumedEndTime)
						{
							yield return null;
						}
						break;
					}
					case "stop":
						playableDirector.Stop();
						nostop = false;
						break;
					}
				}
			}
			Stop();
		}

		public void OnDestroy()
		{
			if (playableDirector != null && !nostop)
			{
				playableDirector.Stop();
				if (mustDestroyPlayableDirector)
				{
					UnityEngine.Object.Destroy(playableDirector.gameObject);
				}
			}
		}
	}
}
