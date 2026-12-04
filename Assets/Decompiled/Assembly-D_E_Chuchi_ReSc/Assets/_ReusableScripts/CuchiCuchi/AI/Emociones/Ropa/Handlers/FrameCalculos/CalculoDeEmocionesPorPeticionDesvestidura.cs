using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Ropa.Handlers.FrameCalculos
{
	public abstract class CalculoDeEmocionesPorPeticionDesvestidura : CalculoDeEmocionesPorDesvestidura
	{
		private static bool printedNoReaccionPAraDesvestiduraPEticion;

		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.peticionDesvestidura;

		protected sealed override DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorDesvestir> GetEstimulosEnFrame(DesvestidurasByMainInFrame collecor)
		{
			return m_EstimuloByMainInFrame.framePeticionesDeDesvestirudas;
		}

		protected override void AlterarDataGenerada(CalculoDeEstimuloDesvestidoResultado data)
		{
			base.AlterarDataGenerada(data);
			data.reaccionable = false;
		}
	}
}
