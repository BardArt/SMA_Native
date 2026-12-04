using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas.Items
{
	[Serializable]
	public sealed class r_EstimuloRecibido : ReglaItem
	{
		public override bool Check(ICalculoDeEstimulo calculo)
		{
			if (!(calculo is ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante))
			{
				return true;
			}
			return calculoDeInteracionEstimulante.estimuloBasico.tipo == DireccionDeEstimulo.recibida;
		}
	}
}
