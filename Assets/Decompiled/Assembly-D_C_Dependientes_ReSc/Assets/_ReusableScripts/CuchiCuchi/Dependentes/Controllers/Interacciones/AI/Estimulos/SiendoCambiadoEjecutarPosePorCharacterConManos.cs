using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Estimulos
{
	public sealed class SiendoCambiadoEjecutarPosePorCharacterConManos : SiendoCambiadoDePosePorCharacter<CambiarEstadoDeInteraccionesConAI>
	{
		protected override EstimuloPorCambiarPose.Estado paraEstado => EstimuloPorCambiarPose.Estado.ejecutada;

		public SiendoCambiadoEjecutarPosePorCharacterConManos(CambiarEstadoDeInteraccionesConAI estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado)
			: base(estimulado, PrioridadesDeObjetoEstimulado)
		{
		}

		protected override bool DataEsValida(ref CambioDePoseData data)
		{
			return data.estimulante == ParteQuePuedeEstimular.manos;
		}

		protected override TipoDeEstimulo ObtenerEstimulo(Character estimulante)
		{
			return TipoDeEstimulo.ejecucionDePose;
		}

		protected override Transform ObtenerTransformEstimulante(Character estimulante)
		{
			return estimulante.trasnformParaManipular;
		}
	}
}
