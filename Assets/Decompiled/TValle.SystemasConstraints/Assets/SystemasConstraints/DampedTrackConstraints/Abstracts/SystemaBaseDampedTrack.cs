using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts.Jobs;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.DampedTrackConstraints.Abstracts
{
	public abstract class SystemaBaseDampedTrack<TSystema, TIUserDeSystema> : SystemaConUsuarios<TSystema, TIUserDeSystema> where TSystema : SystemaConUsuarios<TSystema, TIUserDeSystema> where TIUserDeSystema : IUserDeSystema<TSystema>
	{
		[Header("Cambia la rotacion de los usuarios")]
		public bool dampedTrackUsers = true;

		[Header("Cambia la escala local de los usuarios")]
		public bool stretchUsers = true;

		private TransformsData m_TransformsData = new TransformsData();

		private DampedTrackData m_DampedTrackData = new DampedTrackData();

		private void Reset()
		{
			esGlobal = false;
		}

		public void UpdateUserTransforms(TIUserDeSystema usuario, Transform constraint, Transform target)
		{
			m_TransformsData.UpdateUserTransforms(ObtenerIndexDeUsuario(usuario), constraint, target);
		}

		public void UpdateUserInitialDampedTrackData(TIUserDeSystema usuario, Quaternion initialLocalRotation)
		{
			m_DampedTrackData.UpdateUserInitialLocalRotation(ObtenerIndexDeUsuario(usuario), initialLocalRotation);
		}

		public void UpdateDampedConfigData(TIUserDeSystema usuario, float3 forward)
		{
			m_DampedTrackData.UpdateUserConfig(ObtenerIndexDeUsuario(usuario), forward);
		}

		public Quaternion ObtenerDamepedTrack(TIUserDeSystema usuario)
		{
			return m_DampedTrackData.dampedTrack[ObtenerIndexDeUsuario(usuario)];
		}

		protected override void OnDestroyed(bool wasInitiated, bool usersHadChanged)
		{
			if (usersHadChanged)
			{
				m_TransformsData.Dispose();
				m_DampedTrackData.Dispose();
			}
		}

		protected override void OnUsersChanged(bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount, NativeArray<int> newUsersIndexes, int newUsersIndexesCount)
		{
			int usersCount = ObtenerUsersCount();
			m_TransformsData.OnUsersChanged(this, usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_DampedTrackData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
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
				targetWorldPositions = m_TransformsData.targetsPositions,
				ownInitialLocalRotations = m_DampedTrackData.ownInitialLocalRotations,
				parentRotations = m_TransformsData.constraintsParentsRotation,
				dampedTrack = m_DampedTrackData.dampedTrack
			}, arrayLength, innerloopBatchCount, dependsOn);
			if (dampedTrackUsers)
			{
				dependsOn = new JobChangeTransformRotation
				{
					rotaciones = m_DampedTrackData.dampedTrack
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
