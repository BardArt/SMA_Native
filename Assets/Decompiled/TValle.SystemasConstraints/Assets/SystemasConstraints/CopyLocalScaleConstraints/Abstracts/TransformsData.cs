using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.CopyLocalScaleConstraints.Abstracts
{
	internal class TransformsData : IDisposable
	{
		public TransformAccessArray constraintsAccess;

		public TransformAccessArray targetsAccess;

		public NativeArray<float3> constraintsLocalScales;

		public NativeArray<float3> targetsLocalScales;

		public JobHandle UpdateData(JobHandle dependsOn)
		{
			JobHandle job = new JobLoadTransformData_LocalScale
			{
				localScales = targetsLocalScales
			}.ScheduleReadOnly(targetsAccess, targetsAccess.length.BatchCountSYNC(), dependsOn);
			JobHandle job2 = new JobLoadTransformData_LocalScale
			{
				localScales = constraintsLocalScales
			}.ScheduleReadOnly(constraintsAccess, constraintsAccess.length.BatchCountSYNC(), dependsOn);
			return JobHandle.CombineDependencies(job, job2);
		}

		public void UpdateUserTransforms(int index, Transform constraint, Transform target)
		{
			try
			{
				constraintsAccess[index] = constraint;
				targetsAccess[index] = target;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void Dispose()
		{
			constraintsAccess.Dispose();
			targetsAccess.Dispose();
			constraintsLocalScales.Dispose();
			targetsLocalScales.Dispose();
		}

		public void OnUsersChanged(Singleton systema, int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			TransformAccessArray to = new TransformAccessArray(usersCount);
			TransformAccessArray to2 = new TransformAccessArray(usersCount);
			while (usersCount > to.length)
			{
				to.Add(null);
			}
			while (usersCount > to2.length)
			{
				to2.Add(null);
			}
			NativeArray<float3> to3 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to4 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					UsuariosDeSystemaHandles.MoverArrayData(constraintsAccess, to, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(targetsAccess, to2, usersWentFromToIndexes, usersWentFromToIndexesCount);
					JobHandle job = UsuariosDeSystemaHandles.MoverArrayData(targetsLocalScales, to4, usersWentFromToIndexes, usersWentFromToIndexesCount);
					JobHandle job2 = UsuariosDeSystemaHandles.MoverArrayData(constraintsLocalScales, to3, usersWentFromToIndexes, usersWentFromToIndexesCount);
					JobHandle.CombineDependencies(job, job2).Complete();
				}
				Dispose();
			}
			targetsLocalScales = to4;
			constraintsLocalScales = to3;
			constraintsAccess = to;
			targetsAccess = to2;
			if (constraintsAccess.length != usersCount)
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
