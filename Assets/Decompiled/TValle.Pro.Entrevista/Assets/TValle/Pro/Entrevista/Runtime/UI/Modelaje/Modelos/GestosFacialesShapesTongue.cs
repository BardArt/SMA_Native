using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos
{
	[Serializable]
	[Modelo]
	[Panel(height = 280)]
	public class GestosFacialesShapesTongue
	{
		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Curl U", "US")]
		public float ExpresionTongue_Curl_U__RL_14__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 120f)]
		[Label("Curl D", "US")]
		public float ExpresionTongue_Curl_D__RL_15__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 200f)]
		[Label("Up", "US")]
		public float ExpresionTongue_up__RL_9__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(-100f, 100f)]
		[Label("Narrow", "US")]
		public float ExpresionTongue_Narrow__RL_12__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 200f)]
		[Label("Out", "US")]
		public float ExpresionTongue_Out__RL_11__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 200f)]
		[Label("Raise", "US")]
		public float ExpresionTongue_Raise__RL_10__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 120f)]
		[Label("Lower", "US")]
		public float ExpresionTongue_Lower__RL_13__;
	}
}
