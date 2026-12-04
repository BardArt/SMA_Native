using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts.Jobs;
using Assets.TValle.SystemasConstraints.RunTime._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Abstracts
{
	public abstract class SystemaBaseChildOf<TSystema, TIUserDeSystema> : SystemaConUsuarios<TSystema, TIUserDeSystema> where TSystema : SystemaConUsuarios<TSystema, TIUserDeSystema> where TIUserDeSystema : IUserDeSystema<TSystema>
	{
		public bool actualizarTransforms = true;

		private TransformsData m_TransformsData = new TransformsData();

		private ChildOfData m_ChildOfDataData = new ChildOfData();

		protected override void Initiated()
		{
			base.Initiated();
		}

		private void Reset()
		{
			esGlobal = false;
		}

		public void UpdateUserTransforms(TIUserDeSystema usuario, Transform constraint, Transform target)
		{
			m_TransformsData.UpdateUserTransforms(ObtenerIndexDeUsuario(usuario), constraint, target);
		}

		public void UpdateUserInitialLocalToLocal(TIUserDeSystema usuario, float4x4 initialLocalToLocalTarget, float4x4 initialLocalToLocalParent)
		{
			m_ChildOfDataData.UpdateUserInitialLocalToLocal(ObtenerIndexDeUsuario(usuario), initialLocalToLocalTarget, initialLocalToLocalParent);
		}

		public void UpdateConfigData(TIUserDeSystema usuario, float weight, bool usesPosicion, bool usesRotacion, bool usesScala, float weightPosicion, float weightRotacion, float weightScala)
		{
			m_ChildOfDataData.UpdateUserConfig(ObtenerIndexDeUsuario(usuario), weight, usesPosicion, usesRotacion, usesScala, weightPosicion, weightRotacion, weightScala);
		}

		protected override void OnDestroyed(bool wasInitiated, bool usersHadChanged)
		{
			if (usersHadChanged)
			{
				m_TransformsData.Dispose();
				m_ChildOfDataData.Dispose();
			}
		}

		protected override void OnUsersChanged(bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount, NativeArray<int> newUsersIndexes, int newUsersIndexesCount)
		{
			int usersCount = ObtenerUsersCount();
			m_TransformsData.OnUsersChanged(this, usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_ChildOfDataData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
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
			dependsOn = m_TransformsData.UpdateData(dependsOn);
			dependsOn = IJobParallelForExtensions.Schedule(new JobChildOf
			{
				initialLocalToLocalParentMatrices = m_ChildOfDataData.initialLocalToLocalParentMatrices.AsReadOnly(),
				initialLocalToLocalTargetMatrices = m_ChildOfDataData.initialLocalToLocalTargetMatrices.AsReadOnly(),
				parentsLocalToWorld = m_TransformsData.constraintsParentsLocalToWorld.AsReadOnly(),
				targetsLocalToWorld = m_TransformsData.targetsLocalToWorld.AsReadOnly(),
				weights = m_ChildOfDataData.weights.AsReadOnly(),
				posiciones = m_ChildOfDataData.posiciones,
				rotaciones = m_ChildOfDataData.rotaciones,
				scalas = m_ChildOfDataData.scalas
			}, arrayLength, innerloopBatchCount, dependsOn);
			if (actualizarTransforms)
			{
				dependsOn = new JobChangeTransformLocal
				{
					localPosiciones = m_ChildOfDataData.posiciones.AsReadOnly(),
					localRotaciones = m_ChildOfDataData.rotaciones.AsReadOnly(),
					localScalas = m_ChildOfDataData.scalas.AsReadOnly(),
					uses = m_ChildOfDataData.uses.AsReadOnly()
				}.Schedule(m_TransformsData.constraintsAccess, dependsOn);
			}
			return dependsOn;
		}

		protected override void OnScheduled(JobHandle dependsOn)
		{
		}

		protected override void OnCompleting()
		{
		}

		protected override void OnCompleted()
		{
		}
	}
}
