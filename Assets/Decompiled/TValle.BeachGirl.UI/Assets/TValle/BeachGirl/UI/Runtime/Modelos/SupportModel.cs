using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	public class SupportModel : BindableModel, ISeccionesDeConfiguracionModel
	{
		[Modelo]
		public ThanksModel thanksModel = new ThanksModel();

		[Modelo]
		public TODO_ModelThisGame todo_ModelThisGame = new TODO_ModelThisGame();

		[Modelo]
		public TODO_ModelOverall todo_ModelOverrall = new TODO_ModelOverall();

		public SeccionesDeConfiguracion.Sections tipo => SeccionesDeConfiguracion.Sections.support;

		[PatreonPanelButton]
		public void Patreon()
		{
		}

		[DiscordPanelButton]
		public void Discord()
		{
		}

		[ClickableLabel(enabled = false)]
		[Label("tvallegames@gmail.com   ", alignment = TextAlignmentOptions.MidlineRight)]
		public void Contacto()
		{
		}
	}
}
