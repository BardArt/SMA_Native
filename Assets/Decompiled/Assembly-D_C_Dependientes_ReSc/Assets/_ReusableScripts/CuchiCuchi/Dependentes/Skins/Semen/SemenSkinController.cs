using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Assets.Scripts.MeshCalcules;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Semens;
using Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts;
using Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts.Updaters;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen;
using Assets._ReusableScripts.CuchiCuchi.Chars;
using Assets._ReusableScripts.CuchiCuchi.Particulas;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using Assets._ReusableScripts.Globales.Updater;
using Kalagaan;
using TValleCustomClases;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Skins.Semen
{
	public sealed class SemenSkinController : AplicableBehaviour, ISemenSkinController
	{
		public enum PedidoEstado
		{
			libre,
			calculandoBones,
			calculandoVertices,
			updatingMesh
		}

		[Serializable]
		public class PedidoDeBones
		{
			public List<SemenChainPar> toDoParticles = new List<SemenChainPar>();

			[NonSerialized]
			private UsersData m_UsersData;

			[NonSerialized]
			private UsersBonesDataResult m_usersBonesResultData;

			private JobHandle? m_JobCalculeParticleBonesTransformsJobHandle;

			public int Count => toDoParticles.Count;

			public UsersData usersData => m_UsersData;

			public UsersBonesDataResult usersBonesResultData => m_usersBonesResultData;

			public void LoadData(SemenSkinController controller, IEnumerable<SemenChainPar> enCola)
			{
				if (toDoParticles.Count != 0)
				{
					throw new InvalidOperationException();
				}
				toDoParticles.AddRange(enCola);
				if (toDoParticles.Count == 0)
				{
					throw new InvalidOperationException();
				}
				m_UsersData = new UsersData();
				m_UsersData.Init(controller, toDoParticles);
				m_usersBonesResultData = new UsersBonesDataResult();
				m_usersBonesResultData.Init(toDoParticles.Count);
			}

			public void Schedule(SemenSkinController controller, JobHandle dependsOn = default(JobHandle))
			{
				m_JobCalculeParticleBonesTransformsJobHandle = IJobParallelForExtensions.Schedule(new JobCalculeParticleBonesTransforms
				{
					characterScale = controller.m_SkinData.characterScale,
					skinVertices = controller.m_SkinData.skinVertices,
					skinNormals = controller.m_SkinData.skinNormals,
					skinTangents = controller.m_SkinData.skinTangents,
					headBarycentricCoordinates = m_UsersData.headBarycentricCoordinates.AsReadOnly(),
					tailBarycentricCoordinates = m_UsersData.tailBarycentricCoordinates,
					headTriangleVertexIndexs = m_UsersData.headTriangleVertexIndexs.AsReadOnly(),
					tailTriangleVertexIndexs = m_UsersData.tailTriangleVertexIndexs,
					distacesToBreak = m_UsersData.distacesToBreak.AsReadOnly(),
					headDeltaRotations = m_UsersData.headDeltaRotations.AsReadOnly(),
					tailDeltaRotations = m_UsersData.tailDeltaRotations.AsReadOnly(),
					headDeltaPositions = m_UsersData.headDeltaPositions.AsReadOnly(),
					tailDeltaPositions = m_UsersData.tailDeltaPositions.AsReadOnly(),
					headWTrianglePerimeters = m_UsersData.headWTrianglePerimeters.AsReadOnly(),
					tailWTrianglePerimeters = m_UsersData.tailWTrianglePerimeters.AsReadOnly(),
					skeletonSkinnedLocalScales = m_UsersData.skeletonSkinnedLocalScales.AsReadOnly(),
					bone1SkinnedLocalScales = m_UsersData.bone1SkinnedLocalScales.AsReadOnly(),
					bone2SkinnedLocalScales = m_UsersData.bone2SkinnedLocalScales.AsReadOnly(),
					stretchedBoneSkinnedLocalScales = m_UsersData.stretchedBoneSkinnedLocalScales.AsReadOnly(),
					stretchedBoneSkinnedLocalFromHeadRotation = m_UsersData.stretchedBoneSkinnedLocalFromHeadRotation.AsReadOnly(),
					skeletonLocalPositions = m_usersBonesResultData.skeletonLocalPositions,
					skeletonLocalRotations = m_usersBonesResultData.skeletonLocalRotations,
					skeletonLocalScales = m_usersBonesResultData.skeletonLocalScales,
					headLocalPositions = m_usersBonesResultData.headLocalPositions,
					headLocalRotations = m_usersBonesResultData.headLocalRotations,
					headLocalScales = m_usersBonesResultData.headLocalScales,
					stretchedLocalPositions = m_usersBonesResultData.stretchedLocalPositions,
					stretchedLocalRotations = m_usersBonesResultData.stretchedLocalRotations,
					stretchedLocalScales = m_usersBonesResultData.stretchedLocalScales,
					tailLocalPositions = m_usersBonesResultData.tailLocalPositions,
					tailLocalRotations = m_usersBonesResultData.tailLocalRotations,
					tailLocalScales = m_usersBonesResultData.tailLocalScales
				}, toDoParticles.Count, toDoParticles.Count.BatchCountASYNC(), dependsOn);
			}

			public void Complete()
			{
				m_JobCalculeParticleBonesTransformsJobHandle?.Complete();
				m_JobCalculeParticleBonesTransformsJobHandle = null;
			}

			public void DestroyParticles()
			{
				for (int i = 0; i < toDoParticles.Count; i++)
				{
					toDoParticles[i].OnConvertedToSkin();
				}
				toDoParticles.Clear();
				toDoParticles = null;
			}

			public void Dispose()
			{
				Complete();
				if (toDoParticles != null && toDoParticles.Count != 0)
				{
					Debug.LogError("Before Disposing make sure to destroy used particles");
				}
				toDoParticles = null;
				m_UsersData?.Dispose();
				m_usersBonesResultData?.Dispose();
				m_UsersData = null;
				m_usersBonesResultData = null;
			}
		}

		[Serializable]
		public class PedidoDeVertices
		{
			[NonSerialized]
			public ParticlesMeshData particlesMeshData;

			[NonSerialized]
			public ParticlesMeshDataResult particlesMeshDataResult;

			private JobHandle? m_jobCalculeSemenSkinVertexSkinningHandle;

			private JobHandle? m_jobCalculeSemenSkinVertexAttributesHandle;

			private JobHandle? m_jobCalculeSemenSkinVertexShapingHandle;

			public void LoadData(SemenSkinController controller, SkinData skinData, PedidoDeBones pedidoDeBones)
			{
				particlesMeshData = new ParticlesMeshData();
				particlesMeshData.Init(workingSemenParticle.vertexCount, pedidoDeBones.Count, workingSemenParticle.triangleCount);
				for (int i = 0; i < pedidoDeBones.Count; i++)
				{
					workingSemenParticle.skeleton.SetPositionAndRotation(pedidoDeBones.usersBonesResultData.skeletonLocalPositions[i], pedidoDeBones.usersBonesResultData.skeletonLocalRotations[i]);
					workingSemenParticle.skeleton.localScale = pedidoDeBones.usersBonesResultData.skeletonLocalScales[i];
					workingSemenParticle.bone1.SetPositionAndRotation(pedidoDeBones.usersBonesResultData.headLocalPositions[i], pedidoDeBones.usersBonesResultData.headLocalRotations[i]);
					workingSemenParticle.bone1.localScale = pedidoDeBones.usersBonesResultData.headLocalScales[i];
					workingSemenParticle.stretchedBone.SetPositionAndRotation(pedidoDeBones.usersBonesResultData.stretchedLocalPositions[i], pedidoDeBones.usersBonesResultData.stretchedLocalRotations[i]);
					workingSemenParticle.stretchedBone.localScale = pedidoDeBones.usersBonesResultData.stretchedLocalScales[i];
					workingSemenParticle.bone2.SetPositionAndRotation(pedidoDeBones.usersBonesResultData.tailLocalPositions[i], pedidoDeBones.usersBonesResultData.tailLocalRotations[i]);
					workingSemenParticle.bone2.localScale = pedidoDeBones.usersBonesResultData.tailLocalScales[i];
					workingSemenParticle.Bake();
					particlesMeshData.AddParticleData(controller, i, workingSemenParticle.vertexCount, workingSemenParticle.triangleCount, workingSemenParticle.vertices, workingSemenParticle.normals, workingSemenParticle.tangents, workingSemenParticle.uvs);
				}
				particlesMeshDataResult = new ParticlesMeshDataResult();
				particlesMeshDataResult.Init(pedidoDeBones.Count, workingSemenParticle.vertexCount, workingSemenParticle.triangleCount, skinData.shapeCount);
			}

			public void Schedule(SemenSkinController controller, JobHandle dependsOn = default(JobHandle))
			{
				m_jobCalculeSemenSkinVertexSkinningHandle = new JobCalculeSemenSkinVertexSkinning
				{
					vertexCountPerParticle = particlesMeshData.vertexCountsOfEachParticle.AsReadOnly(),
					headTriangleVertexIndexs = controller.m_pedidoDeBones.usersData.headTriangleVertexIndexs.AsReadOnly(),
					tailTriangleVertexIndexs = controller.m_pedidoDeBones.usersData.tailTriangleVertexIndexs.AsReadOnly(),
					headBarycentricCoordinates = controller.m_pedidoDeBones.usersData.headBarycentricCoordinates.AsReadOnly(),
					tailBarycentricCoordinates = controller.m_pedidoDeBones.usersData.tailBarycentricCoordinates.AsReadOnly(),
					headToTailWeightsPerParticleVertex = workingSemenParticle.headToTailWeights.AsReadOnly(),
					allBoneWeightsPerVertIndexSkin = controller.m_SkinData.allBoneWeightsPerVertIndex,
					allBoneWeightsSemen = particlesMeshDataResult.allBoneWeights,
					bonesPerVertexSemen = particlesMeshDataResult.bonesPerVertex
				}.Schedule(dependsOn);
				m_jobCalculeSemenSkinVertexAttributesHandle = new JobCalculeSemenSkinVertexAttributes
				{
					vertexCountPerParticle = particlesMeshData.vertexCountsOfEachParticle.AsReadOnly(),
					triangleCountPerParticle = particlesMeshData.tiranglesCountsOfEachParticle.AsReadOnly(),
					headTriangleVertexIndexs = controller.m_pedidoDeBones.usersData.headTriangleVertexIndexs.AsReadOnly(),
					tailTriangleVertexIndexs = controller.m_pedidoDeBones.usersData.tailTriangleVertexIndexs.AsReadOnly(),
					headBarycentricCoordinates = controller.m_pedidoDeBones.usersData.headBarycentricCoordinates.AsReadOnly(),
					tailBarycentricCoordinates = controller.m_pedidoDeBones.usersData.tailBarycentricCoordinates.AsReadOnly(),
					headToTailWeightsPerParticleVertex = workingSemenParticle.headToTailWeights.AsReadOnly(),
					particleTriangles = workingSemenParticle.triangles.AsReadOnly(),
					skinColors = controller.m_SkinData.skinColors,
					skinVertices = controller.m_SkinData.skinVertices,
					semenVertexColors = particlesMeshDataResult.vertexColors,
					semenTriangles = particlesMeshDataResult.triangles
				}.Schedule(dependsOn);
				m_jobCalculeSemenSkinVertexShapingHandle = new JobCalculeSemenSkinVertexShaping
				{
					vertexCountPerParticle = particlesMeshData.vertexCountsOfEachParticle.AsReadOnly(),
					headTriangleVertexIndexs = controller.m_pedidoDeBones.usersData.headTriangleVertexIndexs.AsReadOnly(),
					tailTriangleVertexIndexs = controller.m_pedidoDeBones.usersData.tailTriangleVertexIndexs.AsReadOnly(),
					headBarycentricCoordinates = controller.m_pedidoDeBones.usersData.headBarycentricCoordinates.AsReadOnly(),
					tailBarycentricCoordinates = controller.m_pedidoDeBones.usersData.tailBarycentricCoordinates.AsReadOnly(),
					headToTailWeightsPerParticleVertex = workingSemenParticle.headToTailWeights.AsReadOnly(),
					shapeCountOfSkin = controller.m_SkinData.shapeCountNativeReference,
					allShapeDataPerVertIndexSkin = controller.m_SkinData.allShapeDataPerVertIndex,
					vertexCountSemen = controller.m_pedidoDeVertices.particlesMeshData.totalVertexCountNativeReference,
					sparcedDeltaPositionsOfSemen = controller.m_pedidoDeVertices.particlesMeshDataResult.sparcedDeltaPositions
				}.Schedule(dependsOn);
			}

			public void Complete()
			{
				m_jobCalculeSemenSkinVertexSkinningHandle?.Complete();
				m_jobCalculeSemenSkinVertexSkinningHandle = null;
				m_jobCalculeSemenSkinVertexAttributesHandle?.Complete();
				m_jobCalculeSemenSkinVertexAttributesHandle = null;
				m_jobCalculeSemenSkinVertexShapingHandle?.Complete();
				m_jobCalculeSemenSkinVertexShapingHandle = null;
			}

			public void Dispose()
			{
				Complete();
				particlesMeshData?.Dispose();
				particlesMeshDataResult?.Dispose();
			}
		}

		[Serializable]
		public class PedidoDeUpdateVerticesData
		{
			public SemenSkin semenSkin;

			private SemenSkin.PerVertexData m_perVertexData;

			private SemenSkin.PerTriangleData m_perTriangleData;

			private SemenSkin.PerBoneWeightsData m_perBoneWeightsData;

			private SemenSkin.PerSparcedShapeDeltasData m_perSparcedShapeDeltasData;

			private JobHandle? m_jobAddPerSparcedShapeDeltasDataHandle;

			private JobHandle? m_jobAddPerBoneWeightDataHandle;

			private JobHandle? m_jobAddPerTriangleDataHandle;

			private JobHandle? m_jobAddPerVertexDataHandle;

			public void Init(SemenSkin semenSkin)
			{
				if (semenSkin.consolidado)
				{
					throw new InvalidOperationException();
				}
				this.semenSkin = semenSkin;
			}

			public void Schedule(SemenSkinController controller, JobHandle dependsOn = default(JobHandle))
			{
				int num = semenSkin.currentVertexCount + controller.m_pedidoDeVertices.particlesMeshData.totalVertexCount;
				m_perVertexData = new SemenSkin.PerVertexData();
				m_perVertexData.Init(num);
				m_perTriangleData = new SemenSkin.PerTriangleData();
				m_perTriangleData.Init(((semenSkin.currentPerTriangleData != null) ? semenSkin.currentPerTriangleData.dataLength : 0) + controller.m_pedidoDeVertices.particlesMeshDataResult.triangles.Length);
				m_perBoneWeightsData = new SemenSkin.PerBoneWeightsData();
				m_perBoneWeightsData.Init(((semenSkin.currentPerBoneWeightsData != null) ? semenSkin.currentPerBoneWeightsData.dataLength : 0) + controller.m_pedidoDeVertices.particlesMeshDataResult.allBoneWeights.Length);
				m_perSparcedShapeDeltasData = new SemenSkin.PerSparcedShapeDeltasData();
				m_perSparcedShapeDeltasData.Init(controller.m_SkinData.shapeCount * num);
				m_jobAddPerSparcedShapeDeltasDataHandle = IJobParallelForExtensions.Schedule(new JobAddPerSparcedShapeDeltasData
				{
					vectexCountExisting = ((semenSkin.currentPerVertexData == null) ? SemenSkin.PerVertexData.empty.dataLengthNativeReference : semenSkin.currentPerVertexData.dataLengthNativeReference),
					sparcedDeltaPositionsExisting = ((semenSkin.currentPerSparcedShapeDeltasData == null) ? SemenSkin.PerSparcedShapeDeltasData.empty.sparcedDeltaPositions : semenSkin.currentPerSparcedShapeDeltasData.sparcedDeltaPositions),
					vectexCountToAdd = controller.m_pedidoDeVertices.particlesMeshData.totalVertexCountNativeReference,
					sparcedDeltaPositionsToAdd = controller.m_pedidoDeVertices.particlesMeshDataResult.sparcedDeltaPositions.AsReadOnly(),
					vectexCount = m_perVertexData.dataLengthNativeReference,
					sparcedDeltaPositions = m_perSparcedShapeDeltasData.sparcedDeltaPositions
				}, controller.m_SkinData.shapeCount, controller.m_SkinData.shapeCount.BatchCountASYNC(), dependsOn);
				m_jobAddPerBoneWeightDataHandle = new JobAddPerBoneWeightData
				{
					allBoneWeightsExisting = ((semenSkin.currentPerBoneWeightsData == null) ? SemenSkin.PerBoneWeightsData.empty.allBoneWeights : semenSkin.currentPerBoneWeightsData.allBoneWeights),
					allBoneWeightsToAdd = controller.m_pedidoDeVertices.particlesMeshDataResult.allBoneWeights.AsReadOnly(),
					allBoneWeights = m_perBoneWeightsData.allBoneWeights
				}.Schedule(dependsOn);
				m_jobAddPerTriangleDataHandle = new JobAddPerTriangleData
				{
					vectexCountExisting = ((semenSkin.currentPerVertexData == null) ? SemenSkin.PerVertexData.empty.dataLengthNativeReference : semenSkin.currentPerVertexData.dataLengthNativeReference),
					trianglesExisting = ((semenSkin.currentPerTriangleData == null) ? SemenSkin.PerTriangleData.empty.triangles : semenSkin.currentPerTriangleData.triangles),
					trianglesToAdd = controller.m_pedidoDeVertices.particlesMeshDataResult.triangles.AsReadOnly(),
					triangles = m_perTriangleData.triangles
				}.Schedule(dependsOn);
				m_jobAddPerVertexDataHandle = new JobAddPerVertexData
				{
					existingCount = ((semenSkin.currentPerVertexData == null) ? SemenSkin.PerVertexData.empty.dataLengthNativeReference : semenSkin.currentPerVertexData.dataLengthNativeReference),
					verticesExisting = ((semenSkin.currentPerVertexData == null) ? SemenSkin.PerVertexData.empty.vertices : semenSkin.currentPerVertexData.vertices),
					normalsExisting = ((semenSkin.currentPerVertexData == null) ? SemenSkin.PerVertexData.empty.normals : semenSkin.currentPerVertexData.normals),
					tangentsExisting = ((semenSkin.currentPerVertexData == null) ? SemenSkin.PerVertexData.empty.tangents : semenSkin.currentPerVertexData.tangents),
					vertexColorsExisting = ((semenSkin.currentPerVertexData == null) ? SemenSkin.PerVertexData.empty.vertexColors : semenSkin.currentPerVertexData.vertexColors),
					UVsExisting = ((semenSkin.currentPerVertexData == null) ? SemenSkin.PerVertexData.empty.UVs : semenSkin.currentPerVertexData.UVs),
					bonesPerVertexExisting = ((semenSkin.currentPerVertexData == null) ? SemenSkin.PerVertexData.empty.bonesPerVertex : semenSkin.currentPerVertexData.bonesPerVertex),
					toAddCount = controller.m_pedidoDeVertices.particlesMeshData.totalVertexCountNativeReference,
					verticesToAdd = controller.m_pedidoDeVertices.particlesMeshData.vertices.AsReadOnly(),
					normalsToAdd = controller.m_pedidoDeVertices.particlesMeshData.normals.AsReadOnly(),
					tangentsToAdd = controller.m_pedidoDeVertices.particlesMeshData.tangents.AsReadOnly(),
					vertexColorsToAdd = controller.m_pedidoDeVertices.particlesMeshDataResult.vertexColors.AsReadOnly(),
					UVsToAdd = controller.m_pedidoDeVertices.particlesMeshData.UVs.AsReadOnly(),
					bonesPerVertexToAdd = controller.m_pedidoDeVertices.particlesMeshDataResult.bonesPerVertex.AsReadOnly(),
					vertices = m_perVertexData.vertices,
					normals = m_perVertexData.normals,
					tangents = m_perVertexData.tangents,
					vertexColors = m_perVertexData.vertexColors,
					UVs = m_perVertexData.UVs,
					bonesPerVertex = m_perVertexData.bonesPerVertex
				}.Schedule(dependsOn);
			}

			public void CompleteAndUpdateMesh(SemenSkinController controller, IReadOnlyList<SemenChainPar> particles)
			{
				Complete();
				semenSkin.Rebuild(controller, particles, m_perVertexData, m_perTriangleData, m_perBoneWeightsData, m_perSparcedShapeDeltasData);
				m_perVertexData = null;
				m_perTriangleData = null;
				m_perBoneWeightsData = null;
				m_perSparcedShapeDeltasData = null;
			}

			public void Complete()
			{
				m_jobAddPerSparcedShapeDeltasDataHandle?.Complete();
				m_jobAddPerBoneWeightDataHandle?.Complete();
				m_jobAddPerTriangleDataHandle?.Complete();
				m_jobAddPerVertexDataHandle?.Complete();
				m_jobAddPerSparcedShapeDeltasDataHandle = null;
				m_jobAddPerBoneWeightDataHandle = null;
				m_jobAddPerTriangleDataHandle = null;
				m_jobAddPerVertexDataHandle = null;
			}

			public void Dispose()
			{
				Complete();
				m_perVertexData?.Dispose();
				m_perTriangleData?.Dispose();
				m_perBoneWeightsData?.Dispose();
				m_perSparcedShapeDeltasData?.Dispose();
				m_perVertexData = null;
				m_perTriangleData = null;
				m_perBoneWeightsData = null;
				m_perSparcedShapeDeltasData = null;
			}
		}

		public class SkinData
		{
			private Transform[] m_bones;

			private bool m_init;

			public NativeReference<float> characterScale;

			public NativeReference<int> shapeCountNativeReference;

			private SemenSkinController m_controller;

			public bool initiated => m_init;

			public Transform[] bones => m_bones;

			public int shapeCount => m_controller.m_IMeshBlendShapesDataGetter.shapeCount;

			public NativeArray<float3>.ReadOnly skinVertices => m_controller.m_IMeshOriginalDataGetter.verticesOriginales;

			public NativeArray<float3>.ReadOnly skinNormals => m_controller.m_IMeshOriginalDataGetter.normalesOriginales;

			public NativeArray<float4>.ReadOnly skinTangents => m_controller.m_IMeshOriginalDataGetter.tangentesOriginales;

			public NativeArray<Color>.ReadOnly skinColors => m_controller.m_IMeshOriginalDataGetter.colores;

			public NativeParallelMultiHashMap<int, BoneWeight1>.ReadOnly allBoneWeightsPerVertIndex => m_controller.m_IMeshBoneWeightsDataGetter.allBoneWeightsPerVertIndex.AsReadOnly();

			public NativeParallelMultiHashMap<int, ShapeVertexData>.ReadOnly allShapeDataPerVertIndex => m_controller.m_IMeshBlendShapesDataGetter.allShapeDataPerVertIndex.AsReadOnly();

			public void Init(SemenSkinController controller)
			{
				if (m_init)
				{
					throw new InvalidOperationException();
				}
				m_controller = controller;
				characterScale = new NativeReference<float>(Allocator.Persistent);
				shapeCountNativeReference = new NativeReference<int>(shapeCount, Allocator.Persistent);
				characterScale.Value = m_controller.m_Skin.owner.character.escala;
				m_bones = m_controller.m_Skin.skinnedMeshRenderer.bones;
				m_init = true;
			}

			public void Update()
			{
				characterScale.Value = m_controller.m_Skin.owner.character.escala;
			}

			public void Dispose()
			{
				if (m_init)
				{
					characterScale.Dispose();
					shapeCountNativeReference.Dispose();
				}
			}
		}

		public class UsersData
		{
			private bool m_init;

			public NativeArray<float3> headBarycentricCoordinates;

			public NativeArray<float3> tailBarycentricCoordinates;

			public NativeArray<int3> headTriangleVertexIndexs;

			public NativeArray<int3> tailTriangleVertexIndexs;

			public NativeArray<quaternion> headDeltaRotations;

			public NativeArray<quaternion> tailDeltaRotations;

			public NativeArray<float3> headDeltaPositions;

			public NativeArray<float3> tailDeltaPositions;

			public NativeArray<float> headWTrianglePerimeters;

			public NativeArray<float> tailWTrianglePerimeters;

			public NativeArray<float> distacesToBreak;

			public NativeArray<float3> skeletonSkinnedLocalScales;

			public NativeArray<float3> bone1SkinnedLocalScales;

			public NativeArray<float3> bone2SkinnedLocalScales;

			public NativeArray<float3> stretchedBoneSkinnedLocalScales;

			public NativeArray<quaternion> stretchedBoneSkinnedLocalFromHeadRotation;

			public bool initiated => m_init;

			public void Init(SemenSkinController controller, IReadOnlyList<SemenChainPar> particles)
			{
				if (m_init || !controller.m_SkinData.initiated)
				{
					throw new InvalidOperationException();
				}
				int count = particles.Count;
				headBarycentricCoordinates = new NativeArray<float3>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				tailBarycentricCoordinates = new NativeArray<float3>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				headTriangleVertexIndexs = new NativeArray<int3>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				tailTriangleVertexIndexs = new NativeArray<int3>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				headDeltaRotations = new NativeArray<quaternion>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				tailDeltaRotations = new NativeArray<quaternion>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				headDeltaPositions = new NativeArray<float3>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				tailDeltaPositions = new NativeArray<float3>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				headWTrianglePerimeters = new NativeArray<float>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				tailWTrianglePerimeters = new NativeArray<float>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				distacesToBreak = new NativeArray<float>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				skeletonSkinnedLocalScales = new NativeArray<float3>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				bone1SkinnedLocalScales = new NativeArray<float3>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				bone2SkinnedLocalScales = new NativeArray<float3>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				stretchedBoneSkinnedLocalScales = new NativeArray<float3>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				stretchedBoneSkinnedLocalFromHeadRotation = new NativeArray<quaternion>(count, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				for (int i = 0; i < particles.Count; i++)
				{
					SemenChainPar semenChainPar = particles[i];
					if (!semenChainPar.nextData.existio || !semenChainPar.nextData.hitData.usable)
					{
						InitIndex(i, ref semenChainPar.selfData, ref semenChainPar.selfData.semenData);
					}
					else
					{
						InitIndex(i, ref semenChainPar.selfData, ref semenChainPar.nextData);
					}
				}
				m_init = true;
			}

			private void InitIndex(int i, ref SemenSelfPointToSemenSkinData self_Data, ref SemenPointToSemenSkinData next_Data)
			{
				headBarycentricCoordinates[i] = self_Data.semenData.hitData.barycentricCoordinate;
				tailBarycentricCoordinates[i] = next_Data.hitData.barycentricCoordinate;
				headTriangleVertexIndexs[i] = new int3(self_Data.semenData.hitData.hitBakedTriangleData.vertexIndex0, self_Data.semenData.hitData.hitBakedTriangleData.vertexIndex1, self_Data.semenData.hitData.hitBakedTriangleData.vertexIndex2);
				tailTriangleVertexIndexs[i] = new int3(next_Data.hitData.hitBakedTriangleData.vertexIndex0, next_Data.hitData.hitBakedTriangleData.vertexIndex1, next_Data.hitData.hitBakedTriangleData.vertexIndex2);
				headDeltaRotations[i] = self_Data.semenData.deltaRotation;
				headDeltaPositions[i] = self_Data.semenData.deltaPosition;
				headWTrianglePerimeters[i] = self_Data.semenData.hitData.wTrianglePerimeter;
				tailDeltaRotations[i] = next_Data.deltaRotation;
				tailDeltaPositions[i] = next_Data.deltaPosition;
				tailWTrianglePerimeters[i] = next_Data.hitData.wTrianglePerimeter;
				distacesToBreak[i] = self_Data.localDistanceToBreak;
				skeletonSkinnedLocalScales[i] = self_Data.skeletonLocalScales;
				bone1SkinnedLocalScales[i] = self_Data.bone1LocalScales;
				bone2SkinnedLocalScales[i] = self_Data.bone2LocalScales;
				stretchedBoneSkinnedLocalScales[i] = self_Data.StretchedBoneLocalScales;
				stretchedBoneSkinnedLocalFromHeadRotation[i] = self_Data.stretchedBoneLocalRotation;
			}

			public void Dispose()
			{
				if (m_init)
				{
					headBarycentricCoordinates.Dispose();
					headDeltaRotations.Dispose();
					headDeltaPositions.Dispose();
					headWTrianglePerimeters.Dispose();
					tailBarycentricCoordinates.Dispose();
					tailDeltaRotations.Dispose();
					tailDeltaPositions.Dispose();
					tailWTrianglePerimeters.Dispose();
					headTriangleVertexIndexs.Dispose();
					tailTriangleVertexIndexs.Dispose();
					distacesToBreak.Dispose();
					skeletonSkinnedLocalScales.Dispose();
					bone1SkinnedLocalScales.Dispose();
					bone2SkinnedLocalScales.Dispose();
					stretchedBoneSkinnedLocalScales.Dispose();
					stretchedBoneSkinnedLocalFromHeadRotation.Dispose();
				}
			}
		}

		public class UsersBonesDataResult
		{
			private bool m_init;

			public NativeArray<float3> skeletonLocalPositions;

			public NativeArray<quaternion> skeletonLocalRotations;

			public NativeArray<float3> skeletonLocalScales;

			public NativeArray<float3> headLocalPositions;

			public NativeArray<quaternion> headLocalRotations;

			public NativeArray<float3> headLocalScales;

			public NativeArray<float3> stretchedLocalPositions;

			public NativeArray<quaternion> stretchedLocalRotations;

			public NativeArray<float3> stretchedLocalScales;

			public NativeArray<float3> tailLocalPositions;

			public NativeArray<quaternion> tailLocalRotations;

			public NativeArray<float3> tailLocalScales;

			public bool initiated => m_init;

			public void Init(int cantidadDeUsuarios)
			{
				if (m_init)
				{
					throw new InvalidOperationException();
				}
				skeletonLocalPositions = new NativeArray<float3>(cantidadDeUsuarios, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				skeletonLocalRotations = new NativeArray<quaternion>(cantidadDeUsuarios, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				skeletonLocalScales = new NativeArray<float3>(cantidadDeUsuarios, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				headLocalPositions = new NativeArray<float3>(cantidadDeUsuarios, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				headLocalRotations = new NativeArray<quaternion>(cantidadDeUsuarios, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				headLocalScales = new NativeArray<float3>(cantidadDeUsuarios, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				stretchedLocalPositions = new NativeArray<float3>(cantidadDeUsuarios, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				stretchedLocalRotations = new NativeArray<quaternion>(cantidadDeUsuarios, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				stretchedLocalScales = new NativeArray<float3>(cantidadDeUsuarios, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				tailLocalPositions = new NativeArray<float3>(cantidadDeUsuarios, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				tailLocalRotations = new NativeArray<quaternion>(cantidadDeUsuarios, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				tailLocalScales = new NativeArray<float3>(cantidadDeUsuarios, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				m_init = true;
			}

			public void Dispose()
			{
				if (m_init)
				{
					headLocalPositions.Dispose();
					headLocalRotations.Dispose();
					headLocalScales.Dispose();
					tailLocalPositions.Dispose();
					tailLocalRotations.Dispose();
					tailLocalScales.Dispose();
					skeletonLocalPositions.Dispose();
					skeletonLocalRotations.Dispose();
					skeletonLocalScales.Dispose();
					stretchedLocalPositions.Dispose();
					stretchedLocalRotations.Dispose();
					stretchedLocalScales.Dispose();
				}
			}
		}

		public class ParticlesMeshData
		{
			private bool m_init;

			private int m_totalVertexCount;

			public NativeArray<float3> vertices;

			public NativeArray<float3> normals;

			public NativeArray<float4> tangents;

			public NativeArray<float2> UVs;

			public NativeArray<int> vertexCountsOfEachParticle;

			public NativeArray<int> tiranglesCountsOfEachParticle;

			public NativeReference<int> totalVertexCountNativeReference;

			private static ProfilerMarker CombiningData = new ProfilerMarker("SemenSkinController.ParticlesMeshData.AddParticleData");

			public bool initiated => m_init;

			public int totalVertexCount => m_totalVertexCount;

			public void Init(int verticesPorCadaParticula, int cantidadDeParticulas, int triangulosPorParticula)
			{
				if (m_init)
				{
					throw new InvalidOperationException();
				}
				m_totalVertexCount = verticesPorCadaParticula * cantidadDeParticulas;
				totalVertexCountNativeReference = new NativeReference<int>(m_totalVertexCount, Allocator.TempJob);
				vertices = new NativeArray<float3>(m_totalVertexCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				normals = new NativeArray<float3>(m_totalVertexCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				tangents = new NativeArray<float4>(m_totalVertexCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UVs = new NativeArray<float2>(m_totalVertexCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				tiranglesCountsOfEachParticle = new NativeArray<int>(cantidadDeParticulas, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				vertexCountsOfEachParticle = new NativeArray<int>(cantidadDeParticulas, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				m_init = true;
			}

			public void AddParticleData(SemenSkinController controller, int particleIndex, int verticesPorCadaParticula, int triangulosPorParticula, NativeArray<float3> particleVertices, NativeArray<float3> particleNormals, NativeArray<float4> particleTangents, NativeArray<float2> particleUVs)
			{
				int dstIndex = particleIndex * verticesPorCadaParticula;
				NativeArray<float3>.Copy(particleVertices, 0, vertices, dstIndex, verticesPorCadaParticula);
				NativeArray<float3>.Copy(particleNormals, 0, normals, dstIndex, verticesPorCadaParticula);
				NativeArray<float4>.Copy(particleTangents, 0, tangents, dstIndex, verticesPorCadaParticula);
				NativeArray<float2>.Copy(particleUVs, 0, UVs, dstIndex, verticesPorCadaParticula);
				tiranglesCountsOfEachParticle[particleIndex] = triangulosPorParticula;
				vertexCountsOfEachParticle[particleIndex] = verticesPorCadaParticula;
			}

			public void Dispose()
			{
				if (m_init)
				{
					vertices.Dispose();
					normals.Dispose();
					tangents.Dispose();
					UVs.Dispose();
					vertexCountsOfEachParticle.Dispose();
					tiranglesCountsOfEachParticle.Dispose();
					totalVertexCountNativeReference.Dispose();
				}
			}
		}

		public class ParticlesMeshDataResult
		{
			private bool m_init;

			public NativeArray<Color> vertexColors;

			public NativeArray<int> triangles;

			public NativeList<BoneWeight1> allBoneWeights;

			public NativeArray<byte> bonesPerVertex;

			public NativeArray<float3> sparcedDeltaPositions;

			public bool initiated => m_init;

			public void Init(int particlesCount, int particleVertexCount, int particleTriangleCount, int skinShapesCount)
			{
				if (m_init)
				{
					throw new InvalidOperationException();
				}
				int num = particlesCount * particleVertexCount;
				allBoneWeights = new NativeList<BoneWeight1>(Allocator.TempJob);
				bonesPerVertex = new NativeArray<byte>(num, Allocator.TempJob);
				vertexColors = new NativeArray<Color>(num, Allocator.TempJob);
				triangles = new NativeArray<int>(particleTriangleCount * particlesCount, Allocator.TempJob);
				sparcedDeltaPositions = new NativeArray<float3>(num * skinShapesCount, Allocator.TempJob);
				m_init = true;
			}

			public void Dispose()
			{
				if (m_init)
				{
					vertexColors.Dispose();
					allBoneWeights.Dispose();
					bonesPerVertex.Dispose();
					triangles.Dispose();
					sparcedDeltaPositions.Dispose();
				}
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast)]
		public struct JobAddPerSparcedShapeDeltasData : IJobParallelFor
		{
			[ReadOnly]
			public NativeReference<int> vectexCountExisting;

			[NativeDisableParallelForRestriction]
			[ReadOnly]
			public NativeArray<float3> sparcedDeltaPositionsExisting;

			[ReadOnly]
			public NativeReference<int> vectexCountToAdd;

			[NativeDisableParallelForRestriction]
			[ReadOnly]
			public NativeArray<float3>.ReadOnly sparcedDeltaPositionsToAdd;

			[ReadOnly]
			public NativeReference<int> vectexCount;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3> sparcedDeltaPositions;

			public void Execute(int ShapeIndex)
			{
				int value = vectexCount.Value;
				int value2 = vectexCountExisting.Value;
				int value3 = vectexCountToAdd.Value;
				int num = ShapeIndex * value2;
				int num2 = ShapeIndex * value3;
				int num3 = ShapeIndex * value;
				for (int i = 0; i < value2; i++)
				{
					sparcedDeltaPositions[num3 + i] = sparcedDeltaPositionsExisting[num + i];
				}
				for (int j = 0; j < value3; j++)
				{
					sparcedDeltaPositions[num3 + value2 + j] = sparcedDeltaPositionsToAdd[num2 + j];
				}
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast)]
		public struct JobAddPerBoneWeightData : IJob
		{
			[ReadOnly]
			public NativeArray<BoneWeight1> allBoneWeightsExisting;

			[ReadOnly]
			public NativeArray<BoneWeight1>.ReadOnly allBoneWeightsToAdd;

			public NativeArray<BoneWeight1> allBoneWeights;

			public void Execute()
			{
				if (allBoneWeightsToAdd.Length <= 0)
				{
					throw new InvalidOperationException("no need to call this job if no new data exists");
				}
				int length = allBoneWeightsExisting.Length;
				if (length > 0)
				{
					NativeArray<BoneWeight1>.Copy(allBoneWeightsExisting, 0, allBoneWeights, 0, length);
				}
				NativeArray<BoneWeight1>.Copy(allBoneWeightsToAdd, 0, allBoneWeights, length, allBoneWeightsToAdd.Length);
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast)]
		public struct JobAddPerTriangleData : IJob
		{
			[ReadOnly]
			public NativeReference<int> vectexCountExisting;

			[ReadOnly]
			public NativeArray<int> trianglesExisting;

			[ReadOnly]
			public NativeArray<int>.ReadOnly trianglesToAdd;

			public NativeArray<int> triangles;

			public void Execute()
			{
				int value = vectexCountExisting.Value;
				int length = trianglesExisting.Length;
				if (triangles.Length != trianglesToAdd.Length + length)
				{
					throw new InvalidOperationException("colleciones no tiene largo correcto");
				}
				if (trianglesToAdd.Length <= 0)
				{
					throw new InvalidOperationException("no need to call this job if no new data exists");
				}
				if (length > 0)
				{
					NativeArray<int>.Copy(trianglesExisting, 0, triangles, 0, length);
				}
				int num = length;
				for (int i = 0; i < trianglesToAdd.Length; i++)
				{
					triangles[num + i] = trianglesToAdd[i] + value;
				}
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast)]
		public struct JobAddPerVertexData : IJob
		{
			[ReadOnly]
			public NativeReference<int> existingCount;

			[ReadOnly]
			public NativeArray<float3> verticesExisting;

			[ReadOnly]
			public NativeArray<float3> normalsExisting;

			[ReadOnly]
			public NativeArray<float4> tangentsExisting;

			[ReadOnly]
			public NativeArray<Color> vertexColorsExisting;

			[ReadOnly]
			public NativeArray<float2> UVsExisting;

			[ReadOnly]
			public NativeArray<byte> bonesPerVertexExisting;

			[ReadOnly]
			public NativeReference<int>.ReadOnly toAddCount;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly verticesToAdd;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly normalsToAdd;

			[ReadOnly]
			public NativeArray<float4>.ReadOnly tangentsToAdd;

			[ReadOnly]
			public NativeArray<Color>.ReadOnly vertexColorsToAdd;

			[ReadOnly]
			public NativeArray<float2>.ReadOnly UVsToAdd;

			[ReadOnly]
			public NativeArray<byte>.ReadOnly bonesPerVertexToAdd;

			public NativeArray<float3> vertices;

			public NativeArray<float3> normals;

			public NativeArray<float4> tangents;

			public NativeArray<Color> vertexColors;

			public NativeArray<float2> UVs;

			public NativeArray<byte> bonesPerVertex;

			public void Execute()
			{
				int value = existingCount.Value;
				int value2 = toAddCount.Value;
				if (value2 <= 0)
				{
					throw new InvalidOperationException("no need to call this job if no new data exists");
				}
				if (vertices.Length != value + value2)
				{
					throw new InvalidOperationException("collections are not the correct " + value + value2 + " largo");
				}
				if (vertices.Length != normals.Length || vertices.Length != tangents.Length || vertices.Length != vertexColors.Length || vertices.Length != UVs.Length || vertices.Length != bonesPerVertex.Length)
				{
					throw new InvalidOperationException("data largo is not the same for collections");
				}
				if (value > 0)
				{
					NativeArray<float3>.Copy(verticesExisting, 0, vertices, 0, value);
					NativeArray<float3>.Copy(normalsExisting, 0, normals, 0, value);
					NativeArray<float4>.Copy(tangentsExisting, 0, tangents, 0, value);
					NativeArray<Color>.Copy(vertexColorsExisting, 0, vertexColors, 0, value);
					NativeArray<float2>.Copy(UVsExisting, 0, UVs, 0, value);
					NativeArray<byte>.Copy(bonesPerVertexExisting, 0, bonesPerVertex, 0, value);
				}
				NativeArray<float3>.Copy(verticesToAdd, 0, vertices, value, value2);
				NativeArray<float3>.Copy(normalsToAdd, 0, normals, value, value2);
				NativeArray<float4>.Copy(tangentsToAdd, 0, tangents, value, value2);
				NativeArray<Color>.Copy(vertexColorsToAdd, 0, vertexColors, value, value2);
				NativeArray<float2>.Copy(UVsToAdd, 0, UVs, value, value2);
				NativeArray<byte>.Copy(bonesPerVertexToAdd, 0, bonesPerVertex, value, value2);
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast)]
		public struct JobCalculeSemenSkinVertexShaping : IJob
		{
			[ReadOnly]
			public NativeArray<int>.ReadOnly vertexCountPerParticle;

			[ReadOnly]
			public NativeArray<int3>.ReadOnly headTriangleVertexIndexs;

			[ReadOnly]
			public NativeArray<int3>.ReadOnly tailTriangleVertexIndexs;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly headBarycentricCoordinates;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly tailBarycentricCoordinates;

			[ReadOnly]
			public NativeArray<float2>.ReadOnly headToTailWeightsPerParticleVertex;

			[ReadOnly]
			public NativeReference<int>.ReadOnly shapeCountOfSkin;

			[ReadOnly]
			public NativeParallelMultiHashMap<int, ShapeVertexData>.ReadOnly allShapeDataPerVertIndexSkin;

			[ReadOnly]
			public NativeReference<int>.ReadOnly vertexCountSemen;

			[WriteOnly]
			public NativeArray<float3> sparcedDeltaPositionsOfSemen;

			public void Execute()
			{
				int value = shapeCountOfSkin.Value;
				int value2 = vertexCountSemen.Value;
				for (int i = 0; i < headTriangleVertexIndexs.Length; i++)
				{
					int num = vertexCountPerParticle[i];
					int3 @int = headTriangleVertexIndexs[i];
					int3 int2 = tailTriangleVertexIndexs[i];
					float3 barycentricCoordinates = headBarycentricCoordinates[i];
					float3 barycentricCoordinates2 = tailBarycentricCoordinates[i];
					NativeArray<float3> nativeArray = new NativeArray<float3>(value, Allocator.Temp);
					NativeArray<float3> nativeArray2 = new NativeArray<float3>(value, Allocator.Temp);
					NativeArray<float3> nativeArray3 = new NativeArray<float3>(value, Allocator.Temp);
					NativeArray<float3> nativeArray4 = new NativeArray<float3>(value, Allocator.Temp);
					NativeArray<float3> nativeArray5 = new NativeArray<float3>(value, Allocator.Temp);
					NativeArray<float3> nativeArray6 = new NativeArray<float3>(value, Allocator.Temp);
					LoadVertexShapingData(nativeArray, @int.x);
					LoadVertexShapingData(nativeArray2, @int.y);
					LoadVertexShapingData(nativeArray3, @int.z);
					LoadVertexShapingData(nativeArray4, int2.x);
					LoadVertexShapingData(nativeArray5, int2.y);
					LoadVertexShapingData(nativeArray6, int2.z);
					NativeArray<float3> nativeArray7 = new NativeArray<float3>(value, Allocator.Temp);
					NativeArray<float3> nativeArray8 = new NativeArray<float3>(value, Allocator.Temp);
					LoadBoneWeights(barycentricCoordinates, value, nativeArray7, nativeArray, nativeArray2, nativeArray3);
					LoadBoneWeights(barycentricCoordinates2, value, nativeArray8, nativeArray4, nativeArray5, nativeArray6);
					for (int j = 0; j < num; j++)
					{
						int semenVertexIndex = num * i + j;
						float2 headToTailWeight = headToTailWeightsPerParticleVertex[j];
						AddShapeDeltasToSemenVertex(semenVertexIndex, value2, headToTailWeight, nativeArray7, nativeArray8);
					}
				}
			}

			private void LoadVertexShapingData(NativeArray<float3> result, int skinVertexIndex)
			{
				if (allShapeDataPerVertIndexSkin.TryGetFirstValue(skinVertexIndex, out var item, out var it))
				{
					do
					{
						result[item.shapeIndex] = item.deltaVertice;
					}
					while (allShapeDataPerVertIndexSkin.TryGetNextValue(out item, ref it));
				}
			}

			private void LoadBoneWeights(float3 barycentricCoordinates, int shapeCount, NativeArray<float3> combinedDeltas, NativeArray<float3> vertex0Deltas, NativeArray<float3> vertex1Deltas, NativeArray<float3> vertex2Deltas)
			{
				for (int i = 0; i < shapeCount; i++)
				{
					float3 @float = vertex0Deltas[i];
					float3 float2 = vertex1Deltas[i];
					float3 float3 = vertex2Deltas[i];
					float3 value = @float * barycentricCoordinates.x + float2 * barycentricCoordinates.y + float3 * barycentricCoordinates.z;
					combinedDeltas[i] = value;
				}
			}

			private void AddShapeDeltasToSemenVertex(int semenVertexIndex, int semenVertexCount, float2 headToTailWeight, NativeArray<float3> headCombinedDeltas, NativeArray<float3> tailCombinedDeltas)
			{
				for (int i = 0; i < headCombinedDeltas.Length; i++)
				{
					float3 value = headCombinedDeltas[i] * headToTailWeight.x + tailCombinedDeltas[i] * headToTailWeight.y;
					sparcedDeltaPositionsOfSemen[semenVertexCount * i + semenVertexIndex] = value;
				}
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast)]
		public struct JobCalculeSemenSkinVertexAttributes : IJob
		{
			[ReadOnly]
			public NativeArray<int>.ReadOnly vertexCountPerParticle;

			[ReadOnly]
			public NativeArray<int>.ReadOnly triangleCountPerParticle;

			[ReadOnly]
			public NativeArray<int3>.ReadOnly headTriangleVertexIndexs;

			[ReadOnly]
			public NativeArray<int3>.ReadOnly tailTriangleVertexIndexs;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly headBarycentricCoordinates;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly tailBarycentricCoordinates;

			[ReadOnly]
			public NativeArray<float2>.ReadOnly headToTailWeightsPerParticleVertex;

			[ReadOnly]
			public NativeArray<int>.ReadOnly particleTriangles;

			[ReadOnly]
			public NativeArray<Color>.ReadOnly skinColors;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly skinVertices;

			[WriteOnly]
			public NativeArray<Color> semenVertexColors;

			[WriteOnly]
			public NativeArray<int> semenTriangles;

			private const float distanceToIgnoreColorReductionStart = 0.001f;

			private const float distanceToIgnoreColorReductionEnd = 0.005f;

			private const float minColor = 0.05f;

			public void Execute()
			{
				for (int i = 0; i < headTriangleVertexIndexs.Length; i++)
				{
					int num = vertexCountPerParticle[i];
					int3 triangle = headTriangleVertexIndexs[i];
					int3 triangle2 = tailTriangleVertexIndexs[i];
					float3 barycentricCoordinates = headBarycentricCoordinates[i];
					float3 barycentricCoordinates2 = tailBarycentricCoordinates[i];
					float3 position = GetPosition(triangle, barycentricCoordinates);
					float3 position2 = GetPosition(triangle2, barycentricCoordinates2);
					float num2 = math.length(position - position2);
					bool flag = num2 < 0.001f;
					float s = math.saturate(math.unlerp(0.001f, 0.005f, num2));
					s = math.lerp(1f, 0.05f, s);
					Color color = GetColor(triangle, barycentricCoordinates);
					Color color2 = GetColor(triangle2, barycentricCoordinates2);
					for (int j = 0; j < num; j++)
					{
						int index = num * i + j;
						float2 @float = headToTailWeightsPerParticleVertex[j];
						float t;
						if (flag)
						{
							t = 1f;
						}
						else
						{
							t = math.abs(@float.x - @float.y);
							t = math.lerp(s, 1f, t);
						}
						float num3 = @float.x + @float.y;
						@float.x /= num3;
						@float.y /= num3;
						Color b = color * @float.x + color2 * @float.y;
						b = Color.Lerp(Color.black, b, t);
						semenVertexColors[index] = b;
					}
					int num4 = triangleCountPerParticle[i];
					int num5 = num * i;
					for (int k = 0; k < particleTriangles.Length; k++)
					{
						int num6 = particleTriangles[k];
						int index2 = num4 * i + k;
						semenTriangles[index2] = num5 + num6;
					}
				}
			}

			private Color GetColor(int3 triangle, float3 barycentricCoordinates)
			{
				Color color = skinColors[triangle.x];
				Color color2 = skinColors[triangle.y];
				Color color3 = skinColors[triangle.z];
				return color * barycentricCoordinates.x + color2 * barycentricCoordinates.y + color3 * barycentricCoordinates.z;
			}

			private float3 GetPosition(int3 triangle, float3 barycentricCoordinates)
			{
				float3 @float = skinVertices[triangle.x];
				float3 float2 = skinVertices[triangle.y];
				float3 float3 = skinVertices[triangle.z];
				return @float * barycentricCoordinates.x + float2 * barycentricCoordinates.y + float3 * barycentricCoordinates.z;
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast)]
		public struct JobCalculeSemenSkinVertexSkinning : IJob
		{
			[StructLayout(LayoutKind.Sequential, Size = 1)]
			public struct SortW : IComparer<BoneWeight1>
			{
				public static int CompareTo(float a, float b)
				{
					if (a < b)
					{
						return -1;
					}
					if (a > b)
					{
						return 1;
					}
					if (a == b)
					{
						return 0;
					}
					throw new ArgumentOutOfRangeException();
				}

				public int Compare(BoneWeight1 x, BoneWeight1 y)
				{
					return CompareTo(y.weight, x.weight);
				}
			}

			public struct BoneWeightHeadTail
			{
				public int boneIndex;

				public float headWeight;

				public float tailWeight;
			}

			[ReadOnly]
			public NativeArray<int>.ReadOnly vertexCountPerParticle;

			[ReadOnly]
			public NativeArray<int3>.ReadOnly headTriangleVertexIndexs;

			[ReadOnly]
			public NativeArray<int3>.ReadOnly tailTriangleVertexIndexs;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly headBarycentricCoordinates;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly tailBarycentricCoordinates;

			[ReadOnly]
			public NativeArray<float2>.ReadOnly headToTailWeightsPerParticleVertex;

			[ReadOnly]
			public NativeParallelMultiHashMap<int, BoneWeight1>.ReadOnly allBoneWeightsPerVertIndexSkin;

			[WriteOnly]
			public NativeList<BoneWeight1> allBoneWeightsSemen;

			[WriteOnly]
			public NativeArray<byte> bonesPerVertexSemen;

			public void Execute()
			{
				SortW sortw = default(SortW);
				for (int i = 0; i < headTriangleVertexIndexs.Length; i++)
				{
					int num = vertexCountPerParticle[i];
					int3 @int = headTriangleVertexIndexs[i];
					int3 int2 = tailTriangleVertexIndexs[i];
					float3 barycentricCoordinates = headBarycentricCoordinates[i];
					float3 barycentricCoordinates2 = tailBarycentricCoordinates[i];
					NativeHashSet<int> nativeHashSet = new NativeHashSet<int>(2, Allocator.Temp);
					NativeHashMap<int, float> nativeHashMap = new NativeHashMap<int, float>(2, Allocator.Temp);
					NativeHashMap<int, float> nativeHashMap2 = new NativeHashMap<int, float>(2, Allocator.Temp);
					NativeHashMap<int, float> nativeHashMap3 = new NativeHashMap<int, float>(2, Allocator.Temp);
					NativeHashSet<int> nativeHashSet2 = new NativeHashSet<int>(2, Allocator.Temp);
					NativeHashMap<int, float> nativeHashMap4 = new NativeHashMap<int, float>(2, Allocator.Temp);
					NativeHashMap<int, float> nativeHashMap5 = new NativeHashMap<int, float>(2, Allocator.Temp);
					NativeHashMap<int, float> nativeHashMap6 = new NativeHashMap<int, float>(2, Allocator.Temp);
					LoadVertexSkinningData(nativeHashSet, nativeHashMap, @int.x);
					LoadVertexSkinningData(nativeHashSet, nativeHashMap2, @int.y);
					LoadVertexSkinningData(nativeHashSet, nativeHashMap3, @int.z);
					LoadVertexSkinningData(nativeHashSet2, nativeHashMap4, int2.x);
					LoadVertexSkinningData(nativeHashSet2, nativeHashMap5, int2.y);
					LoadVertexSkinningData(nativeHashSet2, nativeHashMap6, int2.z);
					NativeArray<BoneWeight1> nativeArray = new NativeArray<BoneWeight1>(nativeHashSet.Count, Allocator.Temp);
					NativeArray<BoneWeight1> nativeArray2 = new NativeArray<BoneWeight1>(nativeHashSet2.Count, Allocator.Temp);
					LoadBoneWeights(barycentricCoordinates, nativeArray, nativeHashSet, nativeHashMap, nativeHashMap2, nativeHashMap3);
					LoadBoneWeights(barycentricCoordinates2, nativeArray2, nativeHashSet2, nativeHashMap4, nativeHashMap5, nativeHashMap6);
					NativeArray<BoneWeightHeadTail> combinedWeights = CombineHeatAndTailWeights(nativeArray, nativeArray2);
					for (int j = 0; j < num; j++)
					{
						int semenVertexIndex = num * i + j;
						float2 headToTailWeight = headToTailWeightsPerParticleVertex[j];
						AddBoneWeightsToSemenVertex(semenVertexIndex, combinedWeights, headToTailWeight, sortw);
					}
				}
			}

			private void LoadVertexSkinningData(NativeHashSet<int> headBoneIndex, NativeHashMap<int, float> headVertexWeightDeBoneIndex, int skinVertexIndex)
			{
				if (allBoneWeightsPerVertIndexSkin.TryGetFirstValue(skinVertexIndex, out var item, out var it))
				{
					do
					{
						headVertexWeightDeBoneIndex.Add(item.boneIndex, item.weight);
						headBoneIndex.Add(item.boneIndex);
					}
					while (allBoneWeightsPerVertIndexSkin.TryGetNextValue(out item, ref it));
				}
			}

			private void LoadBoneWeights(float3 barycentricCoordinates, NativeArray<BoneWeight1> weights, NativeHashSet<int> boneIndexes, NativeHashMap<int, float> vertex0WeightDeBoneIndex, NativeHashMap<int, float> vertex1WeightDeBoneIndex, NativeHashMap<int, float> vertex2WeightDeBoneIndex)
			{
				NativeArray<int> nativeArray = boneIndexes.ToNativeArray(Allocator.Temp);
				for (int i = 0; i < nativeArray.Length; i++)
				{
					int num = nativeArray[i];
					vertex0WeightDeBoneIndex.TryGetValue(num, out var item);
					vertex1WeightDeBoneIndex.TryGetValue(num, out var item2);
					vertex2WeightDeBoneIndex.TryGetValue(num, out var item3);
					float weight = item * barycentricCoordinates.x + item2 * barycentricCoordinates.y + item3 * barycentricCoordinates.z;
					weights[i] = new BoneWeight1
					{
						boneIndex = num,
						weight = weight
					};
				}
			}

			private NativeArray<BoneWeightHeadTail> CombineHeatAndTailWeights(NativeArray<BoneWeight1> headCombinedWeights, NativeArray<BoneWeight1> tailCombinedWeights)
			{
				NativeHashMap<int, BoneWeightHeadTail> nativeHashMap = new NativeHashMap<int, BoneWeightHeadTail>(2, Allocator.Temp);
				for (int i = 0; i < headCombinedWeights.Length; i++)
				{
					BoneWeight1 boneWeight = headCombinedWeights[i];
					if (!nativeHashMap.TryGetValue(boneWeight.boneIndex, out var item))
					{
						item = new BoneWeightHeadTail
						{
							boneIndex = boneWeight.boneIndex,
							headWeight = boneWeight.weight
						};
						nativeHashMap.Add(boneWeight.boneIndex, item);
					}
				}
				for (int j = 0; j < tailCombinedWeights.Length; j++)
				{
					BoneWeight1 boneWeight2 = tailCombinedWeights[j];
					if (!nativeHashMap.TryGetValue(boneWeight2.boneIndex, out var item2))
					{
						item2 = new BoneWeightHeadTail
						{
							boneIndex = boneWeight2.boneIndex,
							tailWeight = boneWeight2.weight
						};
						nativeHashMap.Add(boneWeight2.boneIndex, item2);
					}
					else
					{
						item2.tailWeight = boneWeight2.weight;
						nativeHashMap[boneWeight2.boneIndex] = item2;
					}
				}
				return nativeHashMap.GetValueArray(Allocator.Temp);
			}

			private void AddBoneWeightsToSemenVertex(int semenVertexIndex, NativeArray<BoneWeightHeadTail> combinedWeights, float2 headToTailWeight, SortW sortw)
			{
				if (combinedWeights.Length == 0)
				{
					throw new InvalidOperationException();
				}
				NativeArray<BoneWeight1> array = new NativeArray<BoneWeight1>(combinedWeights.Length, Allocator.Temp);
				bonesPerVertexSemen[semenVertexIndex] = (byte)combinedWeights.Length;
				for (int i = 0; i < combinedWeights.Length; i++)
				{
					BoneWeightHeadTail boneWeightHeadTail = combinedWeights[i];
					float weight = boneWeightHeadTail.headWeight * headToTailWeight.x + boneWeightHeadTail.tailWeight * headToTailWeight.y;
					array[i] = new BoneWeight1
					{
						boneIndex = boneWeightHeadTail.boneIndex,
						weight = weight
					};
				}
				if (combinedWeights.Length > 1)
				{
					array.Sort(sortw);
				}
				allBoneWeightsSemen.AddRange(array);
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast)]
		public struct JobCalculeParticleBonesTransforms : IJobParallelFor
		{
			[ReadOnly]
			public NativeReference<float>.ReadOnly characterScale;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly skinVertices;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly skinNormals;

			[ReadOnly]
			public NativeArray<float4>.ReadOnly skinTangents;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly headBarycentricCoordinates;

			public NativeArray<float3> tailBarycentricCoordinates;

			[ReadOnly]
			public NativeArray<int3>.ReadOnly headTriangleVertexIndexs;

			public NativeArray<int3> tailTriangleVertexIndexs;

			[ReadOnly]
			public NativeArray<quaternion>.ReadOnly headDeltaRotations;

			[ReadOnly]
			public NativeArray<quaternion>.ReadOnly tailDeltaRotations;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly headDeltaPositions;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly tailDeltaPositions;

			[ReadOnly]
			public NativeArray<float>.ReadOnly headWTrianglePerimeters;

			[ReadOnly]
			public NativeArray<float>.ReadOnly tailWTrianglePerimeters;

			[ReadOnly]
			public NativeArray<float>.ReadOnly distacesToBreak;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly skeletonSkinnedLocalScales;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly bone1SkinnedLocalScales;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly bone2SkinnedLocalScales;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly stretchedBoneSkinnedLocalScales;

			[ReadOnly]
			public NativeArray<quaternion>.ReadOnly stretchedBoneSkinnedLocalFromHeadRotation;

			[WriteOnly]
			public NativeArray<float3> skeletonLocalPositions;

			[WriteOnly]
			public NativeArray<quaternion> skeletonLocalRotations;

			[WriteOnly]
			public NativeArray<float3> skeletonLocalScales;

			[WriteOnly]
			public NativeArray<float3> headLocalPositions;

			[WriteOnly]
			public NativeArray<quaternion> headLocalRotations;

			[WriteOnly]
			public NativeArray<float3> headLocalScales;

			[WriteOnly]
			public NativeArray<float3> stretchedLocalPositions;

			[WriteOnly]
			public NativeArray<quaternion> stretchedLocalRotations;

			[WriteOnly]
			public NativeArray<float3> stretchedLocalScales;

			[WriteOnly]
			public NativeArray<float3> tailLocalPositions;

			[WriteOnly]
			public NativeArray<quaternion> tailLocalRotations;

			[WriteOnly]
			public NativeArray<float3> tailLocalScales;

			public void Execute(int i)
			{
				int3 value = headTriangleVertexIndexs[i];
				int3 @int = tailTriangleVertexIndexs[i];
				float3 @float = skinVertices[value.x];
				float3 float2 = skinVertices[value.y];
				float3 float3 = skinVertices[value.z];
				float3 float4 = skinNormals[value.x];
				float3 float5 = skinNormals[value.y];
				float3 float6 = skinNormals[value.z];
				float4 float7 = skinTangents[value.x];
				float4 float8 = skinTangents[value.y];
				float4 float9 = skinTangents[value.z];
				float3 float10 = skinVertices[@int.x];
				float3 float11 = skinVertices[@int.y];
				float3 float12 = skinVertices[@int.z];
				float3 float13 = skinNormals[@int.x];
				float3 float14 = skinNormals[@int.y];
				float3 float15 = skinNormals[@int.z];
				float4 float16 = skinTangents[@int.x];
				float4 float17 = skinTangents[@int.y];
				float4 float18 = skinTangents[@int.z];
				float num = headWTrianglePerimeters[i];
				float num2 = tailWTrianglePerimeters[i];
				float num3 = num / characterScale.Value;
				float num4 = num2 / characterScale.Value;
				float3 value2 = headBarycentricCoordinates[i];
				float3 float19 = tailBarycentricCoordinates[i];
				quaternion b = headDeltaRotations[i];
				quaternion b2 = tailDeltaRotations[i];
				float3 float20 = headDeltaPositions[i];
				float3 float21 = tailDeltaPositions[i];
				float3 float22 = @float * value2.x + float2 * value2.y + float3 * value2.z;
				float3 float23 = float10 * float19.x + float11 * float19.y + float12 * float19.z;
				float3 forward = float4 * value2.x + float5 * value2.y + float6 * value2.z;
				float3 forward2 = float13 * float19.x + float14 * float19.y + float15 * float19.z;
				float4 float24 = float7 * value2.x + float8 * value2.y + float9 * value2.z;
				float4 float25 = float16 * float19.x + float17 * float19.y + float18 * float19.z;
				float num5 = math.length(float2 - @float) + math.length(float3 - float2) + math.length(@float - float3);
				float num6 = math.length(float11 - float10) + math.length(float12 - float11) + math.length(float10 - float12);
				float3 b3 = new float3(1f, 1f, 1f) / (num / num5);
				float3 b4 = new float3(1f, 1f, 1f) / (num2 / num6);
				float num7 = num3 / num5;
				float num8 = num4 / num6;
				float3 v = float20 / num7;
				float3 v2 = float21 / num8;
				quaternion quaternion = quaternion.LookRotationSafe(forward, float24.xyz);
				quaternion quaternion2 = quaternion.LookRotationSafe(forward2, float25.xyz);
				quaternion quaternion3 = math.mul(quaternion, b);
				quaternion value3 = math.mul(quaternion2, b2);
				float3 float26 = float22 + math.mul(quaternion, v);
				float3 float27 = float23 + math.mul(quaternion2, v2);
				float3 float28 = Scale(bone1SkinnedLocalScales[i], b3);
				float3 value4 = Scale(bone2SkinnedLocalScales[i], b4);
				float num9 = (float28.x + float28.y + float28.z) / 3f;
				float3 float29 = float27 - float26;
				float num10 = math.length(float29);
				float num11 = distacesToBreak[i] * 1.5f * num9;
				bool flag = num10 <= 1.1754944E-38f;
				bool flag2 = num10 > num11;
				quaternion q = math.mul(quaternion3, stretchedBoneSkinnedLocalFromHeadRotation[i]);
				float3 value5;
				quaternion value6;
				if (flag || flag2)
				{
					value5 = new float3(0.9f, 0.9f, 0.05f);
					value6 = quaternion3;
					value4 = float28;
					if (flag2)
					{
						float27 = float26;
						tailBarycentricCoordinates[i] = value2;
						tailTriangleVertexIndexs[i] = value;
					}
				}
				else
				{
					value5 = stretchedBoneSkinnedLocalScales[i];
					value6 = quaternion.LookRotationSafe(float29, math.mul(q, new float3(0f, 1f, 0f)));
				}
				skeletonLocalPositions[i] = float26;
				skeletonLocalRotations[i] = quaternion3;
				skeletonLocalScales[i] = skeletonSkinnedLocalScales[i];
				headLocalPositions[i] = float26;
				headLocalRotations[i] = quaternion3;
				headLocalScales[i] = float28;
				stretchedLocalPositions[i] = float26;
				stretchedLocalRotations[i] = value6;
				stretchedLocalScales[i] = value5;
				tailLocalPositions[i] = float27;
				tailLocalRotations[i] = value3;
				tailLocalScales[i] = value4;
			}

			private static float3 Scale(float3 a, float3 b)
			{
				return new float3(a.x * b.x, a.y * b.y, a.z * b.z);
			}
		}

		[Serializable]
		public class SemenSkin
		{
			[Serializable]
			public struct MaterialFieldValues
			{
				public Color color;

				public float metalic;

				public float smooth;

				public float normal;

				public float heightOffset;

				public static MaterialFieldValues Load(Material mat)
				{
					return new MaterialFieldValues
					{
						color = mat.GetColor(MaterialFieldIDs.@default.color),
						metalic = mat.GetFloat(MaterialFieldIDs.@default.metalic),
						smooth = mat.GetFloat(MaterialFieldIDs.@default.smooth),
						normal = mat.GetFloat(MaterialFieldIDs.@default.normal),
						heightOffset = mat.GetFloat(MaterialFieldIDs.@default.heightOffset)
					};
				}
			}

			public class MaterialFieldIDs
			{
				private static MaterialFieldIDs m_default;

				public int color;

				public int metalic;

				public int smooth;

				public int normal;

				public int heightOffset;

				public static MaterialFieldIDs @default
				{
					get
					{
						if (m_default == null)
						{
							m_default = new MaterialFieldIDs();
						}
						return m_default;
					}
				}

				private MaterialFieldIDs()
				{
					color = Shader.PropertyToID("_BaseColor");
					metalic = Shader.PropertyToID("_Metallic");
					smooth = Shader.PropertyToID("_Smoothness");
					normal = Shader.PropertyToID("_NormalScale");
					heightOffset = Shader.PropertyToID("_HeightOffset");
				}
			}

			public class PerSparcedShapeDeltasData : Data
			{
				private static PerSparcedShapeDeltasData m_empty;

				public NativeArray<float3> sparcedDeltaPositions;

				public static PerSparcedShapeDeltasData empty
				{
					get
					{
						if (m_empty == null)
						{
							m_empty = new PerSparcedShapeDeltasData();
							m_empty.Init(0);
						}
						return m_empty;
					}
				}

				protected override void OnInit(int dataLength)
				{
					sparcedDeltaPositions = new NativeArray<float3>(dataLength, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				}

				protected override void OnDispose()
				{
					if (sparcedDeltaPositions.IsCreated)
					{
						sparcedDeltaPositions.Dispose();
					}
				}
			}

			public class PerBoneWeightsData : Data
			{
				private static PerBoneWeightsData m_empty;

				public NativeArray<BoneWeight1> allBoneWeights;

				public static PerBoneWeightsData empty
				{
					get
					{
						if (m_empty == null)
						{
							m_empty = new PerBoneWeightsData();
							m_empty.Init(0);
						}
						return m_empty;
					}
				}

				protected override void OnInit(int dataLength)
				{
					allBoneWeights = new NativeArray<BoneWeight1>(dataLength, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				}

				protected override void OnDispose()
				{
					if (allBoneWeights.IsCreated)
					{
						allBoneWeights.Dispose();
					}
				}
			}

			public class PerTriangleData : Data
			{
				private static PerTriangleData m_empty;

				public NativeArray<int> triangles;

				public static PerTriangleData empty
				{
					get
					{
						if (m_empty == null)
						{
							m_empty = new PerTriangleData();
							m_empty.Init(0);
						}
						return m_empty;
					}
				}

				protected override void OnInit(int dataLength)
				{
					triangles = new NativeArray<int>(dataLength, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				}

				protected override void OnDispose()
				{
					if (triangles.IsCreated)
					{
						triangles.Dispose();
					}
				}
			}

			public class PerVertexData : Data
			{
				private static PerVertexData m_empty;

				public NativeArray<float3> vertices;

				public NativeArray<float3> normals;

				public NativeArray<float4> tangents;

				public NativeArray<Color> vertexColors;

				public NativeArray<float2> UVs;

				public NativeArray<byte> bonesPerVertex;

				public static PerVertexData empty
				{
					get
					{
						if (m_empty == null)
						{
							m_empty = new PerVertexData();
							m_empty.Init(0);
						}
						return m_empty;
					}
				}

				protected override void OnInit(int dataLength)
				{
					vertices = new NativeArray<float3>(dataLength, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
					normals = new NativeArray<float3>(dataLength, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
					tangents = new NativeArray<float4>(dataLength, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
					vertexColors = new NativeArray<Color>(dataLength, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
					UVs = new NativeArray<float2>(dataLength, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
					bonesPerVertex = new NativeArray<byte>(dataLength, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				}

				protected override void OnDispose()
				{
					if (vertices.IsCreated)
					{
						vertices.Dispose();
					}
					if (normals.IsCreated)
					{
						normals.Dispose();
					}
					if (tangents.IsCreated)
					{
						tangents.Dispose();
					}
					if (vertexColors.IsCreated)
					{
						vertexColors.Dispose();
					}
					if (UVs.IsCreated)
					{
						UVs.Dispose();
					}
					if (bonesPerVertex.IsCreated)
					{
						bonesPerVertex.Dispose();
					}
				}
			}

			public abstract class Data
			{
				private NativeReference<int> m_dataLengthNativeReference;

				private int m_dataLength;

				private bool m_init;

				public NativeReference<int> dataLengthNativeReference => m_dataLengthNativeReference;

				public int dataLength => m_dataLength;

				public bool initiated => m_init;

				public void Init(int dataLength)
				{
					if (!m_init)
					{
						try
						{
							m_dataLength = dataLength;
							m_dataLengthNativeReference = new NativeReference<int>(dataLength, Allocator.Persistent);
							OnInit(dataLength);
						}
						catch (Exception exception)
						{
							Debug.LogException(exception);
						}
						m_init = true;
					}
				}

				protected abstract void OnInit(int dataLength);

				protected abstract void OnDispose();

				public void Dispose()
				{
					if (m_init)
					{
						if (m_dataLengthNativeReference.IsCreated)
						{
							m_dataLengthNativeReference.Dispose();
						}
						OnDispose();
					}
				}
			}

			private PerVertexData m_currentPerVertexData;

			private PerTriangleData m_currentPerTriangleData;

			private PerBoneWeightsData m_currentPerBoneWeightsData;

			private PerSparcedShapeDeltasData m_currentPerSparcedShapeDeltasData;

			private List<(ParteDelCuerpoHumano, Side)> m_partesImpactadas = new List<(ParteDelCuerpoHumano, Side)>();

			private List<(ParteDelCuerpoHumano, Side)> m_newPartesImpactadas = new List<(ParteDelCuerpoHumano, Side)>();

			[ReadOnly]
			[SerializeField]
			private SkinnedMeshRenderer m_SkinnedMeshRenderer;

			private GenericShapeKeyCopier m_ShapeKeyCopier;

			[ReadOnly]
			[SerializeField]
			private Mesh m_currentMesh;

			[ReadOnly]
			[SerializeField]
			private Material m_material;

			[ReadOnly]
			[SerializeField]
			private float m_createdTime;

			[ReadOnly]
			[SerializeField]
			private float m_consolidatedTime;

			[ReadOnly]
			[SerializeField]
			private bool m_consolidado;

			[ReadOnly]
			[SerializeField]
			private float m_duration;

			[SerializeField]
			private MaterialFieldValues m_materialDefaultValues;

			private CoolDown m_updateMaterialCoolDown = new CoolDown();

			[SerializeField]
			private List<(SemenSelfPointToSemenSkinData selfData, SemenPointToSemenSkinData nextData)> m_particlesData = new List<(SemenSelfPointToSemenSkinData, SemenPointToSemenSkinData)>();

			private bool m_unRegistrado;

			public bool consolidado => m_consolidado;

			public int currentVertexCount
			{
				get
				{
					if (m_currentPerVertexData != null)
					{
						return m_currentPerVertexData.vertices.Length;
					}
					return 0;
				}
			}

			public float currentLifeTime => Time.time - m_createdTime;

			public float currentLifeTimeAfterConsolidation => Time.time - m_consolidatedTime;

			public PerVertexData currentPerVertexData => m_currentPerVertexData;

			public PerTriangleData currentPerTriangleData => m_currentPerTriangleData;

			public PerBoneWeightsData currentPerBoneWeightsData => m_currentPerBoneWeightsData;

			public PerSparcedShapeDeltasData currentPerSparcedShapeDeltasData => m_currentPerSparcedShapeDeltasData;

			public SkinnedMeshRenderer skinnedMeshRenderer => m_SkinnedMeshRenderer;

			public void GetParticlesData(List<(SemenSelfPointToSemenSkinData selfData, SemenPointToSemenSkinData nextData)> result)
			{
				if (m_particlesData != null)
				{
					for (int i = 0; i < m_particlesData.Count; i++)
					{
						(SemenSelfPointToSemenSkinData, SemenPointToSemenSkinData) item = m_particlesData[i];
						NativeArray<(ParteDelCuerpoHumano, Side)> partesImpactadas = item.Item1.partesImpactadas;
						item.Item1.partesImpactadas = new NativeArray<(ParteDelCuerpoHumano, Side)>(partesImpactadas, Allocator.Persistent);
						result.Add(item);
					}
				}
			}

			public void Init(SemenSkinController controller, int index)
			{
				m_createdTime = Time.time;
				m_SkinnedMeshRenderer = controller.transform.CreateChild(controller.m_Skin.name + "SemenDynamic" + index).gameObject.AddComponent<SkinnedMeshRenderer>();
				Material[] sharedMaterials = m_SkinnedMeshRenderer.sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if (material != null)
					{
						UnityEngine.Object.Destroy(material);
					}
				}
				m_SkinnedMeshRenderer.bones = controller.m_SkinData.bones;
				m_SkinnedMeshRenderer.rootBone = controller.m_Skin.skinnedMeshRenderer.rootBone;
				m_material = UnityEngine.Object.Instantiate(Singleton<ColleccionDeParticulas>.instance.semenSkinMaterial);
				m_SkinnedMeshRenderer.sharedMaterial = m_material;
				bool updateWhenOffscreen = controller.m_Skin.skinnedMeshRenderer.updateWhenOffscreen;
				controller.m_Skin.skinnedMeshRenderer.updateWhenOffscreen = false;
				m_SkinnedMeshRenderer.localBounds = controller.m_Skin.skinnedMeshRenderer.localBounds;
				controller.m_Skin.skinnedMeshRenderer.updateWhenOffscreen = updateWhenOffscreen;
				m_materialDefaultValues = MaterialFieldValues.Load(m_material);
				if (controller.config.sensibleToMaleSensors || controller.config.sensibleToSelfSensors)
				{
					VertExmotion.SetSensorsCount();
					VertExmotion componentNotNull = m_SkinnedMeshRenderer.GetComponentNotNull<VertExmotion>();
					componentNotNull.m_params.usePaintDataFromMeshColors = true;
					componentNotNull.m_normalCorrection = 0f;
					componentNotNull.m_normalSmooth = 0f;
					componentNotNull.m_useVertexBufferMode = false;
					m_SkinnedMeshRenderer.GetComponentNotNull<VertExmotionUpdater>();
					LoadSensoresDeMainCharacter componentNotNull2 = m_SkinnedMeshRenderer.GetComponentNotNull<LoadSensoresDeMainCharacter>();
					componentNotNull2.layer = SensorConLayers.Layer.skin;
					componentNotNull2.loadFromMainCharacter = controller.config.sensibleToMaleSensors;
					componentNotNull2.loadFromSelfCharacter = controller.config.sensibleToSelfSensors;
				}
			}

			public void Rebuild(SemenSkinController controller, IReadOnlyList<SemenChainPar> particles, PerVertexData perVertexData, PerTriangleData perTriangleData, PerBoneWeightsData perBoneWeightsData, PerSparcedShapeDeltasData perSparcedShapeDeltasData)
			{
				if (!perVertexData.initiated || !perTriangleData.initiated || !perBoneWeightsData.initiated || !perSparcedShapeDeltasData.initiated)
				{
					throw new InvalidOperationException();
				}
				Dispose();
				DestroyCurrentMesh();
				m_currentPerVertexData = perVertexData;
				m_currentPerTriangleData = perTriangleData;
				m_currentPerBoneWeightsData = perBoneWeightsData;
				m_currentPerSparcedShapeDeltasData = perSparcedShapeDeltasData;
				m_currentMesh = new Mesh();
				m_currentMesh.MarkDynamic();
				m_currentMesh.SetVertices(perVertexData.vertices, 0, perVertexData.dataLength, MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontResetBoneBounds | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds);
				m_currentMesh.SetNormals(perVertexData.normals, 0, perVertexData.dataLength, MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontResetBoneBounds | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds);
				m_currentMesh.SetTangents(perVertexData.tangents, 0, perVertexData.dataLength, MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontResetBoneBounds | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds);
				m_currentMesh.SetColors(perVertexData.vertexColors, 0, perVertexData.dataLength, MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontResetBoneBounds | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds);
				m_currentMesh.SetUVs(0, perVertexData.UVs, 0, perVertexData.dataLength, MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontResetBoneBounds | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds);
				m_currentMesh.SetTriangles(perTriangleData.triangles.ToArray(), 0);
				m_currentMesh.SetBoneWeights(perVertexData.bonesPerVertex, perBoneWeightsData.allBoneWeights);
				m_currentMesh.bindposes = controller.m_IMeshSkinningDataGetter.binePoses.Reinterpret<Matrix4x4>().ToArray();
				Mesh originalMesh = controller.m_IMeshGetter.originalMesh;
				Vector3[] array = new Vector3[perVertexData.dataLength];
				NativeArray<Vector3> nativeArray = perSparcedShapeDeltasData.sparcedDeltaPositions.Reinterpret<Vector3>();
				for (int i = 0; i < controller.m_SkinData.shapeCount; i++)
				{
					NativeArray<Vector3>.Copy(nativeArray.GetSubArray(perVertexData.dataLength * i, perVertexData.dataLength), 0, array, 0, perVertexData.dataLength);
					m_currentMesh.AddBlendShapeFrame(originalMesh.GetBlendShapeName(i), originalMesh.GetBlendShapeFrameWeight(i, 0), array, null, null);
				}
				m_SkinnedMeshRenderer.sharedMesh = m_currentMesh;
				m_currentMesh.RecalculateBounds();
				m_currentMesh.MarkModified();
				if (m_ShapeKeyCopier == null)
				{
					m_ShapeKeyCopier = GenericShapeKeyCopier.Add(m_SkinnedMeshRenderer, controller.m_Skin.skinnedMeshRenderer);
				}
				OnRebuilded(controller, particles);
			}

			private void OnRebuilded(SemenSkinController controller, IReadOnlyList<SemenChainPar> particles)
			{
				if (m_consolidado)
				{
					throw new InvalidOperationException();
				}
				for (int i = 0; i < particles.Count; i++)
				{
					SemenChainPar semenChainPar = particles[i];
					if (semenChainPar.selfData.semenData.existio)
					{
						for (int j = 0; j < semenChainPar.selfData.partesImpactadas.Length; j++)
						{
							m_newPartesImpactadas.Add(semenChainPar.selfData.partesImpactadas[j]);
						}
						m_particlesData.Add((semenChainPar.selfData, semenChainPar.nextData));
						m_duration = Mathf.Max(m_duration, semenChainPar.selfData.duraction);
					}
				}
			}

			public void OnParticlesDestroyed(SemenSkinController controller)
			{
				for (int i = 0; i < m_newPartesImpactadas.Count; i++)
				{
					(ParteDelCuerpoHumano, Side) tuple = m_newPartesImpactadas[i];
					if (controller.m_characterAI.isActiveAndEnabled)
					{
						controller.m_characterAI.RegistrarSemenSobre(tuple.Item1, TipoDeSemen.semen, tuple.Item2);
					}
				}
				m_partesImpactadas.AddRange(m_newPartesImpactadas);
				m_newPartesImpactadas.Clear();
			}

			public void Consolidar(SemenSkinController controller)
			{
				Dispose();
				if (!m_consolidado)
				{
					m_consolidatedTime = Time.time;
					m_duration *= 3f.Random(0.3333f);
					m_consolidado = true;
				}
			}

			public void Update(SemenSkinController controller)
			{
				if (!m_consolidado)
				{
					return;
				}
				if (currentLifeTimeAfterConsolidation > m_duration)
				{
					controller.DestroySemenSkin(this);
					return;
				}
				float num = Mathf.InverseLerp(0f, m_duration, currentLifeTimeAfterConsolidation).OutPow(6f);
				if (num > 0.9f)
				{
					UnRegistrar(controller);
				}
				if (!m_updateMaterialCoolDown.isOn)
				{
					Color color = m_materialDefaultValues.color;
					Color.RGBToHSV(color, out var H, out var S, out var V);
					float a = Mathf.Lerp(color.a, 1f, num);
					V = Mathf.Lerp(V, 0f, num);
					color = Color.HSVToRGB(H, S, V);
					color.a = a;
					m_material.SetColor(MaterialFieldIDs.@default.color, color);
					m_material.SetFloat(MaterialFieldIDs.@default.smooth, Mathf.Lerp(m_materialDefaultValues.smooth, 1f, num));
					m_material.SetFloat(MaterialFieldIDs.@default.normal, Mathf.Lerp(m_materialDefaultValues.normal, 0f, num));
					m_material.SetFloat(MaterialFieldIDs.@default.heightOffset, Mathf.Lerp(m_materialDefaultValues.heightOffset, controller.config.semenMinDisplacementOffset, num));
					m_updateMaterialCoolDown.ApplyNext(2f.Random(0.5f));
				}
			}

			private void UnRegistrar(SemenSkinController controller)
			{
				if (m_unRegistrado)
				{
					return;
				}
				for (int i = 0; i < m_partesImpactadas.Count; i++)
				{
					(ParteDelCuerpoHumano, Side) tuple = m_partesImpactadas[i];
					if (controller?.m_characterAI?.isActiveAndEnabled == true)
					{
						controller?.m_characterAI?.UnRegistrarSemenSobre(tuple.Item1, TipoDeSemen.semen, tuple.Item2);
					}
				}
				m_unRegistrado = true;
			}

			public void Destroy(SemenSkinController controller)
			{
				UnRegistrar(controller);
				UnityEngine.Object.Destroy(m_SkinnedMeshRenderer.gameObject);
				UnityEngine.Object.Destroy(m_material);
				Dispose();
				DestroyCurrentMesh();
				for (int i = 0; i < m_particlesData.Count; i++)
				{
					(SemenSelfPointToSemenSkinData, SemenPointToSemenSkinData) tuple = m_particlesData[i];
					if (tuple.Item1.partesImpactadas.IsCreated)
					{
						tuple.Item1.partesImpactadas.Dispose();
					}
				}
				m_particlesData = null;
			}

			private void DestroyCurrentMesh()
			{
				if (m_currentMesh != null)
				{
					UnityEngine.Object.Destroy(m_currentMesh);
				}
				m_currentMesh = null;
			}

			private void Dispose()
			{
				m_currentPerVertexData?.Dispose();
				m_currentPerTriangleData?.Dispose();
				m_currentPerBoneWeightsData?.Dispose();
				m_currentPerSparcedShapeDeltasData?.Dispose();
				m_currentPerVertexData = null;
				m_currentPerTriangleData = null;
				m_currentPerBoneWeightsData = null;
				m_currentPerSparcedShapeDeltasData = null;
			}
		}

		[Serializable]
		public class SemenChainPar
		{
			private static List<(ParteDelCuerpoHumano, Side)> m_impactadasPartes = new List<(ParteDelCuerpoHumano, Side)>();

			[ReadOnly]
			[SerializeField]
			private bool m_isInyectedData;

			[ReadOnly]
			[SerializeField]
			private SemenMeshToSkinMesh m_self;

			[ReadOnly]
			[SerializeField]
			private SemenMeshToSkinMesh m_next;

			public SemenSelfPointToSemenSkinData selfData;

			public SemenPointToSemenSkinData nextData;

			public SemenChainPar(SemenMeshToSkinMesh Self, SemenMeshToSkinMesh Next)
			{
				m_isInyectedData = false;
				m_self = Self;
				m_next = Next;
			}

			public SemenChainPar(SemenSelfPointToSemenSkinData Self, SemenPointToSemenSkinData Next)
				: this(ref Self, ref Next)
			{
			}

			public SemenChainPar(ref SemenSelfPointToSemenSkinData Self, ref SemenPointToSemenSkinData Next)
			{
				m_isInyectedData = true;
				selfData = Self;
				nextData = Next;
			}

			public void Clear()
			{
				m_self = null;
				m_next = null;
				if (selfData.partesImpactadas.IsCreated)
				{
					selfData.partesImpactadas.Dispose();
				}
			}

			public void LoadPostValidationData()
			{
				if (!m_isInyectedData)
				{
					selfData.semenData.existio = m_self != null && m_self.semenPuntoCollisionContraSkin != null && m_self.semenPuntoCollisionContraSkin.semenPunto != null;
					if (selfData.semenData.existio)
					{
						LoadSelfData(ref selfData, m_self);
					}
					nextData.existio = m_next != null && m_next.semenPuntoCollisionContraSkin != null && m_next.semenPuntoCollisionContraSkin.semenPunto != null;
					if (nextData.existio)
					{
						LoadData(ref nextData, m_next);
					}
				}
			}

			private static void LoadData(ref SemenPointToSemenSkinData data, SemenMeshToSkinMesh semen)
			{
				data.deltaRotation = semen.triangleAttachmentUser.deltaRotation;
				data.deltaPosition = semen.triangleAttachmentUser.deltaPosition;
				data.hitData = semen.semenPuntoCollisionContraSkin.currentTriangle.data;
			}

			private static void LoadSelfData(ref SemenSelfPointToSemenSkinData selfData, SemenMeshToSkinMesh semen)
			{
				LoadData(ref selfData.semenData, semen);
				selfData.startTime = semen.semenPuntoCollisionContraSkin.semenPunto.startTime;
				selfData.duraction = semen.semenPuntoCollisionContraSkin.semenPunto.DuracionTotal();
				selfData.localDistanceToBreak = semen.semenPuntoCollisionContraSkin.semenPunto.GetLocalDistanceToBreak();
				SemenPunto.GetSemenBonesLocalScales(semen.semenPuntoCollisionContraSkin.semenPunto, out var skeletonLocalScales, out var bone1LocalScales, out var bone2LocalScales, out var StretchedBoneLocalScales);
				SemenPunto.GetSemenStretchedBoneLocalRotation(semen.semenPuntoCollisionContraSkin.semenPunto, out var stretchedBoneLocalRotation);
				selfData.skeletonLocalScales = skeletonLocalScales;
				selfData.bone1LocalScales = bone1LocalScales;
				selfData.bone2LocalScales = bone2LocalScales;
				selfData.StretchedBoneLocalScales = StretchedBoneLocalScales;
				selfData.stretchedBoneLocalRotation = stretchedBoneLocalRotation;
				try
				{
					SemenPuntoCollisionContraSkin.LoadPartesImpactadas(semen.semenPuntoCollisionContraSkin, m_impactadasPartes);
					selfData.partesImpactadas = new NativeArray<(ParteDelCuerpoHumano, Side)>(m_impactadasPartes.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
					for (int i = 0; i < m_impactadasPartes.Count; i++)
					{
						selfData.partesImpactadas[i] = m_impactadasPartes[i];
					}
				}
				finally
				{
					m_impactadasPartes.Clear();
				}
			}

			public void OnConvertedToSkin()
			{
				if (!(m_self != null))
				{
					return;
				}
				try
				{
					m_self.OnConvertedToSkin();
					if (m_self.CanBeDestroyedWhenConvertedToSkin())
					{
						UnityEngine.Object.Destroy(m_self.gameObject);
					}
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}

			public bool IsValidAndCorrect()
			{
				if (m_isInyectedData)
				{
					return selfData.semenData.existio;
				}
				if (IsValidPar())
				{
					return true;
				}
				m_next = null;
				return IsValidOnlySelf();
			}

			private bool IsValidPar()
			{
				if (m_next != null && m_self != null && m_self.semenPuntoCollisionContraSkin.semenPunto.next == m_next.semenPuntoCollisionContraSkin.semenPunto && m_self.semenPuntoCollisionContraSkin.isAttachedToSkin && m_next.semenPuntoCollisionContraSkin.isAttachedToSkin && m_self.semenPuntoCollisionContraSkin.attachedTo == m_next.semenPuntoCollisionContraSkin.attachedTo && !SemenAttackedHoleBones(m_self) && !SemenAttackedHoleBones(m_next))
				{
					return !m_self.semenPuntoCollisionContraSkin.semenPunto.DistanceToNextSuperadaUnSafe(2f);
				}
				return false;
			}

			private bool IsValidOnlySelf()
			{
				if (m_self != null && m_self.semenPuntoCollisionContraSkin.isAttachedToSkin)
				{
					return !SemenAttackedHoleBones(m_self);
				}
				return false;
			}

			private static bool SemenAttackedHoleBones(SemenMeshToSkinMesh semen)
			{
				IWorkingMesh workingMesh = semen.triangleAttachmentUser?.system?.meshData;
				IMeshSkeleton meshSkeleton = workingMesh?.meshSkeleton;
				if (meshSkeleton == null)
				{
					Debug.LogError("Semen Particle was not a valid attached particle", semen);
					return false;
				}
				SemenPuntoCollisionContraSkin.SkinHitResult.TriangleData hitBakedTriangleData = semen.semenPuntoCollisionContraSkin.currentTriangle.data.hitBakedTriangleData;
				NativeParallelMultiHashMap<int, BoneWeight1> allBoneWeightsPerVertIndex = workingMesh.allBoneWeightsPerVertIndex;
				if (!VertexHasHole(hitBakedTriangleData.vertexIndex0, meshSkeleton, allBoneWeightsPerVertIndex) && !VertexHasHole(hitBakedTriangleData.vertexIndex1, meshSkeleton, allBoneWeightsPerVertIndex))
				{
					return VertexHasHole(hitBakedTriangleData.vertexIndex2, meshSkeleton, allBoneWeightsPerVertIndex);
				}
				return true;
			}

			private static bool VertexHasHole(int vertexIndex, IMeshSkeleton meshSkeleton, NativeParallelMultiHashMap<int, BoneWeight1> boneMap)
			{
				if (boneMap.TryGetFirstValue(vertexIndex, out var item, out var it))
				{
					do
					{
						string item2 = meshSkeleton.NameDeBone(item.boneIndex);
						if (m_VG_Prohibidos.Contains(item2))
						{
							return true;
						}
					}
					while (boneMap.TryGetNextValue(out item, ref it));
				}
				return false;
			}
		}

		[Serializable]
		public class Config
		{
			public bool sensibleToMaleSensors = true;

			public bool sensibleToSelfSensors = true;

			public float semenSkinDuration = 300f;

			public float semenMinDisplacementOffset = -0.07f;

			public int semenSkinVertexCountToConsolidate = 10000;

			public int semenSkinSparcedDeltasCountToConsolidate = 2000000;

			public int semenSkinAllBonesWeightCountToConsolidate = 1000000;

			public float semenSkinLifeTimeToConsolidate = 30f;

			public float waitTimeToConvertSemenMeshToSkin = 10f;

			public int maxParticlesWaiting = 30;
		}

		public class WorkingSemenParticle
		{
			public GameObject instance;

			public SkinnedMeshRenderer skinnedMeshRenderer;

			public Mesh workingMesh;

			public Transform skeleton;

			public Transform bone0;

			public Transform bone1;

			public Transform bone2;

			public Transform stretchedBone;

			public NativeArray<float2> uvs;

			public NativeArray<float2> headToTailWeights;

			public NativeArray<int> triangles;

			public NativeArray<float3> vertices;

			public NativeArray<float3> normals;

			public NativeArray<float4> tangents;

			public int vertexCount => workingMesh.vertexCount;

			public int triangleCount => triangles.Length;

			public void Preparar()
			{
				if (instance != null)
				{
					return;
				}
				instance = UnityEngine.Object.Instantiate(Singleton<ColleccionDeParticulas>.instance.semenParticulaPrefab);
				UnityEngine.Object.DontDestroyOnLoad(instance);
				instance.layer = ConfiguracionGlobal.layersStatic.ignoreAll;
				skinnedMeshRenderer = instance.GetComponentInChildren<SkinnedMeshRenderer>();
				workingMesh = UnityEngine.Object.Instantiate(skinnedMeshRenderer.sharedMesh);
				workingMesh.MarkDynamic();
				SemenPunto.FindSemenBones(instance.transform, out skeleton, out bone0, out bone1, out bone2, out stretchedBone);
				vertices = new NativeArray<float3>(workingMesh.vertexCount, Allocator.Persistent);
				normals = new NativeArray<float3>(workingMesh.vertexCount, Allocator.Persistent);
				tangents = new NativeArray<float4>(workingMesh.vertexCount, Allocator.Persistent);
				uvs = new NativeArray<float2>(workingMesh.vertexCount, Allocator.Persistent);
				triangles = new NativeArray<int>(workingMesh.triangles, Allocator.Persistent);
				using (Mesh.MeshDataArray meshDataArray = Mesh.AcquireReadOnlyMeshData(skinnedMeshRenderer.sharedMesh))
				{
					Mesh.MeshData meshData = meshDataArray[0];
					NativeArray<Vector2> outUVs = uvs.Reinterpret<Vector2>();
					meshData.GetUVs(0, outUVs);
				}
				float[] array = new float[workingMesh.vertexCount];
				float[] array2 = new float[workingMesh.vertexCount];
				float[] array3 = new float[workingMesh.vertexCount];
				Transform[] bones = skinnedMeshRenderer.bones;
				Dictionary<int, float[]> dictionary = new Dictionary<int, float[]>(3);
				for (int i = 0; i < bones.Length; i++)
				{
					Transform transform = bones[i];
					if (transform == bone0)
					{
						dictionary.Add(i, array);
					}
					else if (transform == bone2)
					{
						dictionary.Add(i, array3);
					}
					else if (transform == stretchedBone)
					{
						dictionary.Add(i, array2);
					}
				}
				NativeArray<byte> bonesPerVertex = skinnedMeshRenderer.sharedMesh.GetBonesPerVertex();
				NativeArray<BoneWeight1> allBoneWeights = skinnedMeshRenderer.sharedMesh.GetAllBoneWeights();
				int num = 0;
				for (int j = 0; j < bonesPerVertex.Length; j++)
				{
					byte b = bonesPerVertex[j];
					if (b > 3)
					{
						throw new NotSupportedException("solo se pueden tener 3 bones Por semen particula");
					}
					for (int k = 0; k < b; k++)
					{
						BoneWeight1 boneWeight = allBoneWeights[num];
						dictionary[boneWeight.boneIndex][j] = boneWeight.weight;
						num++;
					}
				}
				headToTailWeights = new NativeArray<float2>(workingMesh.vertexCount, Allocator.Persistent);
				for (int l = 0; l < workingMesh.vertexCount; l++)
				{
					float num2 = array[l];
					float num3 = array3[l];
					float num4 = array2[l] * 0.5f;
					headToTailWeights[l] = new float2(num2 + num4, num3 + num4);
				}
			}

			public void Bake()
			{
				skinnedMeshRenderer.BakeMesh(workingMesh, useScale: true);
				using Mesh.MeshDataArray meshDataArray = Mesh.AcquireReadOnlyMeshData(workingMesh);
				Mesh.MeshData meshData = meshDataArray[0];
				NativeArray<Vector3> outVertices = vertices.Reinterpret<Vector3>();
				NativeArray<Vector3> outNormals = normals.Reinterpret<Vector3>();
				NativeArray<Vector4> outTangents = tangents.Reinterpret<Vector4>();
				meshData.GetVertices(outVertices);
				meshData.GetNormals(outNormals);
				meshData.GetTangents(outTangents);
			}
		}

		private static readonly HashSet<string> m_VG_Prohibidos = new HashSet<string>
		{
			"DEF_Anus_Hole.R.000", "DEF_Anus_Hole.L.000", "DEF_Anus_Hole.R.002", "DEF_Anus_Hole.L.002", "DEF_Anus_Hole.R.001", "DEF_Anus_Hole.L.001", "DEF_Anus_Hole.R.003", "DEF_Anus_Hole.L.003", "DEF_Anus_Inner_Hole.000", "DEF_Anus_Hole_Out.F",
			"DEF_Anus_Hole_Out.B.001", "DEF_Anus_Hole_Out.R.002", "DEF_Anus_Hole_Out.R.001", "DEF_Anus_Hole_Out.R.003", "DEF_Anus_Hole_Out.L.002", "DEF_Anus_Hole_Out.L.001", "DEF_Anus_Hole_Out.L.003", "DEF_Vag_Hole.R.000", "DEF_Vag_Hole.L.000", "DEF_Vag_Hole.R.001",
			"DEF_Vag_Hole.L.001", "DEF_Vag_Hole.R.002", "DEF_Vag_Hole.L.002", "DEF_Vag_Hole.R.003", "DEF_Vag_Hole.L.003", "DEF_Vag_InnerHole.001"
		};

		private static WorkingSemenParticle workingSemenParticle = new WorkingSemenParticle();

		public Config config = new Config();

		[ReadOnlyUI]
		[SerializeField]
		private List<SemenSkin> m_SemenSkins = new List<SemenSkin>();

		[ReadOnlyUI]
		[SerializeField]
		private List<SemenChainPar> m_enCola = new List<SemenChainPar>();

		private BufferedCoolDown m_waitBuffer = new BufferedCoolDown();

		private ICharacter m_character;

		private CharAi m_characterAI;

		private Skin m_Skin;

		private IMeshGetter m_IMeshGetter;

		private IMeshOriginalDataGetter m_IMeshOriginalDataGetter;

		private IMeshBoneWeightsDataGetter m_IMeshBoneWeightsDataGetter;

		private IMeshBlendShapesDataGetter m_IMeshBlendShapesDataGetter;

		private IMeshSkinningDataGetter m_IMeshSkinningDataGetter;

		[NonSerialized]
		private SkinData m_SkinData;

		[SerializeReference]
		private PedidoDeBones m_pedidoDeBones;

		[SerializeReference]
		private PedidoDeVertices m_pedidoDeVertices;

		[SerializeReference]
		private PedidoDeUpdateVerticesData m_pedidoDeUpdateVerticesData;

		public bool flagDontWait;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.meshUpdate3;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.onAI3;

		public IReadOnlyList<SemenSkin> semenSkins => m_SemenSkins;

		public Skin skins => m_Skin;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			workingSemenParticle.Preparar();
			m_Skin = GetComponent<Skin>();
			m_character = this.GetComponentEnRoot<ICharacter>();
			m_characterAI = this.GetComponentEnRoot<CharAi>(includeInactive: true);
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			if (m_characterAI == null)
			{
				throw new ArgumentNullException("m_characterAI", "m_characterAI null reference.");
			}
			SetYieldStart();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Unsubscribe();
			Subscribe();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Unsubscribe();
		}

		private void Subscribe()
		{
			if (m_Skin != null)
			{
				m_Skin.onEnabled += M_Skin_onEnabled;
				m_Skin.onDisabled += M_Skin_onDisabled;
			}
		}

		private void Unsubscribe()
		{
			if (m_Skin != null)
			{
				m_Skin.onEnabled -= M_Skin_onEnabled;
				m_Skin.onDisabled -= M_Skin_onDisabled;
			}
		}

		private void M_Skin_onDisabled(object obj)
		{
			for (int i = 0; i < m_SemenSkins.Count; i++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = m_SemenSkins[i]?.skinnedMeshRenderer;
				if (skinnedMeshRenderer != null)
				{
					skinnedMeshRenderer.enabled = false;
				}
			}
		}

		private void M_Skin_onEnabled(object obj)
		{
			for (int i = 0; i < m_SemenSkins.Count; i++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = m_SemenSkins[i]?.skinnedMeshRenderer;
				if (skinnedMeshRenderer != null)
				{
					skinnedMeshRenderer.enabled = true;
				}
			}
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			do
			{
				if (m_Skin == null)
				{
					m_Skin = GetComponent<Skin>();
				}
				if (m_Skin == null)
				{
					yield return null;
				}
			}
			while (m_Skin == null);
			Unsubscribe();
			Subscribe();
			while (!m_Skin.isStared || !m_Skin.skinIsAdded)
			{
				yield return null;
			}
			m_IMeshGetter = m_Skin.skinnedMeshRenderer.GetComponent<IMeshGetter>();
			m_IMeshOriginalDataGetter = m_Skin.skinnedMeshRenderer.GetComponent<IMeshOriginalDataGetter>();
			m_IMeshBoneWeightsDataGetter = m_Skin.skinnedMeshRenderer.GetComponent<IMeshBoneWeightsDataGetter>();
			m_IMeshBlendShapesDataGetter = m_Skin.skinnedMeshRenderer.GetComponent<IMeshBlendShapesDataGetter>();
			m_IMeshSkinningDataGetter = m_Skin.skinnedMeshRenderer.GetComponent<IMeshSkinningDataGetter>();
			if (m_IMeshOriginalDataGetter == null)
			{
				throw new ArgumentNullException("m_IMeshOriginalDataGetter", "m_IMeshOriginalDataGetter null reference.");
			}
			if (m_IMeshGetter == null)
			{
				throw new ArgumentNullException("m_IMeshGetter", "m_IMeshGetter null reference.");
			}
			if (m_IMeshBoneWeightsDataGetter == null)
			{
				throw new ArgumentNullException("m_IMeshBoneWeightsDataGetter", "m_IMeshBoneWeightsDataGetter null reference.");
			}
			if (m_IMeshBlendShapesDataGetter == null)
			{
				throw new ArgumentNullException("m_IMeshBlendShapesDataGetter", "m_IMeshBlendShapesDataGetter null reference.");
			}
			if (m_IMeshSkinningDataGetter == null)
			{
				throw new ArgumentNullException("m_IMeshSkinningDataGetter", "m_IMeshSkinningDataGetter null reference.");
			}
			while (!m_IMeshGetter.isInitiated || !m_IMeshOriginalDataGetter.isInitiated || !m_IMeshBoneWeightsDataGetter.isInitiated || !m_IMeshSkinningDataGetter.isInitiated)
			{
				yield return null;
			}
			while (!m_IMeshBlendShapesDataGetter.isShapeKeysBinded)
			{
				yield return null;
			}
			m_SkinData = new SkinData();
			m_SkinData.Init(this);
			m_waitBuffer.bufferTime = config.waitTimeToConvertSemenMeshToSkin;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			ClearPedido();
			m_SkinData?.Dispose();
			DestroySemenSkins();
		}

		public void Add(SemenMeshToSkinMesh self, SemenMeshToSkinMesh next)
		{
			m_enCola.Add(new SemenChainPar(self, next));
		}

		public void Add(SemenSelfPointToSemenSkinData Self, SemenPointToSemenSkinData Next)
		{
			Add(ref Self, ref Next);
		}

		public void Add(ref SemenSelfPointToSemenSkinData Self, ref SemenPointToSemenSkinData Next)
		{
			if (Self.semenData.existio)
			{
				m_enCola.Add(new SemenChainPar(ref Self, ref Next));
			}
		}

		private void DestroySemenSkins()
		{
			for (int i = 0; i < m_SemenSkins.Count; i++)
			{
				m_SemenSkins[i]?.Destroy(this);
			}
			m_SemenSkins.Clear();
		}

		private void DestroySemenSkin(SemenSkin semenSkin)
		{
			m_SemenSkins.Remove(semenSkin);
			semenSkin.Destroy(this);
		}

		public override void OnUpdateEvent1()
		{
			try
			{
				switch (GetPedidoEstate())
				{
				case PedidoEstado.libre:
				{
					if (m_enCola.Count <= 0)
					{
						break;
					}
					float bufferWeigth;
					bool flag = m_waitBuffer.IsBuffered(signalExiste: true, out bufferWeigth);
					bool flag2 = m_enCola.Count >= config.maxParticlesWaiting;
					if (!((flagDontWait && m_enCola.Count > 0) || !flag || flag2))
					{
						break;
					}
					List<SemenChainPar> list = new List<SemenChainPar>(config.maxParticlesWaiting);
					List<int> list2 = new List<int>(config.maxParticlesWaiting);
					for (int i = 0; i < m_enCola.Count; i++)
					{
						if (list.Count > config.maxParticlesWaiting)
						{
							break;
						}
						list2.Add(i);
						SemenChainPar semenChainPar = m_enCola[i];
						if (semenChainPar.IsValidAndCorrect())
						{
							semenChainPar.LoadPostValidationData();
							list.Add(semenChainPar);
						}
						else
						{
							semenChainPar.Clear();
						}
					}
					for (int num = list2.Count - 1; num >= 0; num--)
					{
						m_enCola.RemoveAt(list2[num]);
					}
					if (list.Count > 0)
					{
						try
						{
							m_SkinData.Update();
							m_pedidoDeBones = new PedidoDeBones();
							m_pedidoDeBones.LoadData(this, list);
							m_pedidoDeBones.Schedule(this);
							break;
						}
						finally
						{
							m_waitBuffer.bufferTime = config.waitTimeToConvertSemenMeshToSkin;
						}
					}
					break;
				}
				case PedidoEstado.calculandoBones:
					m_pedidoDeBones.Complete();
					m_pedidoDeVertices = new PedidoDeVertices();
					m_pedidoDeVertices.LoadData(this, m_SkinData, m_pedidoDeBones);
					m_pedidoDeVertices.Schedule(this);
					break;
				case PedidoEstado.calculandoVertices:
				{
					m_pedidoDeVertices.Complete();
					SemenSkin semenSkin = m_SemenSkins.LastOrDefault();
					if (semenSkin == null || semenSkin.consolidado || semenSkin.currentVertexCount > config.semenSkinVertexCountToConsolidate || semenSkin.currentLifeTime > config.semenSkinLifeTimeToConsolidate || (semenSkin.currentPerSparcedShapeDeltasData?.dataLength).GetValueOrDefault() > config.semenSkinSparcedDeltasCountToConsolidate || (semenSkin.currentPerBoneWeightsData?.dataLength).GetValueOrDefault() > config.semenSkinAllBonesWeightCountToConsolidate)
					{
						semenSkin?.Consolidar(this);
						semenSkin = new SemenSkin();
						semenSkin.Init(this, m_SemenSkins.Count);
						m_SemenSkins.Add(semenSkin);
					}
					m_pedidoDeUpdateVerticesData = new PedidoDeUpdateVerticesData();
					m_pedidoDeUpdateVerticesData.Init(semenSkin);
					m_pedidoDeUpdateVerticesData.Schedule(this);
					break;
				}
				case PedidoEstado.updatingMesh:
					m_pedidoDeUpdateVerticesData.CompleteAndUpdateMesh(this, m_pedidoDeBones.toDoParticles);
					m_pedidoDeBones.DestroyParticles();
					m_pedidoDeUpdateVerticesData.semenSkin.OnParticlesDestroyed(this);
					ClearPedido();
					break;
				default:
					throw new ArgumentOutOfRangeException(GetPedidoEstate().ToString());
				}
			}
			catch (Exception message)
			{
				ClearPedido();
				Debug.LogError(message, this);
			}
			finally
			{
				flagDontWait = false;
			}
		}

		public override void OnUpdateEvent2()
		{
			if (GetPedidoEstate() == PedidoEstado.libre)
			{
				SemenSkin semenSkin = m_SemenSkins.LastOrDefault();
				if (semenSkin != null && !semenSkin.consolidado && (semenSkin.currentVertexCount > config.semenSkinVertexCountToConsolidate || semenSkin.currentLifeTime > config.semenSkinLifeTimeToConsolidate))
				{
					semenSkin.Consolidar(this);
				}
			}
			for (int i = 0; i < m_SemenSkins.Count; i++)
			{
				m_SemenSkins[i]?.Update(this);
			}
		}

		private void ClearPedido()
		{
			m_pedidoDeBones?.Dispose();
			m_pedidoDeVertices?.Dispose();
			m_pedidoDeUpdateVerticesData?.Dispose();
			m_pedidoDeBones = null;
			m_pedidoDeVertices = null;
			m_pedidoDeUpdateVerticesData = null;
		}

		private PedidoEstado GetPedidoEstate()
		{
			if (m_pedidoDeBones == null && m_pedidoDeVertices == null && m_pedidoDeUpdateVerticesData == null)
			{
				return PedidoEstado.libre;
			}
			if (m_pedidoDeBones != null && m_pedidoDeVertices == null && m_pedidoDeUpdateVerticesData == null)
			{
				return PedidoEstado.calculandoBones;
			}
			if (m_pedidoDeBones != null && m_pedidoDeVertices != null && m_pedidoDeUpdateVerticesData == null)
			{
				return PedidoEstado.calculandoVertices;
			}
			if (m_pedidoDeBones != null && m_pedidoDeVertices != null && m_pedidoDeUpdateVerticesData != null)
			{
				return PedidoEstado.updatingMesh;
			}
			throw new ArgumentOutOfRangeException();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Destruir Semen Skins"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			DestroySemenSkins();
		}
	}
}
