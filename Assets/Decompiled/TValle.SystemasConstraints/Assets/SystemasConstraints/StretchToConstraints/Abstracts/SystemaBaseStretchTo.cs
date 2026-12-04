using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts.Jobs;
using Assets.SystemasConstraints.StretchToConstraints.Abstracts.Jobs;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.StretchToConstraints.Abstracts
{
	public abstract class SystemaBaseStretchTo<TSystema, TIUserDeSystema> : SystemaConUsuarios<TSystema, TIUserDeSystema> where TSystema : SystemaConUsuarios<TSystema, TIUserDeSystema> where TIUserDeSystema : IUserDeSystema<TSystema>
	{
		[Header("Cambia la rotacion de los usuarios")]
		public bool dampedTrackUsers = true;

		[Header("Cambia la escala local de los usuarios")]
		public bool stretchUsers = true;

		private TransformsData m_TransformsData = new TransformsData();

		private DampedTrackData m_DampedTrackData = new DampedTrackData();

		private StretchData m_StretchData = new StretchData();

		private static ProfilerMarker UPDATE_TRANSFORMS = new ProfilerMarker("SystemaStretchTo.OnUsersChangedTransformsData");

		private static ProfilerMarker UPDATE_DAMPEDTRACK = new ProfilerMarker("SystemaStretchTo.OnUsersChangedDampedTrackData");

		private static ProfilerMarker UPDATE_STRETCHTO = new ProfilerMarker("SystemaStretchTo.OnUsersChangedStretchTo");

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

		public void UpdateInitialStretchData(TIUserDeSystema usuario, float3 initialsScaleFromParent, float restLength)
		{
			m_StretchData.SetInitialData(ObtenerIndexDeUsuario(usuario), initialsScaleFromParent, restLength);
		}

		public void UpdateStretchConfigData(TIUserDeSystema usuario, float3 upward, float2 volumenVariation, float2 maxScale, float3 userScale, float minZScale, float maxZScale)
		{
			m_StretchData.SetConfigData(ObtenerIndexDeUsuario(usuario), upward, volumenVariation, maxScale, userScale, minZScale, maxZScale);
		}

		public float3 ObtenerStretched(TIUserDeSystema usuario)
		{
			return m_StretchData.stretched[ObtenerIndexDeUsuario(usuario)];
		}

		public float3 ObtenerStretchedVariated(TIUserDeSystema usuario)
		{
			return m_StretchData.stretchedVariated[ObtenerIndexDeUsuario(usuario)];
		}

		protected override void OnDestroyed(bool wasInitiated, bool usersHadChanged)
		{
			if (usersHadChanged)
			{
				m_TransformsData.Dispose();
				m_DampedTrackData.Dispose();
				m_StretchData.Dispose();
			}
		}

		protected override void OnUsersChanged(bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount, NativeArray<int> newUsersIndexes, int newUsersIndexesCount)
		{
			int usersCount = ObtenerUsersCount();
			m_TransformsData.OnUsersChanged(this, usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_DampedTrackData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_StretchData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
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
			JobHandle job = IJobParallelForExtensions.Schedule(new JobDampedTrack
			{
				forwardAxis = m_DampedTrackData.forwards,
				ownWorldPositions = m_TransformsData.constraintsPositions,
				targetWorldPositions = m_TransformsData.targetsPositions,
				ownInitialLocalRotations = m_DampedTrackData.ownInitialLocalRotations,
				parentRotations = m_TransformsData.constraintsParentsRotation,
				dampedTrack = m_DampedTrackData.dampedTrack
			}, arrayLength, innerloopBatchCount, dependsOn);
			JobHandle job2 = IJobParallelForExtensions.Schedule(new JobStretchTo
			{
				forwardAxis = m_DampedTrackData.forwards,
				upwardsAxis = m_StretchData.upwards,
				volumenVariations = m_StretchData.volumenVariations,
				maxScales = m_StretchData.maxScales,
				userScales = m_StretchData.userScales,
				minZScales = m_StretchData.minZScales,
				initialsScalesFromParents = m_StretchData.initialsScalesFromParents,
				restLengths = m_StretchData.restLengths,
				targetPositions = m_TransformsData.targetsPositions,
				constriantPositions = m_TransformsData.constraintsPositions,
				constraintsParentsWorldToLocal = m_TransformsData.constraintsParentsWorldToLocal,
				stretched = m_StretchData.stretched,
				stretchedVariated = m_StretchData.stretchedVariated
			}, arrayLength, innerloopBatchCount, dependsOn);
			dependsOn = JobHandle.CombineDependencies(job, job2);
			if (dampedTrackUsers && stretchUsers)
			{
				dependsOn = new JobTransformStretchTo
				{
					dampedTracks = m_DampedTrackData.dampedTrack,
					stretcheds = m_StretchData.stretchedVariated
				}.Schedule(m_TransformsData.constraintsAccess, dependsOn);
			}
			else if (dampedTrackUsers)
			{
				dependsOn = new JobChangeTransformRotation
				{
					rotaciones = m_DampedTrackData.dampedTrack
				}.Schedule(m_TransformsData.constraintsAccess, dependsOn);
			}
			else if (stretchUsers)
			{
				dependsOn = new JobChangeTransformLocalScale
				{
					localScales = m_StretchData.stretchedVariated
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
