using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class SetQuestStateClip : PlayableAsset, ITimelineClipAsset
	{
		public SetQuestStateBehaviour template = new SetQuestStateBehaviour();

		public ClipCaps clipCaps => ClipCaps.None;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<SetQuestStateBehaviour>.Create(graph, template);
		}
	}
}
