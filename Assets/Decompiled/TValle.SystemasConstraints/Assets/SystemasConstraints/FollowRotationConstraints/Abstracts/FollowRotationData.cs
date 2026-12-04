using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SystemasConstraints.FollowRotationConstraints.Abstracts
{
	internal class FollowRotationData : IDisposable
	{
		public NativeArray<quaternion> initialsRotationsFromTargets;

		public NativeArray<quaternion> initialsRotationFromParents;

		public NativeArray<float> weights;

		public NativeArray<quaternion> followRotations;

		public void Dispose()
		{
			initialsRotationsFromTargets.Dispose();
			initialsRotationFromParents.Dispose();
			weights.Dispose();
			followRotations.Dispose();
		}

		public void SetInitialData(int index, quaternion initialLocalRotationFromTarget, quaternion initialRotationFromParents)
		{
			initialsRotationFromParents[index] = initialRotationFromParents;
			initialsRotationsFromTargets[index] = initialLocalRotationFromTarget;
		}

		public void SetConfigData(int index, float weight)
		{
			weights[index] = weight;
		}

		public void OnUsersChanged(int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			NativeArray<quaternion> to = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to2 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float> to3 = new NativeArray<float>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to4 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(initialsRotationsFromTargets, to, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(initialsRotationFromParents, to2, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(weights, to3, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(followRotations, to4, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList).Complete();
				}
				Dispose();
			}
			initialsRotationsFromTargets = to;
			initialsRotationFromParents = to2;
			weights = to3;
			followRotations = to4;
		}
	}
}
