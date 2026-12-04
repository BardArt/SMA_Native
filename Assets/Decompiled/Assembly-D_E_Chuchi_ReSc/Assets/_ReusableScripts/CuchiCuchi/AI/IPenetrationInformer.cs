using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface IPenetrationInformer
	{
		FemalePenetracionTipo @enum { get; }

		bool isPenetrated { get; }

		Penetrador penetradoPor { get; }

		BoneStretchedChain hole { get; }

		PenetrationInfoLocal estadoActual { get; }

		PenetrationInfoLocal cambiosEnElUltimoFrame { get; }

		bool CargarPenetracionAEstimulo(ICharacter penetrando, EstimuloPenetrante resultado);

		bool CargarPenetracionAEstimuloInvertido(ICharacter penetrando, EstimuloPenetrante resultado, EstimuloPenetrante original, ParteQuePuedeEstimular estimulanteParteOriginal);
	}
}
