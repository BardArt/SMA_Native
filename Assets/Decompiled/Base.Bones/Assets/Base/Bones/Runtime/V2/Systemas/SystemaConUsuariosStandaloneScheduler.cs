using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.Base.Bones.Runtime.V2.Systemas
{
	[RequireComponent(typeof(ISystemaSchedulable))]
	public sealed class SystemaConUsuariosStandaloneScheduler : CustomUpdatedMonobehaviourBase
	{
		public GlobalUpdater.UpdateType doScheduleEvent;

		public int doScheduleEventPass = 1;

		public GlobalUpdater.UpdateType doCompleteEvent = GlobalUpdater.UpdateType.lateUpdate1;

		public int doCompleteEventPass = 1;

		private ISystemaSchedulable m_systema;

		public override GlobalUpdater.UpdateType? updateEvent1 => doScheduleEvent;

		public override int updateEvent1ExtraCalls => doScheduleEventPass - 1;

		public override GlobalUpdater.UpdateType? updateEvent2 => doCompleteEvent;

		public override int updateEvent2ExtraCalls => doCompleteEventPass - 1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_systema = GetComponent<ISystemaSchedulable>();
		}

		public override void OnUpdateEvent1()
		{
			if (GlobalUpdater.CurrentUserCallCount(base.updaterUser) == doScheduleEventPass)
			{
				m_systema.Schedule();
			}
		}

		public override void OnUpdateEvent2()
		{
			if (GlobalUpdater.CurrentUserCallCount(base.updaterUser) == doCompleteEventPass)
			{
				m_systema.Complete();
			}
		}
	}
}
