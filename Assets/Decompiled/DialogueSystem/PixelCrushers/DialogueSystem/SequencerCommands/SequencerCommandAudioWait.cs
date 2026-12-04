using System;
using System.Collections;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	[AddComponentMenu("")]
	public class SequencerCommandAudioWait : SequencerCommand
	{
		private float stopTime;

		private AudioSource audioSource;

		private int nextClipIndex = 2;

		private AudioClip currentClip;

		private AudioClip originalClip;

		private bool restoreOriginalClip;

		public IEnumerator Start()
		{
			string audioClipName = GetParameter(0);
			Transform subject = GetSubject(1);
			nextClipIndex = 2;
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: AudioWait({1})", new object[2]
				{
					"Dialogue System",
					GetParameters()
				}));
			}
			audioSource = SequencerTools.GetAudioSource(subject);
			if (audioSource == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: AudioWait() command: can't find or add AudioSource to {1}.", new object[2] { "Dialogue System", subject.name }));
				}
				Stop();
			}
			else
			{
				originalClip = audioSource.clip;
				stopTime = DialogueTime.time + 1f;
				yield return null;
				originalClip = audioSource.clip;
				TryAudioClip(audioClipName);
			}
		}

		private void TryAudioClip(string audioClipName)
		{
			try
			{
				AudioClip audioClip = (string.IsNullOrEmpty(audioClipName) ? null : (DialogueManager.LoadAsset(audioClipName) as AudioClip));
				if (audioClip == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Sequencer: AudioWait() command: Clip '{1}' wasn't found.", new object[2] { "Dialogue System", audioClipName }));
					}
				}
				else if (IsAudioMuted())
				{
					if (DialogueDebug.LogInfo)
					{
						Debug.Log(string.Format("{0}: Sequencer: AudioWait(): waiting but not playing '{1}'; audio is muted.", new object[2] { "Dialogue System", audioClipName }));
					}
				}
				else
				{
					if (DialogueDebug.LogInfo)
					{
						Debug.Log(string.Format("{0}: Sequencer: AudioWait(): playing '{1}'.", new object[2] { "Dialogue System", audioClipName }));
					}
					currentClip = audioClip;
					audioSource.clip = audioClip;
					audioSource.Play();
				}
				stopTime = DialogueTime.time + audioClip.length;
			}
			catch (Exception)
			{
				stopTime = 0f;
			}
		}

		public void Update()
		{
			if (DialogueTime.time >= stopTime)
			{
				if (nextClipIndex < base.Parameters.Length)
				{
					TryAudioClip(GetParameter(nextClipIndex));
					nextClipIndex++;
				}
				else
				{
					Stop();
				}
			}
		}

		public void OnDialogueSystemPause()
		{
			if (!(audioSource == null))
			{
				audioSource.Pause();
			}
		}

		public void OnDialogueSystemUnpause()
		{
			if (!(audioSource == null))
			{
				audioSource.Play();
			}
		}

		public void OnDestroy()
		{
			if (audioSource != null)
			{
				if (audioSource.isPlaying && audioSource.clip == currentClip)
				{
					audioSource.Stop();
				}
				if (restoreOriginalClip)
				{
					audioSource.clip = originalClip;
				}
			}
		}
	}
}
