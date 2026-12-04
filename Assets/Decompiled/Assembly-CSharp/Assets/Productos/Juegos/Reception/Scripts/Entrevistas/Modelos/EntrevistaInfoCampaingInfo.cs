using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Panel(width = 500, height = 580)]
	[Modelo]
	[UnTittle]
	public class EntrevistaInfoCampaingInfo
	{
		[Texto(height = 120)]
		public string GuiaProf = "*If none of the models in this phase pique your interest, proceed to the next phase to find additional models. A more expensive campaign will allow you to access more phases.";

		[Label("Campaing")]
		[InfoLabel(height = 60)]
		public string campaing;

		[Label("Phases")]
		[InfoLabel(height = 90)]
		public string phases;

		[Label("Models")]
		[InfoLabel(height = 90)]
		public string models;
	}
}
