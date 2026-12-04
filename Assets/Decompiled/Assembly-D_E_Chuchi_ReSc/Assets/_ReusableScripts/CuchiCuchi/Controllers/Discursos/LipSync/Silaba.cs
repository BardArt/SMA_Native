using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync
{
	[Serializable]
	public struct Silaba : IEnumerable<Casilla>, IEnumerable
	{
		public TipoDeSilaba tipo;

		public float duracionMod;

		public Casilla primera;

		public Casilla segunda;

		public Silaba(Casilla casilla)
		{
			duracionMod = Mathf.Clamp(casilla.largo, 1, 10);
			primera = casilla;
			segunda = default(Casilla);
			switch (primera.tipo)
			{
			case TipoDeCasilla.simple:
				switch (primera.primer.tipo)
				{
				case TipoDeCharacter.espacio:
					tipo = TipoDeSilaba.espacio;
					break;
				case TipoDeCharacter.coma:
				case TipoDeCharacter.punto:
				case TipoDeCharacter.dosPuntos:
				case TipoDeCharacter.puntoYComa:
				case TipoDeCharacter.simbolo:
					tipo = TipoDeSilaba.simbolo;
					break;
				case TipoDeCharacter.consonante:
					tipo = TipoDeSilaba.unaConsonante;
					break;
				case TipoDeCharacter.vocal:
					tipo = TipoDeSilaba.unaVocal;
					break;
				default:
					throw new ArgumentOutOfRangeException(primera.primer.tipo.ToString());
				}
				break;
			case TipoDeCasilla.consonanteCompuesta:
				tipo = TipoDeSilaba.consonanteCompuesta;
				break;
			default:
				throw new ArgumentOutOfRangeException(primera.tipo.ToString());
			}
		}

		public Silaba(Casilla a, Casilla b)
		{
			duracionMod = 1f;
			primera = a;
			segunda = b;
			bool flag = a.tipo == TipoDeCasilla.simple;
			bool flag2 = b.tipo == TipoDeCasilla.simple;
			if (!flag)
			{
				foreach (CasillaDeCharacters item in a)
				{
					if (item.tipo != TipoDeCharacter.consonante)
					{
						throw new NotSupportedException("vocal o simbolo compuesta aun no es soportado: " + item.@char);
					}
				}
			}
			if (!flag2)
			{
				foreach (CasillaDeCharacters item2 in b)
				{
					if (item2.tipo != TipoDeCharacter.consonante)
					{
						throw new NotSupportedException("vocal o simbolo compuesta aun no es soportado: " + item2.@char);
					}
				}
			}
			bool flag3 = flag && a.primer.tipo == TipoDeCharacter.vocal;
			bool flag4 = flag && a.primer.tipo == TipoDeCharacter.consonante;
			bool flag5 = !flag && a.primer.tipo == TipoDeCharacter.consonante;
			bool flag6 = flag2 && b.primer.tipo == TipoDeCharacter.vocal;
			bool flag7 = flag2 && b.primer.tipo == TipoDeCharacter.consonante;
			bool flag8 = flag7 && b.primer.upper == 'Y';
			bool flag9 = !flag2 && b.primer.tipo == TipoDeCharacter.consonante;
			flag6 = flag6 || flag8;
			flag7 = !flag8 && flag7;
			if (flag3 && flag6)
			{
				throw new NotSupportedException();
			}
			if (flag4)
			{
				if (flag7)
				{
					throw new NotSupportedException(a.primer.@char + " y " + b.primer.@char + " debieron haber sido consonante compuesta.");
				}
				if (flag9)
				{
					throw new NotSupportedException(a.primer.@char + " y " + string.Join(string.Empty, b.Select((CasillaDeCharacters i) => i.@char.ToString())) + " debieron haber sido consonante compuesta.");
				}
			}
			if (flag7)
			{
				if (flag4)
				{
					throw new NotSupportedException(a.primer.@char + " y " + b.primer.@char + " debieron haber sido consonante compuesta.");
				}
				if (flag5)
				{
					throw new NotSupportedException(string.Join(string.Empty, a.Select((CasillaDeCharacters i) => i.@char.ToString())) + " y " + b.primer.@char + " debieron haber sido consonante compuesta.");
				}
			}
			if (flag5 && flag9)
			{
				throw new NotSupportedException(string.Join(string.Empty, a.Select((CasillaDeCharacters i) => i.@char.ToString())) + " y " + string.Join(string.Empty, b.Select((CasillaDeCharacters i) => i.@char.ToString())) + " son doble consonante compuesta y no es soportado.");
			}
			if (flag3)
			{
				duracionMod = Mathf.Clamp((float)a.largo * 0.6f + (float)b.largo * 0.4f, 1f, 10f);
				if (flag7)
				{
					tipo = TipoDeSilaba.unaVocalConUnaConsonante;
					return;
				}
				if (flag9)
				{
					tipo = TipoDeSilaba.unaVocalConConsonanteCompuesta;
					return;
				}
				throw new ArgumentOutOfRangeException();
			}
			if (flag6)
			{
				duracionMod = Mathf.Clamp((float)a.largo * 0.4f + (float)b.largo * 0.6f, 1f, 10f);
				if (flag4)
				{
					tipo = TipoDeSilaba.unaConsonanteConUnaVocal;
					return;
				}
				if (flag5)
				{
					tipo = TipoDeSilaba.consonanteCompuestaConUnaVocal;
					return;
				}
				throw new ArgumentOutOfRangeException();
			}
			throw new ArgumentOutOfRangeException();
		}

		public IEnumerator<Casilla> GetEnumerator()
		{
			switch (tipo)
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
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw new NotImplementedException();
		}
	}
}
