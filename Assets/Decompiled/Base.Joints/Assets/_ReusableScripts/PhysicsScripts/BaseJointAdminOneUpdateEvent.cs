using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public abstract class BaseJointAdminOneUpdateEvent<Tconfig> : BaseJointAdmin<Tconfig> where Tconfig : BaseJointAdmin<Tconfig>.BaseConfig, new()
	{
		public new abstract GlobalUpdater.UpdateType updateEvent1 { get; set; }

		public sealed override int updateEvent1Index => (int)updateEvent1;

		public sealed override void OnUpdateEvent2()
		{
		}

		public sealed override void OnUpdateEvent3()
		{
		}

		public sealed override void OnUpdateEvent4()
		{
		}

		public sealed override void OnUpdateEvent5()
		{
		}

		public sealed override void OnUpdateEvent6()
		{
		}
	}
}
