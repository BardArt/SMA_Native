namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculadorDeEstimuloOnCalculoCallbacksCoitalAnchura<TCalculo> : ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where TCalculo : ICalculoDeEstimuloCoitalHole
	{
		event CalculadorOnCalculadoCallbacksHandler<TCalculo> calculadoDeEstimuloPorAnchura;

		event CalculadorOnCalculadoTotalCallbacksHandler calculadoTotalDeFramePorAnchura;
	}
}
