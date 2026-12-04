using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Modelos
{
	[Serializable]
	[Panel(width = 530, height = 200, controlChildHeight = false, controlChildWidth = false, childForceExpandHeight = false, childForceExpandWidth = false, unlockParentFlexibleIfWidthWasSet = true, unlockFlexibleIfWidthWasSet = true)]
	[Modelo]
	[UnTittle]
	public class CurriculumVitaeModeloPortrait
	{
		[Imagen(height = 160, width = 90)]
		public Texture2D imagen;
	}
}
