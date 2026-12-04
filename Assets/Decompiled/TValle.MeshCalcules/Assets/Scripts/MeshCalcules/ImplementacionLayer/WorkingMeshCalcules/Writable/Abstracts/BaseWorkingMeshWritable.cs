using System;
using Assets.Scripts.MeshCalcules.AbstractLayer.Jobs;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Abstracts;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Writable.Abstracts
{
	public abstract class BaseWorkingMeshWritable : BaseWorkingMesh, IWorkingMeshWritable, IWorkingMeshNormalsWritable, IWorkingMesh, IMeshData, IMeshComponentInitializable, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter, IWorkingMeshMesh, IWorkingMeshUpdate
	{
		private bool m_requiredUpdateVertices;

		private NativeArray<float3> m_ToOverrideVertices;

		private JobHandle m_lastOverrideVertices;

		protected override void PreInitiating()
		{
		}

		protected override void Initiating()
		{
		}

		protected override void OnInit()
		{
			m_ToOverrideVertices = new NativeArray<float3>(m_originalMesh.vertexCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		}

		protected override void Initiated()
		{
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			m_ToOverrideVertices.Dispose();
		}

		public JobHandle OverrideVertices(ref NativeArray<float3> vertices, JobHandle dependOn)
		{
			if (!base.isActiveAndEnabled)
			{
				return dependOn;
			}
			try
			{
				dependOn = JobHandle.CombineDependencies(m_lastOverrideVertices, dependOn);
				m_requiredUpdateVertices = true;
				m_lastOverrideVertices = new JobNativeArrayCopyTo<float3>
				{
					source = vertices,
					target = m_ToOverrideVertices
				}.Schedule(dependOn);
				return m_lastOverrideVertices;
			}
			catch (Exception ex)
			{
				dependOn.Complete();
				Debug.LogException(ex, this);
				throw ex;
			}
		}

		public JobHandle Override(ref NativeArray<float3> vertices, ref NativeArray<float3> normales, JobHandle dependOn)
		{
			throw new NotSupportedException();
		}

		public void OverrideNow(ref NativeArray<float3> vertices)
		{
			m_workingMesh.SetVertices(vertices);
		}

		public JobHandle PrepareModifications(JobHandle dependOn)
		{
			return dependOn;
		}

		public void ModifyMesh()
		{
			if (m_requiredUpdateVertices)
			{
				m_lastOverrideVertices.Complete();
				m_requiredUpdateVertices = false;
				m_workingMesh.SetVertices(m_ToOverrideVertices);
			}
		}

		public JobHandle OverrideNormals(ref NativeArray<float3> normals, JobHandle dependOn)
		{
			throw new NotImplementedException();
		}
	}
}
