using System;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public class CharacteresActivos : CharacteresEnScena<CharacteresActivos>, IBuscadorDeCharactersUnicosActivos
	{
		ICharacterUnico IBuscadorDeCharactersUnicosActivos.TryFind(Guid ID_Unico)
		{
			return Obtener(ID_Unico);
		}
	}
}
