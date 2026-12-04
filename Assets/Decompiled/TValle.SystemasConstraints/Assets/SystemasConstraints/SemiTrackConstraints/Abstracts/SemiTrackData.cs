using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SystemasConstraints.SemiTrackConstraints.Abstracts
{
	internal class SemiTrackData : IDisposable
	{
		public NativeArray<quaternion> initialsRotationFromParents;

		public NativeArray<float> weights;

		public NativeArray<quaternion> semiTracked;

		public void Dispose()
		{
			initialsRotationFromParents.Dispose();
			weights.Dispose();
			semiTracked.Dispose();
		}

		public void SetInitialData(int index, quaternion initialRotationFromParents)
		{
			initialsRotationFromParents[index] = initialRotationFromParents;
		}

		public void SetConfigData(int index, float weight)
		{
			weights[index] = weight;
		}

		public void OnUsersChanged(int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			NativeArray<quaternion> to = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float> to2 = new NativeArray<float>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to3 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(initialsRotationFromParents, to, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(weights, to2, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(semiTracked, to3, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList).Complete();
				}
				Dispose();
			}
			initialsRotationFromParents = to;
			weights = to2;
			semiTracked = to3;
		}
	}
}
