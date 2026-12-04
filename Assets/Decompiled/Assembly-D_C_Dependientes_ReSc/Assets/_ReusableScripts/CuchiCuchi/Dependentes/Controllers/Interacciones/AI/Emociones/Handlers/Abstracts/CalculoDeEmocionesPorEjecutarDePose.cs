using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers.Abstracts
{
	public abstract class CalculoDeEmocionesPorEjecutarDePose : CalculoDeEmocionesPorCambioDePose
	{
		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.ejecucionDePose;

		protected sealed override DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorCambiarPose> GetEstimulosEnFrame(CambiosDePoseByMainInFrame collecor)
		{
			return m_EstimuloByMainInFrame.enFrame;
		}
	}
}
