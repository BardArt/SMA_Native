using System;
using System.Collections;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	[AddComponentMenu("")]
	public class SequencerCommandAudioWaitOnce : SequencerCommand
	{
		private static string _VarPrefix = "once_";

		private float _stopTime;

		private AudioSource _audioSource;

		private int _nextClipIndex = 2;

		private AudioClip _currentClip;

		private AudioClip _originalClip;

		private bool _restoreOriginalClip;

		public IEnumerator Start()
		{
			string audioClipName = GetParameter(0);
			Transform subject = GetSubject(1);
			_nextClipIndex = 2;
			if (audioClipName == null || audioClipName.Length < 1)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarningFormat("{0}: Sequencer: AudioWaitOnce(): no audio clip name given", "Dialogue System");
				}
				if (!hasNextClip())
				{
					Stop();
				}
			}
			if (DialogueDebug.LogInfo)
			{
				Debug.LogFormat("{0}: Sequencer: AudioWaitOnce({1})", "Dialogue System", GetParameters());
			}
			if (hasPlayedAlready(audioClipName) && DialogueDebug.LogInfo)
			{
				Debug.LogFormat("{0}: Sequencer: AudioWaitOnce(): clip {1} already played, skipping", "Dialogue System", audioClipName);
				if (!hasNextClip())
				{
					Stop();
				}
			}
			_audioSource = SequencerTools.GetAudioSource(subject);
			if (_audioSource == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarningFormat("{0}: Sequencer: AudioWaitOnce(): can't find or add AudioSource to {1}.", "Dialogue System", subject.name);
				}
				Stop();
			}
			else
			{
				_originalClip = _audioSource.clip;
				_stopTime = DialogueTime.time + 1f;
				yield return null;
				_originalClip = _audioSource.clip;
				TryAudioClip(audioClipName);
			}
		}

		private void TryAudioClip(string audioClipName)
		{
			try
			{
				AudioClip audioClip = ((!string.IsNullOrEmpty(audioClipName)) ? (DialogueManager.LoadAsset(audioClipName) as AudioClip) : null);
				if (audioClip == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarningFormat("{0}: Sequencer: AudioWaitOnce(): Clip '{1}' wasn't found.", "Dialogue System", audioClipName);
					}
					return;
				}
				if (IsAudioMuted())
				{
					if (DialogueDebug.LogInfo)
					{
						Debug.LogFormat("{0}: Sequencer: AudioWaitOnce(): waiting but not playing '{1}'; audio is muted.", "Dialogue System", audioClipName);
					}
				}
				else
				{
					if (hasPlayedAlready(audioClipName))
					{
						Debug.LogFormat("{0}: Sequencer: AudioWaitOnce(): clip {1} already played, skipping", "Dialogue System", audioClipName);
						_stopTime = DialogueTime.time;
						return;
					}
					if (DialogueDebug.LogInfo)
					{
						Debug.LogFormat("{0}: Sequencer: AudioWaitOnce(): playing '{1}'.", "Dialogue System", audioClipName);
					}
					_currentClip = audioClip;
					_audioSource.clip = audioClip;
					_audioSource.Play();
					markAsPlayedAlready(audioClipName);
				}
				_stopTime = DialogueTime.time + audioClip.length;
			}
			catch (Exception)
			{
				_stopTime = 0f;
			}
		}

		private string buildOnceVarName(string audioClipName)
		{
			return _VarPrefix + audioClipName;
		}

		private bool hasPlayedAlready(string audioClipName)
		{
			return DialogueLua.GetVariable(buildOnceVarName(audioClipName)).AsBool;
		}

		private void markAsPlayedAlready(string audioClipName)
		{
			DialogueLua.SetVariable(buildOnceVarName(audioClipName), true);
		}

		private bool hasNextClip()
		{
			return _nextClipIndex < base.Parameters.Length;
		}

		public void Update()
		{
			if (DialogueTime.time >= _stopTime)
			{
				if (hasNextClip())
				{
					TryAudioClip(GetParameter(_nextClipIndex));
					_nextClipIndex++;
				}
				else
				{
					Stop();
				}
			}
		}

		public void OnDialogueSystemPause()
		{
			if (!(_audioSource == null))
			{
				_audioSource.Pause();
			}
		}

		public void OnDialogueSystemUnpause()
		{
			if (!(_audioSource == null))
			{
				_audioSource.Play();
			}
		}

		public void OnDestroy()
		{
			if (_audioSource != null)
			{
				if (_audioSource.isPlaying && _audioSource.clip == _currentClip)
				{
					_audioSource.Stop();
				}
				if (_restoreOriginalClip)
				{
					_audioSource.clip = _originalClip;
				}
			}
		}
	}
}
