using System.Collections.Generic;
using Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools
{
	public class ConcentMinimoParaSerDerramado : ConcentMinimoParaToques
	{
		protected override DireccionDeEstimulo direccion => DireccionDeEstimulo.recibida;

		protected override IEnumerable<ParteQuePuedeEstimular> estimulamtes => new ParteQuePuedeEstimular[1] { ParteQuePuedeEstimular.semen };

		protected override string estimuloTag => null;

		protected override TipoDeEstimulo tipo => TipoDeEstimulo.tactil;
	}
}
