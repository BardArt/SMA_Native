using Assets.Scripts.MeshCalcules;
using Assets._ReusableScripts.Globales.Updater;
using Unity.Jobs;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.TUpdaters.Runtime
{
	[RequireComponent(typeof(IWorkingMeshUpdate))]
	public class WorkingMeshUpdater : CustomUpdatedMonobehaviourBase
	{
		private IWorkingMeshUpdate m_IWorkingMeshUpdate;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.meshUpdate1;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.meshUpdate2;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_IWorkingMeshUpdate = GetComponent<IWorkingMeshUpdate>();
		}

		public override void OnUpdateEvent1()
		{
			if (m_IWorkingMeshUpdate.isInitiated)
			{
				m_IWorkingMeshUpdate.PrepareModifications(default(JobHandle));
			}
		}

		public override void OnUpdateEvent2()
		{
			if (m_IWorkingMeshUpdate.isInitiated)
			{
				m_IWorkingMeshUpdate.ModifyMesh();
			}
		}
	}
}
