using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts.Jobs;
using Assets.SystemasConstraints.RunTime.LimitAxisRotation.Abstracts.Jobs;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.RunTime.LimitAxisRotation.Abstracts
{
	public class SystemaBaseLimitAxisRotation<TSystema, TIUserDeSystema> : SystemaConUsuarios<TSystema, TIUserDeSystema> where TSystema : SystemaConUsuarios<TSystema, TIUserDeSystema> where TIUserDeSystema : IUserDeSystema<TSystema>
	{
		public bool debugUsers;

		[ReadOnly]
		[SerializeField]
		private Transform[] m_debugUsers;

		[Header("Limitar la rotacion de los usuarios")]
		public bool limitUsers = true;

		private TransformsData m_TransformsData = new TransformsData();

		private DampedTrackData m_DampedTrackData = new DampedTrackData();

		private LimitAxisRotationData m_LimitAxisRotationData = new LimitAxisRotationData();

		private void Reset()
		{
			esGlobal = false;
		}

		public void UpdateUserTransforms(TIUserDeSystema usuario, Transform constraint)
		{
			m_TransformsData.UpdateUserTransforms(ObtenerIndexDeUsuario(usuario), constraint);
		}

		public void UpdateUserInitialDampedTrackData(TIUserDeSystema usuario, Quaternion initialLocalRotation)
		{
			m_DampedTrackData.UpdateUserInitialLocalRotation(ObtenerIndexDeUsuario(usuario), initialLocalRotation);
		}

		public void UpdateLimitAxisConfigData(TIUserDeSystema usuario, float degrees, float3 rotationAxis)
		{
			int index = ObtenerIndexDeUsuario(usuario);
			m_DampedTrackData.UpdateUserConfig(index, rotationAxis);
			m_LimitAxisRotationData.SetConfigData(index, degrees);
			m_TransformsData.UpdateUserTransformsConfigs(index, rotationAxis);
		}

		protected override void OnDestroyed(bool wasInitiated, bool usersHadChanged)
		{
			if (usersHadChanged)
			{
				m_TransformsData.Dispose();
				m_DampedTrackData.Dispose();
				m_LimitAxisRotationData.Dispose();
			}
		}

		protected override void OnUsersChanged(bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount, NativeArray<int> newUsersIndexes, int newUsersIndexesCount)
		{
			int usersCount = ObtenerUsersCount();
			m_TransformsData.OnUsersChanged(this, usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_DampedTrackData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_LimitAxisRotationData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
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
			dependsOn = IJobParallelForExtensions.Schedule(new JobDampedTrack
			{
				forwardAxis = m_DampedTrackData.forwards,
				ownWorldPositions = m_TransformsData.constraintsPositions,
				targetWorldPositions = m_TransformsData.constraintsDirectionsPoints,
				ownInitialLocalRotations = m_DampedTrackData.ownInitialLocalRotations,
				parentRotations = m_TransformsData.constraintsParentsRotation,
				dampedTrack = m_DampedTrackData.dampedTrack
			}, arrayLength, innerloopBatchCount, dependsOn);
			dependsOn = IJobParallelForExtensions.Schedule(new JobLimitAxisRotation
			{
				degrees = m_LimitAxisRotationData.degrees,
				currentRotations = m_TransformsData.constraintsRotation,
				dampedRotations = m_DampedTrackData.dampedTrack,
				limited = m_LimitAxisRotationData.limited
			}, arrayLength, innerloopBatchCount, dependsOn);
			if (limitUsers)
			{
				dependsOn = new JobChangeTransformRotation
				{
					rotaciones = m_LimitAxisRotationData.limited
				}.Schedule(m_TransformsData.constraintsAccess, dependsOn);
			}
			if (debugUsers)
			{
				m_debugUsers = new Transform[m_TransformsData.constraintsAccess.length];
				for (int i = 0; i < m_TransformsData.constraintsAccess.length; i++)
				{
					m_debugUsers[i] = m_TransformsData.constraintsAccess[i];
				}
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
