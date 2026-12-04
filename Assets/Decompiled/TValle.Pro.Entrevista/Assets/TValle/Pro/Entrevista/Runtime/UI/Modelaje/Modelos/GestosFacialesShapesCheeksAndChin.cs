using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos
{
	[Serializable]
	[Modelo]
	[Panel(height = 160)]
	public class GestosFacialesShapesCheeksAndChin
	{
		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Cheek Raise L", "US")]
		public float Expresion_Cheek_Raise_L__RL_24__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Cheek Raise R", "US")]
		public float Expresion_Cheek_Raise_R__RL_25__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Chin Raise", "US")]
		public float Expresion_Chin_Raise__RL_38__;
	}
}
