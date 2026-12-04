namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculadorDeEstimuloOnCalculoCallbacksCoitales<TCalculo> : ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where TCalculo : ICalculoDeEstimuloCoitalHole
	{
		event CalculadorOnCalculadoCallbacksHandler<TCalculo> calculadoDeEstimulo;

		event CalculadorOnCalculadoTotalCallbacksHandler generadoFrame;
	}
}
