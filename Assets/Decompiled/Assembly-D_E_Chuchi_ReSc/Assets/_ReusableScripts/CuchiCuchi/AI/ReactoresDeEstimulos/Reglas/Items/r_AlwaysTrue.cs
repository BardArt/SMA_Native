using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas.Items
{
	[Serializable]
	public sealed class r_AlwaysTrue : ReglaItem
	{
		public override bool Check(ICalculoDeEstimulo calculo)
		{
			return true;
		}
	}
}
