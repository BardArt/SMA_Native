using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.ItemsYDetallesDeItems.Modelos
{
	[Serializable]
	[Modelo]
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	[FontProConfigUI(alignment = TextAlignmentOptions.Midline, color = ColorEnum.white, fontSize = 25, fontStyle = (FontStyles.Bold | FontStyles.UpperCase))]
	[Panel(tipo = TipoDePanel.panel1by3Detalles, panelLayoutDynamicMethodTarget = "GetLayout")]
	[Cerrable(accion = CerrableAttribute.Accion.destruir)]
	public class TabsWithCustomInfoModelo : BindableModel
	{
		[Ignore]
		public IPanelLayoutAttribute layout;

		[Ignore]
		public string title = "No se especifico el titulo del panel";

		[Modelo]
		[ParentPanelTarget(index = 0)]
		public TabsListaModelo tabsList = new TabsListaModelo();

		[Modelo]
		[ParentPanelTarget(index = 1)]
		[SerializeReference]
		public object informacionGeneral;

		public IPanelLayoutAttribute GetLayout()
		{
			return layout;
		}

		public string GetTittle()
		{
			return title;
		}
	}
}
