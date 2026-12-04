namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	public interface IViendoA
	{
		bool ContieneEstimuloVisual<T_estimulo>(ICharacter estimulante, out T_estimulo estimulo, out ParteQuePuedeEstimular estimulanteParte) where T_estimulo : EstimuloVisual;
	}
}
