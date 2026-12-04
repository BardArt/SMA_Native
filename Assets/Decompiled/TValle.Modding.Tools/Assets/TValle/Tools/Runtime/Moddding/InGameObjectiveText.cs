using System;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime.Moddding
{
	[Serializable]
	public class InGameObjectiveText
	{
		[Tooltip("Right now, the game is only compatible with English.")]
		public Language language = Language.en;

		[Tooltip("Ex: 'Take a Phooto of her glutes'")]
		public string desc;

		[Tooltip("Ex: 'press NUM 3 to draw the camera and take a photo of her lower back'")]
		[TextArea]
		public string tips;
	}
}
