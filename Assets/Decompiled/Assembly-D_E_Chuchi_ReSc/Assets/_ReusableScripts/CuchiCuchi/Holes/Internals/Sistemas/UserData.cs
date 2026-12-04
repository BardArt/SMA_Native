using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Sistemas
{
	internal class UserData : IDisposable
	{
		public NativeArray<float3> elasticTimesPrevNextRoot;

		public NativeArray<float> worldRadius;

		public void UpdateUserData(int index, float elasticTimesPrev, float elasticTimesNext, float elasticTimesRoot)
		{
			try
			{
				elasticTimesPrevNextRoot[index] = new float3(elasticTimesPrev, elasticTimesNext, elasticTimesRoot);
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void UpdateUserData(int index, float WorldRadius)
		{
			try
			{
				worldRadius[index] = WorldRadius;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void OnUsersChanged(int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			NativeArray<float3> to = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float> to2 = new NativeArray<float>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(elasticTimesPrevNextRoot, to, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(worldRadius, to2, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList.AsArray()).Complete();
				}
				Dispose();
			}
			elasticTimesPrevNextRoot = to;
			worldRadius = to2;
		}

		public void Dispose()
		{
			if (elasticTimesPrevNextRoot.IsCreated)
			{
				elasticTimesPrevNextRoot.Dispose();
			}
			if (worldRadius.IsCreated)
			{
				worldRadius.Dispose();
			}
		}
	}
}
