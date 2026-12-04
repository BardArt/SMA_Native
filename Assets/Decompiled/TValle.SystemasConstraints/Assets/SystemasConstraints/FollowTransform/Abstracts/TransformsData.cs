using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.FollowTransform.Abstracts
{
	internal class TransformsData : IDisposable
	{
		public TransformAccessArray constraintsAccess;

		public TransformAccessArray constraintsScalersAccess;

		public TransformAccessArray targetsAccess;

		public TransformAccessArray targetsScalersAccess;

		public NativeArray<float3> targetsPosition;

		public NativeArray<quaternion> targetsRotation;

		public NativeArray<float3> targetsLocalScale;

		public NativeArray<float3> constraintsScalersLocalScale;

		public NativeArray<float3> targetsScalersLocalScale;

		public JobHandle UpdateData(JobHandle dependsOn)
		{
			NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
			nativeList.Add(new JobLoadTransformData
			{
				rotations = targetsRotation,
				posiciones = targetsPosition,
				localScales = targetsLocalScale
			}.ScheduleReadOnly(targetsAccess, targetsAccess.length.BatchCountSYNC(), dependsOn));
			nativeList.Add(new JobLoadTransformData_LocalScale
			{
				localScales = targetsScalersLocalScale
			}.ScheduleReadOnly(targetsScalersAccess, targetsScalersAccess.length.BatchCountSYNC(), dependsOn));
			nativeList.Add(new JobLoadTransformData_LocalScale
			{
				localScales = constraintsScalersLocalScale
			}.ScheduleReadOnly(constraintsScalersAccess, constraintsScalersAccess.length.BatchCountSYNC(), dependsOn));
			return JobHandle.CombineDependencies(nativeList.AsArray());
		}

		public void UpdateUserTransforms(int index, Transform constraint, Transform constraintScaler, Transform target, Transform targetsScalers)
		{
			try
			{
				constraintsAccess[index] = constraint;
				constraintsScalersAccess[index] = constraintScaler;
				targetsAccess[index] = target;
				targetsScalersAccess[index] = targetsScalers;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void Dispose()
		{
			targetsRotation.Dispose();
			targetsPosition.Dispose();
			targetsLocalScale.Dispose();
			constraintsScalersLocalScale.Dispose();
			targetsScalersLocalScale.Dispose();
			constraintsAccess.Dispose();
			constraintsScalersAccess.Dispose();
			targetsAccess.Dispose();
			targetsScalersAccess.Dispose();
		}

		public void OnUsersChanged(Singleton systema, int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			TransformAccessArray to = new TransformAccessArray(usersCount);
			TransformAccessArray to2 = new TransformAccessArray(usersCount);
			TransformAccessArray to3 = new TransformAccessArray(usersCount);
			TransformAccessArray to4 = new TransformAccessArray(usersCount);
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
			NativeArray<quaternion> to5 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to6 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to7 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to8 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to9 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					UsuariosDeSystemaHandles.MoverArrayData(constraintsAccess, to, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(constraintsScalersAccess, to2, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(targetsAccess, to3, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(targetsScalersAccess, to4, usersWentFromToIndexes, usersWentFromToIndexesCount);
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(targetsRotation, to5, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(targetsPosition, to6, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(targetsLocalScale, to7, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(targetsScalersLocalScale, to9, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(constraintsScalersLocalScale, to8, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList).Complete();
				}
				Dispose();
			}
			targetsRotation = to5;
			targetsPosition = to6;
			targetsLocalScale = to7;
			constraintsScalersLocalScale = to8;
			targetsScalersLocalScale = to9;
			constraintsAccess = to;
			constraintsScalersAccess = to2;
			targetsAccess = to3;
			targetsScalersAccess = to4;
			if (constraintsAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (constraintsScalersAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (targetsAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (targetsScalersAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
		}
	}
}
