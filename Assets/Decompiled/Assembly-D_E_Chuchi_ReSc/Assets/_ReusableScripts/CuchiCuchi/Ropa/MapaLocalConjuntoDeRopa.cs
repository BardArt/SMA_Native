using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public sealed class MapaLocalConjuntoDeRopa : CustomUpdatedMonobehaviourBase, IConjuntoDeRopa
	{
		public List<Pieza> piezas = new List<Pieza>();

		IReadOnlyList<Pieza> IConjuntoDeRopa.piezas => piezas;

		string IConjuntoDeRopa.name => base.name;
	}
}
