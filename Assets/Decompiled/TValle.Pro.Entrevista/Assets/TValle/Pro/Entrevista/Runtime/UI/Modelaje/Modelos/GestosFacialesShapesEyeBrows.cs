using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos
{
	[Serializable]
	[Modelo]
	[Panel(height = 310)]
	public class GestosFacialesShapesEyeBrows
	{
		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Raise Inner L", "US")]
		public float Expresion_Brow_Raise_Inner_L__RL_16__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Raise Inner R", "US")]
		public float Expresion_Brow_Raise_Inner_R__RL_17__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Raise Outer L", "US")]
		public float Expresion_Brow_Raise_Outer_L__RL_18__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Raise Outer R", "US")]
		public float Expresion_Brow_Raise_Outer_R__RL_19__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Drop L", "US")]
		public float Expresion_Brow_Drop_L__RL_20__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Drop R", "US")]
		public float Expresion_Brow_Drop_R__RL_21__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Raise L", "US")]
		public float Expresion_Brow_Raise_L__RL_22__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Raise R", "US")]
		public float Expresion_Brow_Raise_R__RL_23__;
	}
}
