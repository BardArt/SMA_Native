using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.SystemasConstraints.DualQuaternionConstraints.Abstracts.Job;
using Assets.SystemasConstraints._Abstract.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.SystemasConstraints.DualQuaternionConstraints.Abstracts
{
	public abstract class SystemaBaseDualQuaternion<TSystema, TIUserDeSystema> : SystemaConUsuarios<TSystema, TIUserDeSystema> where TSystema : SystemaConUsuarios<TSystema, TIUserDeSystema> where TIUserDeSystema : IUserDeSystema<TSystema>
	{
		[Header("Cambia la rotacion de los usuarios")]
		public bool setRotations = true;

		private TransformsData m_TransformsData = new TransformsData();

		private DualQuaternionData m_DualQuaternionData = new DualQuaternionData();

		private void Reset()
		{
			esGlobal = false;
		}

		public void UpdateUserTransforms(TIUserDeSystema usuario, Transform constraint, Transform target, Transform _01, Transform _02)
		{
			m_TransformsData.UpdateUserTransforms(ObtenerIndexDeUsuario(usuario), constraint, target, _01, _02);
		}

		public void UpdateUserInitialData(TIUserDeSystema usuario, Quaternion constraintInitialLocalRotation, Quaternion targetInitialLocalRotation, Quaternion initial01RotationFromConsrtaint, Quaternion initial02RotationFromConsrtaint)
		{
			m_DualQuaternionData.UpdateUserInitials(ObtenerIndexDeUsuario(usuario), constraintInitialLocalRotation, targetInitialLocalRotation, initial01RotationFromConsrtaint, initial02RotationFromConsrtaint);
		}

		public void UpdateConfigData(TIUserDeSystema usuario, float3 ForwardAxis, float2 Weights)
		{
			m_DualQuaternionData.UpdateUserConfig(ObtenerIndexDeUsuario(usuario), ForwardAxis, Weights);
		}

		public void ObtenerRotations(TIUserDeSystema usuario, out Quaternion _01, out Quaternion _02)
		{
			_01 = m_DualQuaternionData.rotations01[ObtenerIndexDeUsuario(usuario)];
			_02 = m_DualQuaternionData.rotations02[ObtenerIndexDeUsuario(usuario)];
		}

		protected override void OnDestroyed(bool wasInitiated, bool usersHadChanged)
		{
			if (usersHadChanged)
			{
				m_TransformsData.Dispose();
				m_DualQuaternionData.Dispose();
			}
		}

		protected override void OnUsersChanged(bool usersHadChanged, NativeArray<int2> usersWentFromToIndexes, int usersWentFromToIndexesCount, NativeArray<int> newUsersIndexes, int newUsersIndexesCount)
		{
			int usersCount = ObtenerUsersCount();
			m_TransformsData.OnUsersChanged(this, usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
			m_DualQuaternionData.OnUsersChanged(usersCount, usersHadChanged, usersWentFromToIndexes, usersWentFromToIndexesCount);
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
			dependsOn = IJobParallelForExtensions.Schedule(new JobDualQuaternion
			{
				constraintsInitialLocalRotations = m_DualQuaternionData.constraintsInitialLocalRotations,
				targetsInitialLocalRotations = m_DualQuaternionData.targetsInitialLocalRotations,
				initialsRotationsFromConsrtaints01 = m_DualQuaternionData.initialsRotationsFromConsrtaints01,
				initialsRotationsFromConsrtaints02 = m_DualQuaternionData.initialsRotationsFromConsrtaints02,
				weights = m_DualQuaternionData.weights,
				forwardAxis = m_DualQuaternionData.forwardAxis,
				constraintsPositions = m_TransformsData.constraintsPositions,
				targetsPositions = m_TransformsData.targetsPositions,
				constraintsRotation = m_TransformsData.constraintsRotation,
				targetsRotation = m_TransformsData.targetsRotation,
				constraintsParentsRotations = m_TransformsData.constraintsParentsRotations,
				targetsParentsRotations = m_TransformsData.targetsParentsRotations,
				rotations01 = m_DualQuaternionData.rotations01,
				rotations02 = m_DualQuaternionData.rotations02
			}, arrayLength, innerloopBatchCount, dependsOn);
			if (setRotations)
			{
				JobHandle job = new JobChangeTransformRotation
				{
					rotaciones = m_DualQuaternionData.rotations01
				}.Schedule(m_TransformsData.access01, dependsOn);
				JobHandle job2 = new JobChangeTransformRotation
				{
					rotaciones = m_DualQuaternionData.rotations02
				}.Schedule(m_TransformsData.access02, dependsOn);
				dependsOn = JobHandle.CombineDependencies(job, job2);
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
