using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos.Reglas.Items
{
	[Serializable]
	public sealed class r_TipoDeEstimulo : ReglaItem
	{
		public TipoDeEstimuloFlags paraTipoDeEstimulo = (TipoDeEstimuloFlags)(-1);

		public override bool Check(ICalculoDeEstimulo calculo)
		{
			if (!(calculo is ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante))
			{
				return true;
			}
			int enumValue = (int)calculoDeInteracionEstimulante.estimuloBasico.tipoDeEstimulo.ParceAFlags();
			return ((int)paraTipoDeEstimulo).HasFlag(enumValue);
		}
	}
}
