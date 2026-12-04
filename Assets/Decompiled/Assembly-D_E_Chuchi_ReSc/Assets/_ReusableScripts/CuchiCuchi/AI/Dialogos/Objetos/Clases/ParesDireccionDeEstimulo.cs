using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	[Serializable]
	public class ParesDireccionDeEstimulo : BaseParesInt<ParDeDirrecionDeEstimulo, DireccionDeEstimulo>
	{
		public sealed override int GetInt(DireccionDeEstimulo tag)
		{
			return (int)tag;
		}
	}
}
