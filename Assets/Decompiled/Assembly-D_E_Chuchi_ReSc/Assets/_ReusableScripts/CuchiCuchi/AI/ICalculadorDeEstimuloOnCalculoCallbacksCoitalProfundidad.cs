namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculadorDeEstimuloOnCalculoCallbacksCoitalProfundidad<TCalculo> : ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where TCalculo : ICalculoDeEstimuloCoitalHole
	{
		event CalculadorOnCalculadoCallbacksHandler<TCalculo> calculadoDeEstimuloPorProfundidad;

		event CalculadorOnCalculadoTotalCallbacksHandler calculadoTotalDeFramePorProfundidad;
	}
}
