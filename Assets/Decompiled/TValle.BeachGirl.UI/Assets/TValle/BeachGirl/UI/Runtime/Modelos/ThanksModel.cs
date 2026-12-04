using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	[Panel(tipo = TipoDePanel.thanks, height = 1485)]
	public class ThanksModel
	{
		[Order(66)]
		[LayoutConfigUI(heightMod = 1.5f)]
		[FontProConfigUI(fontSize = 35, fontStyle = FontStyles.Italic)]
		public string a = "<color=#FF8FBC>♥</color>Under Reconstruction<color=#FF8FBC>♥</color>";
	}
}
