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
	[FontProConfigUI(alignment = TextAlignmentOptions.Center, fontStyle = FontStyles.Italic)]
	[Panel]
	[HeightDinamico(dinamicoMethodTarget = "GetHeight")]
	public class SessionEndBuffGainCategoria
	{
		[Ignore]
		public string title = "NONE";

		[TittleLabel]
		[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
		[AsyncDrawed]
		public List<LabelData2> items = new List<LabelData2>();

		public int GetHeight()
		{
			return 50 + items.Count * 50 + 20;
		}

		public string GetTittle()
		{
			return title;
		}
	}
}
