namespace com.ootii.Actors.AnimationControllers
{
	public interface IEquipStoreMotion
	{
		bool IsEnabled { get; }

		bool IsActive { get; }

		string OverrideItemID { get; set; }

		string OverrideSlotID { get; set; }
	}
}
