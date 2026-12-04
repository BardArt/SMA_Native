using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	[AddComponentMenu("")]
	public class SequencerCommandSwitchCamera : SequencerCommand
	{
		public void Start()
		{
			Transform subject = GetSubject(0);
			Camera camera = ((!(subject != null)) ? null : subject.GetComponent<Camera>());
			if (camera != null)
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Sequencer: SwitchCamera({1})", new object[2] { "Dialogue System", camera.name }));
				}
				base.Sequencer.SwitchCamera(camera);
			}
			else if (DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Sequencer: SwitchCamera({1}): Camera not found.", new object[2]
				{
					"Dialogue System",
					GetParameter(0)
				}));
			}
			Stop();
		}
	}
}
