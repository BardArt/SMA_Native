using System.Collections.Generic;

namespace Assets.TValle.Tools.Runtime.Clothing
{
	public interface ITVallePiecesOfClothing
	{
		string ID { get; }

		IReadOnlyList<ITValleClothingMaterial> slotMaterial { get; }
	}
}
