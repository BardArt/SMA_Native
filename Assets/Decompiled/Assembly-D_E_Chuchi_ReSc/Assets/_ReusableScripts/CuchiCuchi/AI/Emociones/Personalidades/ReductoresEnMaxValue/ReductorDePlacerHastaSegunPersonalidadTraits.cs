using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Personalidades.ReductoresEnMaxValue.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Personalidades.ReductoresEnMaxValue
{
	public class ReductorDePlacerHastaSegunPersonalidadTraits : ReductorDeEmocionHastaSegunPersonalidadTraits
	{
		protected override float modificadorGeneral => 0.5f;

		protected override TraitHumano trait => TraitHumano.maxPlacerValueEndurance;
	}
}
