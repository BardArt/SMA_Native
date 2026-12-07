using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemaMeshColliderBake.Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.SystemaMeshColliderBake.Abstract
{
	public abstract class SystemaMeshColliderBaker<TSystema, TIUserDeSystema> : SystemaConUsuarios<TSystema, TIUserDeSystema> where TSystema : SystemaConUsuarios<TSystema, TIUserDeSystema> where TIUserDeSystema : IMeshColliderBakerUser<TSystema>
	{
		private NativeArray<EntityId> m_meshIDs;

		private NativeArray<bool> m_convexs;

		private NativeArray<bool> m_doBakes;

		private Queue<JobHandle> m_FIX = new Queue<JobHandle>();

		protected override void Initiated()
		{
			base.Initiated();
		}

		protected override void OnDestroyed(bool wasInitiated, bool usersHadChanged)
		{
			if (wasInitiated && usersHadChanged)
			{
				m_meshIDs.Dispose();
				m_convexs.Dispose();
				m_doBakes.Dispose();
			}
		}

		public void UpdateUserData(EntityId meshID, bool convex, bool doBake, TIUserDeSystema user)
		{
			int index = ObtenerIndexDeUsuario(user);
			m_meshIDs[index] = meshID;
			m_convexs[index] = convex;
			m_doBakes[index] = doBake;
		}

		protected override void OnUsersChanged(bool usersHadChanged, NativeArray<int2> usersWentFromToIndex, int wentFromToCount, NativeArray<int> newWsersIndexes, int newWsersIndexesCount)
		{
			int length = ObtenerUsersCount();
			JobHandle jobHandle = default(JobHandle);
			if (m_meshIDs.IsCreated)
			{
				NativeArray<EntityId> meshIDs = m_meshIDs;
				NativeArray<EntityId> nativeArray = new NativeArray<EntityId>(length, Allocator.Persistent);
				jobHandle = UsuariosDeSystemaHandles.MoverArrayData(meshIDs, nativeArray, usersWentFromToIndex, wentFromToCount, jobHandle);
				meshIDs.Dispose(jobHandle);
				m_meshIDs = nativeArray;
			}
			else
			{
				m_meshIDs = new NativeArray<EntityId>(length, Allocator.Persistent);
			}
			if (m_convexs.IsCreated)
			{
				NativeArray<bool> convexs = m_convexs;
				NativeArray<bool> nativeArray2 = new NativeArray<bool>(length, Allocator.Persistent);
				jobHandle = UsuariosDeSystemaHandles.MoverArrayData(convexs, nativeArray2, usersWentFromToIndex, wentFromToCount, jobHandle);
				convexs.Dispose(jobHandle);
				m_convexs = nativeArray2;
			}
			else
			{
				m_convexs = new NativeArray<bool>(length, Allocator.Persistent);
			}
			if (m_doBakes.IsCreated)
			{
				NativeArray<bool> doBakes = m_doBakes;
				NativeArray<bool> nativeArray3 = new NativeArray<bool>(length, Allocator.Persistent);
				jobHandle = UsuariosDeSystemaHandles.MoverArrayData(doBakes, nativeArray3, usersWentFromToIndex, wentFromToCount, jobHandle);
				doBakes.Dispose(jobHandle);
				m_doBakes = nativeArray3;
			}
			else
			{
				m_doBakes = new NativeArray<bool>(length, Allocator.Persistent);
			}
			jobHandle.Complete();
		}

		protected override JobHandle OnScheduling(JobHandle dependsOn)
		{
			return dependsOn;
		}

		protected override JobHandle OnSchedulingFirstTimeUsers(NativeArray<int>.ReadOnly firstTimeUsersIndexes, JobHandle dependsOn)
		{
			return dependsOn;
		}

		protected override JobHandle OnSchedule(int arrayLength, int innerloopBatchCount, JobHandle dependsOn)
		{
			for (int i = 0; i < arrayLength; i++)
			{
				if (m_doBakes[i])
				{
					return IJobParallelForExtensions.Schedule(new JobPhysicsBake
					{
						convexs = m_convexs,
						meshIDs = m_meshIDs,
						doBakes = m_doBakes
					}, arrayLength, innerloopBatchCount, dependsOn);
				}
			}
			return dependsOn;
		}

		protected override void OnScheduled(JobHandle dependsOn)
		{
		}

		protected override void OnCompleting()
		{
			while (m_FIX.Count > 0)
			{
				m_FIX.Dequeue().Complete();
			}
		}

		protected override void OnCompleted()
		{
		}
	}
}
