using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos
{
	[Serializable]
	public class ModificadorPorCambioDeEstimulada : ModificadorPorCambiosEnCalculos<ParteDelCuerpoHumano>
	{
		public ModificadorPorCambioDeEstimulada()
			: base((Func<ParteDelCuerpoHumano, ParteDelCuerpoHumano, bool>)((ParteDelCuerpoHumano a, ParteDelCuerpoHumano b) => a == b))
		{
		}
	}
}
