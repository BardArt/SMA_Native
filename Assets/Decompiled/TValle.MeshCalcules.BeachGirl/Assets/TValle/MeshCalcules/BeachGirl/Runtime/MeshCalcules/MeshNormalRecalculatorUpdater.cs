using Assets.TValle.MeshCalcules.Runtime.ImplementacionLayer.RecalculeNormals;
using Assets._ReusableScripts.Globales.Updater;
using Unity.Jobs;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime.MeshCalcules
{
	[RequireComponent(typeof(MeshNormalRecalculatorHybrid))]
	public class MeshNormalRecalculatorUpdater : CustomUpdatedMonobehaviourBase
	{
		public enum Turn
		{
			liviano,
			mediano,
			pesado
		}

		public Turn turno;

		private MeshNormalRecalculatorHybrid m_MeshNormalRecalculator;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.meshGeneralModsUpdate1;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.onAI2;

		public override int updateEvent1ExtraCalls => 2;

		public override int updateEvent2ExtraCalls => 2;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_MeshNormalRecalculator = GetComponent<MeshNormalRecalculatorHybrid>();
		}

		public override void OnUpdateEvent1()
		{
			if (m_MeshNormalRecalculator.workingMesh.isVisible && GlobalUpdater.CurrentUserCallCount(base.updaterUser) - 1 == (int)turno)
			{
				m_MeshNormalRecalculator.Schedule(default(JobHandle));
			}
		}

		public override void OnUpdateEvent2()
		{
			if (GlobalUpdater.CurrentUserCallCount(base.updaterUser) - 1 == (int)turno)
			{
				m_MeshNormalRecalculator.Complete();
			}
		}
	}
}
