using System;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones
{
	[RequireComponent(typeof(InteraccionSegundaria))]
	public sealed class FingerPointAtInteraction : AplicableBehaviour
	{
		[SerializeField]
		private Transform m_currentTarget;

		[SerializeField]
		private Vector3 m_currentTargetLocalOffset = Vector3.zero;

		private InteraccionSegundaria m_InteraccionSegundaria;

		private InteractionTarget m_handTarget;

		private IAnimatorCharacter m_character;

		[Range(0f, 1f)]
		public float chainDistanceMod = 0.666f;

		private Vector3 m_localUpFromShoulder;

		private Vector3 m_localPositionShoulderFromChest;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.lateUpdateAfterCameraController;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteraccionSegundaria = GetComponent<InteraccionSegundaria>();
			m_handTarget = m_InteraccionSegundaria.GetComponentInChildren<InteractionTarget>();
			if (m_handTarget == null)
			{
				throw new ArgumentNullException("m_handTarget", "m_handTarget null reference.");
			}
			m_character = this.GetComponentEnRoot<IAnimatorCharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			if (!m_character.isStared)
			{
				m_character.stared += M_character_stared;
			}
			else
			{
				M_character_stared(m_character);
			}
		}

		private void M_character_stared(object sender)
		{
			m_localUpFromShoulder = m_character.bones.armsR.transform.InverseTransformDirection(Vector3.up);
			m_localPositionShoulderFromChest = m_character.bones.chest.transform.InverseTransformPoint(m_character.bones.armsR.transform.position);
		}

		public bool StartPointAt(Transform target, Vector3 targetLocalOffset, float duracion, float velocidadInMod, float velocidadOutMod)
		{
			if (!base.isStared)
			{
				return false;
			}
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			m_currentTarget = target;
			m_currentTargetLocalOffset = targetLocalOffset;
			SetHandTargetToTarget();
			return m_InteraccionSegundaria.Ejecutar(9999999, duracion, ControllerPrioridadConfig.interrumpir, velocidadInMod, velocidadOutMod, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
		}

		public void StopPointAt()
		{
			m_InteraccionSegundaria.Detener();
			m_currentTarget = null;
			m_currentTargetLocalOffset = Vector3.zero;
		}

		public override void OnUpdateEvent1()
		{
			if (!m_InteraccionSegundaria.ejecutandose || m_currentTarget == null)
			{
				m_currentTarget = null;
				m_currentTargetLocalOffset = Vector3.zero;
			}
			else
			{
				SetHandTargetToTarget();
			}
		}

		public void SetHandTargetToTarget()
		{
			Vector3 vector = m_currentTarget.TransformPoint(m_currentTargetLocalOffset);
			Vector3 position = m_character.bones.armsR.transform.position;
			Vector3 position2 = m_character.bones.foreArmsR.transform.position;
			Vector3 position3 = m_character.bones.handR.transform.position;
			float num = Vector3.Distance(position, position2) + Vector3.Distance(position2, position3);
			Vector3 vector2 = m_character.bones.chest.transform.TransformPoint(m_localPositionShoulderFromChest);
			Vector3 vector3 = vector - vector2;
			float magnitude = vector3.magnitude;
			Vector3 normalized = vector3.normalized;
			Quaternion rotation = Quaternion.LookRotation(normalized, m_character.bones.armsR.transform.TransformDirection(m_localUpFromShoulder));
			Vector3 position4 = vector2 + normalized * Mathf.Min(magnitude, num * chainDistanceMod);
			m_handTarget.transform.SetPositionAndRotation(position4, rotation);
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				editorTimeVisible = false,
				text = "Ejecutar: interrumpiendo Permanente"
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			if (StartPointAt(m_currentTarget, Vector3.zero, -1f, 1f, 1f))
			{
				Debug.Log("ejecutando: " + base.name);
			}
			else
			{
				Debug.LogWarning("falla ejecutando: " + base.name);
			}
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton5()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				editorTimeVisible = false,
				text = "Detener"
			};
		}

		protected override void OnAplicar5()
		{
			base.OnAplicar5();
			StopPointAt();
		}
	}
}
