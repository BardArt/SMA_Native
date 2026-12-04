using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	[RequireComponent(typeof(HandControllerV2))]
	public class HandCameraControllerV2 : CustomUpdatedMonobehaviourBase
	{
		public bool activado;

		public float fixPositionRestoreVelocity = 2f;

		public float fixRotationRestoreVelocity = 2f;

		private UpdateAutoId m_updateId;

		[Obsolete("", true)]
		public float positionWeigth;

		[Obsolete("", true)]
		public float rotationWeigth;

		[SerializeField]
		private float handGointOutSpeed = 5f;

		[SerializeField]
		private float handGointOutSpeedInPower = 1.2f;

		[SerializeField]
		private float handGointInSpeed = 3f;

		[SerializeField]
		private float handGointInSpeedInPower = 0.5f;

		private Transform m_hand;

		private Transform m_forearm;

		private Transform m_arm;

		private Animator m_Animator;

		private Character m_character;

		[Obsolete("", true)]
		private HandPoser handPoser;

		public IViewPortPositionContainer viewPortPositionContainer;

		public IDepthPositionContainer depthPositionContainer;

		public Vector3 userDefinedPosition;

		public Quaternion userDefinedRotation;

		public Quaternion cameraRotationOnHandTransformUpdate;

		public Quaternion userRotationOffSet;

		public Vector3 fixingPositionOffSet;

		public Quaternion fixingRotationOffSet;

		[SerializeField]
		private float m_minModBrazoLargo = 0.4f;

		[SerializeField]
		private float m_maxModBrazoLargo = 1.2f;

		public bool limitarDistancia = true;

		public bool limitarAngulo;

		public bool puedeMoverHand = true;

		[SerializeField]
		[Range(1f, 180f)]
		private float m_MaxBrazoAngle = 85f;

		[SerializeField]
		private float m_SmoothTime = 0.01f;

		[SerializeField]
		private float m_MaxSpeed = 20f;

		private Vector3 m_vel;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_limiteAnguloSobrepasado;

		private IIKUpdater m_IIKUpdater;

		private Side m_side;

		[Obsolete("", true)]
		private Camera m_mainCamera;

		private HandControllerV2 m_HandController;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_isMovingHand;

		[Obsolete("", true)]
		private FullBodyBipedIK m_ik;

		protected bool IsActivated
		{
			get
			{
				if (m_HandController.currentPose != null && base.isActiveAndEnabled)
				{
					return activado;
				}
				return false;
			}
		}

		[Obsolete("", true)]
		public Camera referenceCamera => m_mainCamera;

		[Obsolete("", true)]
		public Transform referenceCameraTransform => m_mainCamera.transform;

		public HandControllerV2 handController => m_HandController;

		public bool handWasMoved
		{
			get
			{
				if (m_isMovingHand && activado && puedeMoverHand)
				{
					return base.enabled;
				}
				return false;
			}
		}

		public Transform hand => m_hand;

		public event UpdatingHandPositionV2 updatingHandPosition;

		public event Action updatedHandPosition;

		public event UpdatingHandPositionV2 updatingHandPositionPhysics;

		public event Action updatedHandPositionPhysics;

		[Obsolete("", true)]
		public event UpdatingHandPositionFixing updatingHandPositionFixing1;

		[Obsolete("", true)]
		public event UpdatingHandPositionFixing updatingHandPositionFixing2;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
			m_IIKUpdater = this.GetComponentEnCharacter<IIKUpdater>();
			if (m_IIKUpdater == null)
			{
				throw new ArgumentNullException("iKBeforePhysicsV2", "iKBeforePhysicsV2 null reference.");
			}
			if (m_IIKUpdater.CantidadDePasadasDeIK(2) < 2)
			{
				throw new NotSupportedException();
			}
			m_HandController = GetComponent<HandControllerV2>();
			fixingRotationOffSet = Quaternion.identity;
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_IIKUpdater.onSingleIKUpdatingPass1 += M_IIKUpdater_passing;
			m_IIKUpdater.onPhysicsIKUpdating += M_IIKUpdater_onPhysicsIKUpdating;
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_IIKUpdater != null)
			{
				m_IIKUpdater.onSingleIKUpdatingPass1 -= M_IIKUpdater_passing;
				m_IIKUpdater.onPhysicsIKUpdating -= M_IIKUpdater_onPhysicsIKUpdating;
			}
		}

		public void Init(Side side)
		{
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			m_Animator = m_character.GetComponentInChildren<Animator>();
			m_side = side;
			if (m_character == null)
			{
				throw new ArgumentNullException("character", "character null reference.");
			}
			if (m_Animator == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			switch (side)
			{
			case Side.L:
				m_hand = m_Animator.GetBoneTransform(HumanBodyBones.LeftHand);
				m_forearm = m_Animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
				m_arm = m_Animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
				break;
			case Side.R:
				m_hand = m_Animator.GetBoneTransform(HumanBodyBones.RightHand);
				m_forearm = m_Animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
				m_arm = m_Animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			Initialize();
			ManualStart();
		}

		private void M_IIKUpdater_passing(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (base.isInitiated && IKEventData.layer == 2 && IKEventData.esUltimoDeLayer && PassEventData.esUltimo && IsActivated)
			{
				UpdateHandTransform();
			}
		}

		private void M_IIKUpdater_onPhysicsIKUpdating(IIKUpdater obj)
		{
			Transform currentPose = m_HandController.currentPose;
			if (!(currentPose == null) && puedeMoverHand)
			{
				this.updatingHandPositionPhysics?.Invoke(ref userDefinedPosition, ref userDefinedRotation, m_hand, currentPose, this);
				currentPose.SetPositionAndRotation(userDefinedPosition, userDefinedRotation);
				this.updatedHandPositionPhysics?.Invoke();
			}
		}

		protected sealed override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		private void UpdateHandTransform()
		{
			Transform currentPose = m_HandController.currentPose;
			if (currentPose == null)
			{
				return;
			}
			Camera camera = Singleton<CurrentMainChar>.instance.camara?.camara;
			if (!(camera == null) && viewPortPositionContainer != null && depthPositionContainer != null)
			{
				Vector2 viewportPosition = viewPortPositionContainer.viewportPosition;
				float depthPosition = depthPositionContainer.depthPosition;
				cameraRotationOnHandTransformUpdate = camera.transform.rotation;
				userDefinedPosition = camera.ViewportToWorldPoint(new Vector3(viewportPosition.x, viewportPosition.y, depthPositionContainer.defaultDepth));
				userDefinedPosition += camera.transform.forward * depthPosition;
				Quaternion currentDefOffset = m_HandController.currentDefOffset;
				userDefinedRotation = cameraRotationOnHandTransformUpdate * userRotationOffSet * currentDefOffset;
				if (!m_HandController.usarRotationMetodoViejo)
				{
					Vector2 viewportLookAtPosition = viewPortPositionContainer.viewportLookAtPosition;
					Vector3 vector = camera.transform.forward * 1f + camera.transform.right * ((viewportLookAtPosition.x - 0.5f) * 2f) + camera.transform.up * ((viewportLookAtPosition.y - 0.5f) * 2f);
					Quaternion rotation = camera.transform.rotation * currentDefOffset;
					Vector3 upwards = Quaternion.Inverse(rotation) * camera.transform.up;
					Vector3 forward = Quaternion.Inverse(rotation) * camera.transform.forward;
					Vector3 forward2 = Quaternion.Inverse(rotation) * vector;
					Quaternion rotation2 = Quaternion.LookRotation(forward, upwards);
					Quaternion quaternion = Quaternion.LookRotation(forward2, upwards) * Quaternion.Inverse(rotation2);
					userDefinedRotation *= quaternion;
				}
				m_isMovingHand = !ExtendedMonoBehaviour.AlmostEqual(currentPose.position, userDefinedPosition, 0.01f) || !ExtendedMonoBehaviour.AlmostEqual(currentPose.rotation, userDefinedRotation);
				Vector3 targetWorldPosition = userDefinedPosition;
				targetWorldPosition += fixingPositionOffSet;
				if (limitarDistancia)
				{
					targetWorldPosition = LimitarDistanciaHaciaHombroV2(targetWorldPosition, camera.transform.forward);
				}
				if (limitarAngulo)
				{
					targetWorldPosition = LimitarAngulo(targetWorldPosition);
				}
				else
				{
					m_limiteAnguloSobrepasado = false;
				}
				Quaternion targetWorldRotation = userDefinedRotation * fixingRotationOffSet;
				this.updatingHandPosition?.Invoke(ref targetWorldPosition, ref targetWorldRotation, m_hand, currentPose, this);
				fixingPositionOffSet = Vector3.MoveTowards(fixingPositionOffSet, Vector3.zero, Time.deltaTime * 0.1f * fixPositionRestoreVelocity);
				fixingRotationOffSet = Quaternion.RotateTowards(fixingRotationOffSet, Quaternion.identity, Time.deltaTime * 360f * fixRotationRestoreVelocity);
				if (puedeMoverHand)
				{
					currentPose.position = Vector3.SmoothDamp(currentPose.position, targetWorldPosition, ref m_vel, m_limiteAnguloSobrepasado ? (m_SmoothTime * 20f) : m_SmoothTime, m_limiteAnguloSobrepasado ? (m_MaxSpeed / 20f) : m_MaxSpeed, Time.deltaTime);
					currentPose.rotation = targetWorldRotation;
				}
				this.updatedHandPosition?.Invoke();
			}
		}

		[Obsolete("", true)]
		private void UpdateWeigth()
		{
			if (!m_updateId.IsCurrent())
			{
				m_updateId = UpdateAutoId.current;
				if (IsActivated)
				{
					float num = Mathf.Max((1f - positionWeigth).InPow(handGointOutSpeedInPower), 0.005f);
					positionWeigth = Mathf.MoveTowards(positionWeigth, 1f, Time.deltaTime * handGointOutSpeed * num);
				}
				else
				{
					float num2 = Mathf.Max((1f - positionWeigth).InPow(handGointInSpeedInPower), 0.005f);
					positionWeigth = Mathf.MoveTowards(positionWeigth, 0f, Time.deltaTime * handGointInSpeed * num2);
				}
				rotationWeigth = Mathf.InverseLerp(0.666f, 1f, positionWeigth);
			}
		}

		private Vector3 LimitarAngulo(Vector3 target)
		{
			Vector3 centerOfMassForwardDirection = m_character.centerOfMassForwardDirection;
			Vector3 vector = target - m_arm.position;
			float num = Vector3.Angle(centerOfMassForwardDirection, vector);
			if (m_MaxBrazoAngle > num)
			{
				m_limiteAnguloSobrepasado = false;
				return target;
			}
			m_limiteAnguloSobrepasado = true;
			Quaternion quaternion = Quaternion.LookRotation(centerOfMassForwardDirection, m_character.centerOfMassUpDirection);
			(Quaternion.Inverse(quaternion) * Quaternion.LookRotation(vector, m_character.centerOfMassUpDirection)).ToAngleAxis(out var angle, out var axis);
			if (angle > 180f)
			{
				axis *= -1f;
			}
			Quaternion quaternion2 = Quaternion.AngleAxis((num > m_MaxBrazoAngle) ? m_MaxBrazoAngle : num, axis);
			Vector3 vector2 = quaternion * quaternion2 * Vector3.forward;
			return m_arm.position + vector2.normalized * vector.magnitude;
		}

		private Vector3 LimitarDistanciaHaciaHombroV2(Vector3 target, Vector3 forward)
		{
			Vector3 point = LimitarDistanciaHaciaHombro(target);
			return Math3d.ProjectPointOnLine(target, forward, point);
		}

		private Vector3 LimitarDistanciaHaciaHombro(Vector3 target)
		{
			float num = Vector3.Distance(m_hand.position, m_forearm.position) + Vector3.Distance(m_arm.position, m_forearm.position);
			float num2 = num * m_minModBrazoLargo;
			float num3 = num * m_maxModBrazoLargo;
			Vector3 vector = target - m_arm.position;
			float magnitude = vector.magnitude;
			if (magnitude < num2)
			{
				target = m_arm.position + vector.normalized * num2;
			}
			else if (magnitude > num3)
			{
				target = m_arm.position + vector.normalized * num3;
			}
			return target;
		}
	}
}
