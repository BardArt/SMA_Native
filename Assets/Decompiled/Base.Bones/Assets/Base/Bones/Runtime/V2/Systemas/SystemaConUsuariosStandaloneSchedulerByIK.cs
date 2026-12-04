using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using UnityEngine;

namespace Assets.Base.Bones.Runtime.V2.Systemas
{
	[RequireComponent(typeof(ISystemaSchedulable))]
	public sealed class SystemaConUsuariosStandaloneSchedulerByIK : CustomMonobehaviour
	{
		[Obsolete("", true)]
		[HideInInspector]
		public IKPass paraIK;

		[Obsolete("", true)]
		[HideInInspector]
		public IKPass paraPass;

		public IKLayer iKLayer;

		public IKOrder iKOrder;

		public IKPassOrder iKPassOrder;

		private ISystemaSchedulable m_systema;

		private IIKUpdater m_IKUpdater;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_systema = GetComponent<ISystemaSchedulable>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_IKUpdater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_IKUpdater == null)
			{
				throw new ArgumentNullException("m_IKUpdater", "m_IKUpdater null reference.");
			}
			Subscribe();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				Subscribe();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			UnSubscribe();
		}

		private void Subscribe()
		{
			m_IKUpdater.onSingleIKUpdatingJustPass0 += M_IKUpdater_onSingleIKUpdatingJustPass1;
			m_IKUpdater.onSingleIKUpdatingJustPass1 += M_IKUpdater_onSingleIKUpdatingJustPass2;
		}

		private void UnSubscribe()
		{
			if (m_IKUpdater != null)
			{
				m_IKUpdater.onSingleIKUpdatingJustPass0 -= M_IKUpdater_onSingleIKUpdatingJustPass1;
				m_IKUpdater.onSingleIKUpdatingJustPass1 -= M_IKUpdater_onSingleIKUpdatingJustPass2;
			}
		}

		private void M_IKUpdater_onSingleIKUpdatingJustPass1(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (iKLayer.EsParaCurrentPass(iKOrder, ref IKEventData) && iKPassOrder.EsParaCurrentPassOrder(ref PassEventData))
			{
				m_systema.Schedule();
			}
		}

		private void M_IKUpdater_onSingleIKUpdatingJustPass2(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (iKLayer.EsParaCurrentPass(iKOrder, ref IKEventData) && iKPassOrder.EsParaCurrentPassOrder(ref PassEventData))
			{
				m_systema.Complete();
			}
		}
	}
}
