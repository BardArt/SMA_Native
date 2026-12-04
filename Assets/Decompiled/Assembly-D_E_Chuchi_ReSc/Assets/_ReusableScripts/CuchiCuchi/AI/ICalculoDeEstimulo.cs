using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculoDeEstimulo
	{
		ICalculadorDeEstimulo producidoPor { get; set; }

		ICalculadorDeEstimulo producidoPorSegundario { get; set; }

		string tag { get; set; }

		Emocion emocion { get; set; }

		bool causoMaxValue { get; set; }

		TipoDeCalculoDeEstimulo tipo { get; set; }

		double prioridad { get; }
	}
	public interface ICalculoDeEstimulo<TEstimulo> : ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable where TEstimulo : InteracionEstimulanteBasica
	{
		TEstimulo estimulo { get; }

		TEstimulo estimuloInvertido { get; }

		void SetEstimuloInstance(TEstimulo instance, TEstimulo instanceInverted);
	}
}
