using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Estimulos
{
	public sealed class SiendoPedidoEjecutarPosePorCharacter : SiendoCambiadoDePosePorCharacter<PeticionEstadoDeInteraccionesConAI>
	{
		protected override EstimuloPorCambiarPose.Estado paraEstado => EstimuloPorCambiarPose.Estado.ejecutada;

		public SiendoPedidoEjecutarPosePorCharacter(PeticionEstadoDeInteraccionesConAI estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado)
			: base(estimulado, PrioridadesDeObjetoEstimulado)
		{
		}

		protected override bool DataEsValida(ref CambioDePoseData data)
		{
			return true;
		}

		protected override TipoDeEstimulo ObtenerEstimulo(Character estimulante)
		{
			return TipoDeEstimulo.peticionEjecucionDePose;
		}

		protected override Transform ObtenerTransformEstimulante(Character estimulante)
		{
			return estimulante.trasnformParaComunicarse;
		}
	}
}
