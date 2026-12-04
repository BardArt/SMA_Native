using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculadorDeEstimuloConCalculos : ICalculadorDeEstimulo, IComponentAwakeable
	{
		[Obsolete("", true)]
		bool estimuloExisteEnFrame { get; }

		[Obsolete("", true)]
		ICalculoDeEstimulo calculoMasFuerteBase { get; }

		int cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil { get; }

		int cantidadDeCalculosEnFrame { get; }

		ICalculoDeEstimulo GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(int index);

		ICalculoDeEstimulo GetCalculoEnFrameBase(int index);

		bool TryInstantiateCalculoBase(out ICalculoDeEstimulo calculo);
	}
}
