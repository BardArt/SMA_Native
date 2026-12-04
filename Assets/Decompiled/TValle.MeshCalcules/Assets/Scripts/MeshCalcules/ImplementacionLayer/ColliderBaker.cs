using System;
using System.Collections;
using Assets.Scripts.MeshCalcules.AbstractLayer.PhysicsBaking;
using Assets.Scripts.MeshCalcules.AbstractLayer.PhysicsBaking.Jobs;
using Unity.Jobs;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer
{
	[Obsolete]
	public class ColliderBaker : MonoBehaviour, IColliderBakerSingle
	{
		private Mesh m_meshCollider;

		private Mesh m_instanciated;

		private bool m_initiated;

		private IWorkingMesh m_IWorkingMesh;

		private JobHandle? m_lastBake;

		public bool initiated => m_initiated;

		public bool convex { get; set; }

		public int vertexCount => m_IWorkingMesh.workingMesh.vertexCount;

		public Mesh meshCollider
		{
			get
			{
				if (m_instanciated != null)
				{
					return m_instanciated;
				}
				return m_meshCollider;
			}
		}

		private IEnumerator Start()
		{
			m_IWorkingMesh = GetComponentInParent<IWorkingMesh>();
			if (!m_IWorkingMesh.isInitiated)
			{
				m_IWorkingMesh.Initiate();
				yield return null;
			}
			if (!m_IWorkingMesh.isInitiated)
			{
				throw new InvalidOperationException();
			}
			m_meshCollider = m_IWorkingMesh.workingMesh;
			m_initiated = true;
		}

		public JobHandle BakeMesh(JobHandle dependsOn = default(JobHandle))
		{
			return bakeMesh(m_IWorkingMesh.workingMesh, dependsOn);
		}

		public void BakeMeshSync()
		{
			Physics.BakeMesh(m_IWorkingMesh.workingMesh.GetInstanceID(), GetComponent<MeshCollider>().convex);
		}

		private JobHandle bakeMesh(Mesh mesh, JobHandle dependsOn = default(JobHandle))
		{
			if (!m_initiated)
			{
				Debug.LogException(new InvalidOperationException(), this);
				return dependsOn;
			}
			m_lastBake?.Complete();
			m_lastBake = null;
			m_lastBake = new JobPhysicsBakeMeshSingle
			{
				convex = GetComponent<MeshCollider>().convex,
				meshID = mesh.GetInstanceID()
			}.Schedule(dependsOn);
			return m_lastBake.Value;
		}

		public JobHandle BakeMeshNewMeshInstance(JobHandle dependsOn = default(JobHandle))
		{
			if (m_instanciated != null)
			{
				UnityEngine.Object.Destroy(m_instanciated);
			}
			m_instanciated = UnityEngine.Object.Instantiate(m_IWorkingMesh.workingMesh);
			return bakeMesh(m_instanciated, dependsOn);
		}
	}
}
