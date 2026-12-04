namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics
{
	public interface ICharacterKarma
	{
		ModificableDeFloat sumable { get; }

		ModificableDeFloat modificable { get; }

		float valor { get; }

		void UpdateValor();
	}
}
