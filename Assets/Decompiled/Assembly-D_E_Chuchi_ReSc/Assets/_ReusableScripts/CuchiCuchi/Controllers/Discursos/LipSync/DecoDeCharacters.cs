using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync
{
	public class DecoDeCharacters : IDecoDeCharacters
	{
		public TipoDeCharacter Decodificar(char @char)
		{
			return Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id switch
			{
				Localizacion.US => US(@char), 
				Localizacion.ES => ES(@char), 
				_ => throw new ArgumentOutOfRangeException(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id.ToString()), 
			};
		}

		private TipoDeCharacter ES(char @char)
		{
			if (char.IsWhiteSpace(@char))
			{
				return TipoDeCharacter.espacio;
			}
			switch (@char)
			{
			case ',':
				return TipoDeCharacter.coma;
			case '.':
				return TipoDeCharacter.punto;
			case ';':
				return TipoDeCharacter.puntoYComa;
			case ':':
				return TipoDeCharacter.dosPuntos;
			default:
				if (char.IsLetter(@char))
				{
					switch (char.ToUpperInvariant(@char))
					{
					case 'A':
					case 'E':
					case 'I':
					case 'O':
					case 'U':
						return TipoDeCharacter.vocal;
					default:
						return TipoDeCharacter.consonante;
					}
				}
				return TipoDeCharacter.simbolo;
			}
		}

		private TipoDeCharacter US(char @char)
		{
			return ES(@char);
		}
	}
}
