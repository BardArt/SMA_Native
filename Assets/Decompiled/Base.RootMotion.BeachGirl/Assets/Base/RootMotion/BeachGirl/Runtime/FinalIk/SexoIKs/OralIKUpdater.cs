using Assets._ReusableScripts.Globales.Updater;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.SexoIKs
{
	[RequireComponent(typeof(LookAtIK))]
	public class OralIKUpdater : CustomUpdatedMonobehaviourBase
	{
		private LookAtIK m_lookAt;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.onOralAt;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_lookAt = GetComponent<LookAtIK>();
		}

		public override void OnUpdateEvent1()
		{
			if (m_lookAt.enabled)
			{
				m_lookAt.enabled = false;
			}
			m_lookAt.solver.Update();
		}
	}
}
