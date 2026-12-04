namespace Assets.TValle.BeachGirl
{
	public interface IMaleCharacter : ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable
	{
		IPene peneDeCharacter { get; }

		IPene dedoPeneDeCharacter { get; }
	}
}
