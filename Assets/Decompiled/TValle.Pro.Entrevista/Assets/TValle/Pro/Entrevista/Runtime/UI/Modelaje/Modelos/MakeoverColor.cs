using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos
{
	[Serializable]
	[Modelo]
	[Panel(height = 160)]
	public class MakeoverColor
	{
		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0, orderOverriden = 0)]
		[Range(0f, 360f)]
		[Label("Hue", "US")]
		[SecondaryModel(index = 0)]
		public int hue;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0, orderOverriden = 1)]
		[Range(0f, 100f)]
		[Label("Saturation", "US")]
		[SecondaryModel(index = 1)]
		public int saturation;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0, orderOverriden = 2)]
		[Range(0f, 100f)]
		[Label("Value ", "US")]
		[SecondaryModel(index = 2)]
		public int value;
	}
}
