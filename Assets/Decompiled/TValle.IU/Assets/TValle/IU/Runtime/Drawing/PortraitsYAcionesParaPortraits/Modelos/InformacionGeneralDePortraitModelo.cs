using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.PortraitsYAcionesParaPortraits.Modelos
{
	[Serializable]
	[Modelo]
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	[FontProConfigUI(alignment = TextAlignmentOptions.Midline, color = ColorEnum.white, fontSize = 25, fontStyle = (FontStyles.Bold | FontStyles.UpperCase))]
	[Panel(tipo = TipoDePanel.panel1by3Detalles)]
	[Cerrable(accion = CerrableAttribute.Accion.destruir)]
	public class InformacionGeneralDePortraitModelo : BindableModel
	{
		[Ignore]
		public string title = "No se especifico el titulo del panel";

		[Modelo]
		[ParentPanelTarget(index = 0)]
		public PortraitsListaModelo portraitsLista = new PortraitsListaModelo();

		[Modelo]
		[ParentPanelTarget(index = 1)]
		[SerializeReference]
		public object informacionGeneral;

		public string GetTittle()
		{
			return title;
		}
	}
}
