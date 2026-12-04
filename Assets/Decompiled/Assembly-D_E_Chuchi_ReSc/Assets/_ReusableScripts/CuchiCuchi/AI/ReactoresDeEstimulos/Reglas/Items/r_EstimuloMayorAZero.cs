using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas.Items
{
	[Serializable]
	public sealed class r_EstimuloMayorAZero : ReglaItem
	{
		public override bool Check(ICalculoDeEstimulo calculo)
		{
			if (!(calculo is ICalculoDeEstimuloConEstado calculoDeEstimuloConEstado))
			{
				return true;
			}
			return calculoDeEstimuloConEstado.estimuloGeneradoEnFrame > 0f;
		}
	}
}
