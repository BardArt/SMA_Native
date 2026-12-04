using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos
{
	public interface ICalculadorDeSessionDeCalculosDeEstimulo<TEstimulo> : ICalculadorDeSession, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where TEstimulo : InteracionEstimulanteBasica
	{
		ICalculoDeEstimulo<TEstimulo> calculoDeEstimulo { get; }
	}
}
