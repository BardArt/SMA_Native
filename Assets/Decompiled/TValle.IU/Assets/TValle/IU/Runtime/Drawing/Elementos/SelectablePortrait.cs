using Assets._ReusableScripts.Memorias.Archivos;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos
{
	public class SelectablePortrait : SelectablePortraitBase
	{
		protected sealed override bool linkToggleAndElementClick => true;

		protected override void CargarThumbnail(string idDeProtrait, string nombreDeProtrait, ref Texture2D loadedTexture)
		{
			SaveLoadCharacters.CargarThumbnail(nombreDeProtrait, ref loadedTexture, canBeEmpty: true);
		}
	}
}
