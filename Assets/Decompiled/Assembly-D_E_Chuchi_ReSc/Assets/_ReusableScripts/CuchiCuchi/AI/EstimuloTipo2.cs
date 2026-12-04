using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Obsolete]
	[Flags]
	public enum EstimuloTipo2
	{
		None = 0,
		noDefinido = 1,
		rapido = 2,
		profundo = 4,
		indebido = 8,
		ancho = 0x10,
		estirado = 0x20
	}
}
