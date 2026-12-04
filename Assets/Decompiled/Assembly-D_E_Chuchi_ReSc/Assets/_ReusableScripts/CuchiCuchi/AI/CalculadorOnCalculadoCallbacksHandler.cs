namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public delegate void CalculadorOnCalculadoCallbacksHandler<TCalculo>(TCalculo calculo, float generado, ICalculadorDeEstimuloConCalculos sender) where TCalculo : ICalculoDeEstimulo;
}
