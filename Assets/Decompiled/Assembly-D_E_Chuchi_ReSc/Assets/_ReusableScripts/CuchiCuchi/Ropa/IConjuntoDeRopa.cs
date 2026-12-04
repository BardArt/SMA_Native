using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public interface IConjuntoDeRopa
	{
		string name { get; }

		IReadOnlyList<Pieza> piezas { get; }
	}
}
