using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	[Panel(tipo = TipoDePanel.nestedContainerConTitulo, width = 550)]
	[HeightDinamico(dinamicoMethodTarget = "GetHeight")]
	public class IncomeOrExpenses
	{
		[Ignore]
		public string title = "NONE";

		[TittleLabel]
		[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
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
