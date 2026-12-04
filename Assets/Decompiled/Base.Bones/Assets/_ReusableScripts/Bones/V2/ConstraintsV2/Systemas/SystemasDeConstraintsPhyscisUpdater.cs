using Assets.SystemasConstraints._Implementacion;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.Bones.V2.ConstraintsV2.Systemas
{
	public class SystemasDeConstraintsPhyscisUpdater : CustomUpdatedMonobehaviourBase
	{
		private SystemasDeConstraintsScheduler m_Scheduler;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.onPhyscisConstraints;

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
