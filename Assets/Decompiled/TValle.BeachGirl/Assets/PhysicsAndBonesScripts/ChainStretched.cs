using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets.PhysicsAndBonesScripts
{
	public abstract class ChainStretched : AplicableBehaviour
	{
		public sealed override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.yieldFixedUpdate1;

		public sealed override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.yieldFixedUpdate2;

		public sealed override GlobalUpdater.UpdateType? updateEvent6 => GlobalUpdater.UpdateType.beforeFixedUpdates3;
	}
}
