namespace com.ootii.Actors.AnimationControllers
{
	public interface IWalkRunMotion
	{
		bool IsEnabled { get; }

		bool IsActive { get; }

		bool IsRunActive { get; }

		bool StartInMove { get; set; }

		bool StartInWalk { get; set; }

		bool StartInRun { get; set; }
	}
}
