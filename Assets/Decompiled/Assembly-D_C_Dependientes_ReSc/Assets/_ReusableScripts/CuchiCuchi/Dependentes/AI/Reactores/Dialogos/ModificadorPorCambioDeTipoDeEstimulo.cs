using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos
{
	[Serializable]
	public class ModificadorPorCambioDeTipoDeEstimulo : ModificadorPorCambiosEnCalculos<TipoDeEstimulo>
	{
		public ModificadorPorCambioDeTipoDeEstimulo()
			: base((Func<TipoDeEstimulo, TipoDeEstimulo, bool>)((TipoDeEstimulo a, TipoDeEstimulo b) => a == b))
		{
		}
	}
}
