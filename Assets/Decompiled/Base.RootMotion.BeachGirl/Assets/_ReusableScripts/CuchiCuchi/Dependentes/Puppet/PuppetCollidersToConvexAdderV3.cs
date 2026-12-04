using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	public sealed class PuppetCollidersToConvexAdderV3 : BehaviourAdder
	{
		[Serializable]
		public class HumanBody
		{
			public float widthMod = 1f;

			public HumanBodyBones humanBodyBones;
		}

		private List<PuppetColliderToConvexV2> m_added;

		[SerializeField]
		private PuppetColliderToConvexV2.ToCopyFrom toCopyFrom;

		[CoolArrayItem]
		[SerializeField]
		private List<HumanBody> m_humanBonesColliderToAddV2 = new List<HumanBody>();

		private PuppetMaster m_PuppetMaster;

		private List<Collider> m_ToConvexColliders = new List<Collider>();

		private HashSet<Collider> m_ToConvexCollidersSet = new HashSet<Collider>();

		public sealed override object addedResult => m_added;

		protected override AddType addType => AddType.custom;

		public override bool removerDespuesDeAñadir => false;

		public List<Collider> toConvexColliders => m_ToConvexColliders;

		public HashSet<Collider> toConvexCollidersSet => m_ToConvexCollidersSet;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PuppetMaster = this.GetComponentEnRoot<PuppetMaster>();
			if (m_PuppetMaster == null)
			{
				throw new ArgumentNullException("m_PuppetMaster", "m_PuppetMaster null reference.");
			}
			PuppetMaster puppetMaster = m_PuppetMaster;
			puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Combine(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(base.OnAddBehaviour));
		}

		protected override void AddBehaviour()
		{
			PuppetMaster puppetMaster = m_PuppetMaster;
			puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Remove(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(base.OnAddBehaviour));
			m_added = new List<PuppetColliderToConvexV2>();
			Transform transform = base.transform.CreateChild("OwnToConvexPuppetColliders");
			foreach (HumanBody item in m_humanBonesColliderToAddV2)
			{
				AddHumanBone(item.humanBodyBones, transform, item.widthMod);
			}
			transform.ExecDeepChild(delegate(Transform trans)
			{
				trans.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.toSkinConvexCollider;
			});
		}

		private void AddHumanBone(HumanBodyBones humanBone, Transform root, float widthMod)
		{
			Muscle muscle = m_PuppetMaster.GetMuscle(humanBone);
			if (muscle != null)
			{
				PuppetColliderToConvexV2 puppetColliderToConvexV = root.CreateChild(muscle.name).gameObject.AddComponent<PuppetColliderToConvexV2>();
				puppetColliderToConvexV.alwaysEnabled = true;
				m_added.Add(puppetColliderToConvexV);
				puppetColliderToConvexV.Init(Singleton<ConfiguracionGeneral>.instance.layers.toSkinConvexCollider, m_PuppetMaster, muscle, toCopyFrom, widthMod, 5f, 2f, 0.005f);
				m_ToConvexColliders.AddRange(puppetColliderToConvexV.colliders);
				m_ToConvexCollidersSet.UnionWith(puppetColliderToConvexV.colliders);
			}
		}
	}
}
