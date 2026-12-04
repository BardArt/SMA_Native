using System;
using System.Collections;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores
{
	[Obsolete]
	public class HandController : CustomUpdatedMonobehaviourBase
	{
		public Side side;

		public HandTipoDePose tipoDePose = HandTipoDePose.massage;

		[SerializeField]
		private Transform m_masagePose;

		[SerializeField]
		private Transform m_fingerPose;

		[SerializeField]
		private Quaternion m_defOffsetMassage;

		[SerializeField]
		private Quaternion m_defOffsetFinger;

		private Transform m_head;

		private Character m_Character;

		private FingerPhyscisController m_FingerPhyscisController;

		private HandCameraController m_handCameraController;

		[SerializeField]
		private Vector3 m_handForward = Vector3.up;

		[SerializeField]
		private Vector3 m_handUp = -Vector3.right;

		private Quaternion m_RotationMatrix;

		public Transform currentPose => GetCurrentPose();

		public Quaternion currentDefOffset => GetCurrentDefOffset();

		public HandCameraController handCameraController => m_handCameraController;

		public FingerPhyscisController fingerPhyscisController => m_FingerPhyscisController;

		public bool isMovingHand
		{
			get
			{
				if (m_handCameraController.handWasMoved)
				{
					return base.enabled;
				}
				return false;
			}
		}

		public float handUserWeight => m_handCameraController.positionWeigth;

		public Quaternion armatureOrientationOffSet => m_Character.armatureOrientationOffSet;

		public Quaternion skeletonRotationFix => m_RotationMatrix;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_RotationMatrix = Quaternion.LookRotation(m_handForward, m_handUp);
			m_Character = GetComponentInParent<Character>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			m_handCameraController = this.GetComponentNotNull<HandCameraController>();
			m_head = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.Head);
			m_defOffsetMassage = Quaternion.Inverse(m_head.rotation) * m_masagePose.rotation;
			m_defOffsetFinger = Quaternion.Inverse(m_head.rotation) * m_fingerPose.rotation;
			SetYieldStart();
		}

		private Transform GetCurrentPose()
		{
			return tipoDePose switch
			{
				HandTipoDePose.massage => m_masagePose, 
				HandTipoDePose.finger => m_fingerPose, 
				_ => throw new ArgumentOutOfRangeException(tipoDePose.ToString()), 
			};
		}

		private Quaternion GetCurrentDefOffset()
		{
			return tipoDePose switch
			{
				HandTipoDePose.massage => m_defOffsetMassage, 
				HandTipoDePose.finger => m_defOffsetFinger, 
				_ => throw new ArgumentOutOfRangeException(tipoDePose.ToString()), 
			};
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_handCameraController.activado = true;
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			do
			{
				yield return null;
				m_FingerPhyscisController = this.GetComponentEnRoot<FingerPhyscisController>(includeInactive: true);
			}
			while (m_FingerPhyscisController == null);
			m_handCameraController.Init(side);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_handCameraController.activado = false;
		}

		public void MoveHandToViewPoint(Vector3 viewPoint)
		{
			m_handCameraController.viewPointTarget = viewPoint;
		}

		public void ResetRotationOffset()
		{
			m_handCameraController.fixingRotationOffSet = Quaternion.identity;
			m_handCameraController.userRotationOffSet = Quaternion.identity;
			m_handCameraController.fixingPositionOffSet = Vector3.zero;
		}

		public void SetRotationOffset(Quaternion offsetAngles)
		{
			m_handCameraController.userRotationOffSet = offsetAngles;
		}
	}
}
