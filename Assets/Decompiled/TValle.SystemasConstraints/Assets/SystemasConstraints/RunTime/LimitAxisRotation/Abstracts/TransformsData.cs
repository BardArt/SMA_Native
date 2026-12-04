using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.RunTime.LimitAxisRotation.Abstracts
{
	internal class TransformsData : IDisposable
	{
		public TransformAccessArray constraintsAccess;

		public TransformAccessArray constraintsParentsAccess;

		public NativeArray<float3> rotationAxes;

		public NativeArray<float3> constraintsPositions;

		public NativeArray<quaternion> constraintsRotation;

		public NativeArray<float3> constraintsDirectionsPoints;

		public NativeArray<quaternion> constraintsParentsRotation;

		public JobHandle UpdateData(JobHandle dependsOn)
		{
			NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
			JobHandle dependsOn2 = new JobLoadTransformData_PositionRotation
			{
				posiciones = constraintsPositions,
				rotations = constraintsRotation
			}.ScheduleReadOnly(constraintsAccess, constraintsAccess.length.BatchCountSYNC(), dependsOn);
			nativeList.Add(IJobParallelForExtensions.Schedule(new JobLoadTransformData_DirectionPosition
			{
				posiciones = constraintsPositions,
				rotaciones = constraintsRotation,
				direcciones = rotationAxes,
				directionPositions = constraintsDirectionsPoints
			}, constraintsPositions.Length, constraintsPositions.Length.BatchCountSYNC(), dependsOn2));
			nativeList.Add(new JobLoadTransformData_Rotacion
			{
				rotaciones = constraintsParentsRotation
			}.ScheduleReadOnly(constraintsParentsAccess, constraintsParentsAccess.length.BatchCountSYNC(), dependsOn));
			return JobHandle.CombineDependencies(nativeList);
		}

		public void UpdateUserTransforms(int index, Transform constraint, Transform parentOverride = null)
		{
			try
			{
				constraintsAccess[index] = constraint;
				if (parentOverride == null)
				{
					constraintsParentsAccess[index] = constraint.parent;
				}
				else
				{
					constraintsParentsAccess[index] = parentOverride;
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void UpdateUserTransformsConfigs(int index, float3 rotationAxis)
		{
			try
			{
				rotationAxes[index] = ((math.lengthsq(rotationAxis) < 1.1754944E-38f) ? new float3(0f, 0f, 1f) : math.normalize(rotationAxis));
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
			rotationAxes.Dispose();
			constraintsPositions.Dispose();
			constraintsRotation.Dispose();
			constraintsDirectionsPoints.Dispose();
			constraintsParentsRotation.Dispose();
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
			NativeArray<quaternion> to5 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to6 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to7 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					UsuariosDeSystemaHandles.MoverArrayData(constraintsAccess, to, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(constraintsParentsAccess, to2, usersWentFromToIndexes, usersWentFromToIndexesCount);
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(rotationAxes, to3, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(constraintsPositions, to4, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(constraintsRotation, to5, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(constraintsDirectionsPoints, to6, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(constraintsParentsRotation, to7, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList).Complete();
				}
				Dispose();
			}
			rotationAxes = to3;
			constraintsPositions = to4;
			constraintsRotation = to5;
			constraintsDirectionsPoints = to6;
			constraintsParentsRotation = to7;
			constraintsAccess = to;
			constraintsParentsAccess = to2;
			if (constraintsAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (constraintsParentsAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
		}
	}
}
