using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.Triangles.SkinningShaping
{
	internal class UsersData : IDisposable
	{
		[BurstCompile]
		internal struct LoadVertexOfTriangle : IJob
		{
			[ReadOnly]
			public NativeArray<int>.ReadOnly newUsers;

			[ReadOnly]
			public NativeArray<int> triangleIndices;

			[ReadOnly]
			public NativeArray<int>.ReadOnly meshTriangles;

			[WriteOnly]
			public NativeArray<int3> vertexIndices;

			public void Execute()
			{
				for (int i = 0; i < newUsers.Length; i++)
				{
					int index = newUsers[i];
					int num = triangleIndices[index] * 3;
					int x = meshTriangles[num];
					int y = meshTriangles[num + 1];
					int z = meshTriangles[num + 2];
					vertexIndices[index] = new int3(x, y, z);
				}
			}
		}

		[BurstCompile]
		internal struct LoadVertexData<TValue> : IJob where TValue : unmanaged
		{
			[ReadOnly]
			public NativeArray<int>.ReadOnly newUsers;

			[ReadOnly]
			public NativeArray<int3> vertexIndices;

			[ReadOnly]
			public NativeParallelMultiHashMap<int, TValue> allDataDeVertices;

			public NativeParallelMultiHashMap<int, TValue> userDataVerte0;

			public NativeParallelMultiHashMap<int, TValue> userDataVerte1;

			public NativeParallelMultiHashMap<int, TValue> userDataVerte2;

			public void Execute()
			{
				for (int i = 0; i < newUsers.Length; i++)
				{
					int num = newUsers[i];
					int3 @int = vertexIndices[num];
					int x = @int.x;
					int y = @int.y;
					int z = @int.z;
					userDataVerte0.Remove(num);
					userDataVerte1.Remove(num);
					userDataVerte2.Remove(num);
					if (allDataDeVertices.TryGetFirstValue(x, out var item, out var it))
					{
						do
						{
							userDataVerte0.Add(num, item);
						}
						while (allDataDeVertices.TryGetNextValue(out item, ref it));
					}
					if (allDataDeVertices.TryGetFirstValue(y, out var item2, out var it2))
					{
						do
						{
							userDataVerte1.Add(num, item2);
						}
						while (allDataDeVertices.TryGetNextValue(out item2, ref it2));
					}
					if (allDataDeVertices.TryGetFirstValue(z, out var item3, out var it3))
					{
						do
						{
							userDataVerte2.Add(num, item3);
						}
						while (allDataDeVertices.TryGetNextValue(out item3, ref it3));
					}
				}
			}
		}

		public NativeArray<int> triangleIndices;

		public NativeArray<int3> vertexIndices;

		public NativeParallelMultiHashMap<int, BoneWeight1> skinningDataVertex0;

		public NativeParallelMultiHashMap<int, BoneWeight1> skinningDataVertex1;

		public NativeParallelMultiHashMap<int, BoneWeight1> skinningDataVertex2;

		public NativeParallelMultiHashMap<int, ShapeVertexData> shapingDataVertex0;

		public NativeParallelMultiHashMap<int, ShapeVertexData> shapingDataVertex1;

		public NativeParallelMultiHashMap<int, ShapeVertexData> shapingDataVertex2;

		public NativeArray<float3> barycentricsCoordinates;

		public NativeArray<quaternion> triangleDeltaRotations;

		public NativeArray<float3> triangleDeltaPositions;

		public NativeArray<float3> worldPosition;

		public NativeArray<quaternion> worldRotation;

		public NativeArray<float3> worldScale;

		private static ProfilerMarker CreateNewNativeMultiHashMaps = new ProfilerMarker("LocalSystemSkinAndShapeTransformToTriangleSurface.UsersData.NewNativeMultiHashMaps");

		public void Dispose()
		{
			if (triangleIndices.IsCreated)
			{
				triangleIndices.Dispose();
			}
			if (vertexIndices.IsCreated)
			{
				vertexIndices.Dispose();
			}
			if (skinningDataVertex0.IsCreated)
			{
				skinningDataVertex0.Dispose();
			}
			if (skinningDataVertex1.IsCreated)
			{
				skinningDataVertex1.Dispose();
			}
			if (skinningDataVertex2.IsCreated)
			{
				skinningDataVertex2.Dispose();
			}
			if (shapingDataVertex0.IsCreated)
			{
				shapingDataVertex0.Dispose();
			}
			if (shapingDataVertex1.IsCreated)
			{
				shapingDataVertex1.Dispose();
			}
			if (shapingDataVertex2.IsCreated)
			{
				shapingDataVertex2.Dispose();
			}
			if (barycentricsCoordinates.IsCreated)
			{
				barycentricsCoordinates.Dispose();
			}
			if (triangleDeltaRotations.IsCreated)
			{
				triangleDeltaRotations.Dispose();
			}
			if (triangleDeltaPositions.IsCreated)
			{
				triangleDeltaPositions.Dispose();
			}
			if (worldPosition.IsCreated)
			{
				worldPosition.Dispose();
			}
			if (worldRotation.IsCreated)
			{
				worldRotation.Dispose();
			}
			if (worldScale.IsCreated)
			{
				worldScale.Dispose();
			}
		}

		public void SetInitialData(int index, int triangleIndice)
		{
			triangleIndices[index] = triangleIndice;
		}

		public void SetConfigData(int index, float3 barycentricCoordinates, quaternion deltaRotation, float3 deltaPosition)
		{
			barycentricsCoordinates[index] = barycentricCoordinates;
			triangleDeltaRotations[index] = deltaRotation;
			triangleDeltaPositions[index] = deltaPosition;
		}

		public void OnUsersChanged(LocalSystemSkinAndShapeTransformToTriangleSurface systema, int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount, NativeArray<int> newUsersIndexes, int newUsersIndexesCount)
		{
			NativeArray<int> to = new NativeArray<int>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<int3> to2 = new NativeArray<int3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeParallelMultiHashMap<int, BoneWeight1> to3 = new NativeParallelMultiHashMap<int, BoneWeight1>(2, Allocator.Persistent);
			NativeParallelMultiHashMap<int, BoneWeight1> to4 = new NativeParallelMultiHashMap<int, BoneWeight1>(2, Allocator.Persistent);
			NativeParallelMultiHashMap<int, BoneWeight1> to5 = new NativeParallelMultiHashMap<int, BoneWeight1>(2, Allocator.Persistent);
			NativeParallelMultiHashMap<int, ShapeVertexData> to6 = new NativeParallelMultiHashMap<int, ShapeVertexData>(2, Allocator.Persistent);
			NativeParallelMultiHashMap<int, ShapeVertexData> to7 = new NativeParallelMultiHashMap<int, ShapeVertexData>(2, Allocator.Persistent);
			NativeParallelMultiHashMap<int, ShapeVertexData> to8 = new NativeParallelMultiHashMap<int, ShapeVertexData>(2, Allocator.Persistent);
			NativeArray<float3> to9 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to10 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to11 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to12 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to13 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to14 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(triangleIndices, to, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(vertexIndices, to2, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(MoverMultiHashMapIndexKeyDataBoneWeight(skinningDataVertex0, to3, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(MoverMultiHashMapIndexKeyDataBoneWeight(skinningDataVertex1, to4, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(MoverMultiHashMapIndexKeyDataBoneWeight(skinningDataVertex2, to5, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(MoverMultiHashMapIndexKeyDataShapeVertexData(shapingDataVertex0, to6, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(MoverMultiHashMapIndexKeyDataShapeVertexData(shapingDataVertex1, to7, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(MoverMultiHashMapIndexKeyDataShapeVertexData(shapingDataVertex2, to8, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(barycentricsCoordinates, to9, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(triangleDeltaRotations, to10, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(triangleDeltaPositions, to11, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(worldPosition, to12, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(worldRotation, to13, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(worldScale, to14, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList).Complete();
				}
				Dispose();
			}
			triangleIndices = to;
			vertexIndices = to2;
			skinningDataVertex0 = to3;
			skinningDataVertex1 = to4;
			skinningDataVertex2 = to5;
			shapingDataVertex0 = to6;
			shapingDataVertex1 = to7;
			shapingDataVertex2 = to8;
			barycentricsCoordinates = to9;
			triangleDeltaRotations = to10;
			triangleDeltaPositions = to11;
			worldPosition = to12;
			worldRotation = to13;
			worldScale = to14;
			static JobHandle MoverMultiHashMapIndexKeyDataBoneWeight(NativeParallelMultiHashMap<int, BoneWeight1> from, NativeParallelMultiHashMap<int, BoneWeight1> to15, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
			{
				if (!UsuariosDeSystemaHandlesSub.MoverMultiHashMapIndexKeyDataIsValid(from, to15, fromToCount))
				{
					return dependsOn;
				}
				if (copyOtherData)
				{
					dependsOn = UsuariosDeSystemaHandlesSub.GetJobCopyDataMultiHashMap(from, to15).Schedule(dependsOn);
				}
				dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveMultiHashMapIndexKeyDataFromTo(from, to15, formTo, fromToCount).Schedule(dependsOn);
				return dependsOn;
			}
			static JobHandle MoverMultiHashMapIndexKeyDataShapeVertexData(NativeParallelMultiHashMap<int, ShapeVertexData> from, NativeParallelMultiHashMap<int, ShapeVertexData> to15, NativeArray<int2> formTo, int fromToCount, JobHandle dependsOn = default(JobHandle), bool copyOtherData = false)
			{
				if (!UsuariosDeSystemaHandlesSub.MoverMultiHashMapIndexKeyDataIsValid(from, to15, fromToCount))
				{
					return dependsOn;
				}
				if (copyOtherData)
				{
					dependsOn = UsuariosDeSystemaHandlesSub.GetJobCopyDataMultiHashMap(from, to15).Schedule(dependsOn);
				}
				dependsOn = UsuariosDeSystemaHandlesSub.GetJobMoveMultiHashMapIndexKeyDataFromTo(from, to15, formTo, fromToCount).Schedule(dependsOn);
				return dependsOn;
			}
		}

		public JobHandle PrepareNewUsers(LocalSystemSkinAndShapeTransformToTriangleSurface systema, NativeArray<int>.ReadOnly firstTimeUsersIndexes, JobHandle dependsOn)
		{
			JobHandle dependsOn2 = new LoadVertexOfTriangle
			{
				newUsers = firstTimeUsersIndexes,
				triangleIndices = triangleIndices,
				meshTriangles = systema.meshData.triangles,
				vertexIndices = vertexIndices
			}.Schedule(dependsOn);
			JobHandle job = new LoadVertexData<BoneWeight1>
			{
				newUsers = firstTimeUsersIndexes,
				vertexIndices = vertexIndices,
				allDataDeVertices = systema.meshData.allBoneWeightsPerVertIndex,
				userDataVerte0 = skinningDataVertex0,
				userDataVerte1 = skinningDataVertex1,
				userDataVerte2 = skinningDataVertex2
			}.Schedule(dependsOn2);
			JobHandle job2 = new LoadVertexData<ShapeVertexData>
			{
				newUsers = firstTimeUsersIndexes,
				vertexIndices = vertexIndices,
				allDataDeVertices = systema.meshData.allShapeDataPerVertIndex,
				userDataVerte0 = shapingDataVertex0,
				userDataVerte1 = shapingDataVertex1,
				userDataVerte2 = shapingDataVertex2
			}.Schedule(dependsOn2);
			return JobHandle.CombineDependencies(job, job2);
		}
	}
}
