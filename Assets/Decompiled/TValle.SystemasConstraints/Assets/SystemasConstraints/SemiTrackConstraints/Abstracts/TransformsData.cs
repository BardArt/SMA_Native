using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.SemiTrackConstraints.Abstracts
{
	internal class TransformsData : IDisposable
	{
		public TransformAccessArray constraintsAccess;

		public TransformAccessArray constraintsParentAccess;

		public TransformAccessArray targetsAccess;

		public NativeArray<quaternion> constraintParentsRotations;

		public NativeArray<quaternion> targetsRotations;

		public JobHandle UpdateData(JobHandle dependsOn)
		{
			NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
			nativeList.Add(new JobLoadTransformData_Rotacion
			{
				rotaciones = constraintParentsRotations
			}.ScheduleReadOnly(constraintsParentAccess, constraintsParentAccess.length.BatchCountSYNC(), dependsOn));
			nativeList.Add(new JobLoadTransformData_Rotacion
			{
				rotaciones = targetsRotations
			}.ScheduleReadOnly(targetsAccess, targetsAccess.length.BatchCountSYNC(), dependsOn));
			return JobHandle.CombineDependencies(nativeList.AsArray());
		}

		public void UpdateUserTransforms(int index, Transform constraint, Transform target)
		{
			try
			{
				constraintsAccess[index] = constraint;
				constraintsParentAccess[index] = constraint.parent;
				targetsAccess[index] = target;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void Dispose()
		{
			constraintParentsRotations.Dispose();
			targetsRotations.Dispose();
			constraintsAccess.Dispose();
			constraintsParentAccess.Dispose();
			targetsAccess.Dispose();
		}

		public void OnUsersChanged(Singleton systema, int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			TransformAccessArray to = new TransformAccessArray(usersCount);
			TransformAccessArray to2 = new TransformAccessArray(usersCount);
			TransformAccessArray to3 = new TransformAccessArray(usersCount);
			while (usersCount > to2.length)
			{
				to2.Add(null);
			}
			while (usersCount > to.length)
			{
				to.Add(null);
			}
			while (usersCount > to3.length)
			{
				to3.Add(null);
			}
			NativeArray<quaternion> to4 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to5 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					UsuariosDeSystemaHandles.MoverArrayData(constraintsAccess, to, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(constraintsParentAccess, to2, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(targetsAccess, to3, usersWentFromToIndexes, usersWentFromToIndexesCount);
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(constraintParentsRotations, to4, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(targetsRotations, to5, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList).Complete();
				}
				Dispose();
			}
			constraintParentsRotations = to4;
			targetsRotations = to5;
			constraintsAccess = to;
			constraintsParentAccess = to2;
			targetsAccess = to3;
			if (constraintsParentAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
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
