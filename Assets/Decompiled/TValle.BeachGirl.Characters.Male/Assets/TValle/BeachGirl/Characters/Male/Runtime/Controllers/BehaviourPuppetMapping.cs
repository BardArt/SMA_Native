using RootMotion.Dynamics;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers
{
	[RequireComponent(typeof(BehaviourPuppet))]
	[RequireComponent(typeof(IPuppetBehaviourUpdater))]
	public class BehaviourPuppetMapping : CustomMonobehaviour
	{
		private ModificableDeBool m_esUnmapped = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		private BehaviourPuppet m_BehaviourPuppet;

		private IPuppetBehaviourUpdater m_updater;

		public ModificableDeBool esUnmapped => m_esUnmapped;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_BehaviourPuppet = GetComponent<BehaviourPuppet>();
			m_updater = GetComponent<IPuppetBehaviourUpdater>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_updater.lateUpdating += M_updater_lateUpdating;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_updater != null)
			{
				m_updater.lateUpdating -= M_updater_lateUpdating;
			}
		}

		private void M_updater_lateUpdating(IPuppetBehaviourUpdater arg1, BehaviourBase arg2)
		{
			if (m_esUnmapped.Count > 0)
			{
				if (m_esUnmapped.Or(valor: false))
				{
					m_BehaviourPuppet.masterProps.normalMode = BehaviourPuppet.NormalMode.Unmapped;
				}
				else
				{
					m_BehaviourPuppet.masterProps.normalMode = BehaviourPuppet.NormalMode.Active;
				}
			}
		}
	}
}
