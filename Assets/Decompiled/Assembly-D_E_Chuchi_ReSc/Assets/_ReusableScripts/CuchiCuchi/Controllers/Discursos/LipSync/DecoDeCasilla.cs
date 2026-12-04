using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync
{
	public class DecoDeCasilla : IDecoDeCasilla
	{
		public void Decodificar(ref Silaba owner, ref Casilla casilla, int casillaIndex, out TipoDeCasillaPronunciable tipo, out Phoneme phoneme)
		{
			tipo = TipoDeCasillaPronunciable.None;
			phoneme = Phoneme.None;
			switch (casilla.tipo)
			{
			case TipoDeCasilla.simple:
				switch (casilla.primer.tipo)
				{
				case TipoDeCharacter.espacio:
				case TipoDeCharacter.punto:
				case TipoDeCharacter.dosPuntos:
				case TipoDeCharacter.simbolo:
					phoneme = Phoneme.None;
					tipo = TipoDeCasillaPronunciable.extencion;
					break;
				case TipoDeCharacter.coma:
				case TipoDeCharacter.puntoYComa:
					phoneme = Phoneme.None;
					tipo = TipoDeCasillaPronunciable.None;
					break;
				case TipoDeCharacter.consonante:
					phoneme = ObtenerPhonemeDeConsonante(casilla.primer.upper.Value);
					if (phoneme == Phoneme.None)
					{
						tipo = TipoDeCasillaPronunciable.None;
					}
					else
					{
						tipo = TipoDeCasillaPronunciable.Phoneme;
					}
					break;
				case TipoDeCharacter.vocal:
					phoneme = ObtenerPhonemeDeVocal(casilla.primer.upper.Value);
					if (phoneme == Phoneme.None)
					{
						tipo = TipoDeCasillaPronunciable.None;
					}
					else
					{
						tipo = TipoDeCasillaPronunciable.Phoneme;
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(casilla.primer.tipo.ToString());
				}
				break;
			case TipoDeCasilla.consonanteCompuesta:
				phoneme = ObtenerPhonemeDeConsonante(casilla.primer.upper.Value, casilla.segundo.upper.Value);
				if (phoneme == Phoneme.None)
				{
					phoneme = ObtenerPhonemeDeConsonante(casilla.primer.upper.Value);
				}
				if (phoneme == Phoneme.None)
				{
					tipo = TipoDeCasillaPronunciable.None;
				}
				else
				{
					tipo = TipoDeCasillaPronunciable.Phoneme;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(casilla.tipo.ToString());
			}
		}

		public bool CasillaPrimariaEsMuda(ref Casilla casilla)
		{
			switch (casilla.tipo)
			{
			case TipoDeCasilla.simple:
				if (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id == Localizacion.ES && casilla.primer.upper == 'H')
				{
					return true;
				}
				if (casilla.primer.@char == '\'')
				{
					return true;
				}
				break;
			}
			return false;
		}

		public bool CasillaSegundariaEsMuda(ref Casilla segunda, ref Casilla primera)
		{
			switch (segunda.tipo)
			{
			case TipoDeCasilla.simple:
				if (segunda.primer.upper == 'H')
				{
					return true;
				}
				switch (primera.tipo)
				{
				case TipoDeCasilla.simple:
					if (segunda.primer.upper == 'K' && primera.primer.@char == 'C')
					{
						return true;
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(primera.tipo.ToString());
				case TipoDeCasilla.consonanteCompuesta:
					break;
				}
				return false;
			case TipoDeCasilla.consonanteCompuesta:
				return false;
			default:
				throw new ArgumentOutOfRangeException(segunda.tipo.ToString());
			}
		}

		private Phoneme ObtenerPhonemeDeVocal(char vocal)
		{
			return Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id switch
			{
				Localizacion.US => ObtenerPhonemeDeVocalUS(vocal), 
				Localizacion.ES => ObtenerPhonemeDeVocalES(vocal), 
				_ => throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString()), 
			};
		}

		private Phoneme ObtenerPhonemeDeConsonante(char primeraConsonante, char segundaConsonante)
		{
			return Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id switch
			{
				Localizacion.US => ObtenerPhonemeDeConsonanteUS(primeraConsonante, segundaConsonante), 
				Localizacion.ES => ObtenerPhonemeDeConsonanteES(primeraConsonante, segundaConsonante), 
				_ => throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString()), 
			};
		}

		private Phoneme ObtenerPhonemeDeConsonante(char primeraConsonante)
		{
			return Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id switch
			{
				Localizacion.US => ObtenerPhonemeDeConsonanteUS(primeraConsonante), 
				Localizacion.ES => ObtenerPhonemeDeConsonanteES(primeraConsonante), 
				_ => throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString()), 
			};
		}

		private Phoneme ObtenerPhonemeDeVocalUS(char vocal)
		{
			if (!char.IsLetter(vocal))
			{
				throw new NotSupportedException();
			}
			switch (vocal)
			{
			case 'I':
			case 'Y':
				return Phoneme.A1;
			case 'A':
				return Phoneme.B1;
			case 'E':
				return Phoneme.C1;
			case 'O':
				return Phoneme.D1;
			case 'U':
				return Phoneme.A3;
			default:
				throw new NotSupportedException();
			}
		}

		private Phoneme ObtenerPhonemeDeVocalES(char vocal)
		{
			if (!char.IsLetter(vocal))
			{
				throw new NotSupportedException();
			}
			switch (vocal)
			{
			case 'A':
				return Phoneme.A1;
			case 'E':
				return Phoneme.B1;
			case 'I':
			case 'Y':
				return Phoneme.C1;
			case 'O':
				return Phoneme.D1;
			case 'U':
				return Phoneme.A3;
			default:
				throw new NotSupportedException();
			}
		}

		private Phoneme ObtenerPhonemeDeConsonanteUS(char primeraConsonante)
		{
			if (!char.IsLetter(primeraConsonante))
			{
				throw new NotSupportedException();
			}
			switch (primeraConsonante)
			{
			case 'F':
			case 'V':
				return Phoneme.B2;
			case 'D':
			case 'L':
				return Phoneme.C2;
			case 'B':
			case 'M':
			case 'P':
				return Phoneme.D2;
			case 'Q':
			case 'W':
				return Phoneme.A3;
			case 'H':
				return Phoneme.B3;
			default:
				return Phoneme.A2;
			}
		}

		private Phoneme ObtenerPhonemeDeConsonanteES(char primeraConsonante)
		{
			switch (primeraConsonante)
			{
			case 'F':
			case 'V':
				return Phoneme.B2;
			case 'D':
			case 'L':
				return Phoneme.C2;
			case 'B':
			case 'M':
			case 'P':
				return Phoneme.D2;
			case 'W':
				return Phoneme.A3;
			case 'H':
				return Phoneme.B3;
			default:
				return Phoneme.A2;
			}
		}

		private Phoneme ObtenerPhonemeDeConsonanteUS(char primeraConsonante, char segundaConsonante)
		{
			if (primeraConsonante == 'P' && segundaConsonante == 'H')
			{
				return Phoneme.B2;
			}
			if (primeraConsonante == 'T' && segundaConsonante == 'H')
			{
				return Phoneme.C2;
			}
			if (primeraConsonante == 'S' && segundaConsonante == 'H')
			{
				return Phoneme.A2;
			}
			if (primeraConsonante == 'C' && segundaConsonante == 'H')
			{
				return Phoneme.A2;
			}
			return Phoneme.None;
		}

		private Phoneme ObtenerPhonemeDeConsonanteES(char primeraConsonante, char segundaConsonante)
		{
			return ObtenerPhonemeDeConsonanteUS(primeraConsonante, segundaConsonante);
		}
	}
}
