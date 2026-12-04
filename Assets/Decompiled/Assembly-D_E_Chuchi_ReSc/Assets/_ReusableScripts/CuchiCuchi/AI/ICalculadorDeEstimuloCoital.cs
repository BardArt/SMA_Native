using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculadorDeEstimuloCoital : ICalculadorDeEstimulo<ICalculoDeEstimuloCoitalHole>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable
	{
		[Obsolete("", true)]
		ICalculoDeEstimuloCoital GetCalculos();
	}
}
