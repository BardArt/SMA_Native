using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets._ReusableScripts.BoneColliders;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using Assets._ReusableScripts.Globales;
using RootMotion.Dynamics;
using TValle.BeachGirl.Runtime.Colliders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	public class PuppetExtraColliders : AplicableBehaviour, ICreadorDeCollidersParaManosProducer, IComponentStartable
	{
		[Serializable]
		public class ManoParte : Parte
		{
			[ReadOnlyUI]
			public List<BoneCollider> boneCollidersDedos;

			[ReadOnlyUI]
			public List<CapsuleCollider> collidersDedos;

			public HashSet<CapsuleCollider> collidersSetDedos;

			[ReadOnlyUI]
			public List<BoneCollider> boneCollidersIndice;

			[ReadOnlyUI]
			public List<Collider> collidersIndice;

			public HashSet<Collider> collidersSetIndice;

			public void EnableIndice(bool collidersEnabled, bool boneColliderEnabled)
			{
				for (int i = 0; i < collidersIndice.Count; i++)
				{
					collidersIndice[i].enabled = collidersEnabled;
				}
				for (int j = 0; j < boneCollidersIndice.Count; j++)
				{
					boneCollidersIndice[j].enabled = boneColliderEnabled;
				}
			}

			public void SetRadiusModToFingers(float radiusMod, float largoMod)
			{
				for (int i = 0; i < boneCollidersDedos.Count; i++)
				{
					BoneCollider boneCollider = boneCollidersDedos[i];
					Vector3 sizeMod = boneCollider.sizeMod;
					sizeMod.x = radiusMod;
					sizeMod.y = largoMod;
					boneCollider.sizeMod = sizeMod;
				}
			}
		}

		[Serializable]
		public class Parte
		{
			public bool usar = true;

			public bool startsEnabled = true;

			[ReadOnlyUI]
			public List<BoneCollider> boneColliders;

			public HashSet<Collider> collidersSet;

			[ReadOnlyUI]
			public List<Collider> colliders;

			public virtual void Init()
			{
			}

			public void Enable(bool enable)
			{
				for (int i = 0; i < colliders.Count; i++)
				{
					colliders[i].enabled = enable;
				}
				for (int j = 0; j < boneColliders.Count; j++)
				{
					boneColliders[j].enabled = enable;
				}
			}

			public void SetMaterial(PhysicsMaterial material)
			{
				for (int i = 0; i < colliders.Count; i++)
				{
					colliders[i].sharedMaterial = material;
				}
			}

			public void SetDefaultMaterial()
			{
				if (Singleton<ColecionDePhysicsMaterials>.IsInScene)
				{
					for (int i = 0; i < colliders.Count; i++)
					{
						colliders[i].sharedMaterial = Singleton<ColecionDePhysicsMaterials>.instance.skin;
					}
				}
			}
		}

		[Serializable]
		public class Partes
		{
			public ManoParte handL = new ManoParte();

			public ManoParte handR = new ManoParte();

			public Parte headCamera = new Parte();

			public void Init()
			{
				headCamera.Init();
				handL.Init();
				handR.Init();
			}
		}

		[NonSerialized]
		private CreadorDeCollidersParaManos m_CreadorDeCollidersParaManosR;

		[NonSerialized]
		private CreadorDeCollidersParaManos m_CreadorDeCollidersParaManosL;

		private Animator m_Animator;

		private PuppetMaster m_pupet;

		private ICharacter m_character;

		[SerializeField]
		private Vector3 m_bonesLocalForward = Vector3.forward;

		[SerializeField]
		private float m_contactOffset = 0.0066f;

		private List<Collider> m_extraColliders = new List<Collider>();

		[SerializeField]
		private Partes m_partes = new Partes();

		private IHandFingerSizeModPorShapes m_HandFingerSizeModPorShapes;

		public CreadorDeCollidersParaManos CreadorDeCollidersParaManosR => m_CreadorDeCollidersParaManosR;

		public CreadorDeCollidersParaManos CreadorDeCollidersParaManosL => m_CreadorDeCollidersParaManosL;

		public PuppetMaster pupet => m_pupet;

		public Partes partes => m_partes;

		CreadorDeCollidersParaManos ICreadorDeCollidersParaManosProducer.r => m_CreadorDeCollidersParaManosR;

		CreadorDeCollidersParaManos ICreadorDeCollidersParaManosProducer.l => m_CreadorDeCollidersParaManosL;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Animator = GetComponentInChildren<Animator>();
			if (m_Animator == null)
			{
				throw new ArgumentNullException("m_Animator", "m_Animator null reference.");
			}
			m_HandFingerSizeModPorShapes = this.GetComponentEnRoot<IHandFingerSizeModPorShapes>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_pupet = GetComponentInChildren<PuppetMaster>();
			m_character = GetComponent<ICharacter>();
			if (m_pupet == null)
			{
				throw new ArgumentNullException("m_pupet", "m_pupet null reference.");
			}
			AddHandColliders(m_pupet.GetMuscle(m_Animator, HumanBodyBones.LeftHand), m_partes.handL, ref m_CreadorDeCollidersParaManosL, PonerCollidersDeManosL);
			AddHandColliders(m_pupet.GetMuscle(m_Animator, HumanBodyBones.RightHand), m_partes.handR, ref m_CreadorDeCollidersParaManosR, PonerCollidersDeManosR);
			AddHeadCameraCollider();
			m_partes.Init();
		}

		private void AddHeadCameraCollider()
		{
			Parte headCamera = m_partes.headCamera;
			if (!headCamera.usar)
			{
				return;
			}
			if (m_character == null)
			{
				m_character = GetComponent<ICharacter>();
			}
			Vector3 worldFirstPersonViewPoint = m_character.worldFirstPersonViewPoint;
			Muscle muscle = m_pupet.GetMuscle(m_Animator, HumanBodyBones.Head);
			Transform obj = muscle.rigidbody.transform.CreateChild("Cam Collider");
			obj.position = worldFirstPersonViewPoint;
			obj.rotation = Quaternion.LookRotation(m_Animator.transform.forward, m_Animator.transform.up);
			obj.gameObject.layer = muscle.rigidbody.gameObject.layer;
			CapsuleCollider capsuleCollider = obj.gameObject.AddComponent<CapsuleCollider>();
			capsuleCollider.direction = 2;
			capsuleCollider.radius = 0.05f;
			capsuleCollider.height = 0.35f;
			headCamera.colliders.Add(capsuleCollider);
			headCamera.collidersSet = new HashSet<Collider>(headCamera.colliders);
			if (!headCamera.startsEnabled)
			{
				headCamera.Enable(enable: false);
			}
			IMuscleCollidersUpdater component = muscle.rigidbody.GetComponent<IMuscleCollidersUpdater>();
			if (component != null)
			{
				component.UpdateColliders();
			}
			else
			{
				muscle.UpdateColliders();
			}
			m_pupet.UpdateInternalCollisons();
			m_extraColliders.AddRange(headCamera.colliders);
			foreach (Collider collider in headCamera.colliders)
			{
				collider.contactOffset = m_contactOffset;
				collider.sharedMaterial = Singleton<ColecionDePhysicsMaterials>.instance.zeroFriccion;
			}
		}

		private void AddHandColliders(Muscle muscle, ManoParte hand, ref CreadorDeCollidersParaManos creador, Func<List<Collider>> ponedor)
		{
			hand.colliders = ponedor();
			hand.collidersSet = new HashSet<Collider>(hand.colliders);
			hand.boneColliders = creador.manoBoneColliders;
			hand.boneCollidersIndice = new List<BoneCollider>
			{
				creador.colliders.indexProximal,
				creador.colliders.indexIntermediate,
				creador.colliders.indexDistal
			};
			hand.collidersIndice = new List<Collider>
			{
				creador.colliders.indexProximal.col,
				creador.colliders.indexIntermediate.col,
				creador.colliders.indexDistal.col
			};
			hand.collidersSetIndice = new HashSet<Collider>(hand.collidersIndice);
			hand.boneCollidersDedos = new List<BoneCollider>(creador.manoBoneColliders);
			hand.boneCollidersDedos.Remove(creador.colliders.handCenter);
			hand.boneCollidersDedos.Remove(creador.colliders.handCenter2);
			hand.collidersDedos = hand.boneCollidersDedos.Select((BoneCollider b) => (CapsuleCollider)b.col).ToList();
			hand.collidersSetDedos = new HashSet<CapsuleCollider>(hand.collidersDedos);
			if (!hand.startsEnabled)
			{
				hand.Enable(enable: false);
			}
			IMuscleCollidersUpdater component = muscle.rigidbody.GetComponent<IMuscleCollidersUpdater>();
			if (component != null)
			{
				component.UpdateColliders();
			}
			else
			{
				muscle.UpdateColliders();
			}
			m_pupet.UpdateInternalCollisons();
			m_extraColliders.AddRange(hand.colliders);
			foreach (Collider collider in hand.colliders)
			{
				collider.contactOffset = m_contactOffset;
				collider.sharedMaterial = Singleton<ColecionDePhysicsMaterials>.instance.skin;
			}
		}

		private List<Collider> PonerCollidersDeManosL()
		{
			return new List<Collider>(PonerCollidersDeMano(ref m_CreadorDeCollidersParaManosL, CreadorDeCollidersParaManos.Side.l));
		}

		private List<Collider> PonerCollidersDeManosR()
		{
			return new List<Collider>(PonerCollidersDeMano(ref m_CreadorDeCollidersParaManosR, CreadorDeCollidersParaManos.Side.r));
		}

		private List<Collider> PonerCollidersDeMano(ref CreadorDeCollidersParaManos creador, CreadorDeCollidersParaManos.Side side)
		{
			Transform boneTarget = null;
			Muscle hand = null;
			switch (side)
			{
			case CreadorDeCollidersParaManos.Side.l:
				boneTarget = m_Animator.GetBoneTransform(HumanBodyBones.LeftHand);
				hand = m_pupet.GetMuscle(m_Animator, HumanBodyBones.LeftHand);
				break;
			case CreadorDeCollidersParaManos.Side.r:
				boneTarget = m_Animator.GetBoneTransform(HumanBodyBones.RightHand);
				hand = m_pupet.GetMuscle(m_Animator, HumanBodyBones.RightHand);
				break;
			}
			creador = new CreadorDeCollidersParaManos(side, m_Animator, this, boneTarget, hand.rigidbody);
			creador.localForward = m_bonesLocalForward;
			creador.followScale = false;
			creador.sizeModDelegate = delegate
			{
				Vector3 one = Vector3.one;
				one.x = ((m_HandFingerSizeModPorShapes != null) ? m_HandFingerSizeModPorShapes.currentOverallMod : 1f);
				return one;
			};
			Transform root = hand.rigidbody.transform.CreateChild(hand.name + "_ExtraColliders");
			creador.SetRoot(root);
			creador.Crear();
			creador.rootToColliders.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = hand.rigidbody.gameObject.layer;
			});
			List<Collider> result = new List<Collider>();
			creador.GetColliders(result);
			return result;
		}
	}
}
