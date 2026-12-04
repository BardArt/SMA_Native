using System;
using Assets._ReusableScripts.CuchiCuchi.AI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos
{
	[Serializable]
	public class ModificadorPorCambioDeReaccion : ModificadorPorCambiosEnCalculos<ReaccionHumana>
	{
		public ModificadorPorCambioDeReaccion()
			: base((Func<ReaccionHumana, ReaccionHumana, bool>)((ReaccionHumana a, ReaccionHumana b) => a == b))
		{
		}
	}
}
