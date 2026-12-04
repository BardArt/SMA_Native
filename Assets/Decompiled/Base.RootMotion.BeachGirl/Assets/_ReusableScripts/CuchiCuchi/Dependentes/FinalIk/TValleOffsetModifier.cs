using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public abstract class TValleOffsetModifier : CustomUpdatedMonobehaviourBase
	{
		[Obsolete("", true)]
		[Flags]
		public enum Tipo
		{
			None = 0,
			primero = 1,
			segundo = 2,
			tercero = 4,
			cuarto = 8,
			quinto = 0x10,
			ultimo = 0x20
		}

		[Tooltip("The master weight")]
		public float weight = 1f;

		[NonSerialized]
		[Obsolete("", true)]
		public Tipo updateOnIK;

		[NonSerialized]
		[Obsolete("", true)]
		public Tipo updateOnPass;

		public IKLayerFlag iKLayer;

		public IKOrderFlag iKOrder;

		public IKPassOrderFlag iKPassOrder;

		protected IIKUpdater m_Updater;

		private int m_eventOrder;

		public event Action<TValleOffsetModifier> modifying;

		public event Action<TValleOffsetModifier> modified;

		protected abstract void OnModifyOffset(FullBodyBipedIK ik);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_Updater == null)
			{
				throw new ArgumentNullException("m_Updater", "m_Updater null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			Unsubscribe();
		}

		protected void Subscribe(int eventOrder)
		{
			if (m_Updater != null)
			{
				m_eventOrder = eventOrder;
				switch (eventOrder)
				{
				case 1:
					m_Updater.onSingleIKUpdatingPass1 += M_updater_passing;
					m_Updater.onSingleIKUpdatedPass3 += M_Updater_onSingleIKUpdatedPass;
					break;
				case 2:
					m_Updater.onSingleIKUpdatingPass2 += M_updater_passing;
					m_Updater.onSingleIKUpdatedPass2 += M_Updater_onSingleIKUpdatedPass;
					break;
				case 3:
					m_Updater.onSingleIKUpdatingPass3 += M_updater_passing;
					m_Updater.onSingleIKUpdatedPass1 += M_Updater_onSingleIKUpdatedPass;
					break;
				default:
					throw new ArgumentOutOfRangeException(eventOrder.ToString());
				}
			}
		}

		protected void Unsubscribe()
		{
			if (m_Updater != null)
			{
				switch (m_eventOrder)
				{
				case 1:
					m_Updater.onSingleIKUpdatingPass1 -= M_updater_passing;
					m_Updater.onSingleIKUpdatedPass3 -= M_Updater_onSingleIKUpdatedPass;
					return;
				case 2:
					m_Updater.onSingleIKUpdatingPass2 -= M_updater_passing;
					m_Updater.onSingleIKUpdatedPass2 -= M_Updater_onSingleIKUpdatedPass;
					return;
				case 3:
					m_Updater.onSingleIKUpdatingPass3 -= M_updater_passing;
					m_Updater.onSingleIKUpdatedPass1 -= M_Updater_onSingleIKUpdatedPass;
					return;
				}
				m_Updater.onSingleIKUpdatingPass1 -= M_updater_passing;
				m_Updater.onSingleIKUpdatedPass3 -= M_Updater_onSingleIKUpdatedPass;
				m_Updater.onSingleIKUpdatingPass2 -= M_updater_passing;
				m_Updater.onSingleIKUpdatedPass2 -= M_Updater_onSingleIKUpdatedPass;
				m_Updater.onSingleIKUpdatingPass3 -= M_updater_passing;
				m_Updater.onSingleIKUpdatedPass1 -= M_Updater_onSingleIKUpdatedPass;
			}
		}

		private void M_updater_passing(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (base.isActiveAndEnabled && iKLayer != IKLayerFlag.None && iKOrder != IKOrderFlag.None && iKPassOrder != IKPassOrderFlag.None && iKLayer.EsParaCurrentIkLayer(iKOrder, ref IKEventData) && iKPassOrder.EsParaCurrentPassOrder(ref PassEventData))
			{
				ModifyOffset(IK as FullBodyBipedIK);
			}
		}

		private void M_Updater_onSingleIKUpdatedPass(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (base.isActiveAndEnabled && iKLayer != IKLayerFlag.None && iKOrder != IKOrderFlag.None && iKPassOrder != IKPassOrderFlag.None && iKLayer.EsParaCurrentIkLayer(iKOrder, ref IKEventData) && iKPassOrder.EsParaCurrentPassOrder(ref PassEventData))
			{
				IKUpdated(IK as FullBodyBipedIK);
			}
		}

		protected virtual void IKUpdated(FullBodyBipedIK ik)
		{
		}

		private void ModifyOffset(FullBodyBipedIK ik)
		{
			if (base.isActiveAndEnabled && !base.initPendiente && !(weight <= 0f) && !(ik == null))
			{
				weight = Mathf.Clamp(weight, 0f, 1f);
				this.modifying?.Invoke(this);
				OnModifyOffset(ik);
				this.modified?.Invoke(this);
			}
		}
	}
}
