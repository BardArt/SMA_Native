using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	[Panel(tipo = TipoDePanel.objectivesPanel)]
	public class GamePlayObjectivesModel
	{
		[GameplayObjective]
		public List<GamePlayObjectiveModel> objectives = new List<GamePlayObjectiveModel>();
	}
}
