using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts
{
	internal class ChildOfData : IDisposable
	{
		public NativeArray<float4x4> initialLocalToLocalTargetMatrices;

		public NativeArray<float4x4> initialLocalToLocalParentMatrices;

		public NativeArray<float4> weights;

		public NativeArray<bool3> uses;

		public NativeArray<float3> posiciones;

		public NativeArray<quaternion> rotaciones;

		public NativeArray<float3> scalas;

		public void Dispose()
		{
			initialLocalToLocalTargetMatrices.Dispose();
			initialLocalToLocalParentMatrices.Dispose();
			posiciones.Dispose();
			rotaciones.Dispose();
			scalas.Dispose();
			weights.Dispose();
			uses.Dispose();
		}

		public void UpdateUserInitialLocalToLocal(int index, float4x4 initialLocalToLocalTarget, float4x4 initialLocalToLocalParent)
		{
			initialLocalToLocalTargetMatrices[index] = initialLocalToLocalTarget;
			initialLocalToLocalParentMatrices[index] = initialLocalToLocalParent;
		}

		public void UpdateUserConfig(int index, float weight, bool usesPosicion, bool usesRotacion, bool usesScala, float weightPosicion, float weightRotacion, float weightScala)
		{
			weights[index] = new float4(weightPosicion, weightRotacion, weightScala, weight);
			uses[index] = new bool3(usesPosicion, usesRotacion, usesScala);
		}

		public void OnUsersChanged(int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			NativeArray<float4x4> to = new NativeArray<float4x4>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float4x4> to2 = new NativeArray<float4x4>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float4> to3 = new NativeArray<float4>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<bool3> to4 = new NativeArray<bool3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to5 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to6 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to7 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(initialLocalToLocalTargetMatrices, to, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(initialLocalToLocalParentMatrices, to2, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(weights, to3, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(uses, to4, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(posiciones, to5, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(rotaciones, to6, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(scalas, to7, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList.AsArray()).Complete();
					nativeList.Dispose();
				}
				Dispose();
			}
			initialLocalToLocalTargetMatrices = to;
			initialLocalToLocalParentMatrices = to2;
			weights = to3;
			uses = to4;
			posiciones = to5;
			rotaciones = to6;
			scalas = to7;
		}
	}
}
