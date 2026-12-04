using UnityEngine;

namespace Assets._ReusableScripts.Consolidaciones
{
	public interface IConsolidador
	{
		bool Verificar(IItemConsolidable item, Object contexto);

		bool Verificar(Object item, Object contexto);
	}
}
