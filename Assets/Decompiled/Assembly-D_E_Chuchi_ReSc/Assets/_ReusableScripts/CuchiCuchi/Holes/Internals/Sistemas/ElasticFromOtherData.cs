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
	internal abstract class ElasticFromOtherData : IDisposable
	{
		[BurstCompile(FloatMode = FloatMode.Fast, OptimizeFor = OptimizeFor.Performance)]
		private struct CalculateFromMatrixJob : IJobParallelForTransform
		{
			[ReadOnly]
			public NativeReference<int>.ReadOnly idIndex;

			[ReadOnly]
			public NativeArray<int4>.ReadOnly holeIndex_HolePrevNextIDs;

			[ReadOnly]
			public NativeArray<float3>.ReadOnly internalLossyScale;

			[ReadOnly]
			public NativeReference<bool>.ReadOnly otherEsRoot;

			[WriteOnly]
			public NativeArray<float4x4> currentMatrixFromOther;

			public void Execute(int index, TransformAccess other)
			{
				int4 @int = holeIndex_HolePrevNextIDs[index];
				if (@int[idIndex.Value] != 0 && other.isValid)
				{
					int index2 = @int[0];
					float3 scale = internalLossyScale[index2];
					float4x4 value = (otherEsRoot.Value ? ((float4x4)other.localToWorldMatrix) : float4x4.TRS(other.position, other.rotation, scale));
					currentMatrixFromOther[index] = value;
				}
			}
		}

		public NativeArray<float3> defaultPositionFromOther;

		public NativeArray<float3> currentPositionFromOther;

		public NativeArray<float3> currentVelocityFromOther;

		public NativeArray<float4x4> currentMatrixFromOther;

		private NativeReference<bool> m_esRootData;

		private NativeReference<int> m_IDIndex;

		public void Init()
		{
			m_esRootData = new NativeReference<bool>(EsRoot(), Allocator.Persistent);
			m_IDIndex = new NativeReference<int>(IDIndex(), Allocator.Persistent);
		}

		protected abstract TransformAccessArray GetArray(TransformsData transformsData);

		protected abstract bool EsRoot();

		protected abstract int IDIndex();

		public JobHandle UpdateData(JobHandle dependsOn, InternalData internalData, TransformsData transformsData)
		{
			CalculateFromMatrixJob jobData = new CalculateFromMatrixJob
			{
				idIndex = m_IDIndex.AsReadOnly(),
				holeIndex_HolePrevNextIDs = transformsData.holeIndex_HolePrevNext.AsReadOnly(),
				internalLossyScale = internalData.internalLossyScale.AsReadOnly(),
				otherEsRoot = m_esRootData.AsReadOnly(),
				currentMatrixFromOther = currentMatrixFromOther
			};
			TransformAccessArray array = GetArray(transformsData);
			dependsOn = jobData.ScheduleReadOnly(array, array.length.BatchCountLIGHT(), dependsOn);
			return dependsOn;
		}

		public void UpdateDataNow(InternalData internalData, TransformsData transformsData)
		{
			CalculateFromMatrixJob jobData = new CalculateFromMatrixJob
			{
				idIndex = m_IDIndex.AsReadOnly(),
				holeIndex_HolePrevNextIDs = transformsData.holeIndex_HolePrevNext.AsReadOnly(),
				internalLossyScale = internalData.internalLossyScale.AsReadOnly(),
				otherEsRoot = m_esRootData.AsReadOnly(),
				currentMatrixFromOther = currentMatrixFromOther
			};
			TransformAccessArray array = GetArray(transformsData);
			jobData.RunReadOnly(array);
		}

		public void UpdateUserDefaultPosition(int index, Vector3 defaultPositionFrom)
		{
			try
			{
				defaultPositionFromOther[index] = defaultPositionFrom;
				currentPositionFromOther[index] = defaultPositionFrom;
				currentVelocityFromOther[index] = Vector3.zero;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void OnUsersChanged(int usersCount, bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount)
		{
			NativeArray<float3> to = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to2 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float3> to3 = new NativeArray<float3>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			NativeArray<float4x4> to4 = new NativeArray<float4x4>(usersCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			if (usersHadChanged)
			{
				if (usersWentFromToIndexesCount > 0)
				{
					NativeList<JobHandle> nativeList = new NativeList<JobHandle>(Allocator.Temp);
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(defaultPositionFromOther, to, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(currentPositionFromOther, to2, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(currentVelocityFromOther, to3, usersWentFromToIndexes, usersWentFromToIndexesCount));
					nativeList.Add(UsuariosDeSystemaHandles.MoverArrayData(currentMatrixFromOther, to4, usersWentFromToIndexes, usersWentFromToIndexesCount));
					JobHandle.CombineDependencies(nativeList.AsArray()).Complete();
				}
				Dispose();
			}
			defaultPositionFromOther = to;
			currentPositionFromOther = to2;
			currentVelocityFromOther = to3;
			currentMatrixFromOther = to4;
		}

		public void Dispose()
		{
			if (m_IDIndex.IsCreated)
			{
				m_IDIndex.Dispose();
			}
			if (defaultPositionFromOther.IsCreated)
			{
				defaultPositionFromOther.Dispose();
			}
			if (currentPositionFromOther.IsCreated)
			{
				currentPositionFromOther.Dispose();
			}
			if (currentVelocityFromOther.IsCreated)
			{
				currentVelocityFromOther.Dispose();
			}
			if (currentMatrixFromOther.IsCreated)
			{
				currentMatrixFromOther.Dispose();
			}
			if (m_esRootData.IsCreated)
			{
				m_esRootData.Dispose();
			}
		}
	}
}
