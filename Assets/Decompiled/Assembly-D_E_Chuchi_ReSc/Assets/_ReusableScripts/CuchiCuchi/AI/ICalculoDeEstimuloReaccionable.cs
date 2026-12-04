namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculoDeEstimuloReaccionable : ICalculoDeEstimulo
	{
		bool reaccionable { get; set; }

		bool ignorarCoolDown { get; set; }

		bool ignorarProbabilidad { get; set; }
	}
}
