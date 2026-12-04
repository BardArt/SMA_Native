using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos
{
	[Serializable]
	[Modelo]
	[Panel(height = 160)]
	public class GestosFacialesShapesJaw
	{
		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 20f)]
		[Label("Open", "US")]
		public float x;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Rotate", "US")]
		public float Expresion_Jaw_Rotate_D__RL_58__;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Move", "US")]
		public float Expresion_Jaw_Move_D__RL_61__Exprecion;
	}
}
