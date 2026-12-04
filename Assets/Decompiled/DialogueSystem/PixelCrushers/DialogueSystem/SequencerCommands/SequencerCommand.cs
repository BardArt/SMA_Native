using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public abstract class SequencerCommand : MonoBehaviour
	{
		public bool IsPlaying { get; protected set; }

		protected Sequencer Sequencer { get; private set; }

		protected string[] Parameters { get; private set; }

		public string endMessage { get; private set; }

		public void Initialize(Sequencer sequencer, string endMessage, params string[] parameters)
		{
			Sequencer = sequencer;
			this.endMessage = endMessage;
			Parameters = parameters;
			IsPlaying = true;
		}

		public void Initialize(Sequencer sequencer, params string[] parameters)
		{
			Initialize(sequencer, null, parameters);
		}

		protected void Stop()
		{
			IsPlaying = false;
		}

		protected Transform GetSubject(string specifier, Transform defaultSubject = null)
		{
			return SequencerTools.GetSubject(specifier, Sequencer.Speaker, Sequencer.Listener, defaultSubject);
		}

		protected Transform GetSubject(int i, Transform defaultSubject = null)
		{
			return GetSubject(GetParameter(i), defaultSubject);
		}

		protected string GetParameter(int i, string defaultValue = null)
		{
			return SequencerTools.GetParameter(Parameters, i, defaultValue);
		}

		protected T GetParameterAs<T>(int i, T defaultValue)
		{
			return SequencerTools.GetParameterAs(Parameters, i, defaultValue);
		}

		protected float GetParameterAsFloat(int i, float defaultValue = 0f)
		{
			return GetParameterAs(i, defaultValue);
		}

		protected int GetParameterAsInt(int i, int defaultValue = 0)
		{
			return GetParameterAs(i, defaultValue);
		}

		protected bool GetParameterAsBool(int i, bool defaultValue = false)
		{
			return GetParameterAs(i, defaultValue);
		}

		protected string GetParameters()
		{
			return string.Join(",", Parameters);
		}

		protected bool IsAudioMuted()
		{
			return SequencerTools.IsAudioMuted();
		}
	}
}
