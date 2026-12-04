using com.ootii.Base;
using com.ootii.Items;

namespace com.ootii.Actors.LifeCores
{
	public interface IWeaponCore : IItemCore, IItem, IBaseObject, ILifeCore
	{
		bool IsActive { get; set; }

		bool HasColliders { get; }

		float MinRange { get; }

		float MaxRange { get; }
	}
}
