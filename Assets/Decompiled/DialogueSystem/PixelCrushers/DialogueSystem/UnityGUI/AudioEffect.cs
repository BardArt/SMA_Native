using System.Collections;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.UnityGUI
{
	[AddComponentMenu("Dialogue System/UI/Unity GUI/Controls/Effects/Audio Effect (Unity GUI)")]
	public class AudioEffect : GUIEffect
	{
		private AudioSource myAudio;

		public void Awake()
		{
			myAudio = GetComponent<AudioSource>();
		}

		public override IEnumerator Play()
		{
			if (myAudio != null)
			{
				myAudio.Play();
			}
			yield return null;
		}
	}
}
