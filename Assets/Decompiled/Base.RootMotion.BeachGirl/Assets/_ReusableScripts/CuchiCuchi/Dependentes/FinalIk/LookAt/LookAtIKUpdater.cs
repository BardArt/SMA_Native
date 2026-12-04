using System;
using System.Linq;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.LookAt
{
	[RequireComponent(typeof(LookAtIK))]
	public sealed class LookAtIKUpdater : CustomMonobehaviour
	{
		private IIKUpdater m_updater;

		[NonSerialized]
		[Obsolete("", true)]
		public int indexIK = -1;

		[NonSerialized]
		[Obsolete("", true)]
		public int indexPass = -1;

		public IKLayer iKLayer;

		public IKOrder iKOrder;

		public IKPassOrder iKPassOrder;

		private LookAtIK m_LookAtIK;

		[SerializeField]
		private Transform m_overridingRoot;

		public event Action<LookAtIKUpdater> updating;

		public event Action<LookAtIKUpdater> updated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			m_LookAtIK = GetComponent<LookAtIK>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if ((bool)m_overridingRoot)
			{
				m_LookAtIK.solver.SetChain(m_LookAtIK.solver.spine.Select((IKSolverLookAt.LookAtBone s) => s.transform).ToArray(), m_LookAtIK.solver.head.transform, null, m_overridingRoot);
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_updater.onSingleIKUpdatingPass1 += M_updater_passing;
			m_updater.onFixingTransforms += M_updater_iKsFixedTransforms;
			if (m_LookAtIK.enabled)
			{
				m_LookAtIK.enabled = false;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_updater.onSingleIKUpdatingPass1 -= M_updater_passing;
			m_updater.onFixingTransforms -= M_updater_iKsFixedTransforms;
		}

		private void M_updater_iKsFixedTransforms(IIKUpdater obj)
		{
			if (m_LookAtIK.fixTransforms)
			{
				m_LookAtIK.solver.FixTransforms();
			}
		}

		private void M_updater_passing(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (m_LookAtIK.enabled)
			{
				m_LookAtIK.enabled = false;
			}
			if (iKLayer.EsParaCurrentPass(iKOrder, ref IKEventData) && iKPassOrder.EsParaCurrentPassOrder(ref PassEventData))
			{
				this.updating?.Invoke(this);
				m_LookAtIK.solver.Update();
				this.updated?.Invoke(this);
			}
		}
	}
}
