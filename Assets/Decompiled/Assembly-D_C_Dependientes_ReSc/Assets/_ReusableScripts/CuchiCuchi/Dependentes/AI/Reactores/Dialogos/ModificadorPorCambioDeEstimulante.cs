using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos
{
	[Serializable]
	public class ModificadorPorCambioDeEstimulante : ModificadorPorCambiosEnCalculos<ParteQuePuedeEstimular>
	{
		public ModificadorPorCambioDeEstimulante()
			: base((Func<ParteQuePuedeEstimular, ParteQuePuedeEstimular, bool>)((ParteQuePuedeEstimular a, ParteQuePuedeEstimular b) => a == b))
		{
		}
	}
}
