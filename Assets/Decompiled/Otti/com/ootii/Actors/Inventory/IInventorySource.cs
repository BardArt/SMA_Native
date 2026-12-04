using UnityEngine;

namespace com.ootii.Actors.Inventory
{
	public interface IInventorySource
	{
		bool AllowMotionSelfActivation { get; }

		GameObject EquipItem(string rItemID, string rSlotID, string rResourcePath = "");

		void StoreItem(string rSlotID);

		string GetItemID(string rSlotID, bool rRequireIsEquipped = true);

		T GetItemPropertyValue<T>(string rItemID, string rPropertyID);

		void SetItemPropertyValue<T>(string rItemID, string rPropertyID, T rValue);
	}
}
