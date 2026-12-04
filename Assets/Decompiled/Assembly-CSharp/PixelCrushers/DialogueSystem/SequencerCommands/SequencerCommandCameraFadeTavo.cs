using System;
using Assets;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandCameraFadeTavo : SequencerCommand
	{
		public void Start()
		{
			try
			{
				string text = GetParameter(0, string.Empty).ToLowerInvariant();
				float parameterAsFloat = GetParameterAsFloat(1, 2f);
				if (!(text == "in"))
				{
					if (!(text == "out"))
					{
						throw new ArgumentOutOfRangeException(text.ToString());
					}
					CameraFade.FadeOutMain(parameterAsFloat);
				}
				else
				{
					CameraFade.FadeInMain(parameterAsFloat);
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
