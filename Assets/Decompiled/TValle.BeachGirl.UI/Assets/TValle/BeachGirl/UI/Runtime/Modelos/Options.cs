using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[Panel(tipo = TipoDePanel.panel1by3)]
	[Cerrable(accion = CerrableAttribute.Accion.destruir)]
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	public class Options
	{
		[Ignore]
		public string title = "Options";

		[Modelo]
		[UnTittle]
		[ParentPanelTarget(index = 0)]
		public SeccionesDeConfiguracion seccionesDeConfiguracion = new SeccionesDeConfiguracion();

		[Modelo]
		[ParentPanelTarget(index = 1)]
		public object configuraciones;

		public string GetTittle()
		{
			return title;
		}
	}
}
