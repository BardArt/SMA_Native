using System;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime.Moddding
{
	[Serializable]
	public class InGameNameDesc
	{
		[Tooltip("Right now, the game is only compatible with English.")]
		public Language language = Language.en;

		[Tooltip("How this item will be called in the game by the player, UI, or NPCs.")]
		public string name;

		[Tooltip("How this level will be described in the game by the player, UI, or NPCs.")]
		[TextArea]
		public string desciption;
	}
}
