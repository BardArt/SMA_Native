using System.Collections.Generic;
using Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools
{
	public class RangosDeGeneracionParaDolorPorCaricias : RangosDeGeneracionParaToquesRecibidos<DolorPorToques>
	{
		protected override IEnumerable<ParteQuePuedeEstimular> estimulamtes => new ParteQuePuedeEstimular[1] { ParteQuePuedeEstimular.manos };

		protected override bool Ignorando(ParteDelCuerpoHumano estimulada)
		{
			return false;
		}
	}
}
