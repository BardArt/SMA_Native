using System;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class SelectableWorkingModelPortrait : SelectablePortraitBase
	{
		protected sealed override bool linkToggleAndElementClick => true;

		protected override void CargarThumbnail(string idDeProtrait, string nombreDeProtrait, ref Texture2D loadedTexture)
		{
			throw new NotSupportedException("deberia usarse el custom loader");
		}
	}
}
