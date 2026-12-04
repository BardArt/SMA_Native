using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Personalidades.ReductoresEnMaxValue.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Personalidades.ReductoresEnMaxValue
{
	public class ReductorDeDecepcionHastaSegunPersonalidadTraits : ReductorDeEmocionHastaSegunPersonalidadTraits
	{
		protected override float modificadorGeneral => 1f;

		protected override TraitHumano trait => TraitHumano.maxDeceptionValueEndurance;
	}
}
