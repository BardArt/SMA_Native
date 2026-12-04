using Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools
{
	public class ConcentMinimoParaMirar : ConcentMinimoParaVisionesDadas
	{
		protected override DireccionDeEstimulo direccion => DireccionDeEstimulo.dada;

		protected override string estimuloTag => null;
	}
}
