using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk
{
	[RequireComponent(typeof(GrounderFBBIK))]
	public class IKGrounderManager : CustomMonobehaviour
	{
		[Range(0f, 1f)]
		public float groundWeight = 1f;

		[SerializeField]
		private ModificableDeFloat m_grounderIkWeigthModificable = new ModificableDeFloat(1f);

		private GrounderFBBIK m_grounder;

		private FemaleFullBodyBipedIKs m_iks;

		private IIKUpdater m_iksUpdater;

		public GrounderFBBIK grounder => m_grounder;

		public ModificableDeFloat weigthModificable => m_grounderIkWeigthModificable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_grounder = GetComponent<GrounderFBBIK>();
			m_iks = GetComponentInParent<FemaleFullBodyBipedIKs>();
			m_iksUpdater = this.GetComponentEnRoot<IIKUpdater>();
			if (!m_iks.isAwaken)
			{
				m_iks.ManualAwake();
			}
			SetReferenciasAGrounder();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			GrounderFBBIK grounderFBBIK = m_grounder;
			grounderFBBIK.OnPreGrounder = (Grounder.GrounderDelegate)Delegate.Combine(grounderFBBIK.OnPreGrounder, new Grounder.GrounderDelegate(OnPreGrounder));
			m_iksUpdater.onSingleIKUpdating += M_iksUpdater_onSingleIKUpdating;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_grounder != null)
			{
				GrounderFBBIK grounderFBBIK = m_grounder;
				grounderFBBIK.OnPreGrounder = (Grounder.GrounderDelegate)Delegate.Remove(grounderFBBIK.OnPreGrounder, new Grounder.GrounderDelegate(OnPreGrounder));
			}
			if (m_iksUpdater != null)
			{
				m_iksUpdater.onSingleIKUpdating -= M_iksUpdater_onSingleIKUpdating;
			}
		}

		private void OnPreGrounder()
		{
			SetReferenciasAGrounder();
		}

		private void SetReferenciasAGrounder()
		{
			m_grounder.iKs = m_iks.primarios;
			m_grounder.currentMainIK = m_iks.primarios[0];
		}

		private void M_iksUpdater_onSingleIKUpdating(IIKUpdater updater, Component IK, ref IKEventData IKEventData)
		{
			if (IKEventData.layer == 0 && IKEventData.indexEnLayer == 0)
			{
				m_grounder.weight = m_grounderIkWeigthModificable.ModificarValor(groundWeight);
				m_grounder.UpdateSolverTValle();
			}
		}
	}
}
