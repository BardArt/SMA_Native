using System;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculoDeEstimuloConEstado : ICalculoDeEstimuloGenerando, ICalculoDeEstimulo
	{
		bool esSingleEstado { get; }

		int cantidadDeEstados { get; }

		void GetSingleEstado(out UmbralBasico.Estado estado);

		void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado);

		void GetEstadoCopia(int index, out UmbralBasico.Estado estado);

		void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado);

		[Obsolete("", true)]
		UmbralBasico.Estado EstadoMasFuerte();

		[Obsolete("", true)]
		void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte);
	}
}
