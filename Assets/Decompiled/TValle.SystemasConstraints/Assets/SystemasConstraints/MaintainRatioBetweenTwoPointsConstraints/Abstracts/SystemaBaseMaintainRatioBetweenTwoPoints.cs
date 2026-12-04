using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints.MaintainRatioBetweenTwoPointsConstraints.Abstracts.Jobs;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.MaintainRatioBetweenTwoPointsConstraints.Abstracts
{
	public abstract class SystemaBaseMaintainRatioBetweenTwoPoints<TSystema, TIUserDeSystema> : SystemaConUsuarios<TSystema, TIUserDeSystema> where TSystema : SystemaConUsuarios<TSystema, TIUserDeSystema> where TIUserDeSystema : IUserDeSystema<TSystema>
	{
		[Header("Cambia la rotacion de los usuarios")]
		public bool maintainRatioOfUsers = true;

		private TransformsData m_TransformsData = new TransformsData();

		private MaintainRatioBetweenTwoPointsData m_MaintainRatioBetweenTwoPointsData = new MaintainRatioBetweenTwoPointsData();

		private void Reset()
		{
			esGlobal = false;
		}

		public void UpdateUserTransforms(TIUserDeSystema usuario, Transform constrained, Transform target1, Transform target2)
		{
			m_TransformsData.UpdateUserTransforms(ObtenerIndexDeUsuario(usuario), constrained, target1, target2);
		}

		public void UpdateUserInitialData(TIUserDeSystema usuario, Vector3 initialTarget1Position, Vector3 initialTarget2Position, Vector3 initialConstrainedPosition)
		{
			m_MaintainRatioBetweenTwoPointsData.SetInitialData(ObtenerIndexDeUsuario(usuario), initialTarget1Position, initialTarget2Position, initialConstrainedPosition);
		}

		protected override void OnDestroyed(bool wasInitiated, bool usersHadChanged)
		{
			if (usersHadChanged)
			{
				m_TransformsData.Dispose();
				m_MaintainRatioBetweenTwoPointsData.Dispose();
			}
		}

		protected override void OnUsersChanged(bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount, NativeArray<int> newUsersIndexes, int newUsersIndexesCount)
		{
			int usersCount = ObtenerUsersCount();
			m_TransformsData.OnUsersChanged(this, usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_MaintainRatioBetweenTwoPointsData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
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
			dependsOn = IJobParallelForExtensions.Schedule(new JobMaintainRatioBetweenTwoPoints
			{
				ratios = m_MaintainRatioBetweenTwoPointsData.ratios,
				target1Positions = m_TransformsData.targets1Positions,
				target2Positions = m_TransformsData.targets2Positions,
				maintainedPositions = m_MaintainRatioBetweenTwoPointsData.maintainedPositions
			}, arrayLength, innerloopBatchCount, dependsOn);
			if (maintainRatioOfUsers)
			{
				dependsOn = new JobChangeTransformPosition
				{
					posiciones = m_MaintainRatioBetweenTwoPointsData.maintainedPositions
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
