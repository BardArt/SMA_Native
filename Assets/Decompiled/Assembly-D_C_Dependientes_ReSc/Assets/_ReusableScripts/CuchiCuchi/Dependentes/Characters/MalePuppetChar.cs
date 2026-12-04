using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts;
using RootMotion.Dynamics;
using UnityEngine;
using com.ootii.Actors;
using com.ootii.Actors.AnimationControllers;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	public sealed class MalePuppetChar : MaleChar, IPuppetChar, IPuppetCharacter, ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable, ICharacterControllerChar, IMaleCharacterIdleable, ICharacterIdleable, ICharacterConversador
	{
		private Penis m_penis;

		private CharacterMuscles m_Muscles = new CharacterMuscles();

		private PuppetMaster m_PuppetMaster;

		private BehaviourPuppet m_BehaviourPuppet;

		private PuppetExtraColliders m_PuppetExtraColliders;

		private PuppetCollidersToConvexAdderV2 m_collidersToConvex;

		private PuppetCollidersToPenisAdder m_collidersToPenis;

		private HashSetList<Collider> m_puppetColliders = new HashSetList<Collider>();

		private HashSetList<Collider> m_ActorControllerColliders = new HashSetList<Collider>();

		private ActorController m_ActorController;

		private MotionController m_MotionController;

		private bool OnExtraPuppetCollidersInitiateFlag;

		private bool OnPuppetPostInitiateFlag;

		private MalePuppetCharIdleable m_MalePuppetCharIdleable;

		private ICharacterConversador m_ICharacterConversador;

		private PuppetMaster.Mode? m_lastMode;

		private ModificadorDeMasaDeContactosUser[] m_modsContact;

		private ModificadorDeFloat[] m_modsAgaintsRagdolls;

		public bool puedeConversar => m_ICharacterConversador.puedeConversar;

		public IReadOnlyList<ICharacterPuedeConversar> puedeConversarDelegados => m_ICharacterConversador.puedeConversarDelegados;

		public bool estaConversando => m_ICharacterConversador.estaConversando;

		public bool idle => m_MalePuppetCharIdleable.idle;

		public float desarrollandoActividadPor => m_MalePuppetCharIdleable.desarrollandoActividadPor;

		public float idlePor => m_MalePuppetCharIdleable.idlePor;

		public bool handEsIdle => m_MalePuppetCharIdleable.handEsIdle;

		public bool pelvisEsIdle => m_MalePuppetCharIdleable.pelvisEsIdle;

		HashSetList<Collider> ICharacterControllerChar.characterControllerColliders
		{
			get
			{
				if (m_ActorControllerColliders.Count == 0)
				{
					UpdateActorControllerColliders();
				}
				return m_ActorControllerColliders;
			}
		}

		public PuppetMaster puppetMaster => m_PuppetMaster;

		public CharacterMuscles musculos => m_Muscles;

		public AnimatorCharacter self => this;

		public HashSetList<Collider> puppetColliders => m_puppetColliders;

		public BehaviourPuppet puppetBehaviour => m_BehaviourPuppet;

		Character IPuppetChar.character => this;

		public Vector3 movingOnDirection => m_ActorController.State.Velocity;

		public void UpdateDelegados()
		{
			m_ICharacterConversador.UpdateDelegados();
		}

		public bool TryConversarCon(string title, ICharacterUnico conversant)
		{
			return m_ICharacterConversador.TryConversarCon(title, conversant);
		}

		public bool TrySerConversarzado(string title, ICharacterUnico actor)
		{
			return m_ICharacterConversador.TrySerConversarzado(title, actor);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ActorController = GetComponentInChildren<ActorController>();
			m_MotionController = GetComponentInChildren<MotionController>();
			m_PuppetMaster = base.transform.GetComponentInChildren<PuppetMaster>();
			m_BehaviourPuppet = base.transform.GetComponentInChildren<BehaviourPuppet>();
			m_MalePuppetCharIdleable = GetComponentNotNull<MalePuppetCharIdleable>();
			m_ICharacterConversador = (from c in GetComponentsInChildren<ICharacterConversador>()
				where c != this
				select c).FirstOrDefault();
			if (m_ICharacterConversador == null)
			{
				throw new ArgumentNullException("m_ICharacterConversador", "m_ICharacterConversador null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_PuppetExtraColliders = GetComponentInChildren<PuppetExtraColliders>();
			m_collidersToConvex = GetComponent<PuppetCollidersToConvexAdderV2>();
			m_collidersToPenis = GetComponent<PuppetCollidersToPenisAdder>();
			if (m_PuppetMaster == null)
			{
				throw new ArgumentNullException("m_PuppetMaster", "m_PuppetMaster null reference.");
			}
			m_penis = GetComponentInChildren<Penis>();
			if (m_PuppetMaster.initiated)
			{
				OnPuppetPostInitiate();
			}
			else
			{
				PuppetMaster obj = m_PuppetMaster;
				obj.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Combine(obj.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPuppetPostInitiate));
			}
			if (m_PuppetExtraColliders.isStared)
			{
				OnExtraPuppetCollidersInitiate(m_PuppetExtraColliders);
			}
			else
			{
				m_PuppetExtraColliders.stared += OnExtraPuppetCollidersInitiate;
			}
		}

		protected override void OnAnimatorMove()
		{
			base.OnAnimatorMove();
			m_MotionController.rootMotionScale = escala;
		}

		protected override void OnChangingPositionAndRotation(ref Vector3 posicion, ref Quaternion rotacion)
		{
			base.OnChangingPositionAndRotation(ref posicion, ref rotacion);
			m_lastMode = m_PuppetMaster.mode;
		}

		protected override void OnChangedPositionAndRotation(Vector3 posicion, Quaternion rotacion)
		{
			base.OnChangedPositionAndRotation(posicion, rotacion);
			m_PuppetMaster.transform.SetPositionAndRotation(posicion, rotacion);
			if (m_PuppetMaster.mode != PuppetMaster.Mode.Disabled)
			{
				m_PuppetMaster.KinimaticImmediately();
			}
			Muscle[] muscles = m_PuppetMaster.muscles;
			for (int i = 0; i < muscles.Length; i++)
			{
				muscles[i].ResetForces();
			}
			if (!m_lastMode.HasValue)
			{
				throw new ArgumentNullException("m_lastMode", "m_lastMode null reference.");
			}
			m_PuppetMaster.mode = m_lastMode.Value;
			m_lastMode = null;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_ActorControllerColliders.Clear();
			m_modsAgaintsRagdolls?.ForEach(delegate(ModificadorDeFloat mod)
			{
				mod?.TryRemoverDeOwner();
			});
		}

		public void UpdateActorControllerColliders()
		{
			m_ActorControllerColliders.Clear();
			foreach (BodyShape bodyShape in m_ActorController.BodyShapes)
			{
				try
				{
					Collider[] colliders = bodyShape.Colliders;
					foreach (Collider item in colliders)
					{
						m_ActorControllerColliders.Add(item);
					}
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
		}

		private void OnExtraPuppetCollidersInitiate(object obj)
		{
			OnExtraPuppetCollidersInitiateFlag = true;
			if (OnPuppetPostInitiateFlag)
			{
				LoadPuppetColliders();
			}
		}

		private void OnPuppetPostInitiate()
		{
			PuppetMaster obj = m_PuppetMaster;
			obj.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Remove(obj.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPuppetPostInitiate));
			OnPuppetPostInitiateFlag = true;
			m_Muscles.head = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.Head);
			m_Muscles.anteBrazoL = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.LeftLowerArm);
			m_Muscles.anteBrazoR = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.RightLowerArm);
			m_Muscles.brazoL = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.LeftUpperArm);
			m_Muscles.brazoR = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.RightUpperArm);
			m_Muscles.handL = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.LeftHand);
			m_Muscles.handR = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.RightHand);
			m_Muscles.piernaL = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.LeftUpperLeg);
			m_Muscles.piernaR = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.RightUpperLeg);
			m_Muscles.canillaL = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.LeftLowerLeg);
			m_Muscles.canillaR = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.RightLowerLeg);
			m_Muscles.pieL = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.LeftFoot);
			m_Muscles.pieR = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.RightFoot);
			m_Muscles.hips = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.Hips);
			m_Muscles.spine = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.Spine);
			m_Muscles.chest = m_PuppetMaster.GetMuscle(m_Animator, HumanBodyBones.Chest);
			if (OnExtraPuppetCollidersInitiateFlag)
			{
				LoadPuppetColliders();
			}
		}

		private void LoadPuppetColliders()
		{
			try
			{
				m_modsContact = new ModificadorDeMasaDeContactosUser[m_PuppetMaster.muscles.Length];
				m_modsAgaintsRagdolls = new ModificadorDeFloat[m_PuppetMaster.muscles.Length];
				for (int i = 0; i < m_PuppetMaster.muscles.Length; i++)
				{
					Muscle muscle = m_PuppetMaster.muscles[i];
					ModificadorDeMasaDeContactosUser componentNotNull = muscle.rigidbody.GetComponentNotNull<ModificadorDeMasaDeContactosUser>();
					if (!componentNotNull.isInitiated)
					{
						componentNotNull.InitializedIncluding(muscle.rigidbody.GetComponent<Collider>());
					}
					ModificadorDeFloat modificadorDeFloat = componentNotNull.GetAgaintsLayerModificable(ConfiguracionGlobal.layersStatic.ragdoll).ObtenerModificadorNotNull(this);
					modificadorDeFloat.valor.valor = 0.3333f;
					m_modsContact[i] = componentNotNull;
					m_modsAgaintsRagdolls[i] = modificadorDeFloat;
					try
					{
						Collider[] colliders = muscle.colliders;
						foreach (Collider item in colliders)
						{
							m_puppetColliders.Add(item);
						}
					}
					catch (Exception ex)
					{
						throw ex;
					}
				}
			}
			catch (Exception ex2)
			{
				throw ex2;
			}
		}

		public sealed override bool ObjetoEsMiTorzo(Collider col)
		{
			if (m_collidersToConvex.isActiveAndEnabled && (m_collidersToConvex.hipsCollider.collidersSet.Contains(col) || m_collidersToConvex.spine.collidersSet.Contains(col) || m_collidersToConvex.chest.collidersSet.Contains(col) || m_collidersToConvex.armL.collidersSet.Contains(col) || m_collidersToConvex.armR.collidersSet.Contains(col)))
			{
				return true;
			}
			if (m_collidersToPenis.isActiveAndEnabled && m_collidersToPenis.hipsCollider.collidersSet.Contains(col))
			{
				return true;
			}
			if (m_Muscles.hips.colliders.Contains(col) || m_Muscles.spine.colliders.Contains(col) || m_Muscles.chest.colliders.Contains(col) || m_Muscles.head.colliders.Contains(col) || m_Muscles.brazoL.colliders.Contains(col) || m_Muscles.brazoR.colliders.Contains(col))
			{
				return true;
			}
			return base.ObjetoEsMiTorzo(col);
		}

		public sealed override bool ObjetoEsMiTorzo(Rigidbody obj)
		{
			if (m_collidersToConvex.isActiveAndEnabled && (m_collidersToConvex.hipsCollider.dynamic == obj || m_collidersToConvex.spine.dynamic == obj || m_collidersToConvex.chest.dynamic == obj || m_collidersToConvex.armL.dynamic == obj || m_collidersToConvex.armR.dynamic == obj))
			{
				return true;
			}
			if (m_Muscles.hips.rigidbody == obj || m_Muscles.spine.rigidbody == obj || m_Muscles.chest.rigidbody == obj || m_Muscles.head.rigidbody == obj || m_Muscles.brazoR.rigidbody == obj || m_Muscles.brazoL.rigidbody == obj)
			{
				return true;
			}
			return base.ObjetoEsMiTorzo(obj);
		}

		public sealed override bool ObjetoEsMiTorzo(Transform obj)
		{
			if (m_collidersToConvex.isActiveAndEnabled && (obj.IsChildOf(m_collidersToConvex.hipsCollider.dynamic.transform) || obj.IsChildOf(m_collidersToConvex.spine.dynamic.transform) || obj.IsChildOf(m_collidersToConvex.chest.dynamic.transform) || obj.IsChildOf(m_collidersToConvex.armL.dynamic.transform) || obj.IsChildOf(m_collidersToConvex.armR.dynamic.transform)))
			{
				return true;
			}
			if (m_collidersToPenis.isActiveAndEnabled && obj.IsChildOf(m_collidersToPenis.hipsCollider.transform))
			{
				return true;
			}
			if (obj.IsChildOf(m_Muscles.hips.rigidbody.transform) || obj.IsChildOf(m_Muscles.spine.rigidbody.transform) || obj.IsChildOf(m_Muscles.chest.rigidbody.transform) || obj.IsChildOf(m_Muscles.head.rigidbody.transform) || obj.IsChildOf(m_Muscles.brazoL.rigidbody.transform) || obj.IsChildOf(m_Muscles.brazoR.rigidbody.transform))
			{
				return true;
			}
			return base.ObjetoEsMiTorzo(obj);
		}

		public sealed override bool ObjetoEsMiPierna(Collider col)
		{
			if (m_collidersToConvex.isActiveAndEnabled)
			{
				if (m_collidersToConvex.piernaL.collidersSet.Contains(col))
				{
					return true;
				}
				if (m_collidersToConvex.piernaR.collidersSet.Contains(col))
				{
					return true;
				}
			}
			if (m_collidersToPenis.isActiveAndEnabled)
			{
				if (m_collidersToPenis.piernaL.collidersSet.Contains(col))
				{
					return true;
				}
				if (m_collidersToPenis.piernaR.collidersSet.Contains(col))
				{
					return true;
				}
			}
			if (m_Muscles.piernaL.colliders.Contains(col) || m_Muscles.piernaR.colliders.Contains(col))
			{
				return true;
			}
			if (m_Muscles.canillaL.colliders.Contains(col) || m_Muscles.canillaR.colliders.Contains(col))
			{
				return true;
			}
			if (m_Muscles.pieL.colliders.Contains(col) || m_Muscles.pieR.colliders.Contains(col))
			{
				return true;
			}
			return base.ObjetoEsMiPierna(col);
		}

		public sealed override bool ObjetoEsMiPierna(Rigidbody obj)
		{
			if (m_collidersToConvex.isActiveAndEnabled)
			{
				if (m_collidersToConvex.piernaL.dynamic == obj)
				{
					return true;
				}
				if (m_collidersToConvex.piernaR.dynamic == obj)
				{
					return true;
				}
			}
			if (m_Muscles.piernaL.rigidbody == obj || m_Muscles.piernaR.rigidbody == obj)
			{
				return true;
			}
			if (m_Muscles.canillaL.rigidbody == obj || m_Muscles.canillaR.rigidbody == obj)
			{
				return true;
			}
			if (m_Muscles.pieL.rigidbody == obj || m_Muscles.pieR.rigidbody == obj)
			{
				return true;
			}
			return base.ObjetoEsMiPierna(obj);
		}

		public sealed override bool ObjetoEsMiPierna(Transform obj)
		{
			if (m_collidersToConvex.isActiveAndEnabled)
			{
				if (obj.IsChildOf(m_collidersToConvex.piernaL.dynamic.transform))
				{
					return true;
				}
				if (obj.IsChildOf(m_collidersToConvex.piernaR.dynamic.transform))
				{
					return true;
				}
			}
			if (m_collidersToPenis.isActiveAndEnabled)
			{
				if (obj.IsChildOf(m_collidersToPenis.piernaL.transform))
				{
					return true;
				}
				if (obj.IsChildOf(m_collidersToPenis.piernaR.transform))
				{
					return true;
				}
			}
			if (obj.IsChildOf(m_Muscles.piernaL.rigidbody.transform) || obj.IsChildOf(m_Muscles.piernaR.rigidbody.transform))
			{
				return true;
			}
			if (obj.IsChildOf(m_Muscles.canillaL.rigidbody.transform) || obj.IsChildOf(m_Muscles.canillaR.rigidbody.transform))
			{
				return true;
			}
			if (obj.IsChildOf(m_Muscles.pieL.rigidbody.transform) || obj.IsChildOf(m_Muscles.pieR.rigidbody.transform))
			{
				return true;
			}
			return base.ObjetoEsMiPierna(obj);
		}

		public sealed override bool ObjetoEsMiMano(Collider col)
		{
			if (m_PuppetExtraColliders.partes.handL.collidersSet.Contains(col) || m_PuppetExtraColliders.partes.handR.collidersSet.Contains(col))
			{
				return true;
			}
			if (m_Muscles.handR.colliders.Contains(col) || m_Muscles.handL.colliders.Contains(col))
			{
				return true;
			}
			return base.ObjetoEsMiMano(col);
		}

		public sealed override bool ObjetoEsMiMano(Rigidbody rigid)
		{
			if (m_Muscles.handR.rigidbody == rigid || m_Muscles.handL.rigidbody == rigid)
			{
				return true;
			}
			return base.ObjetoEsMiMano(rigid);
		}

		public sealed override bool ObjetoEsMiMano(Transform obj)
		{
			if (obj.IsChildOf(m_Muscles.handR.rigidbody.transform) || obj.IsChildOf(m_Muscles.handL.rigidbody.transform))
			{
				return true;
			}
			return base.ObjetoEsMiMano(obj);
		}

		public sealed override bool ObjetoEsMiAnteBrazo(Transform obj)
		{
			if (obj.IsChildOf(m_Muscles.anteBrazoR.rigidbody.transform) || obj.IsChildOf(m_Muscles.anteBrazoL.rigidbody.transform))
			{
				return true;
			}
			return base.ObjetoEsMiAnteBrazo(obj);
		}

		public override void IgnorarCollosionesConManos(Collider other, bool ignore)
		{
			m_PuppetMaster.GetMuscle(HumanBodyBones.LeftHand)?.IgnoreCollisions(other, ignore);
			m_PuppetMaster.GetMuscle(HumanBodyBones.RightHand)?.IgnoreCollisions(other, ignore);
		}

		public override void IgnorarCollosionesConMano(Collider other, Side side, bool ignore)
		{
			switch (side)
			{
			case Side.L:
				m_PuppetMaster.GetMuscle(HumanBodyBones.LeftHand)?.IgnoreCollisions(other, ignore);
				break;
			case Side.R:
				m_PuppetMaster.GetMuscle(HumanBodyBones.RightHand)?.IgnoreCollisions(other, ignore);
				break;
			default:
				throw new ArgumentOutOfRangeException(side.ToString());
			}
		}

		public override Rigidbody TryObtenerPartePhysica(HumanBodyBones boneEnum)
		{
			return m_PuppetMaster.GetMuscle(boneEnum)?.rigidbody;
		}

		public override Rigidbody TryObtenerPartePhysica(Transform characterBone)
		{
			return m_PuppetMaster.GetMuscle(characterBone)?.rigidbody;
		}

		public void GetCollidersHead(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.Head).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersBrazoL(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftUpperArm).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersBrazoR(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.RightUpperArm).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersAnteBrazoL(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftLowerArm).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersAnteBrazoR(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.RightLowerArm).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersHandL(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftHand).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersHandR(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.RightHand).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersPiernaL(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftUpperLeg).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersPiernaR(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.RightUpperLeg).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersCanillaL(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftLowerLeg).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersCanillaR(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.RightLowerLeg).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersPieL(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftFoot).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersPieR(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.RightFoot).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersHips(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.Hips).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersSpine(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.Spine).colliders;
			result.AddRange(colliders);
		}

		public void GetCollidersChest(List<Collider> result)
		{
			Collider[] colliders = m_PuppetMaster.GetMuscle(HumanBodyBones.Chest).colliders;
			result.AddRange(colliders);
		}

		public float TryGetMuscleMass(HumanBodyBones humanBone, float defaultValue)
		{
			Muscle muscle = m_PuppetMaster.GetMuscle(humanBone);
			if (!(muscle?.rigidbody == null))
			{
				return muscle.rigidbody.mass;
			}
			return defaultValue;
		}
	}
}
