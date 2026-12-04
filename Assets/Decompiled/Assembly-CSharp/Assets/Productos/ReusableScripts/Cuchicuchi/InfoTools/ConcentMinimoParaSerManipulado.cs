using System.Collections.Generic;
using Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools
{
	public class ConcentMinimoParaSerManipulado : ConcentMinimoPara
	{
		protected override DireccionDeEstimulo direccion => DireccionDeEstimulo.recibida;

		protected override IEnumerable<ParteQuePuedeEstimular> estimulamtes => new ParteQuePuedeEstimular[1] { ParteQuePuedeEstimular.manos };

		protected override string estimuloTag => null;

		protected override TipoDeEstimulo tipo => TipoDeEstimulo.manipulandoBone;

		protected override bool Ignorando(ParteDelCuerpoHumano estimulada)
		{
			return false;
		}
	}
}
