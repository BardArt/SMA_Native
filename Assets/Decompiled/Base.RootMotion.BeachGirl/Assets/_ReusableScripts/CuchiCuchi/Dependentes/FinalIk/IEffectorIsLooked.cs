using RootMotion.FinalIK;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public interface IEffectorIsLooked
	{
		bool PuedeTrasladarse(FullBodyBipedEffector fullBodyBipedEffector);

		bool IsFijaPorAnimacion(FullBodyBipedEffector fullBodyBipedEffector, bool OApoyando = true);
	}
}
