using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers.Abstracts
{
	public abstract class CalculoDeEmocionesPorGuiaDeBones : CalculoDeEmocionesPorMovimientoDeBones
	{
		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.guiandoBone;

		protected sealed override DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorManipulacionDeBone> GetEstimulosEnFrame(MovimientosDeBonesByMainInFrame collecor)
		{
			return m_EstimuloByMainInFrame.enFramePeticiones;
		}
	}
}
