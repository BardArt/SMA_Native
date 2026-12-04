using System;
using System.Collections.Generic;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ControllerPoses;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scriptables;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.Bones.Gizmos.BeachGirl.Runtime
{
	[RequireComponent(typeof(GizmoDeBoneRMInfo))]
	[RequireComponent(typeof(GizmoDeBone))]
	public class LoadAplicarEffectorConfigDeBone : CustomMonobehaviour
	{
		private GizmoDeBone m_GizmoDeBone;

		private GizmoDeBoneRMInfo m_GizmoDeBoneRMInfo;

		private IInteraccionesDeCharacter m_interacciones;

		private PrepararCustomPoseOnEditMode m_owner;

		private static List<IInteractionOrden> m_ejecutandoseTEMP = new List<IInteractionOrden>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_GizmoDeBone = GetComponent<GizmoDeBone>();
			m_GizmoDeBoneRMInfo = GetComponent<GizmoDeBoneRMInfo>();
			m_interacciones = this.GetComponentEnRoot<IInteraccionesDeCharacter>();
			m_owner = GetComponentInParent<PrepararCustomPoseOnEditMode>();
			if (m_interacciones == null)
			{
				throw new ArgumentNullException("m_interacciones", "m_interacciones null reference.");
			}
			if (m_owner == null)
			{
				throw new ArgumentNullException("m_owner", "m_owner null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_GizmoDeBone.userCambioEffectorConfig += M_GizmoDeBone_userActualizoEffectorConfig;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_GizmoDeBone)
			{
				m_GizmoDeBone.userCambioEffectorConfig -= M_GizmoDeBone_userActualizoEffectorConfig;
			}
		}

		private void M_GizmoDeBone_userActualizoEffectorConfig(GizmoDeBone obj)
		{
			SetConfigAEffector();
		}

		public void SetConfigAEffector()
		{
			if (m_GizmoDeBoneRMInfo.isEffector)
			{
				InteraccionDeCharacter interaccionPar = m_interacciones.ObtenerBase(m_owner.interaccionName.GetInteractionID());
				SetConfigAEffectorAInteraccion(interaccionPar, out var user);
				SetConfigAEffectorAOrdenes(user);
			}
		}

		private void SetConfigAEffectorAInteraccion(InteraccionDeCharacter interaccionPar, out IInteractionController user)
		{
			InteraccionEffectorParInfo interaccionEffectorParInfo = interaccionPar.instancia.datosDeParesDeEfecctors.BuscarParaEffector(m_GizmoDeBoneRMInfo.effector);
			interaccionEffectorParInfo.puedeApoyarseExtencion = (interaccionEffectorParInfo.puedeApoyarse = m_GizmoDeBone.boneMuscleConfig.puedeApoyarse);
			interaccionEffectorParInfo.fijaPorAnimacion = !m_GizmoDeBone.boneMuscleConfig.puedeInteractuar;
			interaccionEffectorParInfo.puedeTrasladarse = m_GizmoDeBone.boneMuscleConfig.puedeReaccionar;
			if (interaccionPar.instancia.ejecutandose)
			{
				user = interaccionPar.instancia.user;
			}
			else
			{
				user = null;
			}
		}

		private void SetConfigAEffectorAOrdenes(IInteractionController user)
		{
			if (user == null)
			{
				return;
			}
			try
			{
				user.ObtenerEjecutandose(m_GizmoDeBoneRMInfo.effector, 0, m_ejecutandoseTEMP);
				for (int i = 0; i < m_ejecutandoseTEMP.Count; i++)
				{
					IInteractionOrden interactionOrden = m_ejecutandoseTEMP[i];
					bool puedeApoyarseExt = (interactionOrden.puedeApoyarse = m_GizmoDeBone.boneMuscleConfig.puedeApoyarse);
					interactionOrden.puedeApoyarseExt = puedeApoyarseExt;
					interactionOrden.fijaPorAnimacion = !m_GizmoDeBone.boneMuscleConfig.puedeInteractuar;
					interactionOrden.puedeTrasladarse = m_GizmoDeBone.boneMuscleConfig.puedeReaccionar;
				}
			}
			finally
			{
				m_ejecutandoseTEMP.Clear();
			}
		}

		public void LoadConfigFromInteraction(InteraccionPrimariaBase interaction, ConfiguracionDePoscionSexual currentPoseConfig)
		{
			if (!m_GizmoDeBoneRMInfo.isEffector)
			{
				return;
			}
			if (interaction == null)
			{
				if (currentPoseConfig?.musclesConfig == null)
				{
					switch (m_GizmoDeBoneRMInfo.effector)
					{
					case FullBodyBipedEffector.Body:
					case FullBodyBipedEffector.LeftShoulder:
					case FullBodyBipedEffector.RightShoulder:
					case FullBodyBipedEffector.LeftThigh:
					case FullBodyBipedEffector.RightThigh:
					case FullBodyBipedEffector.LeftHand:
					case FullBodyBipedEffector.RightHand:
						m_GizmoDeBone.boneMuscleConfig.puedeApoyarse = false;
						m_GizmoDeBone.boneMuscleConfig.puedeInteractuar = true;
						m_GizmoDeBone.boneMuscleConfig.puedeReaccionar = true;
						break;
					case FullBodyBipedEffector.LeftFoot:
					case FullBodyBipedEffector.RightFoot:
						m_GizmoDeBone.boneMuscleConfig.puedeApoyarse = true;
						m_GizmoDeBone.boneMuscleConfig.puedeInteractuar = true;
						m_GizmoDeBone.boneMuscleConfig.puedeReaccionar = false;
						break;
					default:
						throw new ArgumentOutOfRangeException(m_GizmoDeBoneRMInfo.effector.ToString());
					}
					SetConfigAEffector();
				}
				else
				{
					ReusableMusclesConfig musclesConfig = currentPoseConfig.musclesConfig;
					bool flag = (m_GizmoDeBoneRMInfo.effector switch
					{
						FullBodyBipedEffector.Body => musclesConfig.musclesConfig.spine1, 
						FullBodyBipedEffector.LeftShoulder => musclesConfig.musclesConfig.shoulders.l, 
						FullBodyBipedEffector.RightShoulder => musclesConfig.musclesConfig.shoulders.r, 
						FullBodyBipedEffector.LeftThigh => musclesConfig.musclesConfig.thighs.l, 
						FullBodyBipedEffector.RightThigh => musclesConfig.musclesConfig.thighs.r, 
						FullBodyBipedEffector.LeftHand => musclesConfig.musclesConfig.hands.l, 
						FullBodyBipedEffector.RightHand => musclesConfig.musclesConfig.hands.r, 
						FullBodyBipedEffector.LeftFoot => musclesConfig.musclesConfig.feets.l, 
						FullBodyBipedEffector.RightFoot => musclesConfig.musclesConfig.feets.r, 
						_ => throw new ArgumentOutOfRangeException(m_GizmoDeBoneRMInfo.effector.ToString()), 
					}).props.pinWeight >= 0.9f;
					m_GizmoDeBone.boneMuscleConfig.puedeApoyarse = flag;
					m_GizmoDeBone.boneMuscleConfig.puedeInteractuar = true;
					m_GizmoDeBone.boneMuscleConfig.puedeReaccionar = !flag;
					SetConfigAEffector();
				}
			}
			else
			{
				InteraccionEffectorParInfo interaccionEffectorParInfo = interaction.datosDeParesDeEfecctors.BuscarParaEffector(m_GizmoDeBoneRMInfo.effector);
				if (interaccionEffectorParInfo == null)
				{
					Debug.LogError("No se encontro config en interaccion para effector: " + m_GizmoDeBoneRMInfo.effector, this);
					return;
				}
				m_GizmoDeBone.boneMuscleConfig.puedeApoyarse = interaccionEffectorParInfo.puedeApoyarse;
				m_GizmoDeBone.boneMuscleConfig.puedeInteractuar = !interaccionEffectorParInfo.fijaPorAnimacion;
				m_GizmoDeBone.boneMuscleConfig.puedeReaccionar = interaccionEffectorParInfo.puedeTrasladarse;
				SetConfigAEffector();
			}
		}
	}
}
