using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos
{
	public interface ITouchedByCharacter
	{
		bool ContieneEstimulosDeCharacter<T_estimulo>(ICharacter estimulanteCharacter, List<T_estimulo> estimulosResultado) where T_estimulo : InteracionEstimulanteBasica;
	}
}
