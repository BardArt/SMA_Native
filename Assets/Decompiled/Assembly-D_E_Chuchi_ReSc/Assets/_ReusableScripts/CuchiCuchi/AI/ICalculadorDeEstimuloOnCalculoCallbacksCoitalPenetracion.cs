namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculadorDeEstimuloOnCalculoCallbacksCoitalPenetracion<TCalculo> : ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where TCalculo : ICalculoDeEstimuloCoitalHole
	{
		event CalculadorOnCalculadoCallbacksHandler<TCalculo> calculadoDeEstimuloPorPenetracion;

		event CalculadorOnCalculadoTotalCallbacksHandler calculadoTotalDeFramePorPenetracion;
	}
}
