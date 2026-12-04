using System;

namespace Assets
{
	public interface ICharacterUnico : ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable
	{
		Guid ID_Unico { get; }

		string ID_UnicoString { get; }
	}
}
