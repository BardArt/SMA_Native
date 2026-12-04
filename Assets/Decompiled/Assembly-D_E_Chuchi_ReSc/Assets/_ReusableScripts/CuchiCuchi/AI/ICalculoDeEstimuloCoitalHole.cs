using System;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculoDeEstimuloCoitalHole : ICalculoDeEstimuloCoitalHoleSimple, ICalculoDeEstimulo<EstimuloPenetrante>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante, ICalculoDeEstimuloCoitalHoleConSubTipoSegundario
	{
		[Obsolete("", true)]
		UmbralBasico.Estado penetracion { get; }

		[Obsolete("", true)]
		UmbralBasico.Estado apertura { get; }

		[Obsolete("", true)]
		UmbralBasico.Estado movimiento { get; }

		[Obsolete("", true)]
		UmbralBasico.Estado profundidad { get; }

		[Obsolete("", true)]
		UmbralBasico.Estado anchura { get; }

		void GetEstados(out UmbralBasico.Estado penetracion, out UmbralBasico.Estado apertura, out UmbralBasico.Estado movimiento, out UmbralBasico.Estado profundidad, out UmbralBasico.Estado anchura);

		void SetEstado(TipoDeEstimuloCoitalSegundaria tipo, ref UmbralBasico.Estado estado);

		void SetEstadoAny(ref UmbralBasico.Estado estado);
	}
}
