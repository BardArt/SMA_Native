using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	[RequireComponent(typeof(InteractionSystem))]
	public sealed class InteractionSystemV2Updater : CustomUpdatedMonobehaviourBase
	{
		private InteractionSystemV3 m_InteractionSystem;

		private IIKUpdater m_IIKUpdater;

		public sealed override int updateEvent1Index => 2;

		public event Action update;

		public event IIKPassEventoHandler lateUpdate;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteractionSystem = GetComponent<InteractionSystemV3>();
			m_IIKUpdater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_IIKUpdater == null)
			{
				throw new ArgumentNullException("m_IIKUpdater", "m_IIKUpdater null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_IIKUpdater.onSingleIKUpdatingJustPass3 += M_IIKUpdater_passing;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_IIKUpdater.onSingleIKUpdatingJustPass3 -= M_IIKUpdater_passing;
		}

		private void M_IIKUpdater_passing(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (!(m_InteractionSystem.ik != IK))
			{
				this.lateUpdate?.Invoke(updater, IK, ref IKEventData, ref PassEventData);
			}
		}

		public sealed override void OnUpdateEvent1()
		{
			if (this.update != null)
			{
				this.update();
			}
		}
	}
}
