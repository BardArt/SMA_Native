using System;

namespace Assets.TValle.Tools.Runtime.UI
{
	[Model]
	public class JobWithEmployerModelGoneDefaultMenuModel
	{
		public event Action onShowEmployerInfo;

		public event Action onEndSession;

		[Label("Employer Info", Language.en)]
		[Description("-Click here to see some information about the current employer.", Language.en)]
		public void ShowClientInfo()
		{
			this.onShowEmployerInfo?.Invoke();
		}

		[Label("Conclude Assignment", Language.en)]
		[Description("-Concludes the assignment.", Language.en)]
		public void EndSession()
		{
			this.onEndSession?.Invoke();
		}
	}
}
