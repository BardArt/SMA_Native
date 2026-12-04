using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools.Abstracts
{
	public abstract class ConcentMinimoParaVisiones : ConcentMinimoPara
	{
		protected override TipoDeEstimulo tipo => TipoDeEstimulo.visual;

		protected override IEnumerable<ParteQuePuedeEstimular> estimulamtes => new ParteQuePuedeEstimular[2]
		{
			ParteQuePuedeEstimular.ojos,
			ParteQuePuedeEstimular.propSexToy
		};

		protected override bool Ignorando(ParteDelCuerpoHumano estimulada)
		{
			return false;
		}
	}
}
