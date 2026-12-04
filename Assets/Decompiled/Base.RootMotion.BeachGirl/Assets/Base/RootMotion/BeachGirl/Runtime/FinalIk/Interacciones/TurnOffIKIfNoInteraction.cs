using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.Interacciones
{
	[RequireComponent(typeof(InteractionSystemV3))]
	[RequireComponent(typeof(FullBodyBipedIK))]
	public class TurnOffIKIfNoInteraction : CustomUpdatedMonobehaviourBase
	{
		private InteractionSystemV3 m_InteractionSystemV3;

		private FullBodyBipedIK m_FullBodyBipedIK;

		public bool forceTurnOn;

		private ModificableDeBool m_forceTurnOnOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public ModificableDeBool forceTurnOnOR => m_forceTurnOnOR;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteractionSystemV3 = GetComponent<InteractionSystemV3>();
			m_FullBodyBipedIK = GetComponent<FullBodyBipedIK>();
		}

		public override void OnUpdateEvent1()
		{
			bool flag = m_forceTurnOnOR.Or(forceTurnOn);
			if (m_InteractionSystemV3.estaInteractuando || flag)
			{
				m_FullBodyBipedIK.solver.IKPositionWeight = Mathf.MoveTowards(m_FullBodyBipedIK.solver.IKPositionWeight, 1f, Time.deltaTime * 4f);
			}
			else
			{
				m_FullBodyBipedIK.solver.IKPositionWeight = Mathf.MoveTowards(m_FullBodyBipedIK.solver.IKPositionWeight, 0f, Time.deltaTime * 0.25f);
			}
		}
	}
}
