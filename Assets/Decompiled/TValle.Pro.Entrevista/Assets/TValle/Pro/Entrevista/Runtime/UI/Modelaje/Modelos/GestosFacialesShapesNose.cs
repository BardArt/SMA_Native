using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos
{
	[Serializable]
	[Modelo]
	[Panel(height = 190)]
	public class GestosFacialesShapesNose
	{
		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Nose Scrunch", "US")]
		public float Expresion_Nose_Scrunch__RL_27__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Flank Raise L", "US")]
		public float Expresion_Nose_Flank_Raise_L__RL_28__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Flank Raise R", "US")]
		public float Expresion_Nose_Flank_Raise_R__RL_29__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Flank Raise", "US")]
		public float Expresion_Nose_Flank_Raise__RL_30__;
	}
}
