using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	[Panel(width = 110, height = 180, controlChildHeight = false, controlChildWidth = false, childForceExpandHeight = false, childForceExpandWidth = false)]
	public class ModelImageModelo
	{
		[Imagen(height = 160, width = 90)]
		public Texture portrait;
	}
}
