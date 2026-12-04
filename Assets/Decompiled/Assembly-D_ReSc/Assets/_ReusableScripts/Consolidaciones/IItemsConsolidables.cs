using System.Collections.Generic;

namespace Assets._ReusableScripts.Consolidaciones
{
	public interface IItemsConsolidables
	{
		IReadOnlyList<IItemConsolidable> items { get; }
	}
}
