using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface IReactor
	{
		bool Reaccionar(IReadOnlyList<ICalculoDeEstimulo> resultadosEnFrame, Comparison<ICalculoDeEstimulo> comparison);
	}
}
