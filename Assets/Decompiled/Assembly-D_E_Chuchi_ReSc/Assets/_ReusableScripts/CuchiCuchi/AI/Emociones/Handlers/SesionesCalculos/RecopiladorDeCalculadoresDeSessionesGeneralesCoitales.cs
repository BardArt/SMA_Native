using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos
{
	[Obsolete("NO RECUERDO PARA Q SON", true)]
	public sealed class RecopiladorDeCalculadoresDeSessionesGeneralesCoitales : RecopiladorDeCalculadoresDeSesionesGenerales<TipoDeEstimuloCoital>
	{
		protected override TipoDeEstimuloCoital Parce(int valor)
		{
			return (TipoDeEstimuloCoital)valor;
		}

		protected override int Parce(TipoDeEstimuloCoital enumerable)
		{
			return (int)enumerable;
		}
	}
}
