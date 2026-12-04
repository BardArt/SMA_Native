using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos
{
	[Serializable]
	[Modelo]
	[Panel(height = 190)]
	public class MakeoverColorOpacity : MakeoverColor
	{
		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0, orderOverriden = 3)]
		[Range(0f, 100f)]
		[Label("Opacity", "US")]
		[SecondaryModel(index = 3)]
		public int opacity;
	}
}
