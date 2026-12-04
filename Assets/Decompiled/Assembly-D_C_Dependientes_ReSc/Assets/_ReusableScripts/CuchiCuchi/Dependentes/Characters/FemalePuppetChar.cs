using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts;
using RootMotion.Dynamics;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	public sealed class FemalePuppetChar : FemaleChar, IPuppetChar, IPuppetCharacter, ICharacter, ICharacterRoot, IComponentStartable, IComponentAwakeable, ICharacterTeleportable, IFemaleCharacterIdleable, ICharacterIdleable
	{
		[Obsolete("", true)]
		public bool añadirRespiracion = true;

		private PuppetMaster m_PuppetMaster;

		private HashSetList<Collider> m_puppetColliders = new HashSetList<Collider>();

		private CharacterMuscles m_Muscles = new CharacterMuscles();

		private FullBodyBipedIK m_ik;

		private RespiracionDeIK m_respiracion;

		private FemalePuppetCharIdleable m_FemalePuppetCharIdleable;

		private ModificadorDeMasaDeContactosUser m_modContact;

		private PuppetMaster.Mode? m_lastMode;

		public bool enAutoInteraccionCoitalHands => m_FemalePuppetCharIdleable.enAutoInteraccionCoitalHands;

		public bool handsEsIdle => m_FemalePuppetCharIdleable.handsEsIdle;

		public bool headEsIdle => m_FemalePuppetCharIdleable.headEsIdle;

		public bool pelvisEsIdle => m_FemalePuppetCharIdleable.pelvisEsIdle;

		public bool idle => m_FemalePuppetCharIdleable.idle;

		public float desarrollandoActividadPor => m_FemalePuppetCharIdleable.desarrollandoActividadPor;

		public float idlePor => m_FemalePuppetCharIdleable.idlePor;

		public bool enAutoInteraccionCoital => m_FemalePuppetCharIdleable.enAutoInteraccionCoital;

		public bool enAutoInteraccionCoitalHead => m_FemalePuppetCharIdleable.enAutoInteraccionCoitalHead;

		public bool enAutoInteraccionCoitalHips => m_FemalePuppetCharIdleable.enAutoInteraccionCoitalHips;

		public bool enAutoInteraccion => m_FemalePuppetCharIdleable.enAutoInteraccion;

		public bool enAutoInteraccionMassage => m_FemalePuppetCharIdleable.enAutoInteraccionMassage;

		public override bool isAlive
		{
			get
			{
				if (base.isAlive)
				{
					return m_PuppetMaster.state == PuppetMaster.State.Alive;
				}
				return false;
			}
		}

		public HashSetList<Collider> puppetColliders => m_puppetColliders;

		public CharacterMuscles musculos => m_Muscles;

		public new AnimatorCharacter self => this;

		public BehaviourPuppet puppetBehaviour => null;

		Character IPuppetChar.character => this;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PuppetMaster = base.transform.GetComponentInChildren<PuppetMaster>();
			m_ik = base.transform.GetComponentInChildren<FullBodyBipedIK>();
			if (m_PuppetMaster == null)
			{
				throw new ArgumentNullException("m_PuppetMaster", "m_PuppetMaster null reference.");
			}
			m_FemalePuppetCharIdleable = GetComponentNotNull<FemalePuppetCharIdleable>();
			PuppetMaster puppetMaster = m_PuppetMaster;
			puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Combine(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPuppetPostInitiate));
			m_modContact = m_PuppetMaster.GetComponentNotNull<ModificadorDeMasaDeContactosUser>();
		}

		protected override void StartUnityEvent()
		{
			if (!m_PuppetMaster.initiated)
			{
				throw new NotSupportedException();
			}
			base.StartUnityEvent();
		}

		private void OnPuppetPostInitiate()
		{
			PuppetMaster puppetMaster = m_PuppetMaster;
			puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Remove(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPuppetPostInitiate));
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
			try
			{
				Muscle[] muscles = m_PuppetMaster.muscles;
				foreach (Muscle muscle in muscles)
				{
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
				m_modContact.InitializedIncluding(m_puppetColliders.Where((Collider col) => col.GetComponentInParent<ModificadorDeMasaDeContactosUser>() == m_modContact));
			}
			catch (Exception ex2)
			{
				throw ex2;
			}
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

		public override Rigidbody TryObtenerPartePhysica(HumanBodyBones boneEnum)
		{
			return m_PuppetMaster.GetMuscle(boneEnum)?.rigidbody;
		}

		public override Rigidbody TryObtenerPartePhysica(Transform characterBone)
		{
			return m_PuppetMaster.GetMuscle(characterBone)?.rigidbody;
		}

		public sealed override bool ObjetoEsMiTorzo(Collider col)
		{
			if (m_Muscles.hips.colliders.Contains(col) || m_Muscles.spine.colliders.Contains(col) || m_Muscles.chest.colliders.Contains(col) || m_Muscles.head.colliders.Contains(col) || m_Muscles.brazoL.colliders.Contains(col) || m_Muscles.brazoR.colliders.Contains(col))
			{
				return true;
			}
			return base.ObjetoEsMiTorzo(col);
		}

		public sealed override bool ObjetoEsMiTorzo(Rigidbody obj)
		{
			if (m_Muscles.hips.rigidbody == obj || m_Muscles.spine.rigidbody == obj || m_Muscles.chest.rigidbody == obj || m_Muscles.head.rigidbody == obj || m_Muscles.brazoR.rigidbody == obj || m_Muscles.brazoL.rigidbody == obj)
			{
				return true;
			}
			return base.ObjetoEsMiTorzo(obj);
		}

		public sealed override bool ObjetoEsMiTorzo(Transform obj)
		{
			if (obj.IsChildOf(m_Muscles.hips.rigidbody.transform) || obj.IsChildOf(m_Muscles.spine.rigidbody.transform) || obj.IsChildOf(m_Muscles.chest.rigidbody.transform) || obj.IsChildOf(m_Muscles.head.rigidbody.transform) || obj.IsChildOf(m_Muscles.brazoL.rigidbody.transform) || obj.IsChildOf(m_Muscles.brazoR.rigidbody.transform))
			{
				return true;
			}
			return base.ObjetoEsMiTorzo(obj);
		}

		public sealed override bool ObjetoEsMiPierna(Collider col)
		{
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
			base.IgnorarCollosionesConManos(other, ignore);
			ExtendedMonoBehaviour.IgnorarCollisiones(other, m_Muscles.handR.colliders, ignore);
			ExtendedMonoBehaviour.IgnorarCollisiones(other, m_Muscles.handL.colliders, ignore);
		}

		public override void IgnorarCollosionesConMano(Collider other, Side side, bool ignore)
		{
			base.IgnorarCollosionesConMano(other, side, ignore);
			switch (side)
			{
			case Side.L:
				ExtendedMonoBehaviour.IgnorarCollisiones(other, m_Muscles.handL.colliders, ignore);
				break;
			case Side.R:
				ExtendedMonoBehaviour.IgnorarCollisiones(other, m_Muscles.handR.colliders, ignore);
				break;
			default:
				throw new ArgumentOutOfRangeException(side.ToString());
			}
		}

		public sealed override void IgnoreCollisions(Collider other, bool ignore = true)
		{
			base.IgnoreCollisions(other, ignore);
			ExtendedMonoBehaviour.IgnorarCollisiones(other, m_puppetColliders, ignore);
		}

		public sealed override void IgnoreCollisions(IList<Collider> others, bool ignore = true)
		{
			base.IgnoreCollisions(others, ignore);
			ExtendedMonoBehaviour.IgnorarCollisiones(others, m_puppetColliders, ignore);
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
