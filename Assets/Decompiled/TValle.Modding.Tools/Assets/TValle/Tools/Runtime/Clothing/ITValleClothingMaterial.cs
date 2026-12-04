using UnityEngine;

namespace Assets.TValle.Tools.Runtime.Clothing
{
	public interface ITValleClothingMaterial
	{
		string ID { get; }

		int slotIndex { get; }

		Color color { get; }
	}
}
