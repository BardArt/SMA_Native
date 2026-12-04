using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	[FontProConfigUI(alignment = TextAlignmentOptions.TopLeft, fontStyle = FontStyles.Normal)]
	[Panel(width = 550, height = 750, childForceExpandHeight = false, childForceExpandWidth = true, controlChildWidth = true, unlockFlexibleIfWidthWasSet = true, unlockParentFlexibleIfWidthWasSet = true)]
	[Cerrable(accion = CerrableAttribute.Accion.destruir)]
	public class BuffAndDebuffModelo
	{
		[Ignore]
		public string title = "NONE";

		[AsyncDrawed]
		[TittleLabel]
		[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
		public List<LabelData2> items = new List<LabelData2>();

		public string GetTittle()
		{
			return title;
		}
	}
}
