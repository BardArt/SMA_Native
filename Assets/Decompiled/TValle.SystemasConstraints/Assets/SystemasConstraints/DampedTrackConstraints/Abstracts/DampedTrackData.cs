using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.SystemasConstraints.DampedTrackConstraints.Abstracts
{
	internal class DampedTrackData : IDisposable
	{
		public NativeArray<quaternion> ownInitialLocalRotations;

		public NativeArray<float3> forwards;

		public NativeArray<quaternion> dampedTrack;

		public void Dispose()
		{
			forwards.Dispose();
			ownInitialLocalRotations.Dispose();
			dampedTrack.Dispose();
		}

		public void UpdateUserInitialLocalRotation(int index, Quaternion initialLocalRotation)
		{
			ownInitialLocalRotations[index] = initialLocalRotation;
		}

		public void UpdateUserConfig(int index, float3 forward)
		{
			forwards[index] = ((math.lengthsq(forward) < 1.1754944E-38f) ? new float3(0f, 0f, 1f) : math.normalize(forward));
		}

		public void OnUsersChanged(int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			NativeArray<float3> to = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to2 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to3 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					JobHandle job = UsuariosDeSystemaHandles.MoverArrayData(forwards, to, usersWentFromToIndexes, usersWentFromToIndexesCount);
					JobHandle job2 = UsuariosDeSystemaHandles.MoverArrayData(ownInitialLocalRotations, to2, usersWentFromToIndexes, usersWentFromToIndexesCount);
					JobHandle job3 = UsuariosDeSystemaHandles.MoverArrayData(dampedTrack, to3, usersWentFromToIndexes, usersWentFromToIndexesCount);
					JobHandle.CombineDependencies(job, job2, job3).Complete();
				}
				Dispose();
			}
			ownInitialLocalRotations = to2;
			forwards = to;
			dampedTrack = to3;
		}
	}
}
