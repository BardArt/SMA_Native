using System;
using System.Collections;
using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync
{
	[Serializable]
	public struct SilabaPronunciable : IEnumerable<CasillaPronunciable>, IEnumerable
	{
		public Silaba silaba;

		public CasillaPronunciable primera;

		public CasillaPronunciable segunda;

		public float duration
		{
			get
			{
				switch (silaba.tipo)
				{
				case TipoDeSilaba.simbolo:
				case TipoDeSilaba.espacio:
				case TipoDeSilaba.unaVocal:
				case TipoDeSilaba.unaConsonante:
				case TipoDeSilaba.consonanteCompuesta:
					return primera.duration;
				case TipoDeSilaba.unaConsonanteConUnaVocal:
				case TipoDeSilaba.consonanteCompuestaConUnaVocal:
				case TipoDeSilaba.unaVocalConUnaConsonante:
				case TipoDeSilaba.unaVocalConConsonanteCompuesta:
					return primera.duration + segunda.duration;
				default:
					throw new ArgumentOutOfRangeException(silaba.tipo.ToString());
				}
			}
		}

		public SilabaPronunciable(Silaba silaba, IDecoDeCasilla deco)
		{
			if (deco == null)
			{
				throw new ArgumentNullException("deco", "deco null reference.");
			}
			float num = 0f;
			if (deco.CasillaPrimariaEsMuda(ref silaba.primera))
			{
				num = silaba.primera.largo;
				primera = default(CasillaPronunciable);
			}
			else
			{
				deco.Decodificar(ref silaba, ref silaba.primera, 0, out var tipo, out var phoneme);
				primera = new CasillaPronunciable(silaba.primera, tipo, phoneme);
				primera.durationMod *= silaba.duracionMod;
			}
			switch (silaba.tipo)
			{
			case TipoDeSilaba.simbolo:
			case TipoDeSilaba.espacio:
			case TipoDeSilaba.unaVocal:
			case TipoDeSilaba.unaConsonante:
			case TipoDeSilaba.consonanteCompuesta:
				segunda = default(CasillaPronunciable);
				break;
			case TipoDeSilaba.unaConsonanteConUnaVocal:
			case TipoDeSilaba.consonanteCompuestaConUnaVocal:
			{
				deco.Decodificar(ref silaba, ref silaba.segunda, 1, out var tipo3, out var phoneme3);
				segunda = new CasillaPronunciable(silaba.segunda, tipo3, phoneme3);
				primera.durationMod *= 0.5f;
				segunda.durationMod = silaba.duracionMod + num;
				break;
			}
			case TipoDeSilaba.unaVocalConUnaConsonante:
			case TipoDeSilaba.unaVocalConConsonanteCompuesta:
				if (deco.CasillaSegundariaEsMuda(ref silaba.segunda, ref silaba.primera))
				{
					segunda = default(CasillaPronunciable);
					primera.durationMod += (float)silaba.segunda.largo * 0.5f;
				}
				else
				{
					deco.Decodificar(ref silaba, ref silaba.segunda, 1, out var tipo2, out var phoneme2);
					segunda = new CasillaPronunciable(silaba.segunda, tipo2, phoneme2);
					segunda.durationMod = 0.5f * silaba.duracionMod * (num * 0.5f);
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(silaba.tipo.ToString());
			}
			this.silaba = silaba;
		}

		public IEnumerator<CasillaPronunciable> GetEnumerator()
		{
			switch (silaba.tipo)
			{
			case TipoDeSilaba.simbolo:
			case TipoDeSilaba.espacio:
			case TipoDeSilaba.unaVocal:
			case TipoDeSilaba.unaConsonante:
			case TipoDeSilaba.consonanteCompuesta:
				yield return primera;
				break;
			case TipoDeSilaba.unaConsonanteConUnaVocal:
			case TipoDeSilaba.consonanteCompuestaConUnaVocal:
			case TipoDeSilaba.unaVocalConUnaConsonante:
			case TipoDeSilaba.unaVocalConConsonanteCompuesta:
				yield return primera;
				yield return segunda;
				break;
			default:
				throw new ArgumentOutOfRangeException(silaba.tipo.ToString());
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}
}
