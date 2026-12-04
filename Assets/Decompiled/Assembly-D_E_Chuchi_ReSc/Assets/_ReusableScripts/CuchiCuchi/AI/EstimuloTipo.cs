using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Obsolete]
	[Flags]
	public enum EstimuloTipo
	{
		None = 0,
		noDefinido = 1,
		cariciaManos = 2,
		cariciaPiernas = 4,
		cariciaTorzo = 8,
		cariciaNoDefinido = 0x10,
		clutch = 0x20,
		penetracionNoDefinida = 0x40,
		penetracionVag = 0x80,
		penetracionAnus = 0x100,
		penetracionFacial = 0x200,
		beso = 0x400,
		golpeNoDefinido = 0x800,
		golpeManos = 0x1000,
		golpePiernas = 0x2000,
		golpeTorzo = 0x4000
	}
}
