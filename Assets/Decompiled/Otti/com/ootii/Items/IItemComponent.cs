using com.ootii.Base;

namespace com.ootii.Items
{
	public interface IItemComponent : IItem, IBaseObject
	{
		bool IsEnabled { get; set; }

		bool IsActive { get; set; }

		void UpdateComponent(IItem rItem);

		void OnEquipped(IItem rItem);

		void OnStored(IItem rItem);
	}
}
