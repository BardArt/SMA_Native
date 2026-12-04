using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Flags]
	public enum ReaccionHumana
	{
		None = 0,
		concentToHero = 1,
		asombro = 2,
		dolor = 4,
		rabia = 8,
		asco = 0x10,
		placer = 0x20,
		arousal = 0x40,
		tristeza = 0x80,
		miedo = 0x100,
		alegria = 0x200,
		felicidad = 0x400,
		decepcion = 0x800,
		alivio = 0x1000,
		aburrimiento = 0x2000,
		desHielo = 0x4000,
		All = -1
	}
}
