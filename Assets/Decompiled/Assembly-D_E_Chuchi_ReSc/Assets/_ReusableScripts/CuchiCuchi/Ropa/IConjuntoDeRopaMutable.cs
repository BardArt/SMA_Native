using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public interface IConjuntoDeRopaMutable : IConjuntoDeRopa
	{
		new string name { get; set; }

		new List<Pieza> piezas { get; set; }
	}
}
