using Assets.Scripts.MeshCalcules;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Abstracts;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.Runtime.ImplementacionLayer.WorkingMeshCalcules.ReadOnlys.Abstracts
{
	public abstract class BaseSkinnedBakedMeshReadOnly : BaseWorkingMesh, IWorkingNormalRecalculableMesh, IWorkingMeshWithCurrentData, IWorkingMeshMesh, IMeshComponentInitializable, IWorkingMesh, IMeshData, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter
	{
		private NativeArray<float3> m_bakedVertices;

		private NativeArray<float3> m_bakedNormals;

		private NativeArray<float4> m_bakedTangents;

		private ForcedUpdateId m_updateId;

		protected abstract SkinnedMeshRenderer skinnedMeshRenderer { get; }

		public NativeArray<float3>.ReadOnly currentVertices => m_bakedVertices.AsReadOnly();

		public NativeArray<float3>.ReadOnly currentNormals => m_bakedNormals.AsReadOnly();

		public NativeArray<float4>.ReadOnly currentTangents => m_bakedTangents.AsReadOnly();

		protected override void OnInit()
		{
			m_bakedVertices = new NativeArray<float3>(m_verticesOriginales, Allocator.Persistent);
			m_bakedNormals = new NativeArray<float3>(m_normalesOriginales, Allocator.Persistent);
			m_bakedTangents = new NativeArray<float4>(m_tangentesOriginales, Allocator.Persistent);
		}

		protected override void Initiated()
		{
		}

		public JobHandle UpdateCurrentVertices(JobHandle dependOn)
		{
			if (m_updateId.IsCurrent())
			{
				return dependOn;
			}
			skinnedMeshRenderer.BakeMesh(m_workingMesh, useScale: true);
			CompleteCurrentVerticesReaders();
			dependOn.Complete();
			using (Mesh.MeshDataArray meshDataArray = Mesh.AcquireReadOnlyMeshData(m_workingMesh))
			{
				Mesh.MeshData meshData = meshDataArray[0];
				NativeArray<Vector3> outVertices = m_bakedVertices.Reinterpret<Vector3>();
				NativeArray<Vector3> outNormals = m_bakedNormals.Reinterpret<Vector3>();
				NativeArray<Vector4> outTangents = m_bakedTangents.Reinterpret<Vector4>();
				meshData.GetVertices(outVertices);
				meshData.GetNormals(outNormals);
				meshData.GetTangents(outTangents);
			}
			m_updateId = ForcedUpdateId.current;
			return dependOn;
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (m_bakedVertices.IsCreated)
			{
				m_bakedVertices.Dispose();
			}
			if (m_bakedNormals.IsCreated)
			{
				m_bakedNormals.Dispose();
			}
			if (m_bakedTangents.IsCreated)
			{
				m_bakedTangents.Dispose();
			}
		}
	}
}
