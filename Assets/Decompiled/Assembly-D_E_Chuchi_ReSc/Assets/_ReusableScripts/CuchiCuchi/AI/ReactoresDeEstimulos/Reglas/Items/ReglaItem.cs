using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas.Items
{
	[Serializable]
	public abstract class ReglaItem : ICheckeadorDeCalculo
	{
		public abstract bool Check(ICalculoDeEstimulo calculo);
	}
}
