using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class ShowAlertClip : PlayableAsset, ITimelineClipAsset
	{
		public ShowAlertBehaviour template = new ShowAlertBehaviour();

		public ClipCaps clipCaps => ClipCaps.None;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return ScriptPlayable<ShowAlertBehaviour>.Create(graph, template);
		}
	}
}
