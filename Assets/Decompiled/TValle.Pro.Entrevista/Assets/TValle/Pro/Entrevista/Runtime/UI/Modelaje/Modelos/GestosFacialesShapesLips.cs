using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos
{
	[Serializable]
	[Modelo]
	[Panel(height = 580)]
	public class GestosFacialesShapesLips
	{
		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Dental Lip", "US")]
		public float Expresion_Dental_Lip__RL_3__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Open", "US")]
		public float Expresion_Lip_Open__RL_8__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Drop", "US")]
		public float Expresion_Lips_Drop__RL_26__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Smirk", "US")]
		public float Expresion_Lips_Smirk__RL_31__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Smirk L", "US")]
		public float Expresion_Lips_Smirk_L__RL_32__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Smirk R", "US")]
		public float Expresion_Lips_Smirk_R__RL_33__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Widen Sides", "US")]
		public float Expresion_Lips_Widen_Sides__RL_34__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Drop Sides", "US")]
		public float Expresion_Lips_Drop_Sides__RL_35__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Drop L Side", "US")]
		public float Expresion_Lips_Drop_L_Side__RL_36__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Drop R Side", "US")]
		public float Expresion_Lips_Drop_R_Side__RL_37__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Jut Open", "US")]
		public float Expresion_Lips_Jut_Open__RL_39__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Widen", "US")]
		public float Expresion_Lips_Widen__RL_40__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Puckered Open", "US")]
		public float Expresion_Lips_Puckered_Open__RL_41__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Zipped Tight", "US")]
		public float Expresion_Lips_Zipped_Tight__RL_43__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Raise Top", "US")]
		public float Expresion_Lip_Raise_Top__RL_45__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Tuck", "US")]
		public float Expresion_Lips_Tuck__RL_46__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Completely Open", "US")]
		public float Expresion_Lips_Open__RL_51__;
	}
}
