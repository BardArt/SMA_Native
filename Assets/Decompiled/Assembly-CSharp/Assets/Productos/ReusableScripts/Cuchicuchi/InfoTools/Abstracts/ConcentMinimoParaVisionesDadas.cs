using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts
{
	public abstract class ConcentMinimoParaVisionesDadas : ConcentMinimoPara
	{
		protected override TipoDeEstimulo tipo => TipoDeEstimulo.visual;

		protected override IEnumerable<ParteQuePuedeEstimular> estimulamtes => new ParteQuePuedeEstimular[4]
		{
			ParteQuePuedeEstimular.ojos,
			ParteQuePuedeEstimular.pene,
			ParteQuePuedeEstimular.dedo,
			ParteQuePuedeEstimular.semen
		};

		protected override bool Ignorando(ParteDelCuerpoHumano estimulada)
		{
			return estimulada != ParteDelCuerpoHumano.ojos;
		}
	}
}
