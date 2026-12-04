using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	[Obsolete]
	[RequireComponent(typeof(HandController))]
	public class HandCameraController : CustomUpdatedMonobehaviourBase
	{
		public bool activado;

		public float fixPositionRestoreVelocity = 2f;

		public float fixRotationRestoreVelocity = 2f;

		private UpdateAutoId m_updateId;

		[Range(0f, 1f)]
		public float positionWeigth;

		[Range(0f, 1f)]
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

		[Obsolete("", true)]
		private Transform m_head;

		private Transform m_ChestBone;

		private FullBodyBipedIK m_ik;

		private Animator m_Animator;

		private Character m_character;

		[SerializeField]
		[ReadOnlyUI]
		private HandPoser handPoser;

		[Obsolete("", true)]
		private Transform handTarget;

		public Vector3 viewPointTarget;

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

		private Camera m_mainCamera;

		private HandController m_HandController;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_isMovingHand;

		[Obsolete("", true)]
		public Quaternion worldDefaultRotation => m_mainCamera.transform.rotation * m_HandController.currentDefOffset;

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

		public Camera referenceCamera => m_mainCamera;

		public Transform referenceCameraTransform => m_mainCamera.transform;

		public HandController handController => m_HandController;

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

		public event UpdatingHandPosition updatingHandPosition;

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
			m_HandController = GetComponent<HandController>();
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_IIKUpdater.onSingleIKUpdatingPass1 += M_IIKUpdater_passing;
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (base.isStared)
			{
				SetConfigs(mostrandoMano: false, 0f, 0f);
			}
			if (m_IIKUpdater != null)
			{
				m_IIKUpdater.onSingleIKUpdatingPass1 -= M_IIKUpdater_passing;
			}
		}

		public void Init(Side side)
		{
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			m_ik = m_character.GetComponentInChildren<FullBodyBipedIK>();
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
			m_mainCamera = Camera.main;
			if (m_mainCamera == null)
			{
				throw new ArgumentNullException("m_mainCamera", "m_mainCamera null reference.");
			}
			switch (side)
			{
			case Side.L:
				m_hand = m_Animator.GetBoneTransform(HumanBodyBones.LeftHand);
				m_forearm = m_Animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
				m_arm = m_Animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
				m_ChestBone = m_Animator.GetBoneTransform(HumanBodyBones.Chest);
				break;
			case Side.R:
				m_hand = m_Animator.GetBoneTransform(HumanBodyBones.RightHand);
				m_forearm = m_Animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
				m_arm = m_Animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
				m_ChestBone = m_Animator.GetBoneTransform(HumanBodyBones.Chest);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			handPoser = m_hand.GetComponentNotNull<HandPoser>();
			Initialize();
			ManualStart();
		}

		[Obsolete("", true)]
		public void SetTarget()
		{
		}

		[Obsolete("", true)]
		public void ClearTarget()
		{
		}

		private void M_IIKUpdater_passing(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (base.isInitiated && IKEventData.layer == 2 && IKEventData.esUltimoDeLayer)
			{
				if (PassEventData.index == 0)
				{
					M_iKBeforePhysicsV2_updatingFBBIK1();
				}
				if (PassEventData.esUltimo)
				{
					M_iKBeforePhysicsV2_updatingFBBIK2();
				}
			}
		}

		private void M_iKBeforePhysicsV2_updatingFBBIK1()
		{
			DisableManoIKPoserOnPass();
		}

		private void M_iKBeforePhysicsV2_updatingFBBIK2()
		{
			UpdateWeigth();
			SetConfigs(IsActivated, positionWeigth, rotationWeigth);
			if (IsActivated)
			{
				UpdatePoser();
			}
		}

		protected sealed override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		private void UpdatePoser()
		{
			Transform currentPose = m_HandController.currentPose;
			if (!(handPoser == null) && !(currentPose == null) && !(m_mainCamera == null))
			{
				Vector3 targetWorldPosition = m_mainCamera.ViewportToWorldPoint(viewPointTarget);
				this.updatingHandPosition?.Invoke(ref targetWorldPosition, ref fixingPositionOffSet, this);
				targetWorldPosition += fixingPositionOffSet;
				fixingPositionOffSet = Vector3.MoveTowards(fixingPositionOffSet, Vector3.zero, Time.deltaTime * fixPositionRestoreVelocity);
				if (limitarDistancia)
				{
					targetWorldPosition = LimitarDistanciaHaciaHombro(targetWorldPosition);
				}
				if (limitarAngulo)
				{
					targetWorldPosition = LimitarAngulo(targetWorldPosition);
				}
				else
				{
					m_limiteAnguloSobrepasado = false;
				}
				Quaternion quaternion = m_mainCamera.transform.rotation * fixingRotationOffSet * userRotationOffSet * m_HandController.currentDefOffset;
				fixingRotationOffSet = Quaternion.RotateTowards(fixingRotationOffSet, Quaternion.identity, Time.deltaTime * 360f * fixRotationRestoreVelocity);
				m_isMovingHand = !ExtendedMonoBehaviour.AlmostEqual(currentPose.position, targetWorldPosition) || !ExtendedMonoBehaviour.AlmostEqual(currentPose.rotation, quaternion);
				if (puedeMoverHand)
				{
					currentPose.position = Vector3.SmoothDamp(currentPose.position, targetWorldPosition, ref m_vel, m_limiteAnguloSobrepasado ? (m_SmoothTime * 20f) : m_SmoothTime, m_limiteAnguloSobrepasado ? (m_MaxSpeed / 20f) : m_MaxSpeed, Time.deltaTime);
					currentPose.rotation = quaternion;
				}
			}
		}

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

		private void DisableManoIKPoserOnPass()
		{
			IKEffector handEfector = GetHandEfector();
			FBIKChain chain = GetChain();
			handPoser.weight = 0f;
			handEfector.positionWeight = 0f;
			handEfector.rotationWeight = 0f;
			chain.reach = 0.1f;
			chain.pull = 1f;
			chain.push = 0f;
			chain.pushParent = 0f;
		}

		private void SetConfigs(bool mostrandoMano, float wPosition, float wRotation)
		{
			Transform currentPose = m_HandController.currentPose;
			IKEffector handEfector = GetHandEfector();
			FBIKChain chain = GetChain();
			if (mostrandoMano)
			{
				if (handPoser.poseRoot != currentPose)
				{
					handPoser.poseRoot = currentPose;
					handPoser.fixTransforms = true;
					handPoser.localRotationWeight = 1f;
					handPoser.localPositionWeight = 0f;
				}
				if (handEfector.target != currentPose)
				{
					handEfector.target = currentPose;
					chain.pull = 0f;
					chain.reach = 0.05f;
					chain.push = 0.05f;
					chain.pushParent = 1f;
					GetMaping().weight = 1f;
				}
			}
			else
			{
				chain.reach = Mathf.Lerp(0.1f, chain.reach, wPosition);
				chain.pull = Mathf.Lerp(1f, chain.pull, wPosition);
				chain.push = Mathf.Lerp(0f, chain.push, wPosition);
				chain.pushParent = Mathf.Lerp(0f, chain.pushParent, wPosition);
				if (wPosition == 0f)
				{
					if (handPoser.poseRoot != null)
					{
						handPoser.poseRoot = null;
						handPoser.fixTransforms = true;
						handPoser.localRotationWeight = 1f;
						handPoser.localPositionWeight = 0f;
					}
					if (handEfector.target != null)
					{
						handEfector.target = null;
					}
				}
			}
			handPoser.weight = wPosition.OutPow(2f);
			handEfector.positionWeight = wPosition;
			handEfector.rotationWeight = wRotation;
		}

		[Obsolete("", true)]
		private void OnWOne(IKEffector handEfector, FBIKChain handChain)
		{
		}

		[Obsolete("", true)]
		private void OnWZero(IKEffector handEfector, FBIKChain handChain)
		{
			if (handPoser.poseRoot != null)
			{
				handPoser.poseRoot = null;
				handPoser.fixTransforms = true;
				handPoser.weight = 0f;
				handPoser.localRotationWeight = 1f;
				handPoser.localPositionWeight = 0f;
			}
			if (handEfector.target != null)
			{
				handEfector.target = null;
				handChain.reach = 0.1f;
				handChain.pull = 1f;
				handChain.push = 0f;
				handChain.pushParent = 0f;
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

		private IKEffector GetHandEfector()
		{
			return m_side switch
			{
				Side.L => m_ik.solver.GetEffector(FullBodyBipedEffector.LeftHand), 
				Side.R => m_ik.solver.GetEffector(FullBodyBipedEffector.RightHand), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		private IKEffector GetHormbroEfector()
		{
			return m_side switch
			{
				Side.L => m_ik.solver.GetEffector(FullBodyBipedEffector.LeftShoulder), 
				Side.R => m_ik.solver.GetEffector(FullBodyBipedEffector.RightShoulder), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		private FBIKChain GetChain()
		{
			return m_side switch
			{
				Side.L => m_ik.solver.GetChain(FullBodyBipedEffector.LeftHand), 
				Side.R => m_ik.solver.GetChain(FullBodyBipedEffector.RightHand), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		private IKMappingLimb GetMaping()
		{
			return m_side switch
			{
				Side.L => m_ik.solver.leftArmMapping, 
				Side.R => m_ik.solver.rightArmMapping, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}
	}
}
