using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	[Serializable]
	public class ParesTipoDeEstimulo : BaseParesInt<ParDeTipoDeEstimulo, TipoDeEstimulo>
	{
		public sealed override int GetInt(TipoDeEstimulo tag)
		{
			return (int)tag;
		}
	}
}
