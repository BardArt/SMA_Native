using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface IReactorRegistrador
	{
		void Registrar(IReadOnlyList<ICalculoDeEstimulo> resultadosEnFrame);
	}
}
