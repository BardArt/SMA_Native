using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.SystemasConstraints.RunTime.FixTransformConstraints.Abstracts.Jobs;
using Assets.TValle.SystemasConstraints.RunTime._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.TValle.SystemasConstraints.RunTime.FixTransformConstraints.Abstracts
{
	public abstract class SystemaBaseFixTransform<TSystema, TIUserDeSystema> : SystemaConUsuarios<TSystema, TIUserDeSystema> where TSystema : SystemaConUsuarios<TSystema, TIUserDeSystema> where TIUserDeSystema : IUserDeSystema<TSystema>
	{
		public bool actualizarTransforms = true;

		private TransformsData m_TransformsData = new TransformsData();

		private FixTransformData m_FixTransformData = new FixTransformData();

		protected override void Initiated()
		{
			base.Initiated();
		}

		private void Reset()
		{
			esGlobal = false;
		}

		public void UpdateUserTransforms(TIUserDeSystema usuario, Transform constraint)
		{
			m_TransformsData.UpdateUserTransforms(ObtenerIndexDeUsuario(usuario), constraint);
		}

		public void UpdateUserInitialLocalToLocal(TIUserDeSystema usuario, float4x4 initialLocalToLocalParent)
		{
			m_FixTransformData.UpdateUserInitialLocalToLocal(ObtenerIndexDeUsuario(usuario), initialLocalToLocalParent);
		}

		public void UpdateConfigData(TIUserDeSystema usuario, bool usarPosicion, bool usarRotacion, bool usarScala)
		{
			m_FixTransformData.UpdateUserConfig(ObtenerIndexDeUsuario(usuario), usarPosicion, usarRotacion, usarScala);
		}

		protected override void OnDestroyed(bool wasInitiated, bool usersHadChanged)
		{
			if (usersHadChanged)
			{
				m_TransformsData.Dispose();
				m_FixTransformData.Dispose();
			}
		}

		protected override void OnUsersChanged(bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount, NativeArray<int> newUsersIndexes, int newUsersIndexesCount)
		{
			int usersCount = ObtenerUsersCount();
			m_TransformsData.OnUsersChanged(this, usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_FixTransformData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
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
			dependsOn = IJobParallelForExtensions.Schedule(new JobFixTransform
			{
				initialLocalToLocalParentMatrices = m_FixTransformData.initialLocalToLocalParentMatrices.AsReadOnly(),
				posiciones = m_FixTransformData.posiciones,
				rotaciones = m_FixTransformData.rotaciones,
				scalas = m_FixTransformData.scalas
			}, arrayLength, innerloopBatchCount, dependsOn);
			if (actualizarTransforms)
			{
				dependsOn = new JobChangeTransformLocal
				{
					localPosiciones = m_FixTransformData.posiciones.AsReadOnly(),
					localRotaciones = m_FixTransformData.rotaciones.AsReadOnly(),
					localScalas = m_FixTransformData.scalas.AsReadOnly(),
					uses = m_FixTransformData.uses.AsReadOnly()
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
