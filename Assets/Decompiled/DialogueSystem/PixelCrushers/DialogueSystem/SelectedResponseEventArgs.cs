using System;

namespace PixelCrushers.DialogueSystem
{
	public class SelectedResponseEventArgs : EventArgs
	{
		public Response response;

		public DialogueEntry DestinationEntry => (response != null) ? response.destinationEntry : null;

		public SelectedResponseEventArgs(Response response)
		{
			this.response = response;
		}
	}
}
