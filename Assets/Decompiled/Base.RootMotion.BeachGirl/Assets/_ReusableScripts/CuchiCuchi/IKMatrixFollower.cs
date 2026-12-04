using System;
using Assets._ReusableScripts.Miscellaneous;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public abstract class IKMatrixFollower : MatrixFollowerGlobalUpdaterEvents
	{
		public IKUpdateType iKUpdateEvent;

		protected IIKUpdater m_updater;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_CustomUpdate = iKUpdateEvent != IKUpdateType.None;
			Subscribe();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			Unsubscribe();
		}

		public override void ActualizarEventos()
		{
			m_CustomUpdate = iKUpdateEvent != IKUpdateType.None;
			base.ActualizarEventos();
			Unsubscribe();
			Subscribe();
		}

		private void OnIKUpdateEvent(IIKUpdater updater)
		{
			if (base.isActiveAndEnabled)
			{
				Follow();
			}
		}

		private void Subscribe()
		{
			if (m_updater != null)
			{
				switch (iKUpdateEvent)
				{
				case IKUpdateType.beforeIK:
					m_updater.onAllIKsUpdating += OnIKUpdateEvent;
					break;
				case IKUpdateType.afterIK:
					m_updater.onAllIKsUpdated += OnIKUpdateEvent;
					break;
				case IKUpdateType.afterPhysicsIK:
					m_updater.onPhysicsIKUpdated += OnIKUpdateEvent;
					break;
				default:
					throw new ArgumentOutOfRangeException(iKUpdateEvent.ToString());
				case IKUpdateType.None:
					break;
				}
			}
		}

		private void Unsubscribe()
		{
			if (m_updater != null)
			{
				m_updater.onAllIKsUpdating -= OnIKUpdateEvent;
				m_updater.onAllIKsUpdated -= OnIKUpdateEvent;
				m_updater.onPhysicsIKUpdated -= OnIKUpdateEvent;
			}
		}
	}
}
