using System;
using System.Collections;
using Assets.Scripts.MeshCalcules.AbstractLayer.Skinning;
using Assets.Scripts.MeshCalcules.AbstractLayer.Skinning.Jobs;
using Assets.Scripts.MeshCalcules.AbstractLayer.WorkingMeshCalcules.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.Skinning
{
	public class SkinnerNormalsMagnitudesJobedLite : MonoBehaviour, ISkinnerJobed
	{
		[Header("hace modificaciones en el mesh SOLO si es visible")]
		public bool soloSiEsVisible = true;

		[NonSerialized]
		private bool m_hacerModificaciones;

		private IWorkingNormalsMagnitudesWritable m_IWorkingMesh;

		private bool m_initiated;

		[Obsolete("", true)]
		private NativeArray<float4x4> m_deformBindPoses;

		[Obsolete("", true)]
		private NativeArray<BoneWeight8> m_deformBoneWeights;

		private JobHandle? m_lastUpdatePosesJob;

		private JobHandle? m_lastSkinningJob;

		[Obsolete("", true)]
		private NativeArray<float4x4> m_updatedDeformLocalToWorldMatrices;

		[Obsolete("", true)]
		private NativeArray<float4x4> m_boneMatrices;

		private NativeArray<float4x4> m_blendMatricesResult;

		private NativeArray<float3> m_skinnedNormals;

		private NativeArray<float> m_skinnedNormalsMagnitudes;

		private NativeArray<float> m_skinnedNormalsToOverride;

		private NativeArray<int> m_MeshBoneToAllBones;

		private NativeArray<float4x4> m_updatedDeformMatrices;

		private NativeReference<float4x4> m_meshLocalToWorld;

		public bool initiated => m_initiated;

		private IEnumerator Start()
		{
			m_IWorkingMesh = GetComponentInParent<IWorkingNormalsMagnitudesWritable>();
			if (!m_IWorkingMesh.isInitiated)
			{
				m_IWorkingMesh.Initiate();
				yield return null;
			}
			if (!m_IWorkingMesh.isInitiated)
			{
				throw new InvalidOperationException();
			}
			Matrix4x4[] bindposes = m_IWorkingMesh.originalMesh.bindposes;
			m_blendMatricesResult = new NativeArray<float4x4>(m_IWorkingMesh.originalMesh.vertexCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_skinnedNormals = new NativeArray<float3>(m_IWorkingMesh.originalMesh.vertexCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_skinnedNormalsMagnitudes = new NativeArray<float>(m_IWorkingMesh.originalMesh.vertexCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_skinnedNormalsToOverride = new NativeArray<float>(m_IWorkingMesh.originalMesh.vertexCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_updatedDeformMatrices = new NativeArray<float4x4>(bindposes.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_meshLocalToWorld = new NativeReference<float4x4>(Allocator.Persistent);
			m_MeshBoneToAllBones = m_IWorkingMesh.skeleton.MeshBoneToAllBonesGenerator(Allocator.Persistent, m_IWorkingMesh.meshSkeleton);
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
			m_skinnedNormals.Dispose();
			m_skinnedNormalsMagnitudes.Dispose();
			m_skinnedNormalsToOverride.Dispose();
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
			bool hacerModificaciones = !soloSiEsVisible || m_IWorkingMesh.isVisible;
			m_hacerModificaciones = hacerModificaciones;
			if (m_hacerModificaciones)
			{
				m_meshLocalToWorld.Value = m_IWorkingMesh.meshTransform.localToWorldMatrix;
				m_lastUpdatePosesJob = m_IWorkingMesh.skeleton.SelectCurrentDeformMatrices(SkeletonContext.None, m_MeshBoneToAllBones.AsReadOnly(), ref m_updatedDeformMatrices, m_meshLocalToWorld.AsReadOnly(), dependsOn);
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
			NativeArray<float3>.ReadOnly normalesOriginales = m_IWorkingMesh.normalesOriginales;
			dependsOn2 = SkinnerJobedHandler.ScheduleCalculeBlendMatrices(m_blendMatricesResult.Length.BatchCountSYNC(), m_IWorkingMesh.maxBoneWeightsPorVertex, ref m_updatedDeformMatrices, m_IWorkingMesh.boneWeights, ref m_blendMatricesResult, dependsOn2);
			JobHandle dependsOn3 = dependsOn2;
			dependsOn3 = IJobParallelForExtensions.Schedule(new JobBlendVector
			{
				vectores = normalesOriginales,
				blendMatrices = m_blendMatricesResult,
				blendedVectores = m_skinnedNormals
			}, m_skinnedNormals.Length, m_skinnedNormals.Length.BatchCountSYNC(), dependsOn3);
			dependsOn3 = IJobParallelForExtensions.Schedule(new JobObtenerNormalesMagnitud
			{
				magnitudesModGlobal = 1f,
				direcciones = m_skinnedNormals,
				magnitudes = m_skinnedNormalsMagnitudes
			}, m_IWorkingMesh.verticesOriginalesCount, m_IWorkingMesh.verticesOriginalesCount.BatchCountSYNC(), dependsOn3);
			dependsOn3 = IJobParallelForExtensions.Schedule(new JobCalcularNormalesMagnitud
			{
				magnitudesOriginales = m_IWorkingMesh.normalesMagnitudesOriginales,
				magnitudesCaculadas = m_skinnedNormalsMagnitudes,
				magnitudesResultado = m_skinnedNormalsToOverride
			}, m_IWorkingMesh.verticesOriginalesCount, m_IWorkingMesh.verticesOriginalesCount.BatchCountSYNC(), dependsOn3);
			m_lastSkinningJob = dependsOn3;
			m_lastSkinningJob = m_IWorkingMesh.OverrideNormalsMagnitudes(ref m_skinnedNormalsToOverride, m_lastSkinningJob.Value);
			return m_lastSkinningJob.Value;
		}
	}
}
