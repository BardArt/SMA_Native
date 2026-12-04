using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	public class PuppetColliderToConvexV2 : AplicableBehaviour
	{
		public enum ToCopyFrom
		{
			muscle,
			characterBone
		}

		public bool alwaysEnabled;

		[SerializeField]
		private float m_widthMod;

		[SerializeField]
		private float m_massMod;

		[SerializeField]
		[ReadOnlyUI]
		private float m_lastMuscleMass;

		[SerializeField]
		[ReadOnlyUI]
		private PuppetMaster m_puppet;

		[SerializeField]
		[ReadOnlyUI]
		private Muscle m_muscle;

		[SerializeField]
		[ReadOnlyUI]
		private ManualCollisionBody m_ManualCollisionBody;

		[SerializeField]
		[ReadOnlyUI]
		private List<Collider> m_Colliders = new List<Collider>();

		private List<Collider> m_MuscleColliders = new List<Collider>();

		private Dictionary<Collider, Collider> m_MuscleCollidersDeToConvexCollider = new Dictionary<Collider, Collider>();

		private HashSet<Collider> m_CollidersSet = new HashSet<Collider>();

		private Rigidbody m_dynamic;

		private MassModifier m_masMod;

		private Func<GameObject, Collider, Collider> colGetter;

		public Muscle muscle => m_muscle;

		public Rigidbody dynamic => m_dynamic;

		public HashSet<Collider> collidersSet => m_CollidersSet;

		public IReadOnlyList<Collider> colliders => m_Colliders;

		public ManualCollisionBody manualCollisionBody => m_ManualCollisionBody;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
		}

		public void Init(int ownlayer, PuppetMaster puppet, Muscle muscle, ToCopyFrom toCopyFrom, float widthMod = 1f, float massMod = 1f, float AccMod = 1f, float? depenOverride = null)
		{
			Init(ownlayer, puppet, muscle, toCopyFrom, (GameObject g, Collider c) => ExtendedMonoBehaviour.CopyCollider(g, c, widthMod), widthMod, massMod, AccMod, depenOverride);
		}

		public void Init(int ownlayer, PuppetMaster puppet, Muscle muscle, ToCopyFrom toCopyFrom, Func<GameObject, Collider, Collider> colliderCopier, float widthMod = 1f, float massMod = 1f, float AccMod = 1f, float? depenOverride = null)
		{
			if (colliderCopier == null)
			{
				throw new ArgumentNullException("colliderCopier", "colliderCopier null reference.");
			}
			if (puppet == null)
			{
				throw new ArgumentNullException("puppet", "puppet null reference.");
			}
			if (muscle == null)
			{
				throw new ArgumentNullException("muscle", "muscle null reference.");
			}
			colGetter = colliderCopier;
			Transform tDynamic = base.transform.CreateChild(base.transform.name + "_Dynamic");
			tDynamic.position = muscle.rigidbody.transform.position;
			tDynamic.rotation = muscle.rigidbody.transform.rotation;
			m_widthMod = widthMod;
			m_massMod = massMod;
			TrasnformCopier trasnformCopier = tDynamic.gameObject.AddComponent<TrasnformCopier>();
			switch (toCopyFrom)
			{
			case ToCopyFrom.muscle:
				trasnformCopier.Init(copyScale: false, trasnformCopier.transform, muscle.rigidbody.transform, GlobalUpdater.UpdateType.afterAnimationConstraints);
				break;
			case ToCopyFrom.characterBone:
				trasnformCopier.Init(copyScale: false, trasnformCopier.transform, muscle.target, GlobalUpdater.UpdateType.afterAnimationConstraints);
				break;
			default:
				throw new ArgumentOutOfRangeException(toCopyFrom.ToString());
			}
			CopyCharacterTransfromAtribute copyCharacterTransfromAtribute = tDynamic.gameObject.AddComponent<CopyCharacterTransfromAtribute>();
			copyCharacterTransfromAtribute.copyScale = true;
			copyCharacterTransfromAtribute.Init(trasnformCopier.target);
			m_dynamic = tDynamic.gameObject.AddComponent<Rigidbody>();
			m_ManualCollisionBody = tDynamic.gameObject.AddComponent<ManualCollisionBody>();
			m_ManualCollisionBody.configuracion.accMod *= AccMod;
			if (depenOverride.HasValue)
			{
				m_ManualCollisionBody.configuracion.depenetrationVelocity = depenOverride.Value;
			}
			m_masMod = tDynamic.gameObject.AddComponent<MassModifier>();
			m_masMod.defaultMod = muscle.rigidbody.GetComponent<MassModifier>()?.defaultMod ?? 1f;
			m_dynamic.constraints = RigidbodyConstraints.FreezeAll;
			m_puppet = puppet;
			m_muscle = muscle;
			CoppyColliders(firstTime: true);
			base.transform.ExecDeepChild(delegate
			{
				tDynamic.gameObject.layer = ownlayer;
			});
			CalculeMass();
			puppet.OnWrite = (PuppetMaster.UpdateDelegate)Delegate.Combine(puppet.OnWrite, new PuppetMaster.UpdateDelegate(OnPuppetMasterWrite));
			Initialize();
		}

		private void OnPuppetMasterWrite()
		{
			if (!ExtendedMonoBehaviour.AlmostEqual(m_lastMuscleMass, m_muscle.rigidbody.mass))
			{
				OnMassChanged();
			}
			bool flag = alwaysEnabled || m_puppet.mode != PuppetMaster.Mode.Disabled;
			for (int i = 0; i < m_Colliders.Count; i++)
			{
				Collider collider = m_Colliders[i];
				if (collider.enabled != flag)
				{
					collider.enabled = flag;
				}
			}
		}

		private void CoppyColliders(bool firstTime)
		{
			if (firstTime || m_muscle.colliders.Length != m_MuscleColliders.Count || !m_muscle.colliders.ContainsAllItems(m_MuscleColliders))
			{
				foreach (Collider collider3 in m_Colliders)
				{
					UnityEngine.Object.Destroy(collider3);
				}
				m_Colliders.Clear();
				m_CollidersSet.Clear();
				m_MuscleColliders.Clear();
				m_MuscleCollidersDeToConvexCollider.Clear();
				Collider[] array = m_muscle.colliders;
				foreach (Collider collider in array)
				{
					Collider collider2 = colGetter(m_dynamic.gameObject, collider);
					m_Colliders.Add(collider2);
					m_CollidersSet.Add(collider2);
					m_MuscleColliders.Add(collider);
					m_MuscleCollidersDeToConvexCollider.Add(collider2, collider);
				}
				return;
			}
			foreach (KeyValuePair<Collider, Collider> item in m_MuscleCollidersDeToConvexCollider)
			{
				ExtendedMonoBehaviour.CopyCollider(item.Key, item.Value, m_widthMod);
			}
		}

		public void CalculeMass()
		{
			m_lastMuscleMass = m_muscle.rigidbody.mass;
			m_dynamic.mass = m_muscle.rigidbody.mass * m_massMod;
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
		}

		protected virtual void OnMassChanged()
		{
			CoppyColliders(firstTime: false);
			CalculeMass();
			m_masMod.defaultMod = muscle.rigidbody.GetComponent<MassModifier>()?.defaultMod ?? 1f;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (!quitting && m_puppet != null)
			{
				PuppetMaster puppet = m_puppet;
				puppet.OnWrite = (PuppetMaster.UpdateDelegate)Delegate.Remove(puppet.OnWrite, new PuppetMaster.UpdateDelegate(OnPuppetMasterWrite));
			}
		}
	}
}
