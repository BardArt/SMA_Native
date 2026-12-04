using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Bones.V2.Constraints.Updaters
{
	public class GlobalSysConstraintUpdaterEventBroadCaster : CustomUpdatedMono
	{
		[ReadOnlyUI]
		[SerializeField]
		private GlobalUpdater.UpdateType m_updateEvent;

		[ReadOnlyUI]
		[SerializeField]
		private int m_iterations;

		public override int updateEvent1Index => (int)m_updateEvent;

		public override int updateEvent1ExtraCalls => m_iterations;

		public event Action onEventUpdate;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetManualStart();
			SetInicializable();
		}

		public void Init(GlobalUpdater.UpdateType updateEvent, int iterations)
		{
			m_updateEvent = updateEvent;
			m_iterations = iterations;
			Initialize();
			ManualStart();
		}

		public override void OnUpdateEvent1()
		{
			this.onEventUpdate?.Invoke();
		}

		public override void OnUpdateEvent2()
		{
			throw new NotImplementedException();
		}

		public override void OnUpdateEvent3()
		{
			throw new NotImplementedException();
		}

		public override void OnUpdateEvent4()
		{
			throw new NotImplementedException();
		}

		public override void OnUpdateEvent5()
		{
			throw new NotImplementedException();
		}

		public override void OnUpdateEvent6()
		{
			throw new NotImplementedException();
		}
	}
}
