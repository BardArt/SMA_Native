using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Agency Information")]
	[FontProConfigUI(alignment = TextAlignmentOptions.Midline, color = ColorEnum.white)]
	[Panel(tipo = TipoDePanel.panel1by1)]
	[Cerrable(accion = CerrableAttribute.Accion.destruir)]
	public class InformacionDeAgenciaModelo : BindableModel
	{
		[Modelo]
		[ParentPanelTarget(index = 0)]
		public EmailsModel emails = new EmailsModel();

		[Modelo]
		[ParentPanelTarget(index = 1)]
		public AcountModel acount = new AcountModel();
	}
}
