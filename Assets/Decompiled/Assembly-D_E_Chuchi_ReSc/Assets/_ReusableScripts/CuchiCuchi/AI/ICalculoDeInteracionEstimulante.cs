using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculoDeInteracionEstimulante : ICalculoDeEstimulo
	{
		InteracionEstimulanteBasica estimuloBasico { get; }

		InteracionEstimulanteBasica estimuloInvertidoBasico { get; }
	}
}
