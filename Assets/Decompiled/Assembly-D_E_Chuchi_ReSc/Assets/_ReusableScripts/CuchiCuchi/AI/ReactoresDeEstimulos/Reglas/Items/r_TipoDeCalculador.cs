using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas.Items
{
	[Serializable]
	public sealed class r_TipoDeCalculador : ReglaItem
	{
		public TipoDeCalculadorDeEstimulo paraTiposDeCalculo = (TipoDeCalculadorDeEstimulo)(-1);

		public override bool Check(ICalculoDeEstimulo calculo)
		{
			if (calculo.producidoPor == null)
			{
				return false;
			}
			int tipo = (int)calculo.producidoPor.tipo;
			return ((int)paraTiposDeCalculo).HasFlag(tipo);
		}
	}
}
