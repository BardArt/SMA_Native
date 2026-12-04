using System;

namespace Assets._ReusableScripts
{
	public interface ICharacterIdentificable : ICharacterUnico, ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable
	{
		bool isBinded { get; }

		void Bind(string nuevoNombreCompleto, string nuevoNombre, string nuevoApellido, Guid nuevoID);

		void UpdateName(string nuevoNombreCompleto, string nuevoNombre, string nuevoApellido);
	}
}
