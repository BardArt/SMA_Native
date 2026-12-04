using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles
{
	[Serializable]
	public class AutoRatingProfile
	{
		public int mode = -1;

		public string nombre = string.Empty;

		public Texture2D picture;

		public InterpretacionSimple simple = InterpretacionSimple.@default;

		public InterpretacionCompletaDeFemale completa = InterpretacionSimple.defaultCompleta;

		public bool IsValid()
		{
			if (mode > -1 && !string.IsNullOrWhiteSpace(nombre))
			{
				return picture != null;
			}
			return false;
		}

		public void Reset()
		{
			mode = -1;
			nombre = string.Empty;
			simple = InterpretacionSimple.@default;
			completa = InterpretacionSimple.defaultCompleta;
			if (picture != null)
			{
				UnityEngine.Object.Destroy(picture);
			}
			picture = null;
		}
	}
}
