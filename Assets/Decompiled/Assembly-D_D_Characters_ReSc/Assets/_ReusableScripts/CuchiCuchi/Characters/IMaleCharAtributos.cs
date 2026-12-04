namespace Assets._ReusableScripts.CuchiCuchi.Characters
{
	public interface IMaleCharAtributos
	{
		float maxAlturaMod { get; }

		float minAlturaMod { get; }

		float muscle { get; }

		float thin { get; }

		float old { get; }

		float fat { get; }

		float money { get; }

		float package { get; }

		float altura { get; }

		ModificableDeFloat sumadorDePorcentageUbicacion { get; }

		ModificableDeFloat sumadorDePorcentageOutfit { get; }
	}
}
