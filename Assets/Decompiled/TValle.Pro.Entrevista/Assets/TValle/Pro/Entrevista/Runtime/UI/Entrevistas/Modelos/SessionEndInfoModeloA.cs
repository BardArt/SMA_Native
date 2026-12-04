using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[LabelDinamico(dinamicoMethodTarget = "GetTittle")]
	[Panel(width = 500)]
	public class SessionEndInfoModeloA
	{
		[Ignore]
		public string title = "";

		[TittleLabel]
		[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
		[LayoutDynamicUI(height = 30)]
		public LabelData2 activityExp = new LabelData2();

		[TittleLabel]
		[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
		[LayoutDynamicUI(height = 30)]
		public LabelData2 modelingExp = new LabelData2();

		[TittleLabel]
		[FontProConfigUI(alignment = TextAlignmentOptions.MidlineLeft)]
		[LayoutDynamicUI(height = 30)]
		public LabelData2 fatigue = new LabelData2();

		public string GetTittle()
		{
			return title;
		}
	}
}
