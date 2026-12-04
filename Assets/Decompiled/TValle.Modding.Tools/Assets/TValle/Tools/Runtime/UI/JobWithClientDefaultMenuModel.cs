using System;

namespace Assets.TValle.Tools.Runtime.UI
{
	[Model]
	public class JobWithClientDefaultMenuModel
	{
		public event Action<JobWithClientDefaultMenuModel> onShowModelInfo;

		public event Action<JobWithClientDefaultMenuModel> onShowClientInfo;

		public event Action<JobWithClientDefaultMenuModel> onLeave;

		[Label("Model Curriculum", Language.en)]
		[Description("-Click here to see the model's measurements, interests, and current job skill.", Language.en)]
		public void ShowModelInfo()
		{
			this.onShowModelInfo?.Invoke(this);
		}

		[Label("Client Info", Language.en)]
		[Description("-Click here to see some information about the current client.", Language.en)]
		public void ShowClientInfo()
		{
			this.onShowClientInfo?.Invoke(this);
		}

		[Label("Leave", Language.en)]
		[Description("-Exit the room and continue on with the rest of the day.", Language.en)]
		public void Leave()
		{
			this.onLeave?.Invoke(this);
		}
	}
}
