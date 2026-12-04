using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas.Items
{
	[Serializable]
	public class r_TipoDeEstimuloVisual : ReglaItem
	{
		public TipoDeEstimuloVisual paraTipoDeEstimuloVisual;

		public override bool Check(ICalculoDeEstimulo calculo)
		{
			if (!(calculo is ICalculoDeEstimuloVisual calculoDeEstimuloVisual))
			{
				return false;
			}
			return paraTipoDeEstimuloVisual == calculoDeEstimuloVisual.estimulo.tipoDeEstimuloVisual;
		}
	}
}
