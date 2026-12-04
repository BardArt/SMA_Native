using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos
{
	[Serializable]
	[Modelo]
	[Panel(height = 290)]
	public class EyebrowsMakeover
	{
		[Modelo]
		[Label("Color", "US", alignment = TextAlignmentOptions.MidlineLeft, fontSizeMod = 0.7f)]
		[SecondaryModel(type = typeof(DiccionarioDeNombresDeAlteradoresFemeninos), member = "Coloreador_Cejas")]
		public MakeoverColorOpacity color = new MakeoverColorOpacity();

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Texture", "US")]
		[SecondaryModel(type = typeof(DiccionarioDeNombresDeAlteradoresFemeninos), member = "Coloreador_NormalCejas", index = 0)]
		public int texture;
	}
}
