using System.Collections.Generic;

namespace Assets
{
	public static class __ICharacterPuedeHablar_EXT
	{
		public static bool PuedeIntentarHablar(this IReadOnlyList<ICharacterPuedeHablar> puedeHablarDelegados, out bool duracionEsIndefinida)
		{
			bool result = true;
			duracionEsIndefinida = false;
			for (int i = 0; i < puedeHablarDelegados.Count; i++)
			{
				if (!puedeHablarDelegados[i].PuedeIntentarHablar(out var duracionEsIndefinida2))
				{
					result = false;
					duracionEsIndefinida |= duracionEsIndefinida2;
				}
			}
			return result;
		}

		public static bool PuedeHablarConClaridad(this IReadOnlyList<ICharacterPuedeHablar> puedeHablarDelegados, out bool duracionEsIndefinida)
		{
			bool result = true;
			duracionEsIndefinida = false;
			for (int i = 0; i < puedeHablarDelegados.Count; i++)
			{
				if (!puedeHablarDelegados[i].PuedeHablarConClaridad(out var duracionEsIndefinida2))
				{
					result = false;
					duracionEsIndefinida |= duracionEsIndefinida2;
				}
			}
			return result;
		}
	}
}
