using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.SystemasConstraints.DualQuaternionConstraints.Abstracts
{
	internal class DualQuaternionData : IDisposable
	{
		public NativeArray<quaternion> constraintsInitialLocalRotations;

		public NativeArray<quaternion> targetsInitialLocalRotations;

		public NativeArray<quaternion> initialsRotationsFromConsrtaints01;

		public NativeArray<quaternion> initialsRotationsFromConsrtaints02;

		public NativeArray<float2> weights;

		public NativeArray<float3> forwardAxis;

		public NativeArray<quaternion> rotations01;

		public NativeArray<quaternion> rotations02;

		public void Dispose()
		{
			constraintsInitialLocalRotations.Dispose();
			targetsInitialLocalRotations.Dispose();
			initialsRotationsFromConsrtaints01.Dispose();
			initialsRotationsFromConsrtaints02.Dispose();
			weights.Dispose();
			forwardAxis.Dispose();
			rotations01.Dispose();
			rotations02.Dispose();
		}

		public void UpdateUserInitials(int index, Quaternion constraintInitialLocalRotation, Quaternion targetInitialLocalRotation, Quaternion initialRotationFromConsrtaint01, Quaternion initialRotationFromConsrtaint02)
		{
			constraintsInitialLocalRotations[index] = constraintInitialLocalRotation;
			targetsInitialLocalRotations[index] = targetInitialLocalRotation;
			initialsRotationsFromConsrtaints01[index] = initialRotationFromConsrtaint01;
			initialsRotationsFromConsrtaints02[index] = initialRotationFromConsrtaint02;
		}

		public void UpdateUserConfig(int index, float3 ForwardAxis, float2 Weights)
		{
			forwardAxis[index] = ((math.lengthsq(ForwardAxis) < 1.1754944E-38f) ? new float3(0f, 0f, 1f) : math.normalize(ForwardAxis));
			weights[index] = Weights;
		}

		public void OnUsersChanged(int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			NativeArray<quaternion> to = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to2 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to3 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to4 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float2> to5 = new NativeArray<float2>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to6 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to7 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to8 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(constraintsInitialLocalRotations, to, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(targetsInitialLocalRotations, to2, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(initialsRotationsFromConsrtaints01, to3, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(initialsRotationsFromConsrtaints02, to4, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(weights, to5, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(forwardAxis, to6, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(rotations01, to7, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(rotations02, to8, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList).Complete();
				}
				Dispose();
			}
			constraintsInitialLocalRotations = to;
			targetsInitialLocalRotations = to2;
			initialsRotationsFromConsrtaints01 = to3;
			initialsRotationsFromConsrtaints02 = to4;
			weights = to5;
			forwardAxis = to6;
			rotations01 = to7;
			rotations02 = to8;
		}
	}
}
