using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Estimulos
{
	public sealed class SiendoCambiadoEjecutarPosePorCharacterConVoz : SiendoCambiadoDePosePorCharacter<CambiarEstadoDeInteraccionesConAI>
	{
		protected override EstimuloPorCambiarPose.Estado paraEstado => EstimuloPorCambiarPose.Estado.ejecutada;

		public SiendoCambiadoEjecutarPosePorCharacterConVoz(CambiarEstadoDeInteraccionesConAI estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado)
			: base(estimulado, PrioridadesDeObjetoEstimulado)
		{
		}

		protected override bool DataEsValida(ref CambioDePoseData data)
		{
			return data.estimulante == ParteQuePuedeEstimular.boca;
		}

		protected override TipoDeEstimulo ObtenerEstimulo(Character estimulante)
		{
			return TipoDeEstimulo.ejecucionDePose;
		}

		protected override Transform ObtenerTransformEstimulante(Character estimulante)
		{
			return estimulante.trasnformParaComunicarse;
		}
	}
}
