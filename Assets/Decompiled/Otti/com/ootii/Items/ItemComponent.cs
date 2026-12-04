using com.ootii.Base;

namespace com.ootii.Items
{
	public abstract class ItemComponent : BaseMonoObject, IItemComponent, IItem, IBaseObject
	{
		public bool _IsEnabled = true;

		public bool _IsActive = true;

		public bool IsEnabled
		{
			get
			{
				return _IsEnabled;
			}
			set
			{
				_IsEnabled = value;
			}
		}

		public bool IsActive
		{
			get
			{
				return _IsActive;
			}
			set
			{
				_IsActive = value;
			}
		}

		public virtual void UpdateComponent(IItem rItem)
		{
		}

		public virtual void OnEquipped(IItem rItem)
		{
		}

		public virtual void OnStored(IItem rItem)
		{
		}
	}
}
