using System;
using Assets.TValle.BeachGirl.Runtime;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync
{
	[Serializable]
	public struct CasillaPronunciable
	{
		public float durationMod;

		public Casilla casilla;

		public TipoDeCasillaPronunciable tipo;

		public Phoneme phenome;

		public float duration
		{
			get
			{
				float num = 1f;
				if (casilla.tipo == TipoDeCasilla.simple)
				{
					switch (casilla.primer.tipo)
					{
					case TipoDeCharacter.espacio:
						num = 1.333f;
						break;
					case TipoDeCharacter.coma:
					case TipoDeCharacter.puntoYComa:
						num = 1.3f;
						break;
					case TipoDeCharacter.dosPuntos:
						num = 1.5f;
						break;
					case TipoDeCharacter.punto:
						num = 0.333f;
						break;
					case TipoDeCharacter.simbolo:
						num = 0.666f;
						break;
					default:
						throw new ArgumentOutOfRangeException(casilla.primer.tipo.ToString());
					case TipoDeCharacter.consonante:
					case TipoDeCharacter.vocal:
						break;
					}
				}
				return (float)casilla.largo * durationMod * num;
			}
		}

		public CasillaPronunciable(Casilla casilla, TipoDeCasillaPronunciable tipo, Phoneme phenome)
		{
			this.casilla = casilla;
			this.tipo = tipo;
			this.phenome = phenome;
			durationMod = 1f;
		}
	}
}
