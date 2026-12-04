using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	[Panel(tipo = TipoDePanel.nestedContainerConTitulo, width = 550)]
	public class SessionEndBuffGain
	{
		[Ignore]
		public string title = "NONE";

		[Modelo]
		public List<SessionEndBuffGainCategoria> buffGains = new List<SessionEndBuffGainCategoria>();

		public string GetTittle()
		{
			return title;
		}
	}
}
