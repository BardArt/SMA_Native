using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos
{
	[Obsolete("NO RECUERDO PARA Q SON", true)]
	public sealed class RecopiladorDeCalculadoresDeSessionesGeneralesTactiles : RecopiladorDeCalculadoresDeSesionesGenerales<TipoDeEstimuloTactil>
	{
		protected override TipoDeEstimuloTactil Parce(int valor)
		{
			return (TipoDeEstimuloTactil)valor;
		}

		protected override int Parce(TipoDeEstimuloTactil enumerable)
		{
			return (int)enumerable;
		}
	}
}
