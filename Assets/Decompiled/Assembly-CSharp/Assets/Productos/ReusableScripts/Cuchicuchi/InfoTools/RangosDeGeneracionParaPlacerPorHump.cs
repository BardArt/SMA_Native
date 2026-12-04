using System.Collections.Generic;
using Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools
{
	public class RangosDeGeneracionParaPlacerPorHump : RangosDeGeneracionParaToquesRecibidos<PlacerPorToques>
	{
		protected override IEnumerable<ParteQuePuedeEstimular> estimulamtes => new ParteQuePuedeEstimular[2]
		{
			ParteQuePuedeEstimular.piernas,
			ParteQuePuedeEstimular.torzo
		};

		protected override bool Ignorando(ParteDelCuerpoHumano estimulada)
		{
			return false;
		}
	}
}
