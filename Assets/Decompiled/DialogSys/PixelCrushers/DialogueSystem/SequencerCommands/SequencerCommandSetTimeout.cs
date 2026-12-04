using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	[AddComponentMenu("")]
	public class SequencerCommandSetTimeout : SequencerCommand
	{
		public void Start()
		{
			float parameterAsFloat = GetParameterAsFloat(0, 0f);
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: SetTimeout({1})", "Dialogue System", parameterAsFloat));
			}
			if (DialogueManager.DisplaySettings != null && DialogueManager.DisplaySettings.inputSettings != null)
			{
				DialogueManager.DisplaySettings.inputSettings.responseTimeout = parameterAsFloat;
			}
			Stop();
		}
	}
}
