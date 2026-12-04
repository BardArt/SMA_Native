using System.Collections.Generic;
using Assets._ReusableScripts.Sonidos;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques
{
	public interface IReproductorDeSonidoDeToques : IReproductorDeSonidos
	{
		event RegistrandoDeToqueDeSonidoHandler registrandoToque;

		void Init(IEstimulablePorToques target);

		void Init(IReadOnlyList<IEstimulablePorToques> targets);
	}
}
