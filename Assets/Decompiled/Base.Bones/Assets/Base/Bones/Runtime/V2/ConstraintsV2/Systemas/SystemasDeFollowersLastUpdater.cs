using Assets.SystemasConstraints._Implementacion;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets.Base.Bones.Runtime.V2.ConstraintsV2.Systemas
{
	public class SystemasDeFollowersLastUpdater : CustomUpdatedMonobehaviourBase
	{
		private SystemasDeConstraintsScheduler m_Scheduler;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.meshUpdate3;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Scheduler = GetComponent<SystemasDeConstraintsScheduler>();
		}

		public sealed override void OnUpdateEvent1()
		{
			m_Scheduler.SchedulePre();
			m_Scheduler.CompletePre();
			m_Scheduler.Schedule();
			m_Scheduler.Complete();
		}
	}
}
