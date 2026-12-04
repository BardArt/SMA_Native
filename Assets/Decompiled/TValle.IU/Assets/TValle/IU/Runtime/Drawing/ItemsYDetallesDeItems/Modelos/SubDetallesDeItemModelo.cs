using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Modelos
{
	[Serializable]
	[Modelo]
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	[Panel(tipo = TipoDePanel.panel1by1)]
	public class SubDetallesDeItemModelo
	{
		[Ignore]
		public string nombre = "---";

		[Modelo]
		[ParentPanelTarget(index = 0)]
		public listaDeSubDetallesDeItemModelo subDetallesIzq = new listaDeSubDetallesDeItemModelo();

		[Modelo]
		[ParentPanelTarget(index = 1)]
		public listaDeSubDetallesDeItemModelo subDetallesDer = new listaDeSubDetallesDeItemModelo();

		public string GetTittle()
		{
			return nombre;
		}
	}
}
