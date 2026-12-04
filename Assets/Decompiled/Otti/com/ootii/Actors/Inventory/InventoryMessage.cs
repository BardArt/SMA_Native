using com.ootii.Collections;
using com.ootii.Messages;

namespace com.ootii.Actors.Inventory
{
	public class InventoryMessage : Message
	{
		public static int MSG_UNKNOWN = 1500;

		public static int MSG_ITEM_EQUIPPED = 1501;

		public static int MSG_ITEM_STORED = 1502;

		public static int MSG_WEAPON_SET_EQUIPPED = 1503;

		public static int MSG_WEAPON_SET_STORED = 1504;

		public IInventorySource InventorySource;

		public string ItemID;

		public string SlotID;

		public string WeaponSetID;

		public int Form;

		private static ObjectPool<InventoryMessage> sPool = new ObjectPool<InventoryMessage>(10, 10);

		public override void Clear()
		{
			InventorySource = null;
			ItemID = null;
			SlotID = null;
			WeaponSetID = null;
			Form = 0;
			base.Clear();
		}

		public override void Release()
		{
			Clear();
			base.IsSent = true;
			base.IsHandled = true;
			if (this != null)
			{
				sPool.Release(this);
			}
		}

		public new static InventoryMessage Allocate()
		{
			InventoryMessage inventoryMessage = sPool.Allocate();
			if (inventoryMessage == null)
			{
				inventoryMessage = new InventoryMessage();
			}
			inventoryMessage.IsSent = false;
			inventoryMessage.IsHandled = false;
			return inventoryMessage;
		}

		public static InventoryMessage Allocate(InventoryMessage rSource)
		{
			InventoryMessage inventoryMessage = sPool.Allocate();
			if (inventoryMessage == null)
			{
				inventoryMessage = new InventoryMessage();
			}
			inventoryMessage.InventorySource = rSource.InventorySource;
			inventoryMessage.ItemID = rSource.ItemID;
			inventoryMessage.SlotID = rSource.SlotID;
			inventoryMessage.WeaponSetID = rSource.WeaponSetID;
			inventoryMessage.Form = rSource.Form;
			inventoryMessage.IsSent = false;
			inventoryMessage.IsHandled = false;
			return inventoryMessage;
		}

		public static void Release(InventoryMessage rInstance)
		{
			if (rInstance != null)
			{
				rInstance.Clear();
				rInstance.IsSent = true;
				rInstance.IsHandled = true;
				sPool.Release(rInstance);
			}
		}

		public new static void Release(IMessage rInstance)
		{
			if (rInstance != null)
			{
				rInstance.Clear();
				rInstance.IsSent = true;
				rInstance.IsHandled = true;
				if (rInstance is InventoryMessage)
				{
					sPool.Release((InventoryMessage)rInstance);
				}
			}
		}
	}
}
