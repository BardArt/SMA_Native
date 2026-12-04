using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos
{
	public interface ICalculadorDeSessionConResultadoDeCalculosDeEstimulo<TCalculoResult, TEstimulo> : ICalculadorDeSessionConResultado<TCalculoResult, TEstimulo>, ICalculadorDeSession, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable, ICalculadorDeSessionDeCalculosDeEstimulo<TEstimulo> where TCalculoResult : ICalculoDeEstimulo<TEstimulo> where TEstimulo : InteracionEstimulanteBasica
	{
	}
}
