using System;

namespace Assets.TValle.Tools.Runtime.UI
{
	[Model]
	public class JobWithEmployerDefaultMenuModel
	{
		public event Action onShowModelInfo;

		public event Action onShowEmployerInfo;

		public event Action onModelDismissed;

		[Label("Model Curriculum", Language.en)]
		[Description("-Click here to see the model's measurements, interests, and current job skill.", Language.en)]
		public void ShowModelInfo()
		{
			this.onShowModelInfo?.Invoke();
		}

		[Label("Employer Info", Language.en)]
		[Description("-Click here to see some information about the current employer.", Language.en)]
		public void ShowClientInfo()
		{
			this.onShowEmployerInfo?.Invoke();
		}

		[Label("Conclude Assignment", Language.en)]
		[Description("-Concludes the assignment.", Language.en)]
		public void DismissClient()
		{
			this.onModelDismissed?.Invoke();
		}
	}
}
