using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts
{
	public abstract class ConcentMinimoParaToques : ConcentMinimoPara
	{
		protected override TipoDeEstimulo tipo => TipoDeEstimulo.tactil;

		protected override bool Ignorando(ParteDelCuerpoHumano estimulada)
		{
			return false;
		}
	}
}
