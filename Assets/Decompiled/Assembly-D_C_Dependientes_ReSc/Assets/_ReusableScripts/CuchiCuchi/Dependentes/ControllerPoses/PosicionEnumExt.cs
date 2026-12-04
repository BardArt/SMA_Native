using System;
using Assets._ReusableScripts.CuchiCuchi.Controllers;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.ControllerPoses
{
	public static class PosicionEnumExt
	{
		[Obsolete]
		public static TipoDePose Parse(this Posicion pos)
		{
			switch (pos)
			{
			case Posicion.ninguna:
				return TipoDePose.dePieRigida;
			case Posicion.doggyTesting:
			case Posicion.doggyManosSuelo:
				return TipoDePose.doggy_ApoyoManosRodillas;
			case Posicion.dePieManosLibres:
				return TipoDePose.dePieRigida;
			case Posicion.sentadaManosLibres:
				return TipoDePose.sentadaRigida;
			default:
				throw new ArgumentOutOfRangeException(pos.ToString());
			}
		}
	}
}
