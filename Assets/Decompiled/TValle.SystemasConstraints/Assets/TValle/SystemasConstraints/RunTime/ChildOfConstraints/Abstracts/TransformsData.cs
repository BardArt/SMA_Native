using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts
{
	internal class TransformsData : IDisposable
	{
		public TransformAccessArray targetsAccess;

		public TransformAccessArray constraintsAccess;

		public TransformAccessArray constraintsParentsAccess;

		public NativeArray<float4x4> targetsLocalToWorld;

		public NativeArray<float4x4> constraintsParentsLocalToWorld;

		private static ProfilerMarker MOVE_DATA_TRANSFORMARRAYS = new ProfilerMarker("SystemaStretchTo.MoverArrayData");

		public JobHandle UpdateData(JobHandle dependsOn)
		{
			NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
			nativeList.Add(new JobLoadTransformData_LocalToWorld
			{
				localToWorlds = constraintsParentsLocalToWorld
			}.ScheduleReadOnly(constraintsParentsAccess, constraintsParentsAccess.length.BatchCountSYNC(), dependsOn));
			nativeList.Add(new JobLoadTransformData_LocalToWorld
			{
				localToWorlds = targetsLocalToWorld
			}.ScheduleReadOnly(targetsAccess, targetsAccess.length.BatchCountSYNC(), dependsOn));
			return JobHandle.CombineDependencies(nativeList);
		}

		public void UpdateUserTransforms(int index, Transform constraint, Transform target)
		{
			try
			{
				targetsAccess[index] = target;
				constraintsAccess[index] = constraint;
				constraintsParentsAccess[index] = constraint.parent;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void Dispose()
		{
			targetsAccess.Dispose();
			constraintsAccess.Dispose();
			constraintsParentsAccess.Dispose();
			targetsLocalToWorld.Dispose();
			constraintsParentsLocalToWorld.Dispose();
		}

		public void OnUsersChanged(Singleton systema, int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			TransformAccessArray to = new TransformAccessArray(usersCount);
			TransformAccessArray to2 = new TransformAccessArray(usersCount);
			TransformAccessArray to3 = new TransformAccessArray(usersCount);
			while (usersCount > to.length)
			{
				to.Add(null);
			}
			while (usersCount > to2.length)
			{
				to2.Add(null);
			}
			while (usersCount > to3.length)
			{
				to3.Add(null);
			}
			NativeArray<float4x4> to4 = new NativeArray<float4x4>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float4x4> to5 = new NativeArray<float4x4>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					UsuariosDeSystemaHandles.MoverArrayData(targetsAccess, to, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(constraintsParentsAccess, to2, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(constraintsAccess, to3, usersWentFromToIndexes, usersWentFromToIndexesCount);
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(targetsLocalToWorld, to4, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(constraintsParentsLocalToWorld, to5, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList).Complete();
				}
				Dispose();
			}
			targetsLocalToWorld = to4;
			constraintsParentsLocalToWorld = to5;
			targetsAccess = to;
			constraintsParentsAccess = to2;
			constraintsAccess = to3;
			if (targetsAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (constraintsParentsAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (constraintsAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
		}
	}
}
