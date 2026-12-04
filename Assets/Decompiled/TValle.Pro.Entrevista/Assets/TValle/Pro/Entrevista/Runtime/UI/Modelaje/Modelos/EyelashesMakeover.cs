using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos
{
	[Serializable]
	[Modelo]
	[Panel(height = 130)]
	public class EyelashesMakeover
	{
		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Label("Style", "US")]
		[SecondaryModel(type = typeof(DiccionarioDeNombresDeAlteradoresFemeninos), member = "Textureador_EyeLashes", index = 0)]
		public int style;

		[DeslizableLabelCorto(wholeNumbers = true, decimalesDibujar = 0)]
		[Range(0f, 100f)]
		[Label("Opacity", "US")]
		[SecondaryModel(type = typeof(DiccionarioDeNombresDeAlteradoresFemeninos), member = "Coloreador_EyeLashes", index = 3)]
		public float opacity;

		public static int styleTypesAmount => ControlladorDeFemaleEyeLashesApariencia.cantidadDeTexturasStatic;

		[ModeloExtraData(para = "style")]
		private object styleTypesRange => (0f, (float)(styleTypesAmount - 1));
	}
}
