using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
	[Label("Available Model Slots")]
	[Panel(tipo = TipoDePanel.nestedContainerConTitulo, height = 100)]
	public class AvailableModelSlots
	{
		[Order(120)]
		[FontProConfigUI(alignment = TextAlignmentOptions.MidlineRight, fontSize = 20, fontStyle = FontStyles.Bold)]
		public string vacantes;
	}
}
