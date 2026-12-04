using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas.Items
{
	[Serializable]
	public sealed class r_TipoDeCalculo : ReglaItem
	{
		public TipoDeCalculoDeEstimulo paraTipoDeCalculo = (TipoDeCalculoDeEstimulo)(-1);

		public override bool Check(ICalculoDeEstimulo calculo)
		{
			int tipo = (int)calculo.tipo;
			return ((int)paraTipoDeCalculo).HasFlag(tipo);
		}
	}
}
