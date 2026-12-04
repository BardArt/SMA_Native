using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	public interface IInterpretadorHelperConAlteradoresDePersonalidad
	{
		IReadOnlyDictionary<string, ModificadoresDeAlterador> GetPreparedAlteradoresPersonalidadDicc();
	}
}
