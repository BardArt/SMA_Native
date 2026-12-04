using System;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	[Flags]
	public enum RopaCubre
	{
		None = 0,
		pectorales = 1,
		pezones = 2,
		labiosVaginales = 4,
		vaginaHole = 8,
		nalgas = 0x10,
		ano = 0x20,
		piernas = 0x40,
		canillas = 0x80,
		brazos = 0x100,
		anteBrazos = 0x200,
		bocaHole = 0x400,
		pene = 0x800,
		testiculos = 0x1000,
		pies = 0x2000,
		manos = 0x4000,
		vientreBajo = 0x8000,
		labios = 0x10000,
		ojos = 0x20000,
		hombros = 0x40000,
		belly = 0x80000,
		rostro = 0x100000,
		torzo = 0x200000,
		cuello = 0x400000,
		espalda = 0x800000,
		cabeza = 0x1000000
	}
}
