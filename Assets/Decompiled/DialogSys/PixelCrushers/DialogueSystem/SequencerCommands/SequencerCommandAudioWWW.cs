using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	[AddComponentMenu("")]
	public class SequencerCommandAudioWWW : SequencerCommand
	{
		private enum State
		{
			Idle,
			Loading,
			Playing
		}

		private State state;

		private AudioSource audioSource;

		private Queue<string> audioURLs = new Queue<string>();

		private WWW www;

		private float stopTime;

		public void Start()
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: AudioWWW({1}).", new object[2]
				{
					"Dialogue System",
					string.Join(", ", base.Parameters)
				}));
			}
			for (int i = 0; i < base.Parameters.Length - 1; i++)
			{
				string parameter = GetParameter(i);
				if (!string.IsNullOrEmpty(parameter))
				{
					audioURLs.Enqueue(parameter);
				}
			}
			Transform transform = null;
			string text = ((base.Parameters.Length != 0) ? GetParameter(base.Parameters.Length - 1) : string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				transform = GetSubject(base.Parameters.Length - 1);
				if (transform == null)
				{
					transform = base.Sequencer.Speaker;
					audioURLs.Enqueue(text);
				}
			}
			if (audioURLs.Count == 0)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: AudioWWW(): No URLs specified.", new object[1] { "Dialogue System" }));
				}
				Stop();
				return;
			}
			AudioSource audioSource = SequencerTools.GetAudioSource(transform);
			if (audioSource == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: AudioWWW(): can't find or add AudioSource to {1}.", new object[2]
					{
						"Dialogue System",
						Tools.GetGameObjectName(transform)
					}));
				}
				Stop();
				return;
			}
			if (Tools.ApproximatelyZero(audioSource.volume))
			{
				audioSource.volume = 1f;
			}
			if (IsAudioMuted() && DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: AudioWWW({1}): audio is muted; waiting but not playing.", new object[2]
				{
					"Dialogue System",
					string.Join(", ", base.Parameters)
				}));
			}
		}

		public void Update()
		{
			switch (state)
			{
			case State.Idle:
				LoadNextAudio();
				break;
			case State.Loading:
				CheckLoadProgress();
				break;
			case State.Playing:
				CheckPlayProgress();
				break;
			}
		}

		private void LoadNextAudio()
		{
			if (audioURLs.Count > 0)
			{
				string text = audioURLs.Dequeue();
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				if (text.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase))
				{
					if (DialogueDebug.LogInfo)
					{
						Debug.Log(string.Format("{0}: AudioWWW(): Retrieving {1}", new object[2] { "Dialogue System", text }));
					}
					www = new WWW(text);
					if (www != null)
					{
						state = State.Loading;
					}
					else if (DialogueDebug.LogInfo)
					{
						Debug.Log(string.Format("{0}: AudioWWW(): Failed to retrieve {1}", new object[2] { "Dialogue System", text }));
					}
				}
				else if (DialogueDebug.LogWarnings)
				{
					Debug.Log(string.Format("{0}: AudioWWW(): Sorry, the player only supports .ogg files. Can't load {1}", new object[2] { "Dialogue System", text }));
				}
			}
			else
			{
				Stop();
			}
		}

		private void CheckLoadProgress()
		{
			if (!www.isDone)
			{
				return;
			}
			AudioClip audioClip = www.GetAudioClip(threeD: false);
			if (audioClip != null)
			{
				if (!IsAudioMuted())
				{
					audioSource.PlayOneShot(audioClip);
				}
				stopTime = DialogueTime.time + audioClip.length;
				state = State.Playing;
			}
			else
			{
				state = State.Idle;
			}
		}

		private void CheckPlayProgress()
		{
			if (DialogueTime.time >= stopTime)
			{
				state = State.Idle;
			}
		}

		private void OnDestroy()
		{
			if (audioSource != null && audioSource.isPlaying)
			{
				audioSource.Stop();
			}
		}
	}
}
