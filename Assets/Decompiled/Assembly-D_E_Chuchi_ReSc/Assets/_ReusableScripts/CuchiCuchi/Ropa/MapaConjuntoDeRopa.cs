using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	[CreateAssetMenu(fileName = "MapaConjuntoDeRopa", menuName = "Objetos/Ropa/MapaConjuntoDeRopa")]
	public class MapaConjuntoDeRopa : AplicableScriptable, IConjuntoDeRopa
	{
		public List<Pieza> piezas = new List<Pieza>();

		IReadOnlyList<Pieza> IConjuntoDeRopa.piezas => piezas;

		string IConjuntoDeRopa.name => base.name;
	}
}
