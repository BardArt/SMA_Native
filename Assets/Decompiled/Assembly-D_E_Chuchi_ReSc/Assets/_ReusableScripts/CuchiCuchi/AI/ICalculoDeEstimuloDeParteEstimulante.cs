namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculoDeEstimuloDeParteEstimulante : ICalculoDeEstimulo
	{
		ParteQuePuedeEstimular estimulanteParte { get; set; }

		ParteQuePuedeEstimular estimulanteParteInvertido { get; set; }
	}
}
