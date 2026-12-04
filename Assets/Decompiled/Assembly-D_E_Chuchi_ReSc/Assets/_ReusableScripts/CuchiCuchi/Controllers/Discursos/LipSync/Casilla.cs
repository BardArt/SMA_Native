using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync
{
	[Serializable]
	public struct Casilla : IEnumerable<CasillaDeCharacters>, IEnumerable
	{
		public CasillaDeCharacters primer;

		public CasillaDeCharacters segundo;

		public TipoDeCasilla tipo;

		public int largo => tipo switch
		{
			TipoDeCasilla.simple => primer.largo, 
			TipoDeCasilla.consonanteCompuesta => Mathf.FloorToInt((float)(primer.largo + segundo.largo) / 2f), 
			_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
		};

		public Casilla(CasillaDeCharacters primer)
		{
			this.primer = primer;
			tipo = TipoDeCasilla.simple;
			segundo = default(CasillaDeCharacters);
		}

		public Casilla(CasillaDeCharacters primer, CasillaDeCharacters segundo)
		{
			this.primer = primer;
			tipo = TipoDeCasilla.consonanteCompuesta;
			this.segundo = segundo;
		}

		public IEnumerator<CasillaDeCharacters> GetEnumerator()
		{
			switch (tipo)
			{
			case TipoDeCasilla.simple:
				yield return primer;
				break;
			case TipoDeCasilla.consonanteCompuesta:
				yield return primer;
				yield return segundo;
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public override string ToString()
		{
			return tipo switch
			{
				TipoDeCasilla.simple => primer.ToString(), 
				TipoDeCasilla.consonanteCompuesta => primer.ToString() + segundo.ToString(), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}
	}
}
