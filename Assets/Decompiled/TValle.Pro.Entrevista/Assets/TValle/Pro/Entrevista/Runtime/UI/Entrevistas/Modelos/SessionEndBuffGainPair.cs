using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	[Panel(tipo = TipoDePanel.panel1by1)]
	public class SessionEndBuffGainPair
	{
		[Modelo]
		[ParentPanelTarget(index = 0)]
		public SessionEndBuffGain nonPlayer = new SessionEndBuffGain();

		[Modelo]
		[ParentPanelTarget(index = 1)]
		public SessionEndBuffGain player = new SessionEndBuffGain();
	}
}
