namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculadorDeEstimuloIgnoradorEnPartesHumanas : ICalculadorDeEstimulo, IComponentAwakeable
	{
		void IgnorarParteHumana(ParteDelCuerpoHumano parte, bool ignorar);
	}
}
