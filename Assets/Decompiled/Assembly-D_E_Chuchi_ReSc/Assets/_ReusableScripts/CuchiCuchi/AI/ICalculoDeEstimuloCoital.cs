namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculoDeEstimuloCoital : ICalculoDeEstimulo, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando
	{
		ICalculoDeEstimuloCoitalHole vaginal { get; }

		ICalculoDeEstimuloCoitalHole anal { get; }

		ICalculoDeEstimuloCoitalHole facial { get; }
	}
}
