using System;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Obsolete("dividir En Varios")]
	public struct InterpretacionModsColor
	{
		public float hue;

		public float saturation;

		public float brightness;

		public float opacity;

		public static InterpretacionModsColor @default => new InterpretacionModsColor
		{
			hue = 1f,
			saturation = 1f,
			brightness = 1f,
			opacity = 1f
		};
	}
}
