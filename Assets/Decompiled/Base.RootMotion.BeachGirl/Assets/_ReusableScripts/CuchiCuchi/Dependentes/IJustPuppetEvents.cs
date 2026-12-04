using System;
using RootMotion.Dynamics;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	public interface IJustPuppetEvents
	{
		event Action<PuppetMasterUpdater, PuppetMaster> justFixedUpdating;

		event Action<PuppetMasterUpdater, PuppetMaster> justFixedUpdated;

		event Action<PuppetMasterUpdater, PuppetMaster> justUpdating;

		event Action<PuppetMasterUpdater, PuppetMaster> justUpdated;

		event Action<PuppetMasterUpdater, PuppetMaster> justLateUpdating;

		event Action<PuppetMasterUpdater, PuppetMaster> justLateUpdated;
	}
}
