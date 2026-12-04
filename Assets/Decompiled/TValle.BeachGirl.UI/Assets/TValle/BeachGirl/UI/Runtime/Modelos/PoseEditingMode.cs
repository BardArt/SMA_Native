using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;
using UnityEngine;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Pose Editing", alignment = TextAlignmentOptions.MidlineLeft)]
	[Panel(tipo = TipoDePanel.scrollableFlotante, height = 222)]
	public class PoseEditingMode
	{
		[Label("View Movement Sensibility", "US")]
		[Range(1f, 99f)]
		[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
		public float viewMoveSensibility;

		[Label("View Rotation Sensibility", "US")]
		[Range(1f, 99f)]
		[Deslizable(decimalesDibujar = 0, wholeNumbers = true)]
		public float viewRotSensibility;
	}
}
