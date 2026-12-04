namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculadorArregladorDeInstanciasDeEstimulos<T> where T : ICalculoDeInteracionEstimulante
	{
		void FixEstimulosInstancesTypes(T original, T instanciado);
	}
}
