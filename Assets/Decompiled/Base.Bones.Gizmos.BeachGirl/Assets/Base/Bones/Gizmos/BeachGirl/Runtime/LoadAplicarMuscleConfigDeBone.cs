using System;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Clases;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ControllerPoses;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scriptables;
using UnityEngine;

namespace Assets.Base.Bones.Gizmos.BeachGirl.Runtime
{
	[RequireComponent(typeof(GizmoDeBoneRMInfo))]
	[RequireComponent(typeof(GizmoDeBone))]
	public class LoadAplicarMuscleConfigDeBone : CustomMonobehaviour
	{
		private GizmoDeBone m_GizmoDeBone;

		private GizmoDeBoneRMInfo m_GizmoDeBoneRMInfo;

		private AnimController m_AnimController;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_GizmoDeBone = GetComponent<GizmoDeBone>();
			m_GizmoDeBoneRMInfo = GetComponent<GizmoDeBoneRMInfo>();
			m_AnimController = this.GetComponentEnRoot<AnimController>();
			if (m_AnimController == null)
			{
				throw new ArgumentNullException("m_AnimController", "m_AnimController null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_GizmoDeBone.userActualizoMuscleConfig += M_GizmoDeBone_userActualizoMuscleConfig;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_GizmoDeBone)
			{
				m_GizmoDeBone.userActualizoMuscleConfig -= M_GizmoDeBone_userActualizoMuscleConfig;
			}
		}

		private void M_GizmoDeBone_userActualizoMuscleConfig(GizmoDeBone obj)
		{
			SetConfigAMuscle(updatePoseConfig: true);
		}

		public void SetConfigAMuscle(bool updatePoseConfig)
		{
			if (!m_GizmoDeBoneRMInfo.esMusculo)
			{
				return;
			}
			PuppetMuscleConfig puppetMuscleConfig = Singleton<FemalePosesConfigs>.instance.GetConfig(TipoDePose.custom).musclesConfig.musclesConfig.Buscar(m_GizmoDeBoneRMInfo.muscle, m_GizmoDeBoneRMInfo.side);
			if (puppetMuscleConfig == null)
			{
				Debug.LogError("No se encontro config de musculo: " + m_GizmoDeBoneRMInfo.muscle, this);
				return;
			}
			puppetMuscleConfig.props.pinWeight = m_GizmoDeBone.boneMuscleConfig.musclePin;
			puppetMuscleConfig.props.muscleWeight = m_GizmoDeBone.boneMuscleConfig.muscleSpring;
			puppetMuscleConfig.props.muscleDamper = m_GizmoDeBone.boneMuscleConfig.muscleDamper;
			if (updatePoseConfig)
			{
				m_AnimController.UpdatePoseConfig(force: true);
			}
		}

		public void LoadConfigFromMuscleConfig(ReusableMusclesConfig muscleConfig)
		{
			if (m_GizmoDeBoneRMInfo.esMusculo)
			{
				if (muscleConfig == null)
				{
					throw new ArgumentNullException("muscleConfig", "muscleConfig null reference.");
				}
				PuppetMuscleConfig puppetMuscleConfig = muscleConfig.musclesConfig.Buscar(m_GizmoDeBoneRMInfo.muscle, m_GizmoDeBoneRMInfo.side);
				if (puppetMuscleConfig == null)
				{
					Debug.LogError("No se encontro config de musculo: " + m_GizmoDeBoneRMInfo.muscle, this);
					return;
				}
				m_GizmoDeBone.boneMuscleConfig.musclePin = puppetMuscleConfig.props.pinWeight;
				m_GizmoDeBone.boneMuscleConfig.muscleSpring = puppetMuscleConfig.props.muscleWeight;
				m_GizmoDeBone.boneMuscleConfig.muscleDamper = puppetMuscleConfig.props.muscleDamper;
				SetConfigAMuscle(updatePoseConfig: false);
			}
		}
	}
}
