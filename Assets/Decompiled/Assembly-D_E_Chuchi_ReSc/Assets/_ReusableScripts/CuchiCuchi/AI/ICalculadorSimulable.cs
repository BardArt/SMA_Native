using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculadorSimulable : ICalculadorDeEstimuloClasificable, ICalculadorDeEstimulo, IComponentAwakeable
	{
		void SimularGlobal(ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada, float deltaTime, out RangeValueV2 intervalo, out UmbralBasico.Estado minGenerado, out UmbralBasico.Estado maxGenerado, EmocionesFemeninasValues? emocionesValoresMods, out ICalculoDeEstimuloCompleto faseTres);
	}
}
