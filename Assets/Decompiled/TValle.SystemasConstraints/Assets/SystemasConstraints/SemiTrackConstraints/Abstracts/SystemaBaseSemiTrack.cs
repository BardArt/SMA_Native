using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints.SemiTrackConstraints.Abstracts.Jobs;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.SemiTrackConstraints.Abstracts
{
	public abstract class SystemaBaseSemiTrack<TSystema, TIUserDeSystema> : SystemaConUsuarios<TSystema, TIUserDeSystema> where TSystema : SystemaConUsuarios<TSystema, TIUserDeSystema> where TIUserDeSystema : IUserDeSystema<TSystema>
	{
		[Header("Cambia la rotacion de los usuarios")]
		public bool semiTrackUsers = true;

		private TransformsData m_TransformsData = new TransformsData();

		private SemiTrackData m_SemiTrackData = new SemiTrackData();

		private void Reset()
		{
			esGlobal = false;
		}

		public void UpdateUserTransforms(TIUserDeSystema usuario, Transform constraint, Transform target)
		{
			m_TransformsData.UpdateUserTransforms(ObtenerIndexDeUsuario(usuario), constraint, target);
		}

		public void UpdateUserInitialData(TIUserDeSystema usuario, Quaternion initialLocalRotation)
		{
			m_SemiTrackData.SetInitialData(ObtenerIndexDeUsuario(usuario), initialLocalRotation);
		}

		public void UpdateConfigData(TIUserDeSystema usuario, float weight)
		{
			m_SemiTrackData.SetConfigData(ObtenerIndexDeUsuario(usuario), weight);
		}

		protected override void OnDestroyed(bool wasInitiated, bool usersHadChanged)
		{
			if (usersHadChanged)
			{
				m_TransformsData.Dispose();
				m_SemiTrackData.Dispose();
			}
		}

		protected override void OnUsersChanged(bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount, NativeArray<int> newUsersIndexes, int newUsersIndexesCount)
		{
			int usersCount = ObtenerUsersCount();
			m_TransformsData.OnUsersChanged(this, usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_SemiTrackData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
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
			dependsOn = IJobParallelForExtensions.Schedule(new JobSemiTrack
			{
				initialconstraintsRotationsFromParents = m_SemiTrackData.initialsRotationFromParents,
				weights = m_SemiTrackData.weights,
				constraintParentsRotations = m_TransformsData.constraintParentsRotations,
				targetsRotations = m_TransformsData.targetsRotations,
				semiTrackeds = m_SemiTrackData.semiTracked
			}, arrayLength, innerloopBatchCount, dependsOn);
			if (semiTrackUsers)
			{
				dependsOn = new JobChangeTransformRotation
				{
					rotaciones = m_SemiTrackData.semiTracked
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
