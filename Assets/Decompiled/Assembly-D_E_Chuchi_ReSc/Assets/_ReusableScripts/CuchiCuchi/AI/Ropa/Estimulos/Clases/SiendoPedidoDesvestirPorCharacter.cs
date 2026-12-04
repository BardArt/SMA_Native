using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos.Clases
{
	public sealed class SiendoPedidoDesvestirPorCharacter : SiendoDesvestido<EstimulosPorQuitarPrendasDeRopa>
	{
		public SiendoPedidoDesvestirPorCharacter(EstimulosPorQuitarPrendasDeRopa estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado)
			: base(estimulado, PrioridadesDeObjetoEstimulado)
		{
		}

		protected override TipoDeEstimulo ObtenerEstimulo(Character estimulante)
		{
			return TipoDeEstimulo.peticionDesvestidura;
		}

		protected override Transform ObtenerTransformEstimulante(Character estimulante)
		{
			return estimulante.trasnformParaComunicarse;
		}
	}
}
