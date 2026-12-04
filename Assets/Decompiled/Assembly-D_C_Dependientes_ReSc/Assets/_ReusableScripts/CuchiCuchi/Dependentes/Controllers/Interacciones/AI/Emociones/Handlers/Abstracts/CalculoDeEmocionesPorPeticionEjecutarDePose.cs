using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers.Abstracts
{
	public abstract class CalculoDeEmocionesPorPeticionEjecutarDePose : CalculoDeEmocionesPorCambioDePose
	{
		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.peticionEjecucionDePose;

		protected sealed override DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose> GetEstimulosEnFrame(CambiosDePoseByMainInFrame collecor)
		{
			return m_EstimuloByMainInFrame.enFramePeticiones;
		}
	}
}
