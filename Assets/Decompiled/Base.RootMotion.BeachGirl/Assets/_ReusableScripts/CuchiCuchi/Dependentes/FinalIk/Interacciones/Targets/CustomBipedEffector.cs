using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets
{
	[Flags]
	public enum CustomBipedEffector
	{
		None = 0,
		head = 1,
		cuello1 = 2,
		cuello2 = 4,
		hombroIzquierdo = 8,
		hombroDerecho = 0x10,
		codoIzquierdo = 0x20,
		codoDerecho = 0x40,
		rodillaIzquierdo = 0x80,
		rodillaDerecho = 0x100,
		toeIzquierdo = 0x200,
		toeDerecho = 0x400
	}
}
