using RootMotion.Dynamics;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandMatarPuppet : SequencerCommand
	{
		public void Start()
		{
			try
			{
				bool parameterAsBool = GetParameterAsBool(0, defaultValue: true);
				PuppetMaster puppetMaster = ((!parameterAsBool) ? base.Sequencer.Listener.GetComponentEnRoot<PuppetMaster>() : base.Sequencer.Speaker.GetComponentEnRoot<PuppetMaster>());
				if (puppetMaster == null)
				{
					Debug.LogError("PuppetMaster no existe en objeto.", parameterAsBool ? base.Sequencer.Speaker : base.Sequencer.Listener);
				}
				else
				{
					puppetMaster.state = PuppetMaster.State.Dead;
				}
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
