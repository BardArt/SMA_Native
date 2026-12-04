using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints.FollowRotationConstraints.Abstracts.Jobs;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.FollowRotationConstraints.Abstracts
{
	public abstract class SystemaBaseFollowRotation<TSystema, TIUserDeSystema> : SystemaConUsuarios<TSystema, TIUserDeSystema> where TSystema : SystemaConUsuarios<TSystema, TIUserDeSystema> where TIUserDeSystema : IUserDeSystema<TSystema>
	{
		[Header("Cambia la rotacion de los usuarios")]
		public bool followRotationUsers = true;

		private TransformsData m_TransformsData = new TransformsData();

		private FollowRotationData m_FollowRotationData = new FollowRotationData();

		private void Reset()
		{
			esGlobal = false;
		}

		public void UpdateUserTransforms(TIUserDeSystema usuario, Transform constraint, Transform target)
		{
			m_TransformsData.UpdateUserTransforms(ObtenerIndexDeUsuario(usuario), constraint, target);
		}

		public void UpdateUserInitialData(TIUserDeSystema usuario, Quaternion constrainedInitialLocalRotationFromTarget, Quaternion constrainedInitialLocalRotation)
		{
			m_FollowRotationData.SetInitialData(ObtenerIndexDeUsuario(usuario), constrainedInitialLocalRotationFromTarget, constrainedInitialLocalRotation);
		}

		public void UpdateConfigData(TIUserDeSystema usuario, float weight)
		{
			m_FollowRotationData.SetConfigData(ObtenerIndexDeUsuario(usuario), weight);
		}

		protected override void OnDestroyed(bool wasInitiated, bool usersHadChanged)
		{
			if (usersHadChanged)
			{
				m_TransformsData.Dispose();
				m_FollowRotationData.Dispose();
			}
		}

		protected override void OnUsersChanged(bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount, NativeArray<int> newUsersIndexes, int newUsersIndexesCount)
		{
			int usersCount = ObtenerUsersCount();
			m_TransformsData.OnUsersChanged(this, usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_FollowRotationData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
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
			dependsOn = IJobParallelForExtensions.Schedule(new JobFollowRotation
			{
				initialConstraintsRotationsFromTargets = m_FollowRotationData.initialsRotationsFromTargets,
				initialConstraintsRotationsFromParents = m_FollowRotationData.initialsRotationFromParents,
				weights = m_FollowRotationData.weights,
				constraintParentsRotations = m_TransformsData.constraintsParentsRotation,
				targetsRotations = m_TransformsData.targetsRotation,
				followRotations = m_FollowRotationData.followRotations
			}, arrayLength, innerloopBatchCount, dependsOn);
			if (followRotationUsers)
			{
				dependsOn = new JobChangeTransformRotation
				{
					rotaciones = m_FollowRotationData.followRotations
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
