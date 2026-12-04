using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.TValle.SystemasConstraints.RunTime.FixTransformConstraints.Abstracts
{
	internal class FixTransformData : IDisposable
	{
		public NativeArray<float4x4> initialLocalToLocalParentMatrices;

		public NativeArray<bool3> uses;

		public NativeArray<float3> posiciones;

		public NativeArray<quaternion> rotaciones;

		public NativeArray<float3> scalas;

		public void Dispose()
		{
			initialLocalToLocalParentMatrices.Dispose();
			posiciones.Dispose();
			rotaciones.Dispose();
			scalas.Dispose();
			uses.Dispose();
		}

		public void UpdateUserInitialLocalToLocal(int index, float4x4 initialLocalToLocalParent)
		{
			initialLocalToLocalParentMatrices[index] = initialLocalToLocalParent;
		}

		public void UpdateUserConfig(int index, bool usarPosicion, bool usarRotacion, bool usarScala)
		{
			uses[index] = new bool3(usarPosicion, usarRotacion, usarScala);
		}

		public void OnUsersChanged(int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			NativeArray<float4x4> to = new NativeArray<float4x4>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<bool3> to2 = new NativeArray<bool3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to3 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<quaternion> to4 = new NativeArray<quaternion>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to5 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(initialLocalToLocalParentMatrices, to, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(uses, to2, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(posiciones, to3, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(rotaciones, to4, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(scalas, to5, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList).Complete();
					nativeList.Dispose();
				}
				Dispose();
			}
			initialLocalToLocalParentMatrices = to;
			uses = to2;
			posiciones = to3;
			rotaciones = to4;
			scalas = to5;
		}
	}
}
