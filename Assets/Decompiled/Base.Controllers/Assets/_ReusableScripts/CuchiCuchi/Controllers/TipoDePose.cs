using System;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers
{
	[Flags]
	public enum TipoDePose
	{
		None = 0,
		dePieRigida = 1,
		[Obsolete("ver si se esta usando", true)]
		dePieSuave = 2,
		[Obsolete("ver si se esta usando", true)]
		dePieSuaveManosRigidas = 4,
		[Obsolete("ver si se esta usando", true)]
		sentadaRigida = 8,
		[Obsolete("ver si se esta usando", true)]
		sentadaSuave = 0x10,
		[Obsolete("ver si se esta usando", true)]
		sentadaSuaveManosRigidas = 0x20,
		doggy_ApoyoManosRodillas = 0x40,
		misioneroMesaPiernasArriba_ApoyoEnCodosManos = 0x80,
		misioneroMesaPiernasArriba_ApoyoManos = 0x100,
		sentadaMesaPiernasAbiertas_ApoyoManosPelvis = 0x200,
		sentadaMesaPiernasAbiertasInver_ApoyoManosPelvis = 0x400,
		doggyTable_ApoyoManos_SemiApoyoPiernas = 0x800,
		doggyLayTable_ApoyoManos_SemiApoyoPiernas = 0x1000,
		sideTableFront_ApoyoManosRodilla = 0x2000,
		sideTableBack_ApoyoManosRodilla = 0x4000,
		dePieWallFrontPiernasAbiertas_ApoyoManosPies = 0x8000,
		dePieWallFront_ApoyoManosPies = 0x10000,
		dePieWallBack_ApoyoManosPies = 0x20000,
		dePieWallBackDoblada_ApoyoManosPies = 0x40000,
		dePieForwardBend_ApoyoManosPies = 0x80000,
		layGround_ApoyoManosCodosPiesRodillas = 0x100000,
		kneelOral_ApoyoRodillasPies = 0x200000,
		sitGroundOral_ApoyoRodillasHips = 0x400000,
		Anim_Sentada_ApoyoPelvis = 0x800000,
		Anim_Sentada_ApoyoPelvisManos = 0x1000000,
		Anim_Acostada_ApoyoPelvisHombros = 0x2000000,
		Anim_AcostadaBocaAbajo_ApoyoPelvisCodosManos = 0x4000000,
		Anim_Doggy_ApoyoRodillasCodos = 0x8000000,
		Anim_Gine = 0x10000000,
		custom = int.MinValue
	}
}
