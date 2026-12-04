using System.Collections.Generic;
using RootMotion;
using RootMotion.Dynamics;
using UnityEngine;
using com.ootii.Actors;
using com.ootii.Actors.AnimationControllers;
using com.ootii.Cameras;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii.Controllers
{
	[RequireComponent(typeof(Character))]
	public sealed class MotionControllerPuppet : CustomUpdatedMonobehaviourBase
	{
		private PuppetMaster puppetMaster;

		private MotionController motionController;

		private ActorController actorController;

		private MotionAndActorControllerActivable m_MotionAndActorControllerActivable;

		[SerializeField]
		private ModificadorDeBool m_MotionAndActorEstanDesactivos;

		private BehaviourPuppet puppet;

		private BehaviourFall fall;

		private Character m_Character;

		private List<BaseCameraRig> cameraRigs = new List<BaseCameraRig>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			actorController = GetComponentInChildren<ActorController>();
			motionController = GetComponentInChildren<MotionController>();
			m_MotionAndActorControllerActivable = GetComponentInChildren<MotionAndActorControllerActivable>();
			m_Character = GetComponent<Character>();
			if (m_MotionAndActorControllerActivable == null)
			{
				Debug.LogWarning("No MotionAndActorControllerActivable found on OotiiPuppet.cs GameObject. Please add OotiiPuppet.cs to the same Gameobject as the MotionAndActorControllerActivable.", base.transform);
				return;
			}
			if (actorController == null)
			{
				Debug.LogWarning("No ActorController found on OotiiPuppet.cs GameObject. Please add OotiiPuppet.cs to the same Gameobject as the ActorController.", base.transform);
				return;
			}
			if (!actorController.IsGroundingLayersEnabled)
			{
				Debug.LogWarning("OotiiPuppet.cs is enabling 'Use Grounding Layers' in the ActorController. Enable it manually in Editor to get rid of this warning.", base.transform);
				actorController.IsGroundingLayersEnabled = true;
			}
			m_Character.stared += M_Character_stared;
		}

		private void M_Character_stared(object obj)
		{
			actorController?.DoStart();
			motionController?.DoStart();
			(actorController.BodyShapes[0] as BodyCapsule).EndTransform = m_Character.bodyAnimator.GetBoneTransform(HumanBodyBones.Head);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_MotionAndActorEstanDesactivos = m_MotionAndActorControllerActivable.estanDesactivadosModificable.ObtenerModificadorNotNull(this);
			puppet = GetComponentInChildren<BehaviourPuppet>();
			fall = GetComponentInChildren<BehaviourFall>();
			puppetMaster = GetComponentInChildren<PuppetMaster>();
			SetUpLayers();
			puppet.onLoseBalance.unityEvent.AddListener(OnLoseBalance);
			puppet.onRegainBalance.unityEvent.AddListener(OnRegainBalance);
			if (LayerMaskExtensions.Contains(actorController.GroundingLayers, puppetMaster.muscles[0].joint.gameObject.layer))
			{
				Debug.LogWarning("ActorController's 'Grounding Layers' includes the ragdoll layer. This will probably send the character flying.", base.transform);
			}
			if (LayerMaskExtensions.Contains(actorController.CollisionLayers, puppetMaster.muscles[0].joint.gameObject.layer))
			{
				Debug.LogWarning("ActorController's 'Collision Layers' includes the ragdoll layer. Please make sure it doesn't", base.transform);
			}
			BaseCameraRig[] array = Object.FindObjectsOfType<BaseCameraRig>();
			foreach (BaseCameraRig baseCameraRig in array)
			{
				if (TransformContains(base.transform, baseCameraRig.Anchor))
				{
					cameraRigs.Add(baseCameraRig);
				}
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_MotionAndActorEstanDesactivos?.TryRemoverDeOwner();
			if ((bool)puppet)
			{
				puppet.onLoseBalance.unityEvent.RemoveListener(OnLoseBalance);
				puppet.onRegainBalance.unityEvent.RemoveListener(OnRegainBalance);
			}
		}

		public void OnLoseBalance()
		{
			m_MotionAndActorEstanDesactivos.valor.valor = true;
			m_MotionAndActorControllerActivable.Actualizar();
		}

		public void OnRegainBalance()
		{
			actorController.State.IsGrounded = true;
			actorController.SetPosition(m_Character.bodyAnimator.transform.position);
			actorController.SetRotation(m_Character.bodyAnimator.transform.rotation);
			actorController.AccumulatedVelocity = Vector3.zero;
			m_MotionAndActorEstanDesactivos.valor.valor = false;
			m_MotionAndActorControllerActivable.Actualizar();
		}

		private bool TransformContains(Transform root, Transform t)
		{
			Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i] == t)
				{
					return true;
				}
			}
			return false;
		}

		public void SetUpLayers()
		{
			if (puppet != null)
			{
				actorController.GroundingLayers = puppet.groundLayers;
				if (fall != null)
				{
					fall.raycastLayers = actorController.GroundingLayers;
				}
			}
		}
	}
}
