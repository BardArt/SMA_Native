using Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Semis.Abstracts;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Semis
{
	[RequireComponent(typeof(SkinnedMeshRenderer))]
	public class SkinnedWorkingMesh : BaseWorkingMeshSemiWritable, IWorkingNormalRecalculableMesh, IWorkingMeshWithCurrentData, IWorkingMeshMesh, IMeshComponentInitializable, IWorkingMesh, IMeshData, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter
	{
		private NativeArray<float3> m_bakedVertices;

		private NativeArray<float3> m_bakedNormals;

		private NativeArray<float4> m_bakedTangents;

		private ForcedUpdateId m_updateId;

		[SerializeField]
		protected Mesh m_bakingMesh;

		private SkinnedMeshRenderer m_SkinnedMeshRenderer;

		public NativeArray<float3>.ReadOnly currentVertices => m_bakedVertices.AsReadOnly();

		public NativeArray<float3>.ReadOnly currentNormals => m_bakedNormals.AsReadOnly();

		public NativeArray<float4>.ReadOnly currentTangents => m_bakedTangents.AsReadOnly();

		private void OnInitHybrid()
		{
			m_bakingMesh = Object.Instantiate(m_originalMesh);
			m_bakingMesh.MarkDynamic();
			m_bakedVertices = new NativeArray<float3>(m_verticesOriginales, Allocator.Persistent);
			m_bakedNormals = new NativeArray<float3>(m_normalesOriginales, Allocator.Persistent);
			m_bakedTangents = new NativeArray<float4>(m_tangentesOriginales, Allocator.Persistent);
		}

		public JobHandle UpdateCurrentVertices(JobHandle dependOn)
		{
			if (m_updateId.IsCurrent())
			{
				return dependOn;
			}
			m_SkinnedMeshRenderer.BakeMesh(m_bakingMesh, useScale: true);
			CompleteCurrentVerticesReaders();
			dependOn.Complete();
			using (Mesh.MeshDataArray meshDataArray = Mesh.AcquireReadOnlyMeshData(m_bakingMesh))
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

		protected override void OnInit()
		{
			base.OnInit();
			OnInitHybrid();
		}

		protected override Mesh ObtenerMeshOriginal()
		{
			return m_SkinnedMeshRenderer.sharedMesh;
		}

		protected override Transform ObtenerMeshTransform()
		{
			return m_SkinnedMeshRenderer.transform;
		}

		protected override ISkeletonGeneral ObtenerSkeleton()
		{
			return m_SkinnedMeshRenderer.rootBone.GetComponentInParent<ISkeletonGeneral>();
		}

		protected override IMeshSkeleton ObtenerMeshSkeleton()
		{
			return m_SkinnedMeshRenderer.GetComponent<IMeshSkeleton>();
		}

		protected override bool IsVisible()
		{
			return m_SkinnedMeshRenderer.isVisible;
		}

		protected override void PreInitiating()
		{
			m_SkinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();
			base.PreInitiating();
		}

		protected override void Initiating()
		{
			base.Initiating();
			m_SkinnedMeshRenderer.sharedMesh = base.workingMesh;
		}

		protected override void OnDestroy()
		{
			if (m_SkinnedMeshRenderer != null)
			{
				m_SkinnedMeshRenderer.sharedMesh = base.originalMesh;
			}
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

		protected override IAllShapeKeys ObtenerOpcionalAllShapeKeys()
		{
			return m_SkinnedMeshRenderer.rootBone.GetComponentInParent<IAllShapeKeys>();
		}
	}
}
