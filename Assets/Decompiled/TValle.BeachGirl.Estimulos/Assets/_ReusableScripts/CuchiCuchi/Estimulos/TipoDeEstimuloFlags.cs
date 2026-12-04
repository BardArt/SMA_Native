using System;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos
{
	[Flags]
	public enum TipoDeEstimuloFlags
	{
		None = 0,
		tactil = 1,
		auditiva = 2,
		visual = 4,
		olfativa = 8,
		gustativa = 0x10,
		energetica = 0x20,
		agarrante = 0x40,
		coital = 0x80,
		desvestidura = 0x100,
		empujante = 0x200,
		peticionDesvestidura = 0x400,
		ejecucionDePose = 0x800,
		peticionEjecucionDePose = 0x1000,
		manipulacionDeBone = 0x2000,
		peticionMovimientoDeBone = 0x4000
	}
}
