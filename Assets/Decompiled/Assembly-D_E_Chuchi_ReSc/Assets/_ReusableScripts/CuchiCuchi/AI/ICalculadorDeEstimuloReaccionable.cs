using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	[Obsolete("nunca lo use", true)]
	public interface ICalculadorDeEstimuloReaccionable : ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable
	{
		bool reaccionable { get; set; }
	}
}
