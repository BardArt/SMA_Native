using Assets.TValle.Tools.Runtime.SMA.Moddding.Jobs.Maps;

namespace Assets.TValle.Tools.Runtime.SMA.Jobs
{
	public interface ISMAUnlockableJob
	{
		bool IsUnlocked(ISMAJobsManager manager, SMAJobMap map);
	}
}
