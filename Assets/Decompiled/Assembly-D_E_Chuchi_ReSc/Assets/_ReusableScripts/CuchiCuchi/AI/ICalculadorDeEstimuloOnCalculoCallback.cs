namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculadorDeEstimuloOnCalculoCallback : ICalculadorDeEstimulo, IComponentAwakeable
	{
		event CalculadorOnCalculadoTotalCallbacksHandler generadoFrame;
	}
}
