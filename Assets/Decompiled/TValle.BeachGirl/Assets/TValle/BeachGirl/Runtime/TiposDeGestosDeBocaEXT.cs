using System;

namespace Assets.TValle.BeachGirl.Runtime
{
	public static class TiposDeGestosDeBocaEXT
	{
		public static bool EsDeseoOral(this TiposDeGestosDeBoca tipo)
		{
			switch (tipo)
			{
			case TiposDeGestosDeBoca.deseoOralSmall:
			case TiposDeGestosDeBoca.deseoOralNormal:
			case TiposDeGestosDeBoca.deseoOralBig:
			case TiposDeGestosDeBoca.deseoOralMoster:
				return true;
			case TiposDeGestosDeBoca.None:
			case TiposDeGestosDeBoca.sorprender:
			case TiposDeGestosDeBoca.aplanarApretando:
			case TiposDeGestosDeBoca.pico:
			case TiposDeGestosDeBoca.sorpresaConLengua:
			case TiposDeGestosDeBoca.sorpresaConLenguaExtrema:
			case TiposDeGestosDeBoca.suck:
			case TiposDeGestosDeBoca.morderLabio:
			case TiposDeGestosDeBoca.abrirLabios:
			case TiposDeGestosDeBoca.exclamar_A:
			case TiposDeGestosDeBoca.exclamar_O:
			case TiposDeGestosDeBoca.exclamar_A_Extrema:
			case TiposDeGestosDeBoca.exclamar_O_Extrema:
			case TiposDeGestosDeBoca.examinarBoca:
				return false;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		public static bool AbreLaBoca(this TiposDeGestosDeBoca tipo)
		{
			switch (tipo)
			{
			case TiposDeGestosDeBoca.sorprender:
			case TiposDeGestosDeBoca.sorpresaConLengua:
			case TiposDeGestosDeBoca.sorpresaConLenguaExtrema:
			case TiposDeGestosDeBoca.deseoOralSmall:
			case TiposDeGestosDeBoca.deseoOralNormal:
			case TiposDeGestosDeBoca.deseoOralBig:
			case TiposDeGestosDeBoca.deseoOralMoster:
			case TiposDeGestosDeBoca.abrirLabios:
			case TiposDeGestosDeBoca.exclamar_A:
			case TiposDeGestosDeBoca.exclamar_O:
			case TiposDeGestosDeBoca.exclamar_A_Extrema:
			case TiposDeGestosDeBoca.exclamar_O_Extrema:
			case TiposDeGestosDeBoca.examinarBoca:
				return true;
			case TiposDeGestosDeBoca.None:
			case TiposDeGestosDeBoca.aplanarApretando:
			case TiposDeGestosDeBoca.pico:
			case TiposDeGestosDeBoca.suck:
			case TiposDeGestosDeBoca.morderLabio:
				return false;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		public static bool AprietaLaBoca(this TiposDeGestosDeBoca tipo)
		{
			switch (tipo)
			{
			case TiposDeGestosDeBoca.None:
			case TiposDeGestosDeBoca.sorprender:
			case TiposDeGestosDeBoca.sorpresaConLengua:
			case TiposDeGestosDeBoca.sorpresaConLenguaExtrema:
			case TiposDeGestosDeBoca.deseoOralSmall:
			case TiposDeGestosDeBoca.deseoOralNormal:
			case TiposDeGestosDeBoca.deseoOralBig:
			case TiposDeGestosDeBoca.deseoOralMoster:
			case TiposDeGestosDeBoca.morderLabio:
			case TiposDeGestosDeBoca.abrirLabios:
			case TiposDeGestosDeBoca.exclamar_A:
			case TiposDeGestosDeBoca.exclamar_O:
			case TiposDeGestosDeBoca.exclamar_A_Extrema:
			case TiposDeGestosDeBoca.exclamar_O_Extrema:
			case TiposDeGestosDeBoca.examinarBoca:
				return false;
			case TiposDeGestosDeBoca.aplanarApretando:
			case TiposDeGestosDeBoca.pico:
			case TiposDeGestosDeBoca.suck:
				return true;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}
	}
}
