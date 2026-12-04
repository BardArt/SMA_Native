using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Flags]
	public enum TipoDeCalculadorDeEstimulo
	{
		None = 0,
		frame = 1,
		sesionEspecifica = 2,
		sesionEspecificaDe = 4,
		sesionGeneral = 8,
		sesionGeneralDe = 0x10,
		[Obsolete]
		sesionGeneralDeTipoDeCualquierEmocion = 0x20
	}
}
