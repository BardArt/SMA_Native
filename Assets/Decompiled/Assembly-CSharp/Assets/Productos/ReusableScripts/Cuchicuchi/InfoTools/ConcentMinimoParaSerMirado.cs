using Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools
{
	public class ConcentMinimoParaSerMirado : ConcentMinimoParaVisiones
	{
		protected override DireccionDeEstimulo direccion => DireccionDeEstimulo.recibida;

		protected override string estimuloTag => null;
	}
}
