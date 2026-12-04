using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Modelos
{
	[Serializable]
	[Modelo]
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft, color = ColorEnum.black, fontSize = 18)]
	[Panel(tipo = TipoDePanel.panel1by3Detalles)]
	[Cerrable(accion = CerrableAttribute.Accion.destruir)]
	public class InformacionDetalladaDeItemsModelo : BindableModel
	{
		[Ignore]
		public string title = "No se especifico el titulo del panel";

		[Modelo]
		[ParentPanelTarget(index = 0)]
		public ItemsListaModelo agenciasListaModelo = new ItemsListaModelo();

		[Modelo]
		[ParentPanelTarget(index = 1)]
		public DetallesDeItemModelo detalles = new DetallesDeItemModelo();

		public string GetTittle()
		{
			return title;
		}
	}
}
