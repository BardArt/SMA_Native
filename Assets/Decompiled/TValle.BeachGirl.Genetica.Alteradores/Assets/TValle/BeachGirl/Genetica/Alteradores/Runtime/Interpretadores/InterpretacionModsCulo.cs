using System;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Obsolete("dividir En Varios")]
	public struct InterpretacionModsCulo
	{
		public float culoGeneral;

		public float culoX;

		public float culoY;

		public float culoZ;

		public static InterpretacionModsCulo @default => new InterpretacionModsCulo
		{
			culoGeneral = 1f,
			culoX = 1f,
			culoY = 1f,
			culoZ = 1f
		};
	}
}
