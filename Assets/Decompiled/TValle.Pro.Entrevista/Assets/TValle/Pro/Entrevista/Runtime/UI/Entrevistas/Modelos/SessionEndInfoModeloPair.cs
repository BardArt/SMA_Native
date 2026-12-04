using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	[Panel(tipo = TipoDePanel.panel1by1, height = 200)]
	public class SessionEndInfoModeloPair
	{
		[Modelo]
		[ParentPanelTarget(index = 0)]
		public SessionEndInfoModeloA nonPlayer = new SessionEndInfoModeloA();

		[Modelo]
		[ParentPanelTarget(index = 1)]
		public SessionEndInfoModeloB player = new SessionEndInfoModeloB();
	}
}
