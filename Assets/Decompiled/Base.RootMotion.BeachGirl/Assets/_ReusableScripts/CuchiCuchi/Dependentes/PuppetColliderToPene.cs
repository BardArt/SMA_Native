using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	public class PuppetColliderToPene : AplicableBehaviour
	{
		public enum ToCopyFrom
		{
			muscle,
			characterBone
		}

		[SerializeField]
		private float m_widthMod;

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
		private List<Collider> m_Colliders = new List<Collider>();

		private List<Collider> m_MuscleColliders = new List<Collider>();

		private Dictionary<Collider, Collider> m_MuscleCollidersDeToConvexCollider = new Dictionary<Collider, Collider>();

		private HashSet<Collider> m_CollidersSet = new HashSet<Collider>();

		private Transform m_root;

		private Func<GameObject, Collider, Collider> colGetter;

		public Muscle muscle => m_muscle;

		public HashSet<Collider> collidersSet => m_CollidersSet;

		public IReadOnlyList<Collider> colliders => m_Colliders;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
		}

		public void Init(int ownlayer, PuppetMaster puppet, Muscle muscle, ToCopyFrom toCopyFrom, float widthMod = 1f)
		{
			Init(ownlayer, puppet, muscle, toCopyFrom, (GameObject g, Collider c) => ExtendedMonoBehaviour.CopyCollider(g, c, widthMod), widthMod);
		}

		public void Init(int ownlayer, PuppetMaster puppet, Muscle muscle, ToCopyFrom toCopyFrom, Func<GameObject, Collider, Collider> colliderCopier, float widthMod = 1f)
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
			m_root = base.transform.CreateChild(base.transform.name + "_Root");
			m_root.position = muscle.rigidbody.transform.position;
			m_root.rotation = muscle.rigidbody.transform.rotation;
			m_widthMod = widthMod;
			TrasnformCopier trasnformCopier = m_root.gameObject.AddComponent<TrasnformCopier>();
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
			CopyCharacterTransfromAtribute copyCharacterTransfromAtribute = m_root.gameObject.AddComponent<CopyCharacterTransfromAtribute>();
			copyCharacterTransfromAtribute.copyScale = true;
			copyCharacterTransfromAtribute.Init(trasnformCopier.target);
			m_puppet = puppet;
			m_muscle = muscle;
			CoppyColliders(firstTime: true);
			base.transform.ExecDeepChild(delegate
			{
				m_root.gameObject.layer = ownlayer;
			});
			puppet.OnWrite = (PuppetMaster.UpdateDelegate)Delegate.Combine(puppet.OnWrite, new PuppetMaster.UpdateDelegate(OnPuppetMasterWrite));
			Initialize();
		}

		private void OnPuppetMasterWrite()
		{
			if (!ExtendedMonoBehaviour.AlmostEqual(m_lastMuscleMass, m_muscle.rigidbody.mass))
			{
				OnMassChanged();
			}
			bool flag = m_puppet.mode != PuppetMaster.Mode.Disabled;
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
					Collider collider2 = colGetter(m_root.gameObject, collider);
					m_Colliders.Add(collider2);
					m_CollidersSet.Add(collider2);
					m_MuscleColliders.Add(collider);
					collider2.layerOverridePriority = 1;
					collider2.includeLayers = Singleton<ConfiguracionGeneral>.instance.layers.penes.ToLayerMask();
					m_MuscleCollidersDeToConvexCollider.Add(collider2, collider);
				}
				return;
			}
			foreach (KeyValuePair<Collider, Collider> item in m_MuscleCollidersDeToConvexCollider)
			{
				ExtendedMonoBehaviour.CopyCollider(item.Key, item.Value, m_widthMod);
			}
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
		}

		protected virtual void OnMassChanged()
		{
			CoppyColliders(firstTime: false);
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
