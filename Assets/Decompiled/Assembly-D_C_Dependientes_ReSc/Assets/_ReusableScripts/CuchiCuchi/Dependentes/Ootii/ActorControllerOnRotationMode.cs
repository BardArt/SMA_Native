using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Abstracts;
using UnityEngine;
using com.ootii.Actors;
using com.ootii.Actors.AnimationControllers;
using com.ootii.Cameras;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii
{
	public sealed class ActorControllerOnRotationMode : CharacterRotationMode
	{
		public bool limitarPitchWithInteractedRootMotion;

		public float minYawMoving = -180f;

		public float maxYawMoving = 180f;

		private MotionController motionController;

		private ActorController actorController;

		private AnimatorCharacter m_AnimatorCharacter;

		private ViewMotor m_motor;

		[SerializeField]
		private float m_defaultMinYaw;

		[SerializeField]
		private float m_defaultMaxYaw;

		[SerializeField]
		private float m_defaultMinPitch;

		[SerializeField]
		private float m_defaultMaxPitch;

		private bool m_lastMotorState;

		private bool m_lastStateIsMoving;

		[SerializeField]
		private ModificableDeFloat m_PitchModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_YawRModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_YawLModificable = new ModificableDeFloat(1f);

		public sealed override int updateEvent3Index => 1;

		public ModificableDeFloat pitchModificable => m_PitchModificable;

		public ModificableDeFloat yawRModificable => m_YawRModificable;

		public ModificableDeFloat yawLModificable => m_YawLModificable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			motionController = GetComponentInChildren<MotionController>();
			actorController = GetComponentInChildren<ActorController>();
			m_AnimatorCharacter = this.GetComponentEnCharacter<AnimatorCharacter>();
			if (m_AnimatorCharacter == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			if (motionController == null)
			{
				Debug.LogWarning("No MotionController found on OotiiPuppet.cs GameObject. Please add OotiiPuppet.cs to the same Gameobject as the MotionController.", base.transform);
			}
			else if (actorController == null)
			{
				Debug.LogWarning("No ActorController found on OotiiPuppet.cs GameObject. Please add OotiiPuppet.cs to the same Gameobject as the ActorController.", base.transform);
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_lastStateIsMoving = false;
		}

		public override void OnUpdateEvent3()
		{
			if (m_motor != null && m_motor.RotateAnchor != m_lastMotorState)
			{
				flagUpdateModo = true;
			}
		}

		public void ActualizarMotor()
		{
			CameraController cameraController = motionController.CameraRig as CameraController;
			if (motionController.CameraRig == null)
			{
				m_motor = null;
				return;
			}
			m_motor = cameraController.ActiveMotor as ViewMotor;
			if (m_motor != null)
			{
				m_defaultMinYaw = m_motor.MinYaw;
				m_defaultMaxYaw = m_motor.MaxYaw;
				m_defaultMinPitch = m_motor.MinPitch;
				m_defaultMaxPitch = m_motor.MaxPitch;
			}
		}

		protected override void OnModoChanged()
		{
			if (m_motor == null)
			{
				ActualizarMotor();
			}
			if (m_motor == null)
			{
				Debug.LogWarning("se requiere un motor de typo " + typeof(ViewMotor).Name, this);
				return;
			}
			switch (modo)
			{
			case Modo.bodyRotation:
			{
				bool lastMotorState = (m_motor.RotateAnchor = true);
				m_lastMotorState = lastMotorState;
				m_motor.RigController._Transform.position = m_motor.Anchor.position + m_motor.Anchor.rotation * m_motor.AnchorOffset + m_motor.Anchor.rotation * m_motor._Offset;
				m_motor.RigController._Transform.rotation = Quaternion.Euler(m_motor.RigController._Transform.rotation.eulerAngles.x, m_motor.Anchor.rotation.eulerAngles.y, 0f);
				break;
			}
			case Modo.headRotation:
			{
				bool lastMotorState = (m_motor.RotateAnchor = false);
				m_lastMotorState = lastMotorState;
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(modo.ToString());
			}
		}

		protected override void OnCharacterPositionChanged(Vector3 position, Quaternion rotation)
		{
			if (!(MainChar.current != base.character))
			{
				m_motor.RotateAnchor = true;
				m_motor.RigController._Transform.position = position + rotation * m_motor.AnchorOffset + rotation * m_motor._Offset;
				m_motor.RigController._Transform.rotation = Quaternion.Euler(m_motor.RigController._Transform.rotation.eulerAngles.x, rotation.eulerAngles.y, 0f);
				Singleton<CurrentMainChar>.instance.camara.UpdateCamera();
				m_motor.RigController._Transform.position = position + rotation * m_motor.AnchorOffset + rotation * m_motor._Offset;
				m_motor.RigController._Transform.rotation = Quaternion.Euler(m_motor.RigController._Transform.rotation.eulerAngles.x, rotation.eulerAngles.y, 0f);
				flagUpdateModo = true;
			}
		}

		protected override void CheckingMode()
		{
			if (m_motor == null)
			{
				ActualizarMotor();
			}
			if (m_motor == null)
			{
				Debug.LogWarning("se requiere un motor de typo " + typeof(ViewMotor).Name, this);
				return;
			}
			float num = 0f;
			if (limitarPitchWithInteractedRootMotion && Singleton<CurrentMainChar>.instance.camara != null && Singleton<CurrentMainChar>.instance.camara.anchorMode == CurrentMainChar.AnchorMode.animatorRootMotion)
			{
				Vector3 vector = Quaternion.Inverse(m_AnimatorCharacter.animatorRootMotionTransform.rotation) * m_AnimatorCharacter.interactedBodyAnimatorRootMotionTransform.rotation * Vector3.forward;
				Vector3 vector2 = Math3d.ProjectVectorOnPlane(Vector3.right, vector);
				if (vector2 != Vector3.zero)
				{
					num = Mathf.Atan2(vector2.y, vector2.z) * 57.29578f;
				}
			}
			ActorState state = actorController.State;
			bool flag = actorController.enabled && state.Velocity.sqrMagnitude > 0f;
			bool num2 = flag != m_lastStateIsMoving;
			m_lastStateIsMoving = flag;
			float num3 = m_PitchModificable.ModificarValor(1f);
			float num4 = m_YawRModificable.ModificarValor(1f);
			float num5 = m_YawLModificable.ModificarValor(1f);
			float target = (flag ? (minYawMoving * num5) : (m_defaultMinYaw * num5));
			float target2 = (flag ? (maxYawMoving * num4) : (m_defaultMaxYaw * num4));
			m_motor._MinYaw = Mathf.MoveTowards(m_motor._MinYaw, target, Time.deltaTime * 360f);
			m_motor._MaxYaw = Mathf.MoveTowards(m_motor._MaxYaw, target2, Time.deltaTime * 360f);
			m_motor.MinPitch = Mathf.MoveTowards(m_motor._MinPitch, (m_defaultMinPitch - num) * num3, Time.deltaTime * 360f);
			m_motor.MaxPitch = Mathf.MoveTowards(m_motor._MaxPitch, (m_defaultMaxPitch - num) * num3, Time.deltaTime * 360f);
			if (num2)
			{
				m_motor._Smoothing = 0f;
			}
		}
	}
}
