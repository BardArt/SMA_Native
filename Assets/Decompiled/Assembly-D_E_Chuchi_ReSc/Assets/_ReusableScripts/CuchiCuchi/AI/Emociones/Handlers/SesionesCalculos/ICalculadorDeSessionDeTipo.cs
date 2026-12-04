using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.SesionesCalculos
{
	[Obsolete("", true)]
	public interface ICalculadorDeSessionDeTipo<T_TipoDeEstimuloEnumerable> : ICalculadorDeSession, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where T_TipoDeEstimuloEnumerable : struct
	{
		T_TipoDeEstimuloEnumerable tipoDeEstimuloEnumerable { get; }
	}
	public interface ICalculadorDeSessionDeTipo<T_TipoDeEstimuloEnumerable, T_DireccionDeEstimuloEnumerable> : ICalculadorDeSession, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where T_TipoDeEstimuloEnumerable : struct where T_DireccionDeEstimuloEnumerable : struct
	{
		T_TipoDeEstimuloEnumerable tipoDeEstimuloEnumerableV2 { get; }

		T_DireccionDeEstimuloEnumerable direccionDeEstimuloEnumerableV2 { get; }
	}
}
