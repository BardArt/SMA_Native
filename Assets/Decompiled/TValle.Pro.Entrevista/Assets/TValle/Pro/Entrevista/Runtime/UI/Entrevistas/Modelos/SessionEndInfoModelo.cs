using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	[Panel(width = 1150, height = 700)]
	public class SessionEndInfoModelo
	{
		[Ignore]
		public string title = "";

		[Modelo]
		public SessionEndInfoModeloPair info = new SessionEndInfoModeloPair();

		[Modelo]
		public SessionEndBuffGainPair buff = new SessionEndBuffGainPair();

		public event Action onNextClick;

		public string GetTittle()
		{
			return title;
		}

		[Label("Leave", "US")]
		[BotonDePanel]
		public void Next()
		{
			this.onNextClick?.Invoke();
		}
	}
}
