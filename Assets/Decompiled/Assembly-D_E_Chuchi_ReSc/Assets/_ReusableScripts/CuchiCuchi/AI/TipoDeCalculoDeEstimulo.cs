using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Flags]
	public enum TipoDeCalculoDeEstimulo
	{
		None = 0,
		frame = 1,
		sesionComienza = 2,
		sesionEnCurso = 4,
		sesionTermina = 8
	}
}
