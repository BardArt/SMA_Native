using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Assets.SystemasConstraints.StretchToConstraints.Abstracts
{
	internal class StretchData : IDisposable
	{
		public NativeArray<float3> upwards;

		public NativeArray<float2> volumenVariations;

		public NativeArray<float2> maxScales;

		public NativeArray<float3> userScales;

		public NativeArray<float2> minZScales;

		public NativeArray<float3> initialsScalesFromParents;

		public NativeArray<float> restLengths;

		public NativeArray<float3> stretched;

		public NativeArray<float3> stretchedVariated;

		public void Dispose()
		{
			upwards.Dispose();
			volumenVariations.Dispose();
			maxScales.Dispose();
			userScales.Dispose();
			minZScales.Dispose();
			initialsScalesFromParents.Dispose();
			restLengths.Dispose();
			stretched.Dispose();
			stretchedVariated.Dispose();
		}

		public void SetInitialData(int index, float3 initialsScaleFromParent, float restLength)
		{
			initialsScalesFromParents[index] = initialsScaleFromParent;
			restLengths[index] = restLength;
		}

		public void SetConfigData(int index, float3 upward, float2 volumenVariation, float2 maxScale, float3 userScale, float minZScale, float maxZScale)
		{
			upwards[index] = upward;
			volumenVariations[index] = volumenVariation;
			maxScales[index] = maxScale;
			userScales[index] = userScale;
			minZScales[index] = new float2(minZScale, maxZScale);
		}

		public void OnUsersChanged(int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			NativeArray<float3> to = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float2> to2 = new NativeArray<float2>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float2> to3 = new NativeArray<float2>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to4 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float2> to5 = new NativeArray<float2>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to6 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float> to7 = new NativeArray<float>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to8 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to9 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(upwards, to, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(volumenVariations, to2, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(maxScales, to3, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(userScales, to4, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(minZScales, to5, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(initialsScalesFromParents, to6, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(restLengths, to7, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(stretched, to8, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(stretchedVariated, to9, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList.AsArray()).Complete();
				}
				Dispose();
			}
			upwards = to;
			volumenVariations = to2;
			maxScales = to3;
			userScales = to4;
			minZScales = to5;
			initialsScalesFromParents = to6;
			restLengths = to7;
			stretched = to8;
			stretchedVariated = to9;
		}
	}
}
