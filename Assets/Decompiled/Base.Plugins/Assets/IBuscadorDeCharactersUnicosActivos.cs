using System;

namespace Assets
{
	public interface IBuscadorDeCharactersUnicosActivos
	{
		ICharacterUnico TryFind(Guid ID_Unico);
	}
}
