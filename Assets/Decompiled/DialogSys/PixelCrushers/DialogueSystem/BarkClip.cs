using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class BarkClip : PlayableAsset, ITimelineClipAsset
	{
		public BarkBehaviour template = new BarkBehaviour();

		public ExposedReference<Transform> listener;

		public ClipCaps clipCaps => ClipCaps.None;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			ScriptPlayable<BarkBehaviour> scriptPlayable = ScriptPlayable<BarkBehaviour>.Create(graph, template);
			scriptPlayable.GetBehaviour().listener = listener.Resolve(graph.GetResolver());
			return scriptPlayable;
		}
	}
}
