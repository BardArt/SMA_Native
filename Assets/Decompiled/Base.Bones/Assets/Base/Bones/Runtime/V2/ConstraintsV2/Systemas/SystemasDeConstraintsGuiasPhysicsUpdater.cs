using System;
using Assets.SystemasConstraints._Implementacion;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets.Base.Bones.Runtime.V2.ConstraintsV2.Systemas
{
	public class SystemasDeConstraintsGuiasPhysicsUpdater : CustomUpdatedMonobehaviourBase
	{
		private SystemasDeConstraintsScheduler m_Scheduler;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.afterPhyscisConstraints;

		public override int updateEvent1ExtraCalls => 5;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Scheduler = GetComponent<SystemasDeConstraintsScheduler>();
		}

		public sealed override void OnUpdateEvent1()
		{
			int num = GlobalUpdater.CurrentUserCallCount(base.updaterUser);
			switch (num)
			{
			case 1:
				break;
			case 2:
				break;
			case 3:
				m_Scheduler.SchedulePre();
				break;
			case 4:
				m_Scheduler.CompletePre();
				break;
			case 5:
				m_Scheduler.Schedule();
				break;
			case 6:
				m_Scheduler.Complete();
				break;
			default:
				throw new ArgumentOutOfRangeException(num.ToString());
			}
		}
	}
}
