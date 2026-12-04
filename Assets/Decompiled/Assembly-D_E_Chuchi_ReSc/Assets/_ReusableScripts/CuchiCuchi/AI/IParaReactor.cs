using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface IParaReactor
	{
		void BeforeReacciones();

		void Reaccionar(IReadOnlyList<ICalculoDeEstimulo> resultadosEnFrame);
	}
}
