using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Assets.Scripts.MeshCalcules;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;

namespace Assets.TValle.MeshCalcules.Runtime.ImplementacionLayer.RecalculeNormals
{
	public class MeshNormalRecalculatorHybrid : MonoBehaviour
	{
		private class Calculator
		{
			private IWorkingNormalRecalculableMesh m_wMesk;

			private SkinnedMeshRenderer m_renderer;

			private BoneIndexFlatConverter.FlatBoneList customSingleIgnore;

			private BoneIndexFlatConverter.IgnorarVgMaskingNativeFlat customInterceptingIgnore;

			private BoneIndexFlatConverter.IgnorarVgMaskingNativeFlat calculedInterceptingIgnore;

			private BoneIndexFlatConverter.IgnorarVgMaskingNativeFlat calculedManyIgnore;

			private BoneIndexFlatConverter.FlatBoneList calculedSingleExagerate;

			public NativeReference<int> vertexCount;

			public NativeReference<float4x4> localToWorld;

			public NativeReference<float3x3> objectoToSkinnedSpace;

			public NativeReference<float4x4> objectToLocal;

			public NativeArray<Point> puntos;

			private NativeParallelHashMap<int, int> m_pointIndexOfVertexIndex;

			private NativeArray<int> m_sparsedVerticesIndicesOfAllPoints;

			public NativeArray<Face> faces;

			public NativeArray<float2> customAndCalculedNormalsWeights;

			public NativeArray<float4> tangents;

			public NativeArray<Vertice> vertices;

			private NativeArray<int2> m_sparsedFacesIndicesOfAllVerices;

			public NativeArray<float3> currentNormalsSkinnedSpace;

			public NativeArray<int> ClaudePointVertices => m_sparsedVerticesIndicesOfAllPoints;

			public NativeArray<int2> ClaudeVertexFaces => m_sparsedFacesIndicesOfAllVerices;

			public Calculator(List<string> customNormalsVGIgnore, List<IgnorarVgMaskingNames> customNormalsVGIgnoreIntercepting, List<IgnorarVgMaskingNames> calculedNormalsVGIgnore, List<IgnorarVgNames> calculedNormalsVGIgnoreMany, List<string> calculedNormalsVGExagerate, SkinnedMeshRenderer renderer, IWorkingNormalRecalculableMesh wMesk)
			{
				m_wMesk = wMesk;
				vertexCount = new NativeReference<int>(m_wMesk.verticesOriginalesCount, Allocator.Persistent);
				_ = (float4x4)renderer.localToWorldMatrix;
				localToWorld = new NativeReference<float4x4>(renderer.localToWorldMatrix, Allocator.Persistent);
				objectoToSkinnedSpace = new NativeReference<float3x3>(Allocator.Persistent);
				objectToLocal = new NativeReference<float4x4>(Allocator.Persistent);
				m_renderer = renderer;
				customSingleIgnore = BoneIndexFlatConverter.ToNativeFlat(customNormalsVGIgnore, IndexDeBone);
				customInterceptingIgnore = BoneIndexFlatConverter.ToNativeMaskingFlat(customNormalsVGIgnoreIntercepting, IndexDeBone);
				calculedInterceptingIgnore = BoneIndexFlatConverter.ToNativeMaskingFlat(calculedNormalsVGIgnore, IndexDeBone);
				calculedManyIgnore = BoneIndexFlatConverter.ToNativeFlatMany(calculedNormalsVGIgnoreMany, IndexDeBone);
				calculedSingleExagerate = BoneIndexFlatConverter.ToNativeFlat(calculedNormalsVGExagerate, IndexDeBone);
				int IndexDeBone(string boneName)
				{
					return wMesk.meshSkeleton.IndexDeBone(boneName);
				}
			}

			public void Init(bool puedeForzarCustomNormals)
			{
				customAndCalculedNormalsWeights = new NativeArray<float2>(m_wMesk.verticesOriginalesCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				tangents = new NativeArray<float4>(m_wMesk.verticesOriginalesCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				currentNormalsSkinnedSpace = new NativeArray<float3>(m_wMesk.verticesOriginalesCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				m_pointIndexOfVertexIndex = new NativeParallelHashMap<int, int>(m_wMesk.verticesOriginalesCount, Allocator.Persistent);
				NativeList<Point> points = new NativeList<Point>(m_wMesk.verticesOriginalesCount, Allocator.TempJob);
				faces = new NativeArray<Face>(m_wMesk.trianglesCount / 3, Allocator.Persistent);
				NativeList<int> sparsedVerticesIndicesOfAllPoints = new NativeList<int>(m_wMesk.verticesOriginalesCount, Allocator.TempJob);
				NativeList<Vertice> nativeList = new NativeList<Vertice>(m_wMesk.verticesOriginalesCount, Allocator.TempJob);
				NativeList<int2> sparsedFacesIndicesOfAllVerices = new NativeList<int2>(m_wMesk.verticesOriginalesCount, Allocator.TempJob);
				new LoadPuntos
				{
					vertices = m_wMesk.verticesOriginales,
					pointIndexOfVertexIndex = m_pointIndexOfVertexIndex,
					sparsedVerticesIndicesOfAllPoints = sparsedVerticesIndicesOfAllPoints,
					points = points
				}.Schedule().Complete();
				puntos = points.ToArray(Allocator.Persistent);
				m_sparsedVerticesIndicesOfAllPoints = sparsedVerticesIndicesOfAllPoints.ToArray(Allocator.Persistent);
				new LoadFaces
				{
					triangles = m_wMesk.triangles,
					puntos = puntos.AsReadOnly(),
					pointIndexOfVertexIndex = m_pointIndexOfVertexIndex.AsReadOnly(),
					faces = faces
				}.Schedule().Complete();
				new LoadWeights
				{
					importedColores = m_wMesk.colores,
					importedVertex = m_wMesk.verticesOriginales,
					importedNormals = m_wMesk.normalesOriginales,
					customAndCalculedNormalsWeights = customAndCalculedNormalsWeights,
					customSingleIgnore = customSingleIgnore,
					customInterceptingIgnore = customInterceptingIgnore,
					calculedInterceptingIgnore = calculedInterceptingIgnore,
					calculedManyIgnore = calculedManyIgnore,
					calculedSingleExagerate = calculedSingleExagerate,
					allBoneWeightsPerVertIndex = m_wMesk.allBoneWeightsPerVertIndex
				}.Schedule().Complete();
				LoadVertices jobData = new LoadVertices
				{
					forzarCustomNormalsByAngle = new NativeReference<bool>(puedeForzarCustomNormals, Allocator.TempJob),
					vertexCount = vertexCount,
					triangles = m_wMesk.triangles,
					faces = faces.AsReadOnly(),
					puntos = puntos.AsReadOnly(),
					sparsedVerticesIndicesOfAllPoints = m_sparsedVerticesIndicesOfAllPoints.AsReadOnly(),
					importedNormals = m_wMesk.normalesOriginales,
					importedCalculatedTangents = m_wMesk.tangentesOriginales,
					importedVertices = m_wMesk.verticesOriginales,
					customAndCalculedNormalsWeights = customAndCalculedNormalsWeights.AsReadOnly(),
					sparsedFacesIndicesOfAllVerices = sparsedFacesIndicesOfAllVerices,
					vertices = nativeList
				};
				jobData.Schedule().Complete();
				vertices = nativeList.ToArray(Allocator.Persistent);
				m_sparsedFacesIndicesOfAllVerices = sparsedFacesIndicesOfAllVerices.ToArray(Allocator.Persistent);
				jobData.forzarCustomNormalsByAngle.Dispose();
				points.Dispose();
				sparsedVerticesIndicesOfAllPoints.Dispose();
				nativeList.Dispose();
				sparsedFacesIndicesOfAllVerices.Dispose();
			}

			private void UpdateMatrix()
			{
				Matrix4x4 localToWorldMatrix = m_renderer.localToWorldMatrix;
				float4x4 value = m_renderer.rootBone.worldToLocalMatrix * localToWorldMatrix;
				objectToLocal.Value = value;
				objectoToSkinnedSpace.Value = new float3x3(value.c0.xyz, value.c1.xyz, value.c2.xyz);
			}

			public JobHandle RecalculateComplex(NativeArray<float3>.ReadOnly currentObjectSpaceVertices, NativeArray<float3>.ReadOnly currentObjectSpaceNormals, NativeArray<float4>.ReadOnly currentObjectSpaceTangents, JobHandle dependOn)
			{
				dependOn = recalculate(currentObjectSpaceVertices, currentObjectSpaceNormals, dependOn);
				UpdateMatrix();
				dependOn = IJobParallelForExtensions.Schedule(new GenerateVertexNormals
				{
					sparsedFacesIndicesOfAllVerices = m_sparsedFacesIndicesOfAllVerices.AsReadOnly(),
					faces = faces.AsReadOnly(),
					vertices = vertices.AsReadOnly(),
					objectToLocalRot = objectoToSkinnedSpace,
					skinnedPositions = currentObjectSpaceVertices,
					skinnedNormals = currentObjectSpaceNormals,
					skinnedCalculedTangents = currentObjectSpaceTangents,
					normalesCalculadasLocalSpace = currentNormalsSkinnedSpace,
					customAndCalculedNormalsWeights = customAndCalculedNormalsWeights.AsReadOnly()
				}, vertices.Length, vertices.Length.BatchCountAllProcessors(), dependOn);
				dependOn = Smooth(dependOn);
				return dependOn;
			}

			public JobHandle RecalculateSimple(NativeArray<float3>.ReadOnly currentObjectSpaceVertices, NativeArray<float3>.ReadOnly currentObjectSpaceNormals, NativeArray<float4>.ReadOnly currentObjectSpaceTangents, JobHandle dependOn)
			{
				dependOn = recalculate(currentObjectSpaceVertices, currentObjectSpaceNormals, dependOn);
				UpdateMatrix();
				dependOn = IJobParallelForExtensions.Schedule(new GenerateVertexNormalsSimple
				{
					sparsedFacesIndicesOfAllVerices = m_sparsedFacesIndicesOfAllVerices.AsReadOnly(),
					faces = faces.AsReadOnly(),
					vertices = vertices.AsReadOnly(),
					objectToLocal = objectoToSkinnedSpace,
					normalesCalculadasLocalSpace = currentNormalsSkinnedSpace
				}, vertices.Length, vertices.Length.BatchCountAllProcessors(), dependOn);
				dependOn = Smooth(dependOn);
				return dependOn;
			}

			private JobHandle recalculate(NativeArray<float3>.ReadOnly currentObjectSpaceVertices, NativeArray<float3>.ReadOnly currentObjectSpaceNormals, JobHandle dependOn)
			{
				dependOn = IJobParallelForExtensions.Schedule(new UpdatePuntosPosition
				{
					sparsedVerticesIndicesOfAllPoints = m_sparsedVerticesIndicesOfAllPoints.AsReadOnly(),
					currentVertices = currentObjectSpaceVertices,
					puntos = puntos
				}, puntos.Length, puntos.Length.BatchCountAllProcessors(), dependOn);
				dependOn = IJobParallelForExtensions.Schedule(new CalculeFaceNormal
				{
					puntos = puntos.AsReadOnly(),
					faces = faces
				}, faces.Length, faces.Length.BatchCountAllProcessors(), dependOn);
				return dependOn;
			}

			private JobHandle Smooth(JobHandle dependOn)
			{
				dependOn = IJobParallelForExtensions.Schedule(new SmoothCalculedsharedNormals
				{
					sparsedVerticesIndicesOfAllPoints = m_sparsedVerticesIndicesOfAllPoints.AsReadOnly(),
					puntos = puntos.AsReadOnly(),
					normalesCalculadasLocalSpace = currentNormalsSkinnedSpace
				}, puntos.Length, puntos.Length.BatchCountAllProcessors(), dependOn);
				return dependOn;
			}

			public void DebugDraw(NativeArray<float3>.ReadOnly currentVertices)
			{
				localToWorld.Value = m_renderer.localToWorldMatrix;
				UpdateMatrix();
				new TestDrawVertexNormals
				{
					sparsedFacesIndicesOfAllVerices = m_sparsedFacesIndicesOfAllVerices.AsReadOnly(),
					faces = faces.AsReadOnly(),
					vertices = vertices.AsReadOnly(),
					normalesCalculadas = currentNormalsSkinnedSpace.AsReadOnly(),
					currentVerticesPosition = currentVertices,
					objectToWorld = localToWorld.AsReadOnly(),
					objectToLocal = objectToLocal.AsReadOnly()
				}.Schedule().Complete();
			}

			public virtual void Dispose()
			{
				if (vertexCount.IsCreated)
				{
					vertexCount.Dispose();
				}
				if (localToWorld.IsCreated)
				{
					localToWorld.Dispose();
				}
				if (objectoToSkinnedSpace.IsCreated)
				{
					objectoToSkinnedSpace.Dispose();
				}
				if (objectToLocal.IsCreated)
				{
					objectToLocal.Dispose();
				}
				if (tangents.IsCreated)
				{
					tangents.Dispose();
				}
				if (puntos.IsCreated)
				{
					puntos.Dispose();
				}
				if (m_sparsedVerticesIndicesOfAllPoints.IsCreated)
				{
					m_sparsedVerticesIndicesOfAllPoints.Dispose();
				}
				if (m_pointIndexOfVertexIndex.IsCreated)
				{
					m_pointIndexOfVertexIndex.Dispose();
				}
				if (faces.IsCreated)
				{
					faces.Dispose();
				}
				if (vertices.IsCreated)
				{
					vertices.Dispose();
				}
				if (m_sparsedFacesIndicesOfAllVerices.IsCreated)
				{
					m_sparsedFacesIndicesOfAllVerices.Dispose();
				}
				if (currentNormalsSkinnedSpace.IsCreated)
				{
					currentNormalsSkinnedSpace.Dispose();
				}
				if (customAndCalculedNormalsWeights.IsCreated)
				{
					customAndCalculedNormalsWeights.Dispose();
				}
				customSingleIgnore.Dispose();
				customInterceptingIgnore.Dispose();
				calculedInterceptingIgnore.Dispose();
				calculedManyIgnore.Dispose();
				calculedSingleExagerate.Dispose();
			}
		}

		private struct Point
		{
			public int sparsedVerticesStart;

			public int sparsedVerticesL;

			public float3 InitialPosition;

			public float3 currentPosition;
		}

		private struct Face
		{
			public int3 puntos;

			public float3 initialNormal;

			public float3 currentNormal;

			public float3 angles;
		}

		private struct Vertice
		{
			public int sparsedFacesStart;

			public int sparsedFacesL;

			public float3 artisticNormalOffset;
		}

		[BurstCompile(FloatPrecision.High, FloatMode.Strict)]
		private struct LoadPuntos : IJob
		{
			[ReadOnly]
			public NativeArray<float3>.ReadOnly vertices;

			public NativeParallelHashMap<int, int> pointIndexOfVertexIndex;

			public NativeList<int> sparsedVerticesIndicesOfAllPoints;

			public NativeList<Point> points;

			public void Execute()
			{
				NativeParallelHashMap<float3, int> nativeParallelHashMap = new NativeParallelHashMap<float3, int>(vertices.Length, Allocator.Temp);
				NativeParallelHashMap<int, float3> nativeParallelHashMap2 = new NativeParallelHashMap<int, float3>(vertices.Length, Allocator.Temp);
				NativeParallelMultiHashMap<int, int> nativeParallelMultiHashMap = new NativeParallelMultiHashMap<int, int>(vertices.Length, Allocator.Temp);
				int num = 0;
				for (int i = 0; i < vertices.Length; i++)
				{
					float3 @float = vertices[i];
					float num2 = 1E-06f;
					float3 key = math.round(@float / num2) * num2;
					if (!nativeParallelHashMap.TryGetValue(key, out var item))
					{
						item = num;
						nativeParallelHashMap.Add(key, item);
						nativeParallelHashMap2.Add(item, @float);
						num++;
					}
					nativeParallelMultiHashMap.Add(item, i);
					pointIndexOfVertexIndex.Add(i, item);
				}
				for (int j = 0; j < num; j++)
				{
					int num3 = 0;
					int length = sparsedVerticesIndicesOfAllPoints.Length;
					if (nativeParallelMultiHashMap.TryGetFirstValue(j, out var item2, out var it))
					{
						do
						{
							sparsedVerticesIndicesOfAllPoints.Add(in item2);
							num3++;
						}
						while (nativeParallelMultiHashMap.TryGetNextValue(out item2, ref it));
						Point value = new Point
						{
							sparsedVerticesStart = length,
							sparsedVerticesL = num3,
							InitialPosition = nativeParallelHashMap2[j]
						};
						points.Add(in value);
					}
				}
				nativeParallelMultiHashMap.Dispose();
				nativeParallelHashMap2.Dispose();
				nativeParallelHashMap.Dispose();
			}
		}

		[BurstCompile(FloatPrecision.High, FloatMode.Strict)]
		private struct LoadFaces : IJob
		{
			[ReadOnly]
			public NativeArray<int>.ReadOnly triangles;

			[ReadOnly]
			public NativeArray<Point>.ReadOnly puntos;

			[ReadOnly]
			public NativeParallelHashMap<int, int>.ReadOnly pointIndexOfVertexIndex;

			public NativeArray<Face> faces;

			public void Execute()
			{
				int num = 0;
				for (int i = 0; i < triangles.Length; i += 3)
				{
					int key = triangles[i];
					int key2 = triangles[i + 1];
					int key3 = triangles[i + 2];
					Face value = default(Face);
					int num2 = pointIndexOfVertexIndex[key];
					int num3 = pointIndexOfVertexIndex[key2];
					int num4 = pointIndexOfVertexIndex[key3];
					value.puntos = new int3(num2, num3, num4);
					float3 initialPosition = puntos[num2].InitialPosition;
					float3 initialPosition2 = puntos[num3].InitialPosition;
					float3 initialPosition3 = puntos[num4].InitialPosition;
					float3 x = initialPosition2 - initialPosition;
					float3 y = initialPosition3 - initialPosition;
					float3 initialNormal = math.normalize(math.cross(x, y));
					value.initialNormal = initialNormal;
					float x2 = ComputeCornerAngle(initialPosition2 - initialPosition, initialPosition3 - initialPosition);
					float y2 = ComputeCornerAngle(initialPosition3 - initialPosition2, initialPosition - initialPosition2);
					float z = ComputeCornerAngle(initialPosition - initialPosition3, initialPosition2 - initialPosition3);
					value.angles = new float3(x2, y2, z);
					faces[num] = value;
					num++;
				}
			}

			private static float ComputeCornerAngle(float3 a, float3 b)
			{
				return math.acos(math.clamp(math.dot(math.normalize(a), math.normalize(b)), -1f, 1f));
			}
		}

		[BurstCompile(FloatPrecision.High, FloatMode.Strict)]
		private struct LoadWeights : IJob
		{
			private const float ignoreCustomNormalPow = 2f;

			private const float ignoreCalculedNormalPow = 3f;

			private const float exagerateCalculedNormalPow = 1f;

			[ReadOnly]
			public NativeArray<Color>.ReadOnly importedColores;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly importedVertex;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly importedNormals;

			[ReadOnly]
			public BoneIndexFlatConverter.FlatBoneList customSingleIgnore;

			[ReadOnly]
			public BoneIndexFlatConverter.IgnorarVgMaskingNativeFlat customInterceptingIgnore;

			[ReadOnly]
			public BoneIndexFlatConverter.IgnorarVgMaskingNativeFlat calculedInterceptingIgnore;

			[ReadOnly]
			public BoneIndexFlatConverter.IgnorarVgMaskingNativeFlat calculedManyIgnore;

			[ReadOnly]
			public BoneIndexFlatConverter.FlatBoneList calculedSingleExagerate;

			[ReadOnly]
			public NativeParallelMultiHashMap<int, BoneWeight1> allBoneWeightsPerVertIndex;

			public NativeArray<float2> customAndCalculedNormalsWeights;

			public void Execute()
			{
				for (int i = 0; i < importedColores.Length; i++)
				{
					customAndCalculedNormalsWeights[i] = new float2(1f - math.saturate(importedColores[i].r), 1f);
				}
				NativeArray<float> nativeArray = new NativeArray<float>(importedColores.Length, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
				for (int j = 0; j < customSingleIgnore.boneIndices.Length; j++)
				{
					int vg = customSingleIgnore.boneIndices[j];
					Clear(nativeArray);
					GetVertexGroupsWNormalized(vg, nativeArray, 2f);
					SetIgnoreCustomWs(nativeArray);
				}
				if (customInterceptingIgnore.mainGroups.Length > 0 && customInterceptingIgnore.mainGroups.Length == customInterceptingIgnore.maskGroups.Length)
				{
					MaskingCalcule(customInterceptingIgnore, trueToCustomFalseToCalculed: true, 2f);
				}
				if (calculedInterceptingIgnore.mainGroups.Length > 0 && calculedInterceptingIgnore.mainGroups.Length == calculedInterceptingIgnore.maskGroups.Length)
				{
					MaskingCalcule(calculedInterceptingIgnore, trueToCustomFalseToCalculed: false, 3f);
				}
				if (calculedManyIgnore.mainGroups.Length > 0)
				{
					NoMaskingCalcule(calculedManyIgnore, trueToCustomFalseToCalculed: false, 1f);
				}
				for (int k = 0; k < calculedSingleExagerate.boneIndices.Length; k++)
				{
					int vg2 = calculedSingleExagerate.boneIndices[k];
					Clear(nativeArray);
					GetVertexGroupsWNormalized(vg2, nativeArray, 1f);
					SetExagerateCalculedWs(nativeArray);
				}
				nativeArray.Dispose();
			}

			private void MaskingCalcule(BoneIndexFlatConverter.IgnorarVgMaskingNativeFlat masked, bool trueToCustomFalseToCalculed, float pow)
			{
				NativeArray<float> nativeArray = new NativeArray<float>(importedColores.Length, Allocator.Temp);
				NativeHashSet<int> mask = new NativeHashSet<int>(masked.allMaskIndices.Length, Allocator.Temp);
				for (int i = 0; i < masked.mainGroups.Length; i++)
				{
					float max = 0f;
					float min = 0f;
					int2 @int = masked.maskGroups[i];
					for (int j = 0; j < @int.y; j++)
					{
						int item = masked.allMaskIndices[@int.x + j];
						mask.Add(item);
					}
					int2 int2 = masked.mainGroups[i];
					for (int k = 0; k < int2.y; k++)
					{
						int num = masked.allMainIndices[int2.x + k];
						if (@int.y == 0)
						{
							mask.Add(num);
						}
						GetVertexGroupsWMult(num, nativeArray, mask, ref max, ref min);
					}
					NormalizeWs(nativeArray, max, min, pow);
					if (trueToCustomFalseToCalculed)
					{
						SetIgnoreCustomWs(nativeArray);
					}
					else
					{
						SetIgnoreCalculedWs(nativeArray);
					}
					mask.Clear();
					Clear(nativeArray);
				}
			}

			private void NoMaskingCalcule(BoneIndexFlatConverter.IgnorarVgMaskingNativeFlat masked, bool trueToCustomFalseToCalculed, float pow)
			{
				NativeArray<float> nativeArray = new NativeArray<float>(importedColores.Length, Allocator.Temp);
				for (int i = 0; i < masked.mainGroups.Length; i++)
				{
					float max = 0f;
					float min = 0f;
					int2 @int = masked.mainGroups[i];
					for (int j = 0; j < @int.y; j++)
					{
						int vg = masked.allMainIndices[@int.x + j];
						GetVertexGroupsWMult(vg, nativeArray, ref max, ref min);
					}
					NormalizeWs(nativeArray, max, min, pow);
					if (trueToCustomFalseToCalculed)
					{
						SetIgnoreCustomWs(nativeArray);
					}
					else
					{
						SetIgnoreCalculedWs(nativeArray);
					}
					Clear(nativeArray);
				}
			}

			private void SetIgnoreCustomWs(NativeArray<float> vgWs)
			{
				for (int i = 0; i < customAndCalculedNormalsWeights.Length; i++)
				{
					float2 @float = customAndCalculedNormalsWeights[i];
					float num = vgWs[i];
					customAndCalculedNormalsWeights[i] = new float2(@float.x * (1f - num), @float.y);
				}
			}

			private void SetIgnoreCalculedWs(NativeArray<float> vgWs)
			{
				for (int i = 0; i < customAndCalculedNormalsWeights.Length; i++)
				{
					float2 @float = customAndCalculedNormalsWeights[i];
					float num = vgWs[i];
					customAndCalculedNormalsWeights[i] = new float2(@float.x, @float.y * (1f - num));
				}
			}

			private void SetExagerateCalculedWs(NativeArray<float> vgWs)
			{
				for (int i = 0; i < customAndCalculedNormalsWeights.Length; i++)
				{
					float2 @float = customAndCalculedNormalsWeights[i];
					float s = vgWs[i];
					customAndCalculedNormalsWeights[i] = new float2(@float.x, math.lerp(@float.y, 1f, s));
				}
			}

			private void GetVertexGroupsWNormalized(int vg, NativeArray<float> vgWs, float pow)
			{
				float num = 0f;
				float num2 = 0f;
				for (int i = 0; i < vgWs.Length; i++)
				{
					if (!allBoneWeightsPerVertIndex.TryGetFirstValue(i, out var item, out var it))
					{
						continue;
					}
					do
					{
						if (item.boneIndex == vg)
						{
							vgWs[i] = item.weight;
							if (item.weight > num)
							{
								num = item.weight;
							}
							if (item.weight < num2)
							{
								num2 = item.weight;
							}
						}
					}
					while (allBoneWeightsPerVertIndex.TryGetNextValue(out item, ref it));
				}
				NormalizeWs(vgWs, num, num2, pow);
			}

			private void GetVertexGroupsWMult(int vg, NativeArray<float> vgWs, NativeHashSet<int> mask, ref float max, ref float min)
			{
				for (int i = 0; i < vgWs.Length; i++)
				{
					vgWs[i] = 0f;
					bool flag = false;
					if (allBoneWeightsPerVertIndex.TryGetFirstValue(i, out var item, out var it))
					{
						do
						{
							flag = mask.Contains(item.boneIndex);
						}
						while (!flag && allBoneWeightsPerVertIndex.TryGetNextValue(out item, ref it));
					}
					if (!flag || !allBoneWeightsPerVertIndex.TryGetFirstValue(i, out item, out it))
					{
						continue;
					}
					do
					{
						if (item.boneIndex == vg)
						{
							vgWs[i] += item.weight;
							if (item.weight > max)
							{
								max = item.weight;
							}
							if (item.weight < min)
							{
								min = item.weight;
							}
						}
					}
					while (allBoneWeightsPerVertIndex.TryGetNextValue(out item, ref it));
				}
			}

			private void GetVertexGroupsWMult(int vg, NativeArray<float> vgWs, ref float max, ref float min)
			{
				for (int i = 0; i < vgWs.Length; i++)
				{
					if (!allBoneWeightsPerVertIndex.TryGetFirstValue(i, out var item, out var it))
					{
						continue;
					}
					do
					{
						if (item.boneIndex == vg)
						{
							vgWs[i] += item.weight;
							if (item.weight > max)
							{
								max = item.weight;
							}
							if (item.weight < min)
							{
								min = item.weight;
							}
						}
					}
					while (allBoneWeightsPerVertIndex.TryGetNextValue(out item, ref it));
				}
			}

			private void NormalizeWs(NativeArray<float> vgWs, float max, float pow)
			{
				if (max <= 0f)
				{
					for (int i = 0; i < vgWs.Length; i++)
					{
						vgWs[i] = 0f;
					}
					return;
				}
				for (int j = 0; j < vgWs.Length; j++)
				{
					vgWs[j] = math.saturate(vgWs[j] / max);
					vgWs[j] = 1f - math.pow(1f - vgWs[j], pow);
				}
			}

			private void NormalizeWs(NativeArray<float> vgWs, float max, float min, float pow)
			{
				if (max <= min)
				{
					for (int i = 0; i < vgWs.Length; i++)
					{
						vgWs[i] = 0f;
					}
					return;
				}
				for (int j = 0; j < vgWs.Length; j++)
				{
					vgWs[j] = math.saturate(math.unlerp(min, max, vgWs[j]));
					vgWs[j] = 1f - math.pow(1f - vgWs[j], pow);
				}
			}

			private void Clear(NativeArray<float> vgWs)
			{
				for (int i = 0; i < vgWs.Length; i++)
				{
					vgWs[i] = 0f;
				}
			}
		}

		[BurstCompile(FloatPrecision.High, FloatMode.Strict)]
		private struct LoadVertices : IJob
		{
			public struct FaceCorner
			{
				public int faceIndex;

				public byte cornerIndex;
			}

			[ReadOnly]
			public NativeReference<bool> forzarCustomNormalsByAngle;

			[ReadOnly]
			public NativeReference<int>.ReadOnly vertexCount;

			[ReadOnly]
			public NativeArray<int>.ReadOnly triangles;

			[ReadOnly]
			public NativeArray<Face>.ReadOnly faces;

			[ReadOnly]
			public NativeArray<Point>.ReadOnly puntos;

			[ReadOnly]
			public NativeArray<int>.ReadOnly sparsedVerticesIndicesOfAllPoints;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly importedNormals;

			[ReadOnly]
			public NativeArray<float4>.ReadOnly importedCalculatedTangents;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly importedVertices;

			[ReadOnly]
			public NativeArray<float2>.ReadOnly customAndCalculedNormalsWeights;

			public NativeList<int2> sparsedFacesIndicesOfAllVerices;

			public NativeList<Vertice> vertices;

			private const float EPS = 0.0001f;

			private static readonly float3 forward = new float3(0f, 0f, 1f);

			public void Execute()
			{
				NativeParallelMultiHashMap<int, FaceCorner> nativeParallelMultiHashMap = new NativeParallelMultiHashMap<int, FaceCorner>(vertices.Length, Allocator.Temp);
				for (int i = 0; i < faces.Length; i++)
				{
					Face face = faces[i];
					Point point = puntos[face.puntos.x];
					Point point2 = puntos[face.puntos.y];
					Point point3 = puntos[face.puntos.z];
					for (int j = point.sparsedVerticesStart; j < point.sparsedVerticesStart + point.sparsedVerticesL; j++)
					{
						int key = sparsedVerticesIndicesOfAllPoints[j];
						nativeParallelMultiHashMap.Add(key, new FaceCorner
						{
							faceIndex = i,
							cornerIndex = 0
						});
					}
					for (int k = point2.sparsedVerticesStart; k < point2.sparsedVerticesStart + point2.sparsedVerticesL; k++)
					{
						int key2 = sparsedVerticesIndicesOfAllPoints[k];
						nativeParallelMultiHashMap.Add(key2, new FaceCorner
						{
							faceIndex = i,
							cornerIndex = 1
						});
					}
					for (int l = point3.sparsedVerticesStart; l < point3.sparsedVerticesStart + point3.sparsedVerticesL; l++)
					{
						int key3 = sparsedVerticesIndicesOfAllPoints[l];
						nativeParallelMultiHashMap.Add(key3, new FaceCorner
						{
							faceIndex = i,
							cornerIndex = 2
						});
					}
				}
				for (int m = 0; m < vertexCount.Value; m++)
				{
					int num = 0;
					int length = sparsedFacesIndicesOfAllVerices.Length;
					if (!nativeParallelMultiHashMap.TryGetFirstValue(m, out var item, out var it))
					{
						continue;
					}
					float3 x = default(float3);
					do
					{
						Face face2 = faces[item.faceIndex];
						byte cornerIndex = item.cornerIndex;
						x += face2.initialNormal * face2.angles[cornerIndex];
						sparsedFacesIndicesOfAllVerices.Add(new int2(item.faceIndex, cornerIndex));
						num++;
					}
					while (nativeParallelMultiHashMap.TryGetNextValue(out item, ref it));
					x = math.normalize(x);
					float3 @float = math.normalize(importedNormals[m]);
					float4 float2 = importedCalculatedTangents[m];
					float3 y = math.normalize(float2.xyz);
					float3 up = math.normalize(math.cross(@float, y) * float2.w);
					float3 v = @float - x;
					float3 float3 = math.mul(math.inverse(math.normalize(quaternion.LookRotationSafe(@float, up))), v);
					if (math.lengthsq(float3) > 0.0001f)
					{
						float num2 = customAndCalculedNormalsWeights[m].x;
						if (forzarCustomNormalsByAngle.Value)
						{
							float x2 = math.degrees(math.acos(math.clamp(math.dot(@float, x), -1f, 1f)));
							float x3 = math.saturate(math.unlerp(12f, 25f, x2));
							num2 = math.lerp(num2, 1f, InPow(x3, 2f));
						}
						float3 *= num2;
					}
					Vertice value = new Vertice
					{
						sparsedFacesStart = length,
						sparsedFacesL = num,
						artisticNormalOffset = float3
					};
					vertices.Add(in value);
				}
				nativeParallelMultiHashMap.Dispose();
			}

			private static float InPow(float x, float p)
			{
				if (x <= 0f)
				{
					return 0f;
				}
				if (x >= 1f)
				{
					return 1f;
				}
				if (p == 1f)
				{
					return x;
				}
				return math.pow(x, p);
			}

			private static float OutPow(float x, float p)
			{
				if (x <= 0f)
				{
					return 0f;
				}
				if (x >= 1f)
				{
					return 1f;
				}
				if (p == 1f)
				{
					return x;
				}
				return 1f - math.pow(1f - x, p);
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
		private struct UpdatePuntosPosition : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int>.ReadOnly sparsedVerticesIndicesOfAllPoints;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly currentVertices;

			public NativeArray<Point> puntos;

			public void Execute(int index)
			{
				Point value = puntos[index];
				float3 @float = new float3(0f, 0f, 0f);
				for (int i = value.sparsedVerticesStart; i < value.sparsedVerticesStart + value.sparsedVerticesL; i++)
				{
					@float += currentVertices[sparsedVerticesIndicesOfAllPoints[i]];
				}
				value.currentPosition = @float / value.sparsedVerticesL;
				puntos[index] = value;
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
		private struct CalculeFaceNormal : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<Point>.ReadOnly puntos;

			public NativeArray<Face> faces;

			public void Execute(int index)
			{
				Face value = faces[index];
				Point point = puntos[value.puntos.x];
				Point point2 = puntos[value.puntos.y];
				Point point3 = puntos[value.puntos.z];
				float3 x = point2.currentPosition - point.currentPosition;
				float3 y = point3.currentPosition - point.currentPosition;
				value.currentNormal = math.normalize(math.cross(x, y));
				faces[index] = value;
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
		private struct GenerateVertexNormalsSimple : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int2>.ReadOnly sparsedFacesIndicesOfAllVerices;

			[ReadOnly]
			public NativeArray<Face>.ReadOnly faces;

			[ReadOnly]
			public NativeArray<Vertice>.ReadOnly vertices;

			[ReadOnly]
			public NativeReference<float3x3>.ReadOnly objectToLocal;

			[WriteOnly]
			public NativeArray<float3> normalesCalculadasLocalSpace;

			public void Execute(int index)
			{
				Vertice vertice = vertices[index];
				float3 x = new float3(0f, 0f, 0f);
				for (int i = vertice.sparsedFacesStart; i < vertice.sparsedFacesStart + vertice.sparsedFacesL; i++)
				{
					int2 @int = sparsedFacesIndicesOfAllVerices[i];
					Face face = faces[@int.x];
					float num = face.angles[@int.y];
					x += face.currentNormal * num;
				}
				x = math.normalize(x);
				normalesCalculadasLocalSpace[index] = math.mul(objectToLocal.Value, x);
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
		private struct GenerateVertexNormals : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int2>.ReadOnly sparsedFacesIndicesOfAllVerices;

			[ReadOnly]
			public NativeArray<Face>.ReadOnly faces;

			[ReadOnly]
			public NativeArray<Vertice>.ReadOnly vertices;

			[ReadOnly]
			public NativeReference<float3x3>.ReadOnly objectToLocalRot;

			[ReadOnly]
			public NativeArray<float2>.ReadOnly customAndCalculedNormalsWeights;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly skinnedPositions;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly skinnedNormals;

			[ReadOnly]
			public NativeArray<float4>.ReadOnly skinnedCalculedTangents;

			[WriteOnly]
			public NativeArray<float3> normalesCalculadasLocalSpace;

			private static readonly float3 forward = new float3(0f, 0f, 1f);

			private const float EPS = 0.0001f;

			private const float AlmostOne = 0.9999f;

			public void Execute(int index)
			{
				float3x3 value = objectToLocalRot.Value;
				Vertice vertice = vertices[index];
				float2 @float = customAndCalculedNormalsWeights[index];
				float3 x = 0;
				for (int i = vertice.sparsedFacesStart; i < vertice.sparsedFacesStart + vertice.sparsedFacesL; i++)
				{
					int2 @int = sparsedFacesIndicesOfAllVerices[i];
					Face face = faces[@int.x];
					x += face.currentNormal * face.angles[@int.y];
				}
				float3 x2 = skinnedNormals[index];
				x = math.normalize(x);
				float y = @float.y;
				if (y > 0.0001f)
				{
					float3 x3 = math.normalize(skinnedNormals[index]);
					float4 float2 = skinnedCalculedTangents[index];
					float3 y2 = math.normalize(float2.xyz);
					float3 up = math.normalize(math.cross(x3, y2) * float2.w);
					float3 float3 = math.mul(quaternion.LookRotation(x3, up), vertice.artisticNormalOffset);
					x = math.normalize(x + float3);
				}
				x = ((y > 0.9999f) ? x : math.normalize(math.lerp(x2, x, y)));
				normalesCalculadasLocalSpace[index] = math.mul(value, x);
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
		private struct SmoothCalculedsharedNormals : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int>.ReadOnly sparsedVerticesIndicesOfAllPoints;

			[ReadOnly]
			public NativeArray<Point>.ReadOnly puntos;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3> normalesCalculadasLocalSpace;

			public void Execute(int index)
			{
				Point point = puntos[index];
				int sparsedVerticesL = point.sparsedVerticesL;
				if (sparsedVerticesL >= 2)
				{
					float3 x = 0;
					int sparsedVerticesStart = point.sparsedVerticesStart;
					int num = sparsedVerticesStart + sparsedVerticesL;
					for (int i = sparsedVerticesStart; i < num; i++)
					{
						int index2 = sparsedVerticesIndicesOfAllPoints[i];
						float3 @float = normalesCalculadasLocalSpace[index2];
						x += @float;
					}
					x = math.normalize(x);
					for (int j = sparsedVerticesStart; j < num; j++)
					{
						int index3 = sparsedVerticesIndicesOfAllPoints[j];
						normalesCalculadasLocalSpace[index3] = x;
					}
				}
			}
		}

		private struct TestDrawVertexNormals : IJob
		{
			[ReadOnly]
			public NativeArray<int2>.ReadOnly sparsedFacesIndicesOfAllVerices;

			[ReadOnly]
			public NativeArray<Face>.ReadOnly faces;

			[ReadOnly]
			public NativeArray<Vertice>.ReadOnly vertices;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly normalesCalculadas;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly currentVerticesPosition;

			[ReadOnly]
			public NativeReference<float4x4>.ReadOnly objectToWorld;

			[ReadOnly]
			public NativeReference<float4x4>.ReadOnly objectToLocal;

			public void Execute()
			{
				for (int i = 0; i < normalesCalculadas.Length; i++)
				{
					float3 @float = currentVerticesPosition[i];
					Debug.DrawRay(dir: normalesCalculadas[i] * 0.2f, start: @float, color: Color.cyan, duration: 0f, depthTest: true);
					_ = vertices[i];
				}
			}
		}

		[Serializable]
		public class IgnorarVgNames : IgnorarVg<string>
		{
		}

		[Serializable]
		public class IgnorarVg<T>
		{
			public T[] mains;
		}

		[Serializable]
		public class IgnorarVgMaskingNames : IgnorarVgMasking<string>
		{
		}

		[Serializable]
		public class IgnorarVgMasking<T>
		{
			public T[] mains;

			public T[] mask;
		}

		private static class BoneIndexFlatConverter
		{
			public struct IgnorarVgMaskingNativeFlat : IDisposable
			{
				public NativeArray<int> allMainIndices;

				public NativeArray<int> allMaskIndices;

				public NativeArray<int2> mainGroups;

				public NativeArray<int2> maskGroups;

				public void Dispose()
				{
					if (allMainIndices.IsCreated)
					{
						allMainIndices.Dispose();
					}
					if (allMaskIndices.IsCreated)
					{
						allMaskIndices.Dispose();
					}
					if (mainGroups.IsCreated)
					{
						mainGroups.Dispose();
					}
					if (maskGroups.IsCreated)
					{
						maskGroups.Dispose();
					}
				}
			}

			public struct FlatBoneList : IDisposable
			{
				public NativeArray<int> boneIndices;

				public void Dispose()
				{
					if (boneIndices.IsCreated)
					{
						boneIndices.Dispose();
					}
				}
			}

			public static FlatBoneList ToNativeFlat(List<string> list, Func<string, int> IndexDeBone)
			{
				NativeArray<int> boneIndices = new NativeArray<int>(list.Count, Allocator.Persistent);
				for (int i = 0; i < list.Count; i++)
				{
					boneIndices[i] = IndexDeBone(list[i]);
				}
				return new FlatBoneList
				{
					boneIndices = boneIndices
				};
			}

			public static IgnorarVgMaskingNativeFlat ToNativeMaskingFlat(List<IgnorarVgMaskingNames> list, Func<string, int> IndexDeBone)
			{
				List<int> list2 = new List<int>();
				List<int> list3 = new List<int>();
				List<int2> list4 = new List<int2>();
				List<int2> list5 = new List<int2>();
				foreach (IgnorarVgMaskingNames item in list)
				{
					int count = list2.Count;
					if (item.mains != null && item.mains.Length != 0)
					{
						string[] mains = item.mains;
						foreach (string arg in mains)
						{
							list2.Add(IndexDeBone(arg));
						}
						list4.Add(new int2(count, item.mains.Length));
					}
					else
					{
						list4.Add(new int2(count, 0));
					}
					int count2 = list3.Count;
					if (item.mask != null && item.mask.Length != 0)
					{
						string[] mains = item.mask;
						foreach (string arg2 in mains)
						{
							list3.Add(IndexDeBone(arg2));
						}
						list5.Add(new int2(count2, item.mask.Length));
					}
					else
					{
						list5.Add(new int2(count2, 0));
					}
				}
				int num = math.max(list4.Count, list5.Count);
				while (list4.Count < num)
				{
					list4.Add(new int2(0, 0));
				}
				while (list5.Count < num)
				{
					list5.Add(new int2(0, 0));
				}
				return new IgnorarVgMaskingNativeFlat
				{
					allMainIndices = new NativeArray<int>(list2.ToArray(), Allocator.Persistent),
					allMaskIndices = new NativeArray<int>(list3.ToArray(), Allocator.Persistent),
					mainGroups = new NativeArray<int2>(list4.ToArray(), Allocator.Persistent),
					maskGroups = new NativeArray<int2>(list5.ToArray(), Allocator.Persistent)
				};
			}

			public static IgnorarVgMaskingNativeFlat ToNativeFlatMany(List<IgnorarVgNames> list, Func<string, int> IndexDeBone)
			{
				List<int> list2 = new List<int>();
				List<int2> list3 = new List<int2>();
				foreach (IgnorarVgNames item in list)
				{
					int count = list2.Count;
					string[] mains = item.mains;
					foreach (string arg in mains)
					{
						list2.Add(IndexDeBone(arg));
					}
					list3.Add(new int2(count, item.mains.Length));
				}
				return new IgnorarVgMaskingNativeFlat
				{
					allMainIndices = new NativeArray<int>(list2.ToArray(), Allocator.Persistent),
					allMaskIndices = new NativeArray<int>(0, Allocator.Persistent),
					mainGroups = new NativeArray<int2>(list3.ToArray(), Allocator.Persistent),
					maskGroups = new NativeArray<int2>(0, Allocator.Persistent)
				};
			}
		}

		private sealed class ClaudeGpuNormalsKernel : IDisposable
		{
			private const string ShaderPath = "ClaudeGpuSkinNormals";

			private const int Group = 64;

			private readonly SkinnedMeshRenderer m_smr;

			private readonly List<ComputeBuffer> m_buffers = new List<ComputeBuffer>();

			private ComputeShader m_cs;

			private int m_weld;

			private int m_face;

			private int m_vertex;

			private int m_vertexSimple;

			private int m_store;

			private int m_pointCount;

			private int m_faceCount;

			private int m_vertexCount;

			private GraphicsBuffer m_vb;

			public GraphicsBuffer VertexBuffer => m_vb;

			public int MeshVertexCount => m_vertexCount;

			private ClaudeGpuNormalsKernel(SkinnedMeshRenderer smr)
			{
				m_smr = smr;
			}

			public static ClaudeGpuNormalsKernel Create(SkinnedMeshRenderer smr, Calculator calc, out string failure)
			{
				failure = Validate(smr, calc);
				if (failure != null)
				{
					return null;
				}
				ClaudeGpuNormalsKernel kernel = new ClaudeGpuNormalsKernel(smr);
				try
				{
					kernel.Build(calc);
					return kernel;
				}
				catch
				{
					kernel.Dispose();
					throw;
				}
			}

			private static string Validate(SkinnedMeshRenderer smr, Calculator calc)
			{
				if (!SystemInfo.supportsComputeShaders)
				{
					return "compute shaders unsupported";
				}
				if (Resources.Load<ComputeShader>(ShaderPath) == null)
				{
					return "Resources/ClaudeGpuSkinNormals.compute not found";
				}
				if (smr == null || smr.sharedMesh == null)
				{
					return "missing SkinnedMeshRenderer or sharedMesh";
				}
				int expectedCount = calc.vertexCount.Value;
				int meshCount = smr.sharedMesh.vertexCount;
				if (expectedCount != meshCount)
				{
					return $"vertex count mismatch (calc={expectedCount}, mesh={meshCount})";
				}
				if (calc.vertices.Length != expectedCount)
				{
					return $"vertex table mismatch (delta={expectedCount - calc.vertices.Length})";
				}
				if (!calc.puntos.IsCreated || calc.puntos.Length == 0 ||
					!calc.faces.IsCreated || calc.faces.Length == 0 ||
					!calc.customAndCalculedNormalsWeights.IsCreated || calc.customAndCalculedNormalsWeights.Length != expectedCount ||
					!calc.ClaudePointVertices.IsCreated || calc.ClaudePointVertices.Length == 0 ||
					!calc.ClaudeVertexFaces.IsCreated || calc.ClaudeVertexFaces.Length == 0)
				{
					return "empty or uninitialized calculator topology buffers";
				}
				return null;
			}

			private void Build(Calculator calc)
			{
				m_smr.vertexBufferTarget |= GraphicsBuffer.Target.Raw;
				m_cs = UnityEngine.Object.Instantiate(Resources.Load<ComputeShader>(ShaderPath));
				m_weld = m_cs.FindKernel("WeldPoints");
				m_face = m_cs.FindKernel("FaceNormals");
				m_vertex = m_cs.FindKernel("VertexNormals");
				m_vertexSimple = m_cs.FindKernel("VertexNormalsSimple");
				m_store = m_cs.FindKernel("SmoothStore");

				m_pointCount = calc.puntos.Length;
				m_faceCount = calc.faces.Length;
				m_vertexCount = calc.vertices.Length;

				ComputeBuffer pointsBuf = Upload(calc.puntos);
				ComputeBuffer pointVertsBuf = Upload(calc.ClaudePointVertices);
				ComputeBuffer facesBuf = Upload(calc.faces);
				ComputeBuffer verticesBuf = Upload(calc.vertices);
				ComputeBuffer vertexFacesBuf = Upload(calc.ClaudeVertexFaces);
				ComputeBuffer weightsBuf = Upload(calc.customAndCalculedNormalsWeights);

				ComputeBuffer pointPosBuf = Scratch(m_pointCount);
				ComputeBuffer faceNormalsBuf = Scratch(m_faceCount);
				ComputeBuffer gatheredNormalsBuf = Scratch(m_vertexCount);

				m_cs.SetInt("_PointCount", m_pointCount);
				m_cs.SetInt("_FaceCount", m_faceCount);
				m_cs.SetInt("_VertexCount", m_vertexCount);

				m_cs.SetBuffer(m_weld, "_Points", pointsBuf);
				m_cs.SetBuffer(m_weld, "_PointVertices", pointVertsBuf);
				m_cs.SetBuffer(m_weld, "_PointPositions", pointPosBuf);

				m_cs.SetBuffer(m_face, "_Faces", facesBuf);
				m_cs.SetBuffer(m_face, "_PointPositions", pointPosBuf);
				m_cs.SetBuffer(m_face, "_FaceNormals", faceNormalsBuf);

				int[] vertexKernels = new int[] { m_vertex, m_vertexSimple };
				for (int i = 0; i < vertexKernels.Length; i++)
				{
					int k = vertexKernels[i];
					m_cs.SetBuffer(k, "_Vertices", verticesBuf);
					m_cs.SetBuffer(k, "_VertexFaces", vertexFacesBuf);
					m_cs.SetBuffer(k, "_Faces", facesBuf);
					m_cs.SetBuffer(k, "_FaceNormals", faceNormalsBuf);
					m_cs.SetBuffer(k, "_GatheredNormals", gatheredNormalsBuf);
				}
				m_cs.SetBuffer(m_vertex, "_Weights", weightsBuf);

				m_cs.SetBuffer(m_store, "_Points", pointsBuf);
				m_cs.SetBuffer(m_store, "_PointVertices", pointVertsBuf);
				m_cs.SetBuffer(m_store, "_GatheredNormals", gatheredNormalsBuf);
			}

			private ComputeBuffer Upload<T>(NativeArray<T> data) where T : struct
			{
				ComputeBuffer buf = new ComputeBuffer(data.Length, Marshal.SizeOf<T>());
				buf.SetData(data);
				m_buffers.Add(buf);
				return buf;
			}

			private ComputeBuffer Scratch(int count)
			{
				ComputeBuffer buf = new ComputeBuffer(count, 12);
				m_buffers.Add(buf);
				return buf;
			}

			public bool Acquire(bool simple, out int stride, out string failure)
			{
				stride = 0;
				failure = null;
				m_vb?.Dispose();
				m_vb = (m_smr != null) ? m_smr.GetVertexBuffer() : null;
				if (m_vb == null)
				{
					return false;
				}
				stride = m_vb.stride;
				if (!((simple && stride == 24) || stride == 40))
				{
					failure = $"unexpected vertex buffer stride {stride} (simple={simple})";
					m_vb.Dispose();
					m_vb = null;
					return false;
				}
				if (m_vb.count < m_vertexCount)
				{
					failure = $"vertex buffer count {m_vb.count} < expected {m_vertexCount}";
					m_vb.Dispose();
					m_vb = null;
					return false;
				}
				return true;
			}

			public void Run(bool simple)
			{
				int vertexKernel = simple ? m_vertexSimple : m_vertex;
				m_cs.SetInt("_VertexBufferStride", m_vb.stride);
				m_cs.SetBuffer(m_weld, "_VertexBuffer", m_vb);
				if (!simple)
				{
					m_cs.SetBuffer(m_vertex, "_VertexBuffer", m_vb);
				}
				m_cs.SetBuffer(m_store, "_VertexBuffer", m_vb);

				Profiler.BeginSample("ClaudeGpuSkinNormals");
				m_cs.Dispatch(m_weld, Groups(m_pointCount), 1, 1);
				m_cs.Dispatch(m_face, Groups(m_faceCount), 1, 1);
				m_cs.Dispatch(vertexKernel, Groups(m_vertexCount), 1, 1);
				m_cs.Dispatch(m_store, Groups(m_pointCount), 1, 1);
				Profiler.EndSample();
			}

			private static int Groups(int count)
			{
				return (count + Group - 1) / Group;
			}

			public void Dispose()
			{
				for (int i = 0; i < m_buffers.Count; i++)
				{
					m_buffers[i]?.Release();
				}
				m_buffers.Clear();
				m_vb?.Dispose();
				m_vb = null;
				if (m_cs != null)
				{
					if (Application.isPlaying)
					{
						UnityEngine.Object.Destroy(m_cs);
					}
					else
					{
						UnityEngine.Object.DestroyImmediate(m_cs);
					}
					m_cs = null;
				}
			}
		}

		public static bool ClaudeGpuNormals = true;

		public static bool ClaudeKill;

		public static int ClaudeNormalThrottle = 1;

		private ClaudeGpuNormalsKernel m_claudeGpu;

		private string m_claudeGpuFailure;

		private bool m_claudeGpuPending;

		private int m_claudeGpuFrames;

		private int m_claudeGpuStride;

		public bool forzarCustomNormalsIfDramaticCustomNormal = true;

		public bool useSimpleCalcule;

		private SkinnedMeshRenderer m_SkinnedMeshRenderer;

		private IWorkingNormalRecalculableMesh m_workingMesh;

		[SerializeField]
		private Calculator m_Calculator;

		private JobHandle? m_lastJob;

		public List<string> customNormalsVGIgnoreV3 = new List<string>();

		public List<IgnorarVgMaskingNames> customNormalsVGIgnoreInterceptingV3 = new List<IgnorarVgMaskingNames>();

		public List<IgnorarVgMaskingNames> calculedNormalsVGIgnoreInterceptingV3 = new List<IgnorarVgMaskingNames>();

		public List<IgnorarVgNames> calculedNormalsVGIgnoreManyV3 = new List<IgnorarVgNames>();

		public List<string> calculedNormalsVGExagerate = new List<string>();

		private bool m_updateToGpuFrame;

		private TvalleUpdateNormalsKernel m_gpuDispacher;

		private bool m_stared;

		public IWorkingNormalRecalculableMesh workingMesh => m_workingMesh;

		public bool isStared => m_stared;

		public void Awake()
		{
			m_SkinnedMeshRenderer = GetComponentInParent<SkinnedMeshRenderer>();
			m_workingMesh = GetComponentInParent<IWorkingNormalRecalculableMesh>();
			m_gpuDispacher = new TvalleUpdateNormalsKernel(m_SkinnedMeshRenderer, "UpdateNormalsInGpu", "ReplaceNormals");
		}

		private void Start()
		{
			if (!m_workingMesh.isInitiated)
			{
				m_workingMesh.Initiate();
			}
			m_Calculator = new Calculator(customNormalsVGIgnoreV3, customNormalsVGIgnoreInterceptingV3, calculedNormalsVGIgnoreInterceptingV3, calculedNormalsVGIgnoreManyV3, calculedNormalsVGExagerate, m_SkinnedMeshRenderer, m_workingMesh);
			m_Calculator.Init(forzarCustomNormalsIfDramaticCustomNormal);
			m_stared = true;
		}

		private void OnEnable()
		{
			RenderPipelineManager.beginFrameRendering -= OnPreVertExmotionPass;
			RenderPipelineManager.beginFrameRendering += OnPreVertExmotionPass;
		}

		private void OnDisable()
		{
			RenderPipelineManager.beginFrameRendering -= OnPreVertExmotionPass;
			Complete();
		}

		private void OnBecameInvisible()
		{
			RenderPipelineManager.beginFrameRendering -= OnPreVertExmotionPass;
		}

		private void OnBecameVisible()
		{
			RenderPipelineManager.beginFrameRendering -= OnPreVertExmotionPass;
			RenderPipelineManager.beginFrameRendering += OnPreVertExmotionPass;
		}

		private void OnDestroy()
		{
			Complete();
			m_Calculator?.Dispose();
			m_gpuDispacher?.Dispose();
			ClaudeDisposeGpu();
		}

		private bool ClaudeGpuReady()
		{
			if (m_claudeGpu != null)
			{
				return true;
			}
			if (m_claudeGpuFailure != null || !m_stared || m_Calculator == null)
			{
				return false;
			}
			try
			{
				m_claudeGpu = ClaudeGpuNormalsKernel.Create(m_SkinnedMeshRenderer, m_Calculator, out var failure);
				if (m_claudeGpu == null)
				{
					ClaudeGpuFail(failure);
				}
			}
			catch (Exception ex)
			{
				ClaudeGpuFail(ex.GetType().Name + ": " + ex.Message);
			}
			return m_claudeGpu != null;
		}

		private void ClaudeGpuFail(string reason)
		{
			m_claudeGpuFailure = reason ?? "unknown GPU normals failure";
			ClaudeDisposeGpu();
			Debug.LogWarning("[ClaudeGpuSkinNormals] Falling back to CPU for '" + ClaudeSkinName() + "': " + m_claudeGpuFailure, this);
		}

		private void ClaudeDisposeGpu()
		{
			m_claudeGpu?.Dispose();
			m_claudeGpu = null;
		}

		private string ClaudeSkinName()
		{
			if (m_SkinnedMeshRenderer != null)
			{
				return m_SkinnedMeshRenderer.name;
			}
			return base.name;
		}

		private bool ClaudeScheduleGpu()
		{
			if (!ClaudeGpuNormals)
			{
				return false;
			}
			if (!ClaudeGpuReady())
			{
				return false;
			}
			m_claudeGpuPending = true;
			return true;
		}

		private void ClaudeRenderHook()
		{
			if (!m_claudeGpuPending)
			{
				return;
			}
			m_claudeGpuPending = false;
			if (m_claudeGpu == null)
			{
				return;
			}
			string failure = null;
			bool ran = false;
			try
			{
				if (m_claudeGpu.Acquire(useSimpleCalcule, out m_claudeGpuStride, out failure))
				{
					m_claudeGpu.Run(useSimpleCalcule);
					ran = true;
				}
			}
			catch (Exception ex)
			{
				failure = ex.GetType().Name + ": " + ex.Message;
			}
			if (failure != null)
			{
				ClaudeGpuFail(failure);
			}
			else if (ran)
			{
				m_claudeGpuFrames++;
			}
		}

		private void OnPreVertExmotionPass(ScriptableRenderContext ctx, Camera[] cams)
		{
			ClaudeRenderHook();
			Complete();
			if (m_updateToGpuFrame)
			{
				m_gpuDispacher.VBufferUpdate(m_Calculator.currentNormalsSkinnedSpace);
			}
			m_updateToGpuFrame = false;
		}

		public JobHandle Schedule(JobHandle dependOn)
		{
			if (ClaudeKill)
			{
				return dependOn;
			}
			if (ClaudeNormalThrottle > 1 && Time.frameCount % ClaudeNormalThrottle != 0)
			{
				return dependOn;
			}
			if (ClaudeScheduleGpu())
			{
				return dependOn;
			}
			Complete();
			dependOn = m_workingMesh.UpdateCurrentVertices(dependOn);
			dependOn = ((!useSimpleCalcule) ? m_Calculator.RecalculateComplex(m_workingMesh.currentVertices, m_workingMesh.currentNormals, m_workingMesh.currentTangents, dependOn) : m_Calculator.RecalculateSimple(m_workingMesh.currentVertices, m_workingMesh.currentNormals, m_workingMesh.currentTangents, dependOn));
			m_lastJob = dependOn;
			m_workingMesh.RegisterCurrentVerticesReader(dependOn);
			return dependOn;
		}

		public void Complete()
		{
			if (m_lastJob.HasValue)
			{
				m_lastJob.Value.Complete();
				m_updateToGpuFrame = true;
			}
			m_lastJob = null;
		}
	}
}
