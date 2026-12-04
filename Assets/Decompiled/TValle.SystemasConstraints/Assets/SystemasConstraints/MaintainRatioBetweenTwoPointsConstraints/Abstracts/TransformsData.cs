using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.MaintainRatioBetweenTwoPointsConstraints.Abstracts
{
	internal class TransformsData : IDisposable
	{
		public TransformAccessArray constraintsAccess;

		public TransformAccessArray targets1Access;

		public TransformAccessArray targets2Access;

		public NativeArray<float3> targets1Positions;

		public NativeArray<float3> targets2Positions;

		public JobHandle UpdateData(JobHandle dependsOn)
		{
			NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
			nativeList.Add(new JobLoadTransformData_Position
			{
				posiciones = targets1Positions
			}.ScheduleReadOnly(targets1Access, targets1Access.length.BatchCountSYNC(), dependsOn));
			nativeList.Add(new JobLoadTransformData_Position
			{
				posiciones = targets2Positions
			}.ScheduleReadOnly(targets2Access, targets2Access.length.BatchCountSYNC(), dependsOn));
			return JobHandle.CombineDependencies(nativeList.AsArray());
		}

		public void UpdateUserTransforms(int index, Transform constraint, Transform target1, Transform target2)
		{
			try
			{
				constraintsAccess[index] = constraint;
				targets1Access[index] = target1;
				targets2Access[index] = target2;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void Dispose()
		{
			constraintsAccess.Dispose();
			targets1Access.Dispose();
			targets2Access.Dispose();
			targets1Positions.Dispose();
			targets2Positions.Dispose();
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
			NativeArray<float3> to4 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to5 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					UsuariosDeSystemaHandles.MoverArrayData(constraintsAccess, to, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(targets1Access, to2, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(targets2Access, to3, usersWentFromToIndexes, usersWentFromToIndexesCount);
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(targets1Positions, to4, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(targets2Positions, to5, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList).Complete();
				}
				Dispose();
			}
			constraintsAccess = to;
			targets1Access = to2;
			targets2Access = to3;
			targets1Positions = to4;
			targets2Positions = to5;
			if (constraintsAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (targets1Access.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (targets2Access.length != usersCount)
			{
				throw new InvalidOperationException();
			}
		}
	}
}
