using Unity.Jobs;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Updaters
{
	[RequireComponent(typeof(IWorkingMeshUpdate))]
	public class DefaultWorkingMeshUpdater : MonoBehaviour
	{
		private IWorkingMeshUpdate m_IWorkingMeshUpdate;

		private JobHandle m_lastJob;

		private void Awake()
		{
			m_IWorkingMeshUpdate = GetComponent<IWorkingMeshUpdate>();
		}

		private void LateUpdate()
		{
			if (m_IWorkingMeshUpdate.isInitiated)
			{
				m_lastJob.Complete();
				m_lastJob = m_IWorkingMeshUpdate.PrepareModifications(m_lastJob);
				m_IWorkingMeshUpdate.ModifyMesh();
			}
		}
	}
}
