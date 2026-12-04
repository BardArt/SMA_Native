using System;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	[AddComponentMenu("")]
	public class SequencerCommandVoice : SequencerCommand
	{
		private float stopTime;

		private Transform subject;

		private string finalClipName = string.Empty;

		private Animation anim;

		private AudioSource audioSource;

		public void Start()
		{
			string parameter = GetParameter(0);
			string parameter2 = GetParameter(1);
			finalClipName = GetParameter(2);
			subject = GetSubject(3);
			anim = ((!(subject == null)) ? subject.GetComponent<Animation>() : null);
			AudioClip audioClip = (string.IsNullOrEmpty(parameter) ? null : (DialogueManager.LoadAsset(parameter) as AudioClip));
			if (subject == null || anim == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: Voice({1}, {2}, {3}, {4}) command: No Animation component found on {3}.", "Dialogue System", parameter, parameter2, finalClipName, (!(subject != null)) ? GetParameter(2) : subject.name));
				}
				return;
			}
			if (audioClip == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: Voice({1}, {2}, {3}, {4}) command: Clip is null.", "Dialogue System", parameter, parameter2, finalClipName, subject.name));
				}
				return;
			}
			if (string.IsNullOrEmpty(parameter2))
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: Voice({1}, {2}, {3}, {4}) command: Animation name is blank.", "Dialogue System", parameter, parameter2, finalClipName, subject.name));
				}
				return;
			}
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: Voice({1}, {2}, {3}, {4})", "Dialogue System", parameter, parameter2, finalClipName, Tools.GetObjectName(subject)));
			}
			audioSource = SequencerTools.GetAudioSource(subject);
			if (audioSource == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: Voice() command: can't find or add AudioSource to {1}.", new object[2] { "Dialogue System", subject.name }));
				}
				return;
			}
			if (IsAudioMuted())
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Sequencer: Voice({1}, {2}, {3}, {4}): Audio is muted; not playing it.", "Dialogue System", parameter, parameter2, finalClipName, Tools.GetObjectName(subject)));
				}
			}
			else
			{
				audioSource.clip = audioClip;
				audioSource.Play();
			}
			anim.CrossFade(parameter2);
			try
			{
				stopTime = DialogueTime.time + Mathf.Max(0.1f, anim[parameter2].length - 0.3f);
				if (audioClip.length > anim[parameter2].length)
				{
					stopTime = DialogueTime.time + audioClip.length;
				}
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
				Stop();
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
			if (subject != null && anim != null)
			{
				if (!string.IsNullOrEmpty(finalClipName))
				{
					anim.CrossFade(finalClipName);
				}
				else if (anim.clip != null)
				{
					anim.CrossFade(anim.clip.name);
				}
			}
			if (audioSource != null && DialogueTime.time < stopTime)
			{
				audioSource.Stop();
			}
		}
	}
}
