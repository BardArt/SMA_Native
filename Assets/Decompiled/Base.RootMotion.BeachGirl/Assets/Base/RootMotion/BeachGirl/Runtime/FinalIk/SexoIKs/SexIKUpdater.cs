using System;
using System.Collections.Generic;
using System.Linq;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.SexoIKs
{
	[RequireComponent(typeof(LookAtIK))]
	public class SexIKUpdater : CustomMonobehaviour
	{
		private IIKUpdater m_updater;

		private LookAtIK m_LookAtIK;

		private TValleEffectorForcer[] m_forcers;

		[SerializeField]
		[ReadOnlyUI]
		private TValleEffectorForcer m_main;

		[SerializeField]
		[ReadOnlyUI]
		private TValleEffectorForcer m_off;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_forcerMainChanged;

		public FullBodyBipedIK fullBodyBipedIK => m_updater.SortedIKsDeLayer(0)[0] as FullBodyBipedIK;

		public event Action updating;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			m_LookAtIK = GetComponent<LookAtIK>();
			IReadOnlyList<Component> readOnlyList = m_updater?.SortedIKsDeLayer(0);
			if (readOnlyList == null)
			{
				throw new ArgumentNullException("userIK", "userIK null reference.");
			}
			m_forcers = readOnlyList.Select((Component ik) => ik.GetComponent<TValleEffectorForcer>()).ToArray();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_updater.onAllIKsUpdating += M_IKUpdater_onAllIKsUpdating;
			for (int i = 0; i < m_forcers.Length; i++)
			{
				if (m_forcers[i] != null)
				{
					m_forcers[i].updated += M_forcer_updated;
				}
			}
			m_updater.onFixingTransforms += M_updater_iKsFixedTransforms;
			if (m_LookAtIK.enabled)
			{
				m_LookAtIK.enabled = false;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_updater.onAllIKsUpdating -= M_IKUpdater_onAllIKsUpdating;
			if (m_updater != null)
			{
				m_updater.onFixingTransforms -= M_updater_iKsFixedTransforms;
			}
			for (int i = 0; i < m_forcers.Length; i++)
			{
				if (m_forcers[i] != null)
				{
					m_forcers[i].updated -= M_forcer_updated;
				}
			}
		}

		private void GetForcers(out TValleEffectorForcer main, out TValleEffectorForcer off)
		{
			IReadOnlyList<Component> readOnlyList = m_updater.SortedIKsDeLayer(0);
			if (readOnlyList[0] == m_forcers[0].fullBodyBipedIK)
			{
				main = m_forcers[0];
				off = m_forcers[1];
				return;
			}
			if (readOnlyList[0] == m_forcers[1].fullBodyBipedIK)
			{
				main = m_forcers[1];
				off = m_forcers[0];
				return;
			}
			throw new ArgumentOutOfRangeException();
		}

		private void M_IKUpdater_onAllIKsUpdating(IIKUpdater obj)
		{
			GetForcers(out var main, out var off);
			m_forcerMainChanged = main != m_main;
			m_main = main;
			m_off = off;
		}

		private void M_updater_iKsFixedTransforms(IIKUpdater obj)
		{
			if (m_LookAtIK.fixTransforms)
			{
				m_LookAtIK.solver.FixTransforms();
			}
		}

		private void M_forcer_updated(FullBodyBipedIK IK, IKEventData IKEventData, IKPassEventData PassEventData, TValleEffectorForcer sender)
		{
			if (PassEventData.esUltimo && !(IK != m_main.fullBodyBipedIK))
			{
				this.updating?.Invoke();
				m_LookAtIK.solver.Update();
			}
		}
	}
}
