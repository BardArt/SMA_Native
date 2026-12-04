using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	[Serializable]
	public class ParDeDirrecionDeEstimulo : BaseParInt<DireccionDeEstimulo>
	{
		public sealed override int GetInt()
		{
			return (int)flag;
		}
	}
}
