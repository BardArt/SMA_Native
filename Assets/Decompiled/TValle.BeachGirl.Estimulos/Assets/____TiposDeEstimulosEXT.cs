using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets
{
	public static class ____TiposDeEstimulosEXT
	{
		public const int PrioridadDeTipoDeEstimuloMasAlta = 500;

		public static bool UsadoPorSMA(this TipoDeEstimuloTactil tipo)
		{
			switch (tipo)
			{
			case TipoDeEstimuloTactil.None:
				return false;
			case TipoDeEstimuloTactil.caricia:
			case TipoDeEstimuloTactil.golpe:
			case TipoDeEstimuloTactil.beso:
			case TipoDeEstimuloTactil.lambida:
			case TipoDeEstimuloTactil.derramamientoSobre:
			case TipoDeEstimuloTactil.derramamientoDentro:
			case TipoDeEstimuloTactil.poking:
			case TipoDeEstimuloTactil.slapping:
			case TipoDeEstimuloTactil.humping:
			case TipoDeEstimuloTactil.dryHump:
				return true;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		public static bool UsadoPorSMA(this TipoDeEstimulo tipo)
		{
			switch (tipo)
			{
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.visual:
			case TipoDeEstimulo.coital:
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
			case TipoDeEstimulo.manipulandoBone:
				return true;
			case TipoDeEstimulo.None:
			case TipoDeEstimulo.auditiva:
			case TipoDeEstimulo.olfativa:
			case TipoDeEstimulo.gustativa:
			case TipoDeEstimulo.energetica:
			case TipoDeEstimulo.agarrante:
			case TipoDeEstimulo.empujante:
				return false;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		public static TipoDeEstimuloBasico GetTipoBasico(this TipoDeEstimulo tipo)
		{
			switch (tipo)
			{
			case TipoDeEstimulo.None:
				return TipoDeEstimuloBasico.None;
			case TipoDeEstimulo.visual:
				return TipoDeEstimuloBasico.visual;
			case TipoDeEstimulo.auditiva:
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
				return TipoDeEstimuloBasico.verbal;
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.agarrante:
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.empujante:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.manipulandoBone:
				return TipoDeEstimuloBasico.tactil;
			case TipoDeEstimulo.coital:
				return TipoDeEstimuloBasico.coital;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		public static DireccionDeEstimulo DeFlag(this DireccionDeEstimuloFlags flags)
		{
			return flags switch
			{
				DireccionDeEstimuloFlags.recibida => DireccionDeEstimulo.recibida, 
				DireccionDeEstimuloFlags.dada => DireccionDeEstimulo.dada, 
				_ => throw new ArgumentOutOfRangeException(flags.ToString()), 
			};
		}

		public static bool HasFlag(this DireccionDeEstimuloFlags flags, DireccionDeEstimulo direccion)
		{
			return ((int)flags).HasFlag(direccion switch
			{
				DireccionDeEstimulo.recibida => 1, 
				DireccionDeEstimulo.dada => 2, 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			});
		}

		public static bool TipoDeAccionProvenienteDeTipoDeEstimuloEsAutoEjecutadaPorDefecto(this TipoDeEstimulo tipoDeEstimulo)
		{
			switch (tipoDeEstimulo)
			{
			case TipoDeEstimulo.None:
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.auditiva:
			case TipoDeEstimulo.visual:
			case TipoDeEstimulo.olfativa:
			case TipoDeEstimulo.gustativa:
			case TipoDeEstimulo.energetica:
			case TipoDeEstimulo.agarrante:
			case TipoDeEstimulo.coital:
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.empujante:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.manipulandoBone:
				return false;
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
				return true;
			default:
				throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
			}
		}

		public static bool TipoDeAccionProvenienteDeTipoDeEstimuloEsAutoEjecutadaPorDefectoVar2(this TipoDeEstimulo tipoDeEstimulo)
		{
			switch (tipoDeEstimulo)
			{
			case TipoDeEstimulo.None:
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.auditiva:
			case TipoDeEstimulo.visual:
			case TipoDeEstimulo.olfativa:
			case TipoDeEstimulo.gustativa:
			case TipoDeEstimulo.energetica:
			case TipoDeEstimulo.agarrante:
			case TipoDeEstimulo.coital:
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.empujante:
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.manipulandoBone:
				return false;
			case TipoDeEstimulo.guiandoBone:
				return true;
			default:
				throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
			}
		}

		public static TipoDeEstimuloFlags ParceAFlags(this TipoDeEstimulo tipo)
		{
			return tipo switch
			{
				TipoDeEstimulo.None => TipoDeEstimuloFlags.None, 
				TipoDeEstimulo.tactil => TipoDeEstimuloFlags.tactil, 
				TipoDeEstimulo.auditiva => TipoDeEstimuloFlags.auditiva, 
				TipoDeEstimulo.visual => TipoDeEstimuloFlags.visual, 
				TipoDeEstimulo.olfativa => TipoDeEstimuloFlags.olfativa, 
				TipoDeEstimulo.gustativa => TipoDeEstimuloFlags.gustativa, 
				TipoDeEstimulo.energetica => TipoDeEstimuloFlags.energetica, 
				TipoDeEstimulo.agarrante => TipoDeEstimuloFlags.agarrante, 
				TipoDeEstimulo.coital => TipoDeEstimuloFlags.coital, 
				TipoDeEstimulo.desvestidura => TipoDeEstimuloFlags.desvestidura, 
				TipoDeEstimulo.empujante => TipoDeEstimuloFlags.empujante, 
				TipoDeEstimulo.peticionDesvestidura => TipoDeEstimuloFlags.peticionDesvestidura, 
				TipoDeEstimulo.ejecucionDePose => TipoDeEstimuloFlags.ejecucionDePose, 
				TipoDeEstimulo.peticionEjecucionDePose => TipoDeEstimuloFlags.peticionEjecucionDePose, 
				TipoDeEstimulo.guiandoBone => TipoDeEstimuloFlags.peticionMovimientoDeBone, 
				TipoDeEstimulo.manipulandoBone => TipoDeEstimuloFlags.manipulacionDeBone, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		public static TipoDeEstimulo ParceDesdeFlags(this TipoDeEstimuloFlags tipo)
		{
			return tipo switch
			{
				TipoDeEstimuloFlags.None => TipoDeEstimulo.None, 
				TipoDeEstimuloFlags.tactil => TipoDeEstimulo.tactil, 
				TipoDeEstimuloFlags.auditiva => TipoDeEstimulo.auditiva, 
				TipoDeEstimuloFlags.visual => TipoDeEstimulo.visual, 
				TipoDeEstimuloFlags.olfativa => TipoDeEstimulo.olfativa, 
				TipoDeEstimuloFlags.gustativa => TipoDeEstimulo.gustativa, 
				TipoDeEstimuloFlags.energetica => TipoDeEstimulo.energetica, 
				TipoDeEstimuloFlags.agarrante => TipoDeEstimulo.agarrante, 
				TipoDeEstimuloFlags.coital => TipoDeEstimulo.coital, 
				TipoDeEstimuloFlags.desvestidura => TipoDeEstimulo.desvestidura, 
				TipoDeEstimuloFlags.empujante => TipoDeEstimulo.empujante, 
				TipoDeEstimuloFlags.peticionDesvestidura => TipoDeEstimulo.peticionDesvestidura, 
				TipoDeEstimuloFlags.ejecucionDePose => TipoDeEstimulo.ejecucionDePose, 
				TipoDeEstimuloFlags.peticionEjecucionDePose => TipoDeEstimulo.peticionEjecucionDePose, 
				TipoDeEstimuloFlags.manipulacionDeBone => TipoDeEstimulo.manipulandoBone, 
				TipoDeEstimuloFlags.peticionMovimientoDeBone => TipoDeEstimulo.guiandoBone, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		public static ParteQuePuedeEstimular ObtenerEstimulanteDeTipoDeEstimuloEspecifico(this int TipoDeEstimuloEspecifico, TipoDeEstimulo tipoDeEstimulo)
		{
			return tipoDeEstimulo switch
			{
				TipoDeEstimulo.tactil => ((TipoDeEstimuloTactil)TipoDeEstimuloEspecifico).ObtenerEstimulanteDeTipoDeEstimuloEspecifico(), 
				TipoDeEstimulo.visual => ((TipoDeEstimuloVisual)TipoDeEstimuloEspecifico).ObtenerEstimulanteDeTipoDeEstimuloEspecifico(), 
				TipoDeEstimulo.coital => ((TipoDeEstimuloCoital)TipoDeEstimuloEspecifico).ObtenerEstimulanteDeTipoDeEstimuloEspecifico(), 
				_ => throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString()), 
			};
		}

		public static ParteQuePuedeEstimular ObtenerEstimulanteDeTipoDeEstimuloEspecifico(this TipoDeEstimuloTactil TipoDeEstimuloEspecifico)
		{
			return TipoDeEstimuloEspecifico switch
			{
				TipoDeEstimuloTactil.None => ParteQuePuedeEstimular.noEspecificada, 
				TipoDeEstimuloTactil.caricia => ParteQuePuedeEstimular.manos, 
				TipoDeEstimuloTactil.golpe => ParteQuePuedeEstimular.manos, 
				TipoDeEstimuloTactil.beso => ParteQuePuedeEstimular.boca, 
				TipoDeEstimuloTactil.lambida => ParteQuePuedeEstimular.lengua, 
				TipoDeEstimuloTactil.derramamientoSobre => ParteQuePuedeEstimular.semen, 
				TipoDeEstimuloTactil.derramamientoDentro => ParteQuePuedeEstimular.semen, 
				TipoDeEstimuloTactil.poking => ParteQuePuedeEstimular.dedo, 
				TipoDeEstimuloTactil.slapping => ParteQuePuedeEstimular.manos, 
				TipoDeEstimuloTactil.humping => ParteQuePuedeEstimular.torzo, 
				TipoDeEstimuloTactil.dryHump => ParteQuePuedeEstimular.pene, 
				_ => throw new ArgumentOutOfRangeException(TipoDeEstimuloEspecifico.ToString()), 
			};
		}

		public static ParteQuePuedeEstimular ObtenerEstimulanteDeTipoDeEstimuloEspecifico(this TipoDeEstimuloVisual TipoDeEstimuloEspecifico)
		{
			return TipoDeEstimuloEspecifico switch
			{
				TipoDeEstimuloVisual.None => ParteQuePuedeEstimular.noEspecificada, 
				TipoDeEstimuloVisual.normal => ParteQuePuedeEstimular.ojos, 
				TipoDeEstimuloVisual.fotografiada => ParteQuePuedeEstimular.propSexToy, 
				_ => throw new ArgumentOutOfRangeException(TipoDeEstimuloEspecifico.ToString()), 
			};
		}

		public static ParteQuePuedeEstimular ObtenerEstimulanteDeTipoDeEstimuloEspecifico(this TipoDeEstimuloCoital TipoDeEstimuloEspecifico)
		{
			return TipoDeEstimuloEspecifico switch
			{
				TipoDeEstimuloCoital.None => ParteQuePuedeEstimular.noEspecificada, 
				TipoDeEstimuloCoital.otros => ParteQuePuedeEstimular.propSexToy, 
				TipoDeEstimuloCoital.conPene => ParteQuePuedeEstimular.pene, 
				TipoDeEstimuloCoital.conDedo => ParteQuePuedeEstimular.dedo, 
				_ => throw new ArgumentOutOfRangeException(TipoDeEstimuloEspecifico.ToString()), 
			};
		}

		public static int ObtenerTipoDeEstimulo(this ParteQuePuedeEstimular estimulanteParte, TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano estimulada, bool esGolpe = false, InteracionEstimulanteBasica estimulo = null)
		{
			return tipoDeEstimulo switch
			{
				TipoDeEstimulo.tactil => (int)(estimulo?.ObtenerTipoDeEstimuloTactil(estimulada, estimulanteParte, esGolpe) ?? estimulanteParte.ObtenerTipoDeEstimuloTactil(esGolpe, estimulada)), 
				TipoDeEstimulo.visual => (int)estimulanteParte.ObtenerTipoDeEstimuloVisual(), 
				TipoDeEstimulo.coital => (int)estimulanteParte.ObtenerTipoDeEstimuloCoital(), 
				_ => 1, 
			};
		}

		public static TipoDeEstimuloVisual ObtenerTipoDeEstimuloVisual(this ParteQuePuedeEstimular estimulanteParte)
		{
			switch (estimulanteParte)
			{
			case ParteQuePuedeEstimular.None:
			case ParteQuePuedeEstimular.noEspecificada:
			case ParteQuePuedeEstimular.piernas:
			case ParteQuePuedeEstimular.manos:
			case ParteQuePuedeEstimular.pene:
			case ParteQuePuedeEstimular.torzo:
			case ParteQuePuedeEstimular.lengua:
			case ParteQuePuedeEstimular.boca:
			case ParteQuePuedeEstimular.ojos:
			case ParteQuePuedeEstimular.semen:
			case ParteQuePuedeEstimular.dedo:
				return TipoDeEstimuloVisual.normal;
			case ParteQuePuedeEstimular.propSexToy:
				return TipoDeEstimuloVisual.fotografiada;
			default:
				throw new ArgumentOutOfRangeException(estimulanteParte.ToString());
			}
		}

		public static TipoDeEstimuloCoital ObtenerTipoDeEstimuloCoitalInvertido(this ParteDelCuerpoHumano estimulanteParte)
		{
			return estimulanteParte switch
			{
				ParteDelCuerpoHumano.pene => TipoDeEstimuloCoital.conPene, 
				ParteDelCuerpoHumano.manos => TipoDeEstimuloCoital.conDedo, 
				_ => TipoDeEstimuloCoital.otros, 
			};
		}

		public static TipoDeEstimuloCoital ObtenerTipoDeEstimuloCoital(this ParteQuePuedeEstimular estimulanteParte)
		{
			switch (estimulanteParte)
			{
			case ParteQuePuedeEstimular.None:
			case ParteQuePuedeEstimular.noEspecificada:
				return TipoDeEstimuloCoital.None;
			case ParteQuePuedeEstimular.piernas:
			case ParteQuePuedeEstimular.manos:
			case ParteQuePuedeEstimular.propSexToy:
			case ParteQuePuedeEstimular.torzo:
			case ParteQuePuedeEstimular.lengua:
			case ParteQuePuedeEstimular.boca:
			case ParteQuePuedeEstimular.ojos:
			case ParteQuePuedeEstimular.semen:
				return TipoDeEstimuloCoital.otros;
			case ParteQuePuedeEstimular.dedo:
				return TipoDeEstimuloCoital.conDedo;
			case ParteQuePuedeEstimular.pene:
				return TipoDeEstimuloCoital.conPene;
			default:
				throw new ArgumentOutOfRangeException(estimulanteParte.ToString());
			}
		}

		private static TipoDeEstimuloTactil ObtenerTipoDeEstimuloTactilDerramamiento(this ParteQuePuedeEstimular estimulanteParte, ParteDelCuerpoHumano estimulada)
		{
			if (estimulanteParte != ParteQuePuedeEstimular.semen)
			{
				throw new InvalidOperationException();
			}
			if (estimulada == ParteDelCuerpoHumano.bocaInterno || estimulada == ParteDelCuerpoHumano.globosOculares || (uint)(estimulada - 31) <= 1u)
			{
				return TipoDeEstimuloTactil.derramamientoDentro;
			}
			return TipoDeEstimuloTactil.derramamientoSobre;
		}

		private static TipoDeEstimuloTactil ObtenerTipoDeEstimuloTactilDerramamiento(this ParteQuePuedeEstimular estimulanteParte)
		{
			if (estimulanteParte != ParteQuePuedeEstimular.semen)
			{
				throw new InvalidOperationException();
			}
			return TipoDeEstimuloTactil.derramamientoSobre;
		}

		private static TipoDeEstimuloTactil ObtenerTipoDeEstimuloTactilDeGolpe(this ParteQuePuedeEstimular estimulanteParte, ParteDelCuerpoHumano estimulada)
		{
			if (estimulanteParte == ParteQuePuedeEstimular.semen)
			{
				return estimulanteParte.ObtenerTipoDeEstimuloTactilDerramamiento(estimulada);
			}
			switch (estimulada)
			{
			case ParteDelCuerpoHumano.globosOculares:
				switch (estimulanteParte)
				{
				case ParteQuePuedeEstimular.noEspecificada:
				case ParteQuePuedeEstimular.piernas:
				case ParteQuePuedeEstimular.manos:
				case ParteQuePuedeEstimular.pene:
				case ParteQuePuedeEstimular.propSexToy:
				case ParteQuePuedeEstimular.torzo:
				case ParteQuePuedeEstimular.dedo:
					return TipoDeEstimuloTactil.poking;
				}
				break;
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.nalgas:
				if (estimulanteParte == ParteQuePuedeEstimular.pene || estimulanteParte == ParteQuePuedeEstimular.propSexToy)
				{
					return TipoDeEstimuloTactil.slapping;
				}
				break;
			}
			return estimulanteParte.ObtenerTipoDeEstimuloTactilDeGolpe();
		}

		private static TipoDeEstimuloTactil ObtenerTipoDeEstimuloTactilDeGolpe(this ParteQuePuedeEstimular estimulanteParte)
		{
			switch (estimulanteParte)
			{
			case ParteQuePuedeEstimular.None:
			case ParteQuePuedeEstimular.noEspecificada:
				return TipoDeEstimuloTactil.None;
			case ParteQuePuedeEstimular.piernas:
			case ParteQuePuedeEstimular.torzo:
			case ParteQuePuedeEstimular.boca:
			case ParteQuePuedeEstimular.ojos:
				return TipoDeEstimuloTactil.golpe;
			case ParteQuePuedeEstimular.lengua:
			case ParteQuePuedeEstimular.dedo:
				return TipoDeEstimuloTactil.poking;
			case ParteQuePuedeEstimular.manos:
			case ParteQuePuedeEstimular.pene:
			case ParteQuePuedeEstimular.propSexToy:
				return TipoDeEstimuloTactil.slapping;
			case ParteQuePuedeEstimular.semen:
				return estimulanteParte.ObtenerTipoDeEstimuloTactilDerramamiento();
			default:
				throw new ArgumentOutOfRangeException(estimulanteParte.ToString());
			}
		}

		private static TipoDeEstimuloTactil ObtenerTipoDeEstimuloTactilDeNOGolpe(this ParteQuePuedeEstimular estimulanteParte)
		{
			switch (estimulanteParte)
			{
			case ParteQuePuedeEstimular.None:
			case ParteQuePuedeEstimular.noEspecificada:
				return TipoDeEstimuloTactil.None;
			case ParteQuePuedeEstimular.piernas:
			case ParteQuePuedeEstimular.manos:
			case ParteQuePuedeEstimular.torzo:
			case ParteQuePuedeEstimular.ojos:
				return TipoDeEstimuloTactil.caricia;
			case ParteQuePuedeEstimular.propSexToy:
			case ParteQuePuedeEstimular.dedo:
				return TipoDeEstimuloTactil.poking;
			case ParteQuePuedeEstimular.pene:
				return TipoDeEstimuloTactil.dryHump;
			case ParteQuePuedeEstimular.lengua:
				return TipoDeEstimuloTactil.lambida;
			case ParteQuePuedeEstimular.boca:
				return TipoDeEstimuloTactil.beso;
			case ParteQuePuedeEstimular.semen:
				return estimulanteParte.ObtenerTipoDeEstimuloTactilDerramamiento();
			default:
				throw new ArgumentOutOfRangeException(estimulanteParte.ToString());
			}
		}

		private static TipoDeEstimuloTactil ObtenerTipoDeEstimuloTactilDeNOGolpe(this ParteQuePuedeEstimular estimulanteParte, ParteDelCuerpoHumano estimulada)
		{
			switch (estimulanteParte)
			{
			case ParteQuePuedeEstimular.propSexToy:
				return TipoDeEstimuloTactil.poking;
			case ParteQuePuedeEstimular.pene:
				if (estimulada != ParteDelCuerpoHumano.globosOculares || estimulada != ParteDelCuerpoHumano.vag || estimulada != ParteDelCuerpoHumano.ano || estimulada != ParteDelCuerpoHumano.bocaInterno)
				{
					return TipoDeEstimuloTactil.dryHump;
				}
				return TipoDeEstimuloTactil.poking;
			case ParteQuePuedeEstimular.dedo:
				switch (estimulada)
				{
				case ParteDelCuerpoHumano.labios:
				case ParteDelCuerpoHumano.bocaInterno:
				case ParteDelCuerpoHumano.pezones:
				case ParteDelCuerpoHumano.labiosVaginales:
				case ParteDelCuerpoHumano.clitoris:
				case ParteDelCuerpoHumano.vag:
					return TipoDeEstimuloTactil.caricia;
				}
				break;
			case ParteQuePuedeEstimular.manos:
				if (estimulada == ParteDelCuerpoHumano.nariz || (uint)(estimulada - 12) <= 1u || estimulada == ParteDelCuerpoHumano.ano)
				{
					return TipoDeEstimuloTactil.poking;
				}
				break;
			case ParteQuePuedeEstimular.semen:
				return estimulanteParte.ObtenerTipoDeEstimuloTactilDerramamiento(estimulada);
			case ParteQuePuedeEstimular.piernas:
			case ParteQuePuedeEstimular.torzo:
				if (estimulada != ParteDelCuerpoHumano.globosOculares)
				{
					return TipoDeEstimuloTactil.humping;
				}
				break;
			}
			if (estimulada == ParteDelCuerpoHumano.globosOculares)
			{
				return TipoDeEstimuloTactil.poking;
			}
			return estimulanteParte.ObtenerTipoDeEstimuloTactilDeNOGolpe();
		}

		public static TipoDeEstimuloTactilInvertido ObtenerTipoDeEstimuloTactil(this ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada, bool esHandjob)
		{
			switch (estimulante)
			{
			case ParteQuePuedeEstimular.manos:
				if (estimulada == ParteDelCuerpoHumano.pene)
				{
					if (esHandjob)
					{
						return TipoDeEstimuloTactilInvertido.handjob;
					}
					return TipoDeEstimuloTactilInvertido.massage;
				}
				return TipoDeEstimuloTactilInvertido.massage;
			case ParteQuePuedeEstimular.None:
			case ParteQuePuedeEstimular.noEspecificada:
			case ParteQuePuedeEstimular.piernas:
			case ParteQuePuedeEstimular.pene:
			case ParteQuePuedeEstimular.propSexToy:
			case ParteQuePuedeEstimular.torzo:
			case ParteQuePuedeEstimular.lengua:
			case ParteQuePuedeEstimular.boca:
			case ParteQuePuedeEstimular.ojos:
			case ParteQuePuedeEstimular.semen:
			case ParteQuePuedeEstimular.dedo:
				return TipoDeEstimuloTactilInvertido.None;
			default:
				throw new ArgumentOutOfRangeException(estimulante.ToString());
			}
		}

		[Obsolete("OJO, no es compatible con masaje vs pene, siempre retornara hand job en lugar de masaje en el pene...")]
		public static TipoDeEstimuloTactilInvertido ObtenerTipoDeEstimuloTactil(this ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada)
		{
			switch (estimulante)
			{
			case ParteQuePuedeEstimular.manos:
				if (estimulada == ParteDelCuerpoHumano.pene)
				{
					return TipoDeEstimuloTactilInvertido.handjob;
				}
				return TipoDeEstimuloTactilInvertido.massage;
			case ParteQuePuedeEstimular.None:
			case ParteQuePuedeEstimular.noEspecificada:
			case ParteQuePuedeEstimular.piernas:
			case ParteQuePuedeEstimular.pene:
			case ParteQuePuedeEstimular.propSexToy:
			case ParteQuePuedeEstimular.torzo:
			case ParteQuePuedeEstimular.lengua:
			case ParteQuePuedeEstimular.boca:
			case ParteQuePuedeEstimular.ojos:
			case ParteQuePuedeEstimular.semen:
			case ParteQuePuedeEstimular.dedo:
				return TipoDeEstimuloTactilInvertido.None;
			default:
				throw new ArgumentOutOfRangeException(estimulante.ToString());
			}
		}

		public static TipoDeEstimuloTactil ObtenerTipoDeEstimuloTactil(this InteracionEstimulanteBasica estimulo, PrioridadDeParteDelCuerpoHumanoContexto contexto, ParteQuePuedeEstimular estimulante, bool esGolpe)
		{
			ParteDelCuerpoHumano estimulada = estimulo.PartePrincipalEstimulada(contexto);
			return estimulo.ObtenerTipoDeEstimuloTactil(estimulada, estimulante, esGolpe);
		}

		public static TipoDeEstimuloTactil ObtenerTipoDeEstimuloTactil(this InteracionEstimulanteBasica estimulo, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, bool esGolpe)
		{
			if (!(estimulo is EstimuloTactilDeSemen estimuloTactilDeSemen) || estimulante != ParteQuePuedeEstimular.semen)
			{
				return estimulante.ObtenerTipoDeEstimuloTactil(esGolpe, estimulada);
			}
			if (!estimuloTactilDeSemen.penetrando.HasValue)
			{
				return estimulante.ObtenerTipoDeEstimuloTactilDerramamiento(estimulada);
			}
			return estimulante.ObtenerTipoDeEstimuloTactilDerramamientoEnHole(estimulada, estimuloTactilDeSemen.penetrando.Value);
		}

		public static TipoDeEstimuloTactil ObtenerTipoDeEstimuloTactilDerramamientoEnHole(this ParteQuePuedeEstimular estimulanteParte, ParteDelCuerpoHumano estimulada, ParteDelCuerpoHumano penetrando)
		{
			if (estimulanteParte != ParteQuePuedeEstimular.semen)
			{
				throw new InvalidOperationException();
			}
			switch (penetrando)
			{
			case ParteDelCuerpoHumano.bocaInterno:
				if (estimulada == ParteDelCuerpoHumano.bocaInterno)
				{
					return TipoDeEstimuloTactil.derramamientoDentro;
				}
				return TipoDeEstimuloTactil.derramamientoSobre;
			case ParteDelCuerpoHumano.ano:
				if (estimulada == ParteDelCuerpoHumano.ano)
				{
					return TipoDeEstimuloTactil.derramamientoDentro;
				}
				return TipoDeEstimuloTactil.derramamientoSobre;
			case ParteDelCuerpoHumano.vag:
				if (estimulada == ParteDelCuerpoHumano.vag)
				{
					return TipoDeEstimuloTactil.derramamientoDentro;
				}
				return TipoDeEstimuloTactil.derramamientoSobre;
			default:
				throw new ArgumentOutOfRangeException(penetrando.ToString());
			}
		}

		public static TipoDeEstimuloTactil ObtenerTipoDeEstimuloTactil(this ParteQuePuedeEstimular estimulanteParte, bool esGolpe, ParteDelCuerpoHumano estimulada)
		{
			if (esGolpe)
			{
				return estimulanteParte.ObtenerTipoDeEstimuloTactilDeGolpe(estimulada);
			}
			return estimulanteParte.ObtenerTipoDeEstimuloTactilDeNOGolpe(estimulada);
		}

		public static TipoDeEstimuloTactil ObtenerTipoDeEstimuloTactil(this ParteQuePuedeEstimular estimulanteParte, bool esGolpe)
		{
			if (esGolpe)
			{
				return estimulanteParte.ObtenerTipoDeEstimuloTactilDeGolpe();
			}
			return estimulanteParte.ObtenerTipoDeEstimuloTactilDeNOGolpe();
		}

		public static float Prioridad(this TipoDeEstimuloVisual tipo)
		{
			return tipo switch
			{
				TipoDeEstimuloVisual.None => 1f, 
				TipoDeEstimuloVisual.normal => 2f, 
				TipoDeEstimuloVisual.fotografiada => 4f, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		public static float Prioridad(this TipoDeEstimuloTactil tipo)
		{
			return tipo switch
			{
				TipoDeEstimuloTactil.None => 1f, 
				TipoDeEstimuloTactil.caricia => 1.11f, 
				TipoDeEstimuloTactil.humping => 1.13f, 
				TipoDeEstimuloTactil.beso => 1.14f, 
				TipoDeEstimuloTactil.lambida => 1.15f, 
				TipoDeEstimuloTactil.poking => 1.16f, 
				TipoDeEstimuloTactil.slapping => 1.17f, 
				TipoDeEstimuloTactil.dryHump => 1.7f, 
				TipoDeEstimuloTactil.derramamientoSobre => 1.9f, 
				TipoDeEstimuloTactil.derramamientoDentro => 1.95f, 
				TipoDeEstimuloTactil.golpe => 2f, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		public static float Prioridad(this TipoDeEstimuloCoital coital)
		{
			return coital switch
			{
				TipoDeEstimuloCoital.None => 1f, 
				TipoDeEstimuloCoital.otros => 1.8f, 
				TipoDeEstimuloCoital.conPene => 1.9f, 
				TipoDeEstimuloCoital.conDedo => 2f, 
				_ => throw new ArgumentOutOfRangeException(coital.ToString()), 
			};
		}

		public static int Prioridad(this TipoDeEstimulo tipo)
		{
			int num = 1;
			return tipo switch
			{
				TipoDeEstimulo.None => 0, 
				TipoDeEstimulo.desvestidura => num * 500, 
				TipoDeEstimulo.ejecucionDePose => num * 400, 
				TipoDeEstimulo.manipulandoBone => num * 300, 
				TipoDeEstimulo.peticionEjecucionDePose => num * 250, 
				TipoDeEstimulo.peticionDesvestidura => num * 200, 
				TipoDeEstimulo.guiandoBone => num * 150, 
				TipoDeEstimulo.coital => num * 100, 
				TipoDeEstimulo.tactil => num * 10, 
				TipoDeEstimulo.visual => num, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		public static bool EsIntercambioCoital(this TipoDeEstimulo tipo)
		{
			switch (tipo)
			{
			case TipoDeEstimulo.coital:
				return true;
			case TipoDeEstimulo.None:
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.auditiva:
			case TipoDeEstimulo.visual:
			case TipoDeEstimulo.olfativa:
			case TipoDeEstimulo.gustativa:
			case TipoDeEstimulo.energetica:
			case TipoDeEstimulo.agarrante:
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.empujante:
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
			case TipoDeEstimulo.manipulandoBone:
				return false;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		public static bool EsIntercambioFisico(this TipoDeEstimulo tipo)
		{
			switch (tipo)
			{
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.gustativa:
			case TipoDeEstimulo.agarrante:
			case TipoDeEstimulo.coital:
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.empujante:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.manipulandoBone:
				return true;
			case TipoDeEstimulo.None:
			case TipoDeEstimulo.auditiva:
			case TipoDeEstimulo.visual:
			case TipoDeEstimulo.olfativa:
			case TipoDeEstimulo.energetica:
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
				return false;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		[Obsolete("TODO")]
		public static bool EsIntercambioVisual(this TipoDeEstimulo tipo)
		{
			switch (tipo)
			{
			case TipoDeEstimulo.visual:
				return true;
			case TipoDeEstimulo.None:
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.auditiva:
			case TipoDeEstimulo.olfativa:
			case TipoDeEstimulo.gustativa:
			case TipoDeEstimulo.energetica:
			case TipoDeEstimulo.agarrante:
			case TipoDeEstimulo.coital:
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.empujante:
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
			case TipoDeEstimulo.manipulandoBone:
				return false;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		public static bool EsIntercambioVerbal(this TipoDeEstimulo tipo)
		{
			switch (tipo)
			{
			case TipoDeEstimulo.auditiva:
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
				return true;
			case TipoDeEstimulo.None:
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.visual:
			case TipoDeEstimulo.olfativa:
			case TipoDeEstimulo.gustativa:
			case TipoDeEstimulo.energetica:
			case TipoDeEstimulo.agarrante:
			case TipoDeEstimulo.coital:
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.empujante:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.manipulandoBone:
				return false;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		public static bool EsIntercambioExposicion(this TipoDeEstimulo tipo)
		{
			switch (tipo)
			{
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
			case TipoDeEstimulo.manipulandoBone:
				return true;
			case TipoDeEstimulo.None:
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.auditiva:
			case TipoDeEstimulo.visual:
			case TipoDeEstimulo.olfativa:
			case TipoDeEstimulo.gustativa:
			case TipoDeEstimulo.energetica:
			case TipoDeEstimulo.agarrante:
			case TipoDeEstimulo.coital:
			case TipoDeEstimulo.empujante:
				return false;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}
	}
}
