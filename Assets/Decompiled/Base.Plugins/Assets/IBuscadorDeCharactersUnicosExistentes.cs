using System;

namespace Assets
{
	public interface IBuscadorDeCharactersUnicosExistentes
	{
		ICharacterUnico TryFind(Guid ID_Unico);
	}
}
