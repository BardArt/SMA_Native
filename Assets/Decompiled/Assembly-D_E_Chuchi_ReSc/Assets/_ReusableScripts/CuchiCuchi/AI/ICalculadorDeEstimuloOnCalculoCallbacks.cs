namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculadorDeEstimuloOnCalculoCallbacks<TCalculo> : ICalculadorDeEstimulo, IComponentAwakeable where TCalculo : ICalculoDeEstimulo
	{
		event CalculadorOnCalculadoCallbacksHandler<TCalculo> preCalculadoDeEstimulo;

		event CalculadorOnCalculadoCallbacksHandler<TCalculo> postCalculadoDeEstimulo;

		event CalculadorOnCalculadoTotalCallbacksHandler generadoFrame;
	}
}
