using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos
{
	public abstract class SessionGeneral<TCalculador, TCalculoResult, TSelf, TResultWrapper, TEstimulo, T_TipoDeEstimuloEnumerable> : SessionDeCalculosDeEstimulo<TCalculador, TCalculoResult, TSelf, TResultWrapper, TEstimulo, T_TipoDeEstimuloEnumerable, DireccionDeEstimulo> where TCalculador : ICalculadorDeEstimulo<TCalculoResult>, IActivable where TCalculoResult : ICalculoDeEstimulo<TEstimulo>, ICalculoDeEstimuloGenerando, IConvinable, IClearable, ICopiableA, ICalculoDeEstimuloDeParteEstimulante, ICalculoDeEstimuloPrioridadModificable, new() where TSelf : SessionDeCalculosDeEstimulo<TCalculador, TCalculoResult, TSelf, TResultWrapper, TEstimulo, T_TipoDeEstimuloEnumerable, DireccionDeEstimulo> where TResultWrapper : SessionDeCalculosDeEstimulo<TCalculador, TCalculoResult, TSelf, TResultWrapper, TEstimulo, T_TipoDeEstimuloEnumerable, DireccionDeEstimulo>.ResultadoDeSession, IClearable, new() where TEstimulo : InteracionEstimulanteBasica where T_TipoDeEstimuloEnumerable : struct
	{
		public sealed override TipoDeCalculadorDeEstimulo tipo => TipoDeCalculadorDeEstimulo.sesionGeneral;

		protected sealed override bool EsAcumulable(TCalculoResult calculo)
		{
			return true;
		}

		protected override void Acumulado(TResultWrapper resultado, TCalculoResult resultadoAcumulado, TCalculoResult acumulando)
		{
		}

		protected override void Acumuladondo(TResultWrapper resultado, TCalculoResult resultadoAcumulado, TCalculoResult acumulando)
		{
			resultadoAcumulado.estimulanteParte = acumulando.estimulanteParte;
		}
	}
}
