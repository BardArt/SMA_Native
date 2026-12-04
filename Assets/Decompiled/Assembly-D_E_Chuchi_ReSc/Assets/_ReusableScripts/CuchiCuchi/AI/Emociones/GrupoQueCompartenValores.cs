using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	[Flags]
	public enum GrupoQueCompartenValores
	{
		None = 0,
		f = 1,
		e = 2,
		d = 4,
		c = 8,
		b = 0x10,
		a = 0x20,
		aPlus = 0x40
	}
}
