using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculadorDeEstimuloClasificable : ICalculadorDeEstimulo, IComponentAwakeable
	{
		DireccionDeEstimulo direccionDeEstimulo { get; }

		TipoDeEstimulo tipoDeEstimulo { get; }

		ReaccionHumana reaccion { get; }

		bool esGolpe { get; }
	}
}
