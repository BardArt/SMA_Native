using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PixelCrushers.DialogueSystem
{
	[Serializable]
	public class StartConversationClip : PlayableAsset, ITimelineClipAsset
	{
		public StartConversationBehaviour template = new StartConversationBehaviour();

		public ExposedReference<Transform> conversant;

		public ClipCaps clipCaps => ClipCaps.None;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			ScriptPlayable<StartConversationBehaviour> scriptPlayable = ScriptPlayable<StartConversationBehaviour>.Create(graph, template);
			scriptPlayable.GetBehaviour().conversant = conversant.Resolve(graph.GetResolver());
			return scriptPlayable;
		}
	}
}
