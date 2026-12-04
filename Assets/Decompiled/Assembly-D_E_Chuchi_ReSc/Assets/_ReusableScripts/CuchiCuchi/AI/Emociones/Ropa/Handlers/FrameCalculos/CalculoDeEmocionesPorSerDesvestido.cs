using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Ropa.Handlers.FrameCalculos
{
	public abstract class CalculoDeEmocionesPorSerDesvestido : CalculoDeEmocionesPorDesvestidura
	{
		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.desvestidura;

		protected sealed override DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir> GetEstimulosEnFrame(DesvestidurasByMainInFrame collecor)
		{
			return m_EstimuloByMainInFrame.frameDesvestirudas;
		}
	}
}
