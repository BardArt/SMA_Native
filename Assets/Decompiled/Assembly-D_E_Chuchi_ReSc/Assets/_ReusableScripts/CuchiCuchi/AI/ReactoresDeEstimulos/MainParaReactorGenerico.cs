using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	[Obsolete("los para reactores son solo reactores q no necesitan data y que son de baja prioridad", true)]
	public class MainParaReactorGenerico : ReactorPadreSinLogica, IParaReactor
	{
		protected sealed override bool ArgumentoEsValido(object arg)
		{
			return arg == null;
		}

		public void Reaccionar(IReadOnlyList<ICalculoDeEstimulo> resultadosEnFrame)
		{
			throw new NotImplementedException();
		}

		public void BeforeReacciones()
		{
			throw new NotImplementedException();
		}
	}
}
