using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.SystemasConstraints.MaintainRatioBetweenTwoPointsConstraints.Abstracts
{
	internal class MaintainRatioBetweenTwoPointsData : IDisposable
	{
		public NativeArray<float> ratios;

		public NativeArray<float3> maintainedPositions;

		public void Dispose()
		{
			ratios.Dispose();
			maintainedPositions.Dispose();
		}

		public static Vector3 ProjectPointOnLine(Vector3 linePoint, Vector3 lineVec, Vector3 point)
		{
			float num = Vector3.Dot(point - linePoint, lineVec);
			return linePoint + lineVec * num;
		}

		public void SetInitialData(int index, Vector3 initialTarget1Position, Vector3 initialTarget2Position, Vector3 initialConstrainedPosition)
		{
			Vector3 vector = initialTarget2Position - initialTarget1Position;
			initialConstrainedPosition = ProjectPointOnLine(initialTarget1Position, vector.normalized, initialConstrainedPosition);
			Vector3 vector2 = initialConstrainedPosition - initialTarget1Position;
			float magnitude = vector.magnitude;
			if (magnitude == 0f)
			{
				ratios[index] = 0f;
			}
			else
			{
				ratios[index] = vector2.magnitude / magnitude;
			}
		}

		public void OnUsersChanged(int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			NativeArray<float> to = new NativeArray<float>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to2 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(ratios, to, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(maintainedPositions, to2, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList).Complete();
				}
				Dispose();
			}
			ratios = to;
			maintainedPositions = to2;
		}
	}
}
