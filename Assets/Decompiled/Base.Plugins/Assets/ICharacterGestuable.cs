namespace Assets
{
	public interface ICharacterGestuable
	{
		ModificableDeBool bocaSelladaOverrideOR { get; }

		ModificableDeBool bocaAbiertaOverrideOR { get; }

		CharacterEstadoDeBoca estadoDeBocaPorUser { get; }

		CharacterEstadoDeBoca estadoDeBocaReal { get; }
	}
}
