using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.StretchToConstraints.Abstracts
{
	internal class TransformsData : IDisposable
	{
		public TransformAccessArray constraintsAccess;

		public TransformAccessArray constraintsParentsAccess;

		public TransformAccessArray targetsAccess;

		public NativeArray<float3> constraintsPositions;

		public NativeArray<float3> targetsPositions;

		public NativeArray<quaternion> constraintsParentsRotation;

		public NativeArray<float4x4> constraintsParentsWorldToLocal;

		private static ProfilerMarker MOVE_DATA_TRANSFORMARRAYS = new ProfilerMarker("SystemaStretchTo.MoverArrayData");

		public JobHandle UpdateData(JobHandle dependsOn)
		{
			NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
			nativeList.Add(new JobLoadTransformData_Position
			{
				posiciones = constraintsPositions
			}.ScheduleReadOnly(constraintsAccess, constraintsAccess.length.BatchCountSYNC(), dependsOn));
			nativeList.Add(new JobLoadTransformData_RotationWorldToLocal
			{
				rotations = constraintsParentsRotation,
				worldToLocals = constraintsParentsWorldToLocal
			}.ScheduleReadOnly(constraintsParentsAccess, constraintsParentsAccess.length.BatchCountSYNC(), dependsOn));
			nativeList.Add(new JobLoadTransformData_Position
			{
				posiciones = targetsPositions
			}.ScheduleReadOnly(targetsAccess, targetsAccess.length.BatchCountSYNC(), dependsOn));
			return JobHandle.CombineDependencies(nativeList);
		}

		public void UpdateUserTransforms(int index, Transform constraint, Transform target)
		{
			try
			{
				constraintsAccess[index] = constraint;
				constraintsParentsAccess[index] = constraint.parent;
				targetsAccess[index] = target;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void Dispose()
		{
			constraintsPositions.Dispose();
			targetsPositions.Dispose();
			constraintsParentsRotation.Dispose();
			constraintsParentsWorldToLocal.Dispose();
			constraintsAccess.Dispose();
			constraintsParentsAccess.Dispose();
			targetsAccess.Dispose();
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
			NativeArray<float3> to4 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to5 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to6 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float4x4> to7 = new NativeArray<float4x4>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					UsuariosDeSystemaHandles.MoverArrayData(constraintsAccess, to, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(constraintsParentsAccess, to2, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(targetsAccess, to3, usersWentFromToIndexes, usersWentFromToIndexesCount);
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(constraintsPositions, to4, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(targetsPositions, to5, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(constraintsParentsRotation, to6, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(constraintsParentsWorldToLocal, to7, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList).Complete();
				}
				Dispose();
			}
			constraintsPositions = to4;
			targetsPositions = to5;
			constraintsParentsRotation = to6;
			constraintsParentsWorldToLocal = to7;
			constraintsAccess = to;
			constraintsParentsAccess = to2;
			targetsAccess = to3;
			if (constraintsAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (constraintsParentsAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (targetsAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
		}
	}
}
