using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.SystemasConstraints.RunTime._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.FollowTransform.Abstracts
{
	public abstract class SystemaBaseFollowTransform<TSystema, TIUserDeSystema> : SystemaConUsuarios<TSystema, TIUserDeSystema> where TSystema : SystemaConUsuarios<TSystema, TIUserDeSystema> where TIUserDeSystema : IUserDeSystema<TSystema>
	{
		public bool followUsers = true;

		private TransformsData m_TransformsData = new TransformsData();

		private void Reset()
		{
			esGlobal = false;
		}

		public void UpdateUserTransforms(TIUserDeSystema usuario, Transform constraint, Transform constraintScaler, Transform target, Transform targetsScalers)
		{
			m_TransformsData.UpdateUserTransforms(ObtenerIndexDeUsuario(usuario), constraint, constraintScaler, target, targetsScalers);
		}

		protected override void OnDestroyed(bool wasInitiated, bool usersHadChanged)
		{
			if (usersHadChanged)
			{
				m_TransformsData.Dispose();
			}
		}

		protected override void OnUsersChanged(bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount, NativeArray<int> newUsersIndexes, int newUsersIndexesCount)
		{
			int usersCount = ObtenerUsersCount();
			m_TransformsData.OnUsersChanged(this, usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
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
			if (followUsers)
			{
				dependsOn = new JobChangeTransformWorld
				{
					rotaciones = m_TransformsData.targetsRotation.AsReadOnly(),
					posiciones = m_TransformsData.targetsPosition.AsReadOnly(),
					targetLocalScalas = m_TransformsData.targetsLocalScale.AsReadOnly(),
					targetScalerLocalScalas = m_TransformsData.targetsScalersLocalScale.AsReadOnly(),
					constraintScalerLocalScalas = m_TransformsData.constraintsScalersLocalScale.AsReadOnly()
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
