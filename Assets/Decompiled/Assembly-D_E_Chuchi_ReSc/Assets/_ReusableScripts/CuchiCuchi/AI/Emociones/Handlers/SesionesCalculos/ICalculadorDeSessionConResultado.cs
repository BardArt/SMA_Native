using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos
{
	public interface ICalculadorDeSessionConResultado<TCalculoResult, TEstimulo> : ICalculadorDeSession, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where TCalculoResult : ICalculoDeEstimulo<TEstimulo> where TEstimulo : InteracionEstimulanteBasica
	{
		TCalculoResult resultado { get; }
	}
}
