using System;
using System.Collections;
using Assets.Scripts.MeshCalcules.AbstractLayer.Skinning;
using Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs;
using Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs.ShapeKeys;
using Assets.TValle.MeshCalcules.Runtime.AbstractLayer.Skinning.Jobs.ShapeKeys;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.Skinning
{
	[RequireComponent(typeof(IWorkingMeshWritable))]
	public class SkinnerVerticesJobed : MonoBehaviour, ISkinnerJobed
	{
		public bool usarShapeKeys = true;

		public bool alwaysUpdateShapeKeys;

		[Header("hace modificaciones en el mesh SOLO si es visible")]
		public bool soloSiEsVisible = true;

		[NonSerialized]
		private bool m_hacerModificaciones;

		private IWorkingMeshWritable m_IWorkingMeshBasicWritable;

		private bool m_initiated;

		[Obsolete("", true)]
		private NativeArray<float4x4> m_deformBindPoses;

		[Obsolete("", true)]
		private NativeArray<BoneWeight8> m_deformBoneWeights;

		[Obsolete("Usar verticesOriginales De iworkingMesh", true)]
		private NativeArray<float3> m_originalVertices;

		private JobHandle? m_lastUpdatePosesJob;

		private JobHandle? m_lastSkinningJob;

		[Obsolete("ahora son defomr matrices NO local to world de bones", true)]
		private NativeArray<float4x4> m_updatedDeformLocalToWorldMatrices;

		[Obsolete("ahora ya vienen actualizadas desde skeleton", true)]
		private NativeArray<float4x4> m_boneMatrices;

		private NativeArray<float4x4> m_blendMatricesResult;

		private NativeArray<float3> m_skinnedVertices;

		private NativeArray<int> m_shapeKeyNamesHashes;

		private int m_shapeCount;

		private int m_vertexCount;

		private NativeArray<int> m_MeshBoneToAllBones;

		private NativeArray<float4x4> m_updatedDeformMatrices;

		private NativeReference<float4x4> m_meshLocalToWorld;

		private NativeArray<int> m_shapeKeyDeSparcedIndice;

		private NativeArray<float3> m_sparcedOffsetsDeVertices;

		private NativeArray<int> m_sparcedIndicesDeVertices;

		private NativeArray<int2> m_startLargoIndexesDeShapeKeys_Sparced;

		private NativeArray<float3> m_offSetsDeVertices_CLEAN;

		private FakeNativeList<int> m_changedShapesIndexes;

		private FakeNativeList<float> m_changedShapesWeights;

		private NativeArray<float> m_shapeKeysWeights;

		private NativeArray<float3> m_offSetsDeVertices;

		private NativeArray<float3> m_weightedOffsetsDeSparcedVertices;

		private NativeArray<float3> m_shapedVertices;

		private static ProfilerMarker GGet_ShapeKeysW = new ProfilerMarker("IWorkingMeshBasicWritable.allShapeKeys.UpdateShapesWeightsForThisFrame");

		public bool initiated => m_initiated;

		private IEnumerator Start()
		{
			m_IWorkingMeshBasicWritable = GetComponent<IWorkingMeshWritable>();
			if (!m_IWorkingMeshBasicWritable.isInitiated)
			{
				m_IWorkingMeshBasicWritable.Initiate();
				yield return null;
			}
			if (!m_IWorkingMeshBasicWritable.isInitiated)
			{
				throw new InvalidOperationException();
			}
			Matrix4x4[] bindposes = m_IWorkingMeshBasicWritable.originalMesh.bindposes;
			_ = m_IWorkingMeshBasicWritable.boneWeights;
			_ = m_IWorkingMeshBasicWritable.boneWeightsCount;
			m_blendMatricesResult = new NativeArray<float4x4>(m_IWorkingMeshBasicWritable.originalMesh.vertexCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_skinnedVertices = new NativeArray<float3>(m_IWorkingMeshBasicWritable.originalMesh.vertexCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_updatedDeformMatrices = new NativeArray<float4x4>(bindposes.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_meshLocalToWorld = new NativeReference<float4x4>(Allocator.Persistent);
			m_MeshBoneToAllBones = m_IWorkingMeshBasicWritable.skeleton.MeshBoneToAllBonesGenerator(Allocator.Persistent, m_IWorkingMeshBasicWritable.meshSkeleton);
			m_shapeCount = m_IWorkingMeshBasicWritable.originalMesh.blendShapeCount;
			m_vertexCount = m_IWorkingMeshBasicWritable.originalMesh.vertexCount;
			Mesh originalMesh = m_IWorkingMeshBasicWritable.originalMesh;
			m_shapeKeyNamesHashes = new NativeArray<int>(m_shapeCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			for (int i = 0; i < m_shapeCount; i++)
			{
				string blendShapeName = m_IWorkingMeshBasicWritable.originalMesh.GetBlendShapeName(i);
				m_shapeKeyNamesHashes[i] = blendShapeName.GetHashCode();
			}
			m_shapeKeysWeights = new NativeArray<float>(m_shapeCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_offSetsDeVertices = new NativeArray<float3>(m_vertexCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_offSetsDeVertices_CLEAN = new NativeArray<float3>(m_vertexCount, Allocator.Persistent);
			m_shapedVertices = new NativeArray<float3>(m_vertexCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_changedShapesIndexes.Init(m_shapeCount, Allocator.Persistent);
			m_changedShapesWeights.Init(m_shapeCount, Allocator.Persistent);
			NativeList<float3> sparcedOffsetsDeShapes = new NativeList<float3>(Allocator.TempJob);
			NativeList<int> sparcedIndicesDeShapes = new NativeList<int>(Allocator.TempJob);
			NativeList<int> shapeKeyDeSparcedIndice = new NativeList<int>(Allocator.TempJob);
			NativeList<int2> startLargoIndexesDeShapeKeys_Sparced = new NativeList<int2>(Allocator.TempJob);
			Vector3[] array = new Vector3[m_vertexCount];
			JobHandle wait = default(JobHandle);
			for (int j = 0; j < m_shapeCount; j++)
			{
				originalMesh.GetBlendShapeFrameVertices(j, 0, array, null, null);
				NativeArray<Vector3> nativeArray = new NativeArray<Vector3>(m_vertexCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				nativeArray.CopyFrom(array);
				wait = new JobLoadSparcedShapeKeys
				{
					currentShapeKeyIndex = j,
					shapeKeyOffsets = nativeArray.Reinterpret<float3>(),
					sparcedOffsetsDeShapes = sparcedOffsetsDeShapes,
					sparcedIndicesDeShapes = sparcedIndicesDeShapes,
					shapeKeyDeSparcedIndice = shapeKeyDeSparcedIndice,
					startLargoIndexesDeShapeKeys_Sparced = startLargoIndexesDeShapeKeys_Sparced
				}.Schedule(wait);
				nativeArray.Dispose(wait);
			}
			yield return null;
			wait.Complete();
			m_sparcedOffsetsDeVertices = sparcedOffsetsDeShapes.ToArray(Allocator.Persistent);
			m_sparcedIndicesDeVertices = sparcedIndicesDeShapes.ToArray(Allocator.Persistent);
			m_shapeKeyDeSparcedIndice = shapeKeyDeSparcedIndice.ToArray(Allocator.Persistent);
			m_startLargoIndexesDeShapeKeys_Sparced = startLargoIndexesDeShapeKeys_Sparced.ToArray(Allocator.Persistent);
			m_weightedOffsetsDeSparcedVertices = new NativeArray<float3>(m_sparcedIndicesDeVertices.Length, Allocator.Persistent);
			sparcedOffsetsDeShapes.Dispose();
			sparcedIndicesDeShapes.Dispose();
			shapeKeyDeSparcedIndice.Dispose();
			startLargoIndexesDeShapeKeys_Sparced.Dispose();
			m_initiated = true;
		}

		private void OnDestroy()
		{
			m_lastUpdatePosesJob?.Complete();
			m_lastSkinningJob?.Complete();
			m_meshLocalToWorld.Dispose();
			m_updatedDeformMatrices.Dispose();
			m_MeshBoneToAllBones.Dispose();
			m_blendMatricesResult.Dispose();
			m_skinnedVertices.Dispose();
			m_shapeKeysWeights.Dispose();
			m_offSetsDeVertices.Dispose();
			m_offSetsDeVertices_CLEAN.Dispose();
			m_weightedOffsetsDeSparcedVertices.Dispose();
			m_shapedVertices.Dispose();
			m_sparcedOffsetsDeVertices.Dispose();
			m_sparcedIndicesDeVertices.Dispose();
			m_shapeKeyDeSparcedIndice.Dispose();
			m_shapeKeyNamesHashes.Dispose();
			m_changedShapesIndexes.Dispose();
			m_changedShapesWeights.Dispose();
			m_startLargoIndexesDeShapeKeys_Sparced.Dispose();
		}

		public JobHandle UpdatePoses(JobHandle dependsOn = default(JobHandle))
		{
			if (!m_initiated)
			{
				Debug.LogException(new InvalidOperationException(), this);
				return dependsOn;
			}
			m_lastUpdatePosesJob?.Complete();
			m_lastUpdatePosesJob = null;
			bool hacerModificaciones = !soloSiEsVisible || m_IWorkingMeshBasicWritable.isVisible;
			m_hacerModificaciones = hacerModificaciones;
			if (m_hacerModificaciones)
			{
				m_meshLocalToWorld.Value = m_IWorkingMeshBasicWritable.meshTransform.localToWorldMatrix;
				JobHandle jobHandle = m_IWorkingMeshBasicWritable.skeleton.SelectCurrentDeformMatrices(SkeletonContext.None, m_MeshBoneToAllBones.AsReadOnly(), ref m_updatedDeformMatrices, m_meshLocalToWorld.AsReadOnly(), dependsOn);
				if (usarShapeKeys)
				{
					JobHandle job = m_IWorkingMeshBasicWritable.allShapeKeys.UpdateShapesWeightsForThisFrame(ref m_shapeKeyNamesHashes, ref m_shapeKeysWeights, ref m_changedShapesIndexes, ref m_changedShapesWeights, dependsOn);
					m_lastUpdatePosesJob = JobHandle.CombineDependencies(jobHandle, job);
				}
				else
				{
					m_lastUpdatePosesJob = jobHandle;
				}
				return m_lastUpdatePosesJob.Value;
			}
			return dependsOn;
		}

		public JobHandle Skin(JobHandle dependsOn = default(JobHandle))
		{
			if (!m_initiated)
			{
				Debug.LogException(new InvalidOperationException(), this);
				return dependsOn;
			}
			m_lastUpdatePosesJob?.Complete();
			m_lastUpdatePosesJob = null;
			m_lastSkinningJob?.Complete();
			m_lastSkinningJob = null;
			if (!m_hacerModificaciones)
			{
				return dependsOn;
			}
			JobHandle dependsOn2 = dependsOn;
			dependsOn2 = SkinnerJobedHandler.ScheduleCalculeBlendMatrices(m_blendMatricesResult.Length.BatchCountASYNC(), m_IWorkingMeshBasicWritable.maxBoneWeightsPorVertex, ref m_updatedDeformMatrices, m_IWorkingMeshBasicWritable.boneWeights, ref m_blendMatricesResult, dependsOn2);
			JobHandle jobHandle = dependsOn;
			if (usarShapeKeys && (alwaysUpdateShapeKeys || m_changedShapesIndexes.Count > 0))
			{
				JobCalculeWeightedSparcedShapeOffsets sparcedOffsetsCalcule = new JobCalculeWeightedSparcedShapeOffsets
				{
					shapeKeysWeightsGlobal = 1f,
					m_startLargoIndexesDeShapeKeys_Sparced = m_startLargoIndexesDeShapeKeys_Sparced,
					changedIndexes = m_changedShapesIndexes.items,
					changedIndexesCount = m_changedShapesIndexes.count,
					changedWeights = m_changedShapesWeights.items,
					changedWeightsCount = m_changedShapesWeights.count,
					sparcedOffsetsDeVertices = m_sparcedOffsetsDeVertices,
					weightedOffsetsDeSparcedVertices = m_weightedOffsetsDeSparcedVertices
				};
				jobHandle = new JobCalculeWeightedSparcedShapeOffsetsAndJoin
				{
					sparcedOffsetsCalcule = sparcedOffsetsCalcule,
					cleanOffSets = m_offSetsDeVertices_CLEAN,
					sparcedIndicesDeVertices = m_sparcedIndicesDeVertices,
					offsets = m_offSetsDeVertices
				}.Schedule(jobHandle);
			}
			JobHandle dependsOn3 = JobHandle.CombineDependencies(dependsOn2, jobHandle);
			dependsOn3 = IJobParallelForExtensions.Schedule(new JobBlendVertices
			{
				vertices = m_IWorkingMeshBasicWritable.verticesOriginales,
				shapedOffSets = m_offSetsDeVertices,
				blendMatrices = m_blendMatricesResult,
				blendedVertices = m_skinnedVertices
			}, m_shapedVertices.Length, m_shapedVertices.Length.BatchCountASYNC(), dependsOn3);
			m_lastSkinningJob = dependsOn3;
			m_lastSkinningJob = m_IWorkingMeshBasicWritable.OverrideVertices(ref m_skinnedVertices, m_lastSkinningJob.Value);
			return m_lastSkinningJob.Value;
		}
	}
}
