using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandEreccion : SequencerCommand
	{
		public void Start()
		{
			try
			{
				bool parameterAsBool = GetParameterAsBool(1, defaultValue: true);
				Penis penis = ((!parameterAsBool) ? base.Sequencer.Listener.GetComponentEnRoot<Penis>(includeInactive: true) : base.Sequencer.Speaker.GetComponentEnRoot<Penis>(includeInactive: true));
				if (penis == null)
				{
					Debug.LogError("Penis no existe en objeto.", parameterAsBool ? base.Sequencer.Speaker : base.Sequencer.Listener);
					return;
				}
				float parameterAsFloat = GetParameterAsFloat(0, 0f);
				penis.SetErectionTarget(parameterAsFloat);
			}
			finally
			{
				Stop();
			}
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
