using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.DualQuaternionConstraints.Abstracts
{
	internal class TransformsData : IDisposable
	{
		public TransformAccessArray constraintsAccess;

		public TransformAccessArray constraintsParentsAccess;

		public TransformAccessArray targetsAccess;

		public TransformAccessArray targetsParentsAccess;

		public TransformAccessArray access01;

		public TransformAccessArray access02;

		public NativeArray<float3> constraintsPositions;

		public NativeArray<quaternion> constraintsRotation;

		public NativeArray<float3> targetsPositions;

		public NativeArray<quaternion> targetsRotation;

		public NativeArray<quaternion> constraintsParentsRotations;

		public NativeArray<quaternion> targetsParentsRotations;

		private static ProfilerMarker MOVE_DATA_TRANSFORMARRAYS = new ProfilerMarker("SystemaStretchTo.MoverArrayData");

		public JobHandle UpdateData(JobHandle dependsOn)
		{
			NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
			nativeList.Add(new JobLoadTransformData_PositionRotation
			{
				posiciones = constraintsPositions,
				rotations = constraintsRotation
			}.ScheduleReadOnly(constraintsAccess, constraintsAccess.length.BatchCountSYNC(), dependsOn));
			nativeList.Add(new JobLoadTransformData_PositionRotation
			{
				posiciones = targetsPositions,
				rotations = targetsRotation
			}.ScheduleReadOnly(targetsAccess, targetsAccess.length.BatchCountSYNC(), dependsOn));
			nativeList.Add(new JobLoadTransformData_Rotacion
			{
				rotaciones = constraintsParentsRotations
			}.ScheduleReadOnly(constraintsParentsAccess, constraintsParentsAccess.length.BatchCountSYNC(), dependsOn));
			nativeList.Add(new JobLoadTransformData_Rotacion
			{
				rotaciones = targetsParentsRotations
			}.ScheduleReadOnly(targetsParentsAccess, targetsParentsAccess.length.BatchCountSYNC(), dependsOn));
			return JobHandle.CombineDependencies(nativeList.AsArray());
		}

		public void UpdateUserTransforms(int index, Transform constraint, Transform target, Transform _01, Transform _02)
		{
			try
			{
				constraintsAccess[index] = constraint;
				constraintsParentsAccess[index] = constraint.parent;
				targetsAccess[index] = target;
				targetsParentsAccess[index] = target.parent;
				access01[index] = _01;
				access02[index] = _02;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void Dispose()
		{
			constraintsAccess.Dispose();
			constraintsParentsAccess.Dispose();
			targetsAccess.Dispose();
			targetsParentsAccess.Dispose();
			access01.Dispose();
			access02.Dispose();
			constraintsPositions.Dispose();
			constraintsRotation.Dispose();
			targetsPositions.Dispose();
			targetsRotation.Dispose();
			constraintsParentsRotations.Dispose();
			targetsParentsRotations.Dispose();
		}

		public void OnUsersChanged(Singleton systema, int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			TransformAccessArray to = new TransformAccessArray(usersCount);
			TransformAccessArray to2 = new TransformAccessArray(usersCount);
			TransformAccessArray to3 = new TransformAccessArray(usersCount);
			TransformAccessArray to4 = new TransformAccessArray(usersCount);
			TransformAccessArray to5 = new TransformAccessArray(usersCount);
			TransformAccessArray to6 = new TransformAccessArray(usersCount);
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
			while (usersCount > to4.length)
			{
				to4.Add(null);
			}
			while (usersCount > to5.length)
			{
				to5.Add(null);
			}
			while (usersCount > to6.length)
			{
				to6.Add(null);
			}
			NativeArray<float3> to7 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to8 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to9 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to10 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to11 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to12 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					UsuariosDeSystemaHandles.MoverArrayData(constraintsAccess, to, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(constraintsParentsAccess, to2, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(targetsAccess, to3, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(targetsParentsAccess, to4, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(access01, to5, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(access02, to6, usersWentFromToIndexes, usersWentFromToIndexesCount);
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(constraintsPositions, to7, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(constraintsRotation, to8, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(targetsPositions, to9, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(targetsRotation, to10, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(constraintsParentsRotations, to11, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(targetsParentsRotations, to12, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList).Complete();
				}
				Dispose();
			}
			constraintsPositions = to7;
			constraintsRotation = to8;
			targetsPositions = to9;
			targetsRotation = to10;
			constraintsParentsRotations = to11;
			targetsParentsRotations = to12;
			constraintsAccess = to;
			constraintsParentsAccess = to2;
			targetsAccess = to3;
			targetsParentsAccess = to4;
			access01 = to5;
			access02 = to6;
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
			if (targetsParentsAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (access01.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (access02.length != usersCount)
			{
				throw new InvalidOperationException();
			}
		}
	}
}
