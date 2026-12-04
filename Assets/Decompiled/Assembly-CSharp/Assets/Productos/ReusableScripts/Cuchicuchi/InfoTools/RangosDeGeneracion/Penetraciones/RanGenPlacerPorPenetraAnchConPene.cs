using System.Collections.Generic;
using Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.RangosDeGeneracion.Penetraciones
{
	public class RanGenPlacerPorPenetraAnchConPene : RangosDeGeneracionParaPenetraAnchura<PlacerPorPenetraciones>
	{
		protected override IEnumerable<ParteQuePuedeEstimular> estimulamtes => new ParteQuePuedeEstimular[1] { ParteQuePuedeEstimular.pene };
	}
}
