using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Sistemas
{
	internal class TransformsData : IDisposable
	{
		[BurstCompile(FloatMode = FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
		private struct GetCurrentWorldPosition : IJobParallelForTransform
		{
			[WriteOnly]
			public NativeArray<float3> currentWorldPosition;

			public void Execute(int index, TransformAccess other)
			{
				currentWorldPosition[index] = (other.isValid ? other.position : default(Vector3));
			}
		}

		[BurstCompile(FloatMode = FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
		private struct SetCurrentWorldPosition : IJobParallelForTransform
		{
			[ReadOnly]
			public NativeArray<float3> currentWorldPosition;

			public void Execute(int index, TransformAccess other)
			{
				if (other.isValid)
				{
					other.position = currentWorldPosition[index];
				}
			}
		}

		public TransformAccessArray rootAccess;

		public TransformAccessArray prevAccess;

		public TransformAccessArray puntosAccess;

		public TransformAccessArray nextAccess;

		public NativeArray<float3> currentPuntoWorldPosition;

		public NativeArray<float3> currentNextWorldPosition;

		public NativeArray<int> nextIndexDePointIndex;

		public Transform[] rootAccessTEST;

		public Transform[] prevAccessTEST;

		public Transform[] puntosAccessTEST;

		public Transform[] nextAccessTEST;

		public NativeArray<int4> holeIndex_HolePrevNext;

		public void UpdateUserTransforms(InternalData holeData, int index, Transform internalRoot, Transform Root, Transform Prev, Transform Punto, Transform Next)
		{
			try
			{
				rootAccess[index] = Root;
				prevAccess[index] = Prev;
				puntosAccess[index] = Punto;
				nextAccess[index] = Next;
				holeIndex_HolePrevNext[index] = new int4(holeData.IndexOf(internalRoot), internalRoot != null ? 1 : 0, Prev != null ? 1 : 0, Next != null ? 1 : 0);
				rootAccessTEST[index] = Root;
				prevAccessTEST[index] = Prev;
				puntosAccessTEST[index] = Punto;
				nextAccessTEST[index] = Next;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void UpdateNextIndexDeIndex(int index)
		{
			Transform transform = nextAccess[index];
			if (transform == null)
			{
				nextIndexDePointIndex[index] = -1;
				return;
			}
			for (int i = 0; i < puntosAccess.length; i++)
			{
				if (puntosAccess[i] == transform)
				{
					nextIndexDePointIndex[index] = i;
					return;
				}
			}
			nextIndexDePointIndex[index] = -1;
		}

		public JobHandle GetPointsCurrentPositions(JobHandle dependsOn)
		{
			return new GetCurrentWorldPosition
			{
				currentWorldPosition = currentPuntoWorldPosition
			}.ScheduleReadOnly(puntosAccess, puntosAccess.length.BatchCountLIGHT(), dependsOn);
		}

		public JobHandle GetNextCurrentPositions(JobHandle dependsOn)
		{
			return new GetCurrentWorldPosition
			{
				currentWorldPosition = currentNextWorldPosition
			}.ScheduleReadOnly(nextAccess, nextAccess.length.BatchCountLIGHT(), dependsOn);
		}

		public void ReadPositionsNow()
		{
			var job = new GetCurrentWorldPosition { currentWorldPosition = currentPuntoWorldPosition };
			job.RunReadOnly(puntosAccess);
			job.currentWorldPosition = currentNextWorldPosition;
			job.RunReadOnly(nextAccess);
		}

		public JobHandle SetPointsCurrentPositions(JobHandle dependsOn)
		{
			return new SetCurrentWorldPosition
			{
				currentWorldPosition = currentPuntoWorldPosition
			}.Schedule(puntosAccess, dependsOn);
		}

		public void SetPointsCurrentPositionsNow()
		{
			for (int i = 0; i < puntosAccess.length; i++)
			{
				puntosAccess[i].position = currentPuntoWorldPosition[i];
			}
		}

		public void OnUsersChanged(int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			TransformAccessArray to = new TransformAccessArray(usersCount);
			TransformAccessArray to2 = new TransformAccessArray(usersCount);
			TransformAccessArray to3 = new TransformAccessArray(usersCount);
			TransformAccessArray to4 = new TransformAccessArray(usersCount);
			NativeArray<int4> to5 = new NativeArray<int4>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to6 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to7 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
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
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					UsuariosDeSystemaHandles.MoverArrayData(rootAccess, to, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(prevAccess, to2, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(puntosAccess, to3, usersWentFromToIndexes, usersWentFromToIndexesCount);
					UsuariosDeSystemaHandles.MoverArrayData(nextAccess, to4, usersWentFromToIndexes, usersWentFromToIndexesCount);
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(holeIndex_HolePrevNext, to5, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(currentPuntoWorldPosition, to6, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(currentNextWorldPosition, to7, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList.AsArray()).Complete();
				}
				Dispose();
			}
			rootAccess = to;
			prevAccess = to2;
			puntosAccess = to3;
			nextAccess = to4;
			holeIndex_HolePrevNext = to5;
			currentPuntoWorldPosition = to6;
			currentNextWorldPosition = to7;
			if (rootAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (prevAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (puntosAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			if (nextAccess.length != usersCount)
			{
				throw new InvalidOperationException();
			}
			rootAccessTEST = new Transform[usersCount];
			prevAccessTEST = new Transform[usersCount];
			puntosAccessTEST = new Transform[usersCount];
			nextAccessTEST = new Transform[usersCount];
			for (int i = 0; i < rootAccess.length; i++)
			{
				rootAccessTEST[i] = rootAccess[i];
			}
			for (int j = 0; j < prevAccess.length; j++)
			{
				prevAccessTEST[j] = prevAccess[j];
			}
			for (int k = 0; k < puntosAccess.length; k++)
			{
				puntosAccessTEST[k] = puntosAccess[k];
			}
			for (int l = 0; l < nextAccess.length; l++)
			{
				nextAccessTEST[l] = nextAccess[l];
			}
			nextIndexDePointIndex = new NativeArray<int>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			for (int m = 0; m < usersCount; m++)
			{
				UpdateNextIndexDeIndex(m);
			}
		}

		public void Dispose()
		{
			if (rootAccess.isCreated)
			{
				rootAccess.Dispose();
			}
			if (prevAccess.isCreated)
			{
				prevAccess.Dispose();
			}
			if (puntosAccess.isCreated)
			{
				puntosAccess.Dispose();
			}
			if (nextAccess.isCreated)
			{
				nextAccess.Dispose();
			}
			if (holeIndex_HolePrevNext.IsCreated)
			{
				holeIndex_HolePrevNext.Dispose();
			}
			if (currentPuntoWorldPosition.IsCreated)
			{
				currentPuntoWorldPosition.Dispose();
			}
			if (currentNextWorldPosition.IsCreated)
			{
				currentNextWorldPosition.Dispose();
			}
		}
	}
}
