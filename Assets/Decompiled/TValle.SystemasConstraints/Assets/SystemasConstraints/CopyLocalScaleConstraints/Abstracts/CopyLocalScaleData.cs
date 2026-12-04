using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SystemasConstraints.CopyLocalScaleConstraints.Abstracts
{
	internal class CopyLocalScaleData : IDisposable
	{
		public NativeArray<bool3> uses;

		public NativeArray<float3> copiedLocalScales;

		public void Dispose()
		{
			uses.Dispose();
			copiedLocalScales.Dispose();
		}

		public void SetConfigData(int index, bool3 Uses)
		{
			uses[index] = Uses;
		}

		public void OnUsersChanged(int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			NativeArray<bool3> to = new NativeArray<bool3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to2 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(uses, to, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(copiedLocalScales, to2, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList).Complete();
				}
				Dispose();
			}
			uses = to;
			copiedLocalScales = to2;
		}
	}
}
