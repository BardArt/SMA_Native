using System;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Obsolete("dividir En Varios")]
	public struct InterpretacionMods
	{
		public float general;

		public static InterpretacionMods @default => new InterpretacionMods
		{
			general = 1f
		};
	}
}
