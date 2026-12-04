using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas.Items
{
	[Serializable]
	public sealed class r_AlwaysFalse : ReglaItem
	{
		public override bool Check(ICalculoDeEstimulo calculo)
		{
			return false;
		}
	}
}
