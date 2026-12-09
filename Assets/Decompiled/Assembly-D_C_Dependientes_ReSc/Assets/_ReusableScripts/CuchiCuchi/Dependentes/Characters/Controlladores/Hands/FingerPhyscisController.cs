using System;
using System.Linq;
using Assets.TValle.BeachGirl.Runtime.Males;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	public sealed class FingerPhyscisController : CustomUpdatedMonobehaviourBase
	{
		public bool fixFingerRotations = true;

		public Side side;

		public Muscle handMuscle;

		public Muscle forearmMuscle;

		public Muscle armMuscle;

		public BufferDeFuerzasConfig bufferDeFuerzasConfig = new BufferDeFuerzasConfig();

		public TrasnformCopier rootToHandFollower;

		public Transform rootTransform;

		public Transform baseTransform;

		public Quaternion armatureRotationOffset;

		public Animator animator;

		private Finger m_Finger;

		private GameObject[] m_children;

		private HandCameraControllerV2 m_HandCameraController;

		private ModificadorDeFloat[] m_modsDeAnchoDePartesDeDedo;

		private MaleHandFingerSizeModPorShapes m_MaleHandFingerSizeModPorShapes;

		private Vector3 m_fingerPhysicsInitialLocalPosition;

		private Vector3 m_fingerBoneInitialLocalPosition;

		private Transform m_boneProximal;

		private Transform m_boneIntermediate;

		private Transform m_boneDistal;

		private HandConstraintPositionOnFingerPenetration m_HandConstraintPositionOnFingerPenetration;

		private ForcedFixedJoint m_FixedJoint;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update2;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.lateUpdateAfterCameraController;

		public Finger finger => m_Finger;

		public Vector3 fingerPhysicsInitialLocalPosition => m_fingerPhysicsInitialLocalPosition;

		public Vector3 fingerBoneInitialLocalPosition => m_fingerBoneInitialLocalPosition;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (handMuscle == null)
			{
				throw new ArgumentNullException("handMuscle", "handMuscle null reference.");
			}
			if (forearmMuscle == null)
			{
				throw new ArgumentNullException("forearmMuscle", "forearmMuscle null reference.");
			}
			if (armMuscle == null)
			{
				throw new ArgumentNullException("armMuscle", "armMuscle null reference.");
			}
			if (baseTransform == null)
			{
				throw new ArgumentNullException("baseTransform", "baseTransform null reference.");
			}
			if (rootTransform == null)
			{
				throw new ArgumentNullException("rootTransform", "rootTransform null reference.");
			}
			if (animator == null)
			{
				throw new ArgumentNullException("animator", "animator null reference.");
			}
			m_HandCameraController = this.GetComponentEnRoot<HandCameraControllerV2>();
			if (m_HandCameraController == null)
			{
				throw new ArgumentNullException("m_HandCameraController", "m_HandCameraController null reference.");
			}
			m_Finger = GetComponentInChildren<Finger>();
			if (m_Finger == null)
			{
				throw new ArgumentNullException("m_Finger", "m_Finger null reference.");
			}
			if (!m_Finger.isStared)
			{
				throw new InvalidOperationException("Finger debe estar inicializado");
			}
			m_MaleHandFingerSizeModPorShapes = this.GetComponentEnRoot<MaleHandFingerSizeModPorShapes>();
			if (m_MaleHandFingerSizeModPorShapes == null)
			{
				throw new ArgumentNullException("m_MaleHandFingerSizeModPorShapes", "m_MaleHandFingerSizeModPorShapes null reference.");
			}
			m_children = (from t in GetComponentsInChildren<Transform>()
				where t != base.transform
				select t.gameObject).ToArray();
			m_modsDeAnchoDePartesDeDedo = new ModificadorDeFloat[6];
			for (int num = 0; num < m_Finger.partesEnOrden.Count; num++)
			{
				PenisPart penisPart = m_Finger.partesEnOrden[num];
				m_modsDeAnchoDePartesDeDedo[num * 2] = penisPart.mainCollider.modificableDeAncho.ObtenerModificadorNotNull(this);
				m_modsDeAnchoDePartesDeDedo[num * 2 + 1] = penisPart.complementoCollider.modificableDeAncho.ObtenerModificadorNotNull(this);
			}
			m_fingerPhysicsInitialLocalPosition = rootTransform.InverseTransformPoint(baseTransform.position);
			m_fingerBoneInitialLocalPosition = rootToHandFollower.target.InverseTransformPoint(baseTransform.position);
			rootToHandFollower.enabled = false;
			m_HandConstraintPositionOnFingerPenetration = this.GetComponentNotNull<HandConstraintPositionOnFingerPenetration>();
			if (!m_HandConstraintPositionOnFingerPenetration.isStared)
			{
				m_HandConstraintPositionOnFingerPenetration.ManualStart();
			}
			m_boneProximal = animator.GetBoneTransform(HumanBodyBones.RightIndexProximal);
			m_boneIntermediate = animator.GetBoneTransform(HumanBodyBones.RightIndexIntermediate);
			m_boneDistal = animator.GetBoneTransform(HumanBodyBones.RightIndexDistal);
			base.transform.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.tag = "Finger";
			});
			this.GetComponentNotNull<HandDamperChangeOnFingerTouch>();
			for (int num2 = 0; num2 < m_Finger.partesEnOrden.Count; num2++)
			{
				m_Finger.partesEnOrden[num2].physicBone.GetComponentNotNull<RedirectorDeSkinOnCollisionStayListiner>();
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared && m_Finger != null)
			{
				if (!m_Finger.isStared)
				{
					throw new InvalidOperationException("Finger debe estar inicializado");
				}
				Transform transform = handMuscle.rigidbody.transform;
				base.transform.parent = transform;
				base.transform.localPosition = Vector3.zero;
				base.transform.localRotation = Quaternion.identity;
				base.transform.localScale = Vector3.one;
				rootTransform.localPosition = Vector3.zero;
				rootTransform.localRotation = Quaternion.identity;
				rootTransform.localScale = Vector3.one;
				rootTransform.rotation *= armatureRotationOffset;
				if (m_FixedJoint == null)
				{
					m_FixedJoint = m_Finger.penisLinearChain.rootPunto.jointRigidbody.gameObject.AddComponent<ForcedFixedJoint>();
					m_FixedJoint.connectedBody = handMuscle.rigidbody;
					m_FixedJoint.ManualStart();
					m_FixedJoint.connectedMassScale = 30f;
					m_FixedJoint.enabled = false;
				}
				m_FixedJoint.enabled = true;
				m_Finger.penisLinearChain.rootPunto.jointRigidbody.mass = handMuscle.rigidbody.mass;
				for (int i = 0; i < m_children.Length; i++)
				{
					m_children[i].SetActive(value: true);
				}
				rootTransform.SetPositionAndRotation(transform.position, transform.rotation * armatureRotationOffset);
				m_Finger.penisLinearChain.rootPunto.jointRigidbody.isKinematic = false;
				m_Finger.penisLinearChain.rootPunto.jointRigidbody.useGravity = false;
				m_Finger.penisLinearChain.RestoreBasePositionRotation();
				m_Finger.penisLinearChain.FixPointsEnOrdenAsc();
				m_Finger.FlagUpdateSizesData();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (!base.isStared)
			{
				throw new InvalidOperationException("FingerPhyscisController debe estar inicializado");
			}
			Transform parent = animator.transform;
			base.transform.parent = parent;
			if ((bool)m_FixedJoint)
			{
				m_FixedJoint.enabled = false;
			}
			if (m_Finger != null)
			{
				if (!m_Finger.isStared)
				{
					throw new InvalidOperationException("Finger debe estar inicializado");
				}
				m_Finger.penisLinearChain.RestoreBasePositionRotation();
				m_Finger.penisLinearChain.rootPunto.jointRigidbody.isKinematic = true;
				for (int i = 0; i < m_children.Length; i++)
				{
					m_children[i].SetActive(value: false);
				}
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			for (int i = 0; i < m_modsDeAnchoDePartesDeDedo.Length; i++)
			{
				m_modsDeAnchoDePartesDeDedo[i]?.TryRemoverDeOwner();
			}
		}

		public override void OnUpdateEvent1()
		{
			m_Finger.penisLinearChain.rootPunto.jointRigidbody.mass = handMuscle.rigidbody.mass;
			for (int i = 0; i < m_modsDeAnchoDePartesDeDedo.Length; i++)
			{
				m_modsDeAnchoDePartesDeDedo[i].valor.valor = m_MaleHandFingerSizeModPorShapes.currentOverallMod;
			}
		}

		public override void OnUpdateEvent2()
		{
			if (fixFingerRotations)
			{
				Vector3 position = m_boneProximal.position;
				Vector3 position2 = m_boneIntermediate.position;
				Vector3 position3 = m_boneDistal.position;
				Vector3 upwards = m_boneProximal.rotation * -Vector3.right;
				Vector3 upwards2 = m_boneIntermediate.rotation * -Vector3.right;
				Vector3 upwards3 = m_boneDistal.rotation * -Vector3.right;
				Vector3 forward = m_boneDistal.rotation * Vector3.up;
				Quaternion quaternion = Quaternion.Inverse(armatureRotationOffset);
				m_boneProximal.SetPositionAndRotation(position, Quaternion.LookRotation(position2 - position, upwards) * quaternion);
				m_boneIntermediate.SetPositionAndRotation(position2, Quaternion.LookRotation(position3 - position2, upwards2) * quaternion);
				m_boneDistal.SetPositionAndRotation(position3, Quaternion.LookRotation(forward, upwards3) * quaternion);
			}
		}
	}
}
