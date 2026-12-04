using System;
using System.Collections.Generic;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	public class MuscleCollidersCopier : CustomUpdatedMonobehaviourBase
	{
		private abstract class Par
		{
			public ParConfig config;

			public SizeMods mods;

			public Muscle muscle;

			public abstract Collider baseCollider { get; }

			public Par(SizeMods Mods, ParConfig Config)
			{
				if (Mods == null)
				{
					throw new ArgumentNullException("Mods", "Mods null reference.");
				}
				if (Config == null)
				{
					throw new ArgumentNullException("Config", "Config null reference.");
				}
				mods = Mods;
				config = Config;
			}

			public abstract void Sync(MuscleCollidersCopier parent, float anchoMod, float largoMod);
		}

		private abstract class Par<TCollider> : Par where TCollider : Collider
		{
			public TCollider collider;

			public sealed override Collider baseCollider => collider;

			public Par(SizeMods Mods, ParConfig Config)
				: base(Mods, Config)
			{
			}

			public override void Sync(MuscleCollidersCopier parent, float anchoMod, float largoMod)
			{
				collider.transform.SetPositionAndRotation(muscle.rigidbody.transform.position, muscle.rigidbody.transform.rotation);
				collider.transform.localScale = muscle.rigidbody.transform.lossyScale;
			}
		}

		private class ParSphere : Par<SphereCollider>
		{
			public ParSphere(SizeMods Mods, ParConfig Config)
				: base(Mods, Config)
			{
			}

			public sealed override void Sync(MuscleCollidersCopier parent, float anchoMod, float largoMod)
			{
				base.Sync(parent, anchoMod, largoMod);
				SphereCollider sphereCollider = (SphereCollider)muscle.colliders[0];
				ExtendedMonoBehaviour.CopyCollider(collider, sphereCollider);
				collider.radius = sphereCollider.radius * anchoMod * mods.ancho;
			}
		}

		private class ParCapsule : Par<CapsuleCollider>
		{
			public ParCapsule(SizeMods Mods, ParConfig Config)
				: base(Mods, Config)
			{
			}

			public sealed override void Sync(MuscleCollidersCopier parent, float anchoMod, float largoMod)
			{
				base.Sync(parent, anchoMod, largoMod);
				CapsuleCollider capsuleCollider = (CapsuleCollider)muscle.colliders[0];
				ExtendedMonoBehaviour.CopyCollider(collider, capsuleCollider);
				collider.radius = capsuleCollider.radius * anchoMod * mods.ancho;
				collider.height = capsuleCollider.height * largoMod * mods.largo;
				if (config.recalculeCenter)
				{
					collider.center = Vector3.zero + Vector3.forward * (collider.height * 0.5f - collider.radius * 0.5f);
				}
			}
		}

		private class ParBox : Par<BoxCollider>
		{
			public ParBox(SizeMods Mods, ParConfig Config)
				: base(Mods, Config)
			{
			}

			public sealed override void Sync(MuscleCollidersCopier parent, float anchoMod, float largoMod)
			{
				base.Sync(parent, anchoMod, largoMod);
				BoxCollider boxCollider = (BoxCollider)muscle.colliders[0];
				ExtendedMonoBehaviour.CopyCollider(collider, boxCollider);
				anchoMod *= mods.ancho;
				largoMod *= mods.largo;
				Vector3 vector = new Vector3(Mathf.Lerp(anchoMod, 1f, parent.m_bonesForward.x), Mathf.Lerp(anchoMod, 1f, parent.m_bonesForward.y), Mathf.Lerp(anchoMod, 1f, parent.m_bonesForward.z));
				Vector3 vector2 = new Vector3(Mathf.Lerp(1f, largoMod, parent.m_bonesForward.x), Mathf.Lerp(1f, largoMod, parent.m_bonesForward.y), Mathf.Lerp(1f, largoMod, parent.m_bonesForward.z));
				Vector3 size = boxCollider.size;
				collider.size = new Vector3(vector.x * size.x * vector2.x, vector.y * size.y * vector2.y, vector.z * size.z * vector2.z);
			}
		}

		[Serializable]
		public class SizeMods
		{
			public float ancho = 0.9f;

			public float largo = 0.9f;
		}

		[Serializable]
		public class ParConfig
		{
			public bool recalculeCenter;
		}

		public Vector3 bonesForward = Vector3.forward;

		private PuppetMaster m_PuppetMaster;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_bonesForward;

		[SerializeField]
		private SizeMods m_generalMods = new SizeMods();

		[SerializeField]
		private SizeMods m_piernasMods = new SizeMods
		{
			ancho = 0.9f,
			largo = 0.6f
		};

		[SerializeField]
		private ParConfig m_generalConfig = new ParConfig();

		[SerializeField]
		private ParConfig m_piernasConfig = new ParConfig
		{
			recalculeCenter = true
		};

		private List<Par> m_pares = new List<Par>();

		[SerializeField]
		private bool m_copieArms;

		[SerializeField]
		private bool m_copieLegs;

		public override int updateEvent1Index => 53;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PuppetMaster = this.GetComponentEnRoot<PuppetMaster>();
			if (m_PuppetMaster == null)
			{
				throw new ArgumentNullException("m_PuppetMaster", "m_PuppetMaster null reference.");
			}
			PuppetMaster puppetMaster = m_PuppetMaster;
			puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Combine(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPostInitiate_m_PuppetMaster));
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_bonesForward = bonesForward.normalized;
		}

		private void OnPostInitiate_m_PuppetMaster()
		{
			PuppetMaster puppetMaster = m_PuppetMaster;
			puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Remove(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPostInitiate_m_PuppetMaster));
			Muscle muscle = m_PuppetMaster.GetMuscle(HumanBodyBones.RightLowerLeg);
			Muscle muscle2 = m_PuppetMaster.GetMuscle(HumanBodyBones.LeftLowerLeg);
			Muscle[] muscles = m_PuppetMaster.muscles;
			foreach (Muscle muscle3 in muscles)
			{
				SizeMods mods = m_generalMods;
				ParConfig config = m_generalConfig;
				if (muscle3.props.group == Muscle.Group.Hand || muscle3.props.group == Muscle.Group.Foot || (!m_copieArms && muscle3.props.group == Muscle.Group.Arm))
				{
					continue;
				}
				if (muscle3.props.group == Muscle.Group.Leg)
				{
					if (!m_copieLegs)
					{
						continue;
					}
					mods = m_piernasMods;
					config = m_piernasConfig;
				}
				if (muscle3 != muscle && muscle3 != muscle2)
				{
					Collider collider = muscle3.colliders[0];
					Par par = null;
					if (collider is SphereCollider)
					{
						par = new ParSphere(mods, config);
						SphereCollider collider2 = base.transform.CreateChild(muscle3.name).gameObject.AddComponent<SphereCollider>();
						((ParSphere)par).collider = collider2;
					}
					if (collider is CapsuleCollider)
					{
						par = new ParCapsule(mods, config);
						CapsuleCollider collider3 = base.transform.CreateChild(muscle3.name).gameObject.AddComponent<CapsuleCollider>();
						((ParCapsule)par).collider = collider3;
					}
					if (collider is BoxCollider)
					{
						par = new ParBox(mods, config);
						BoxCollider collider4 = base.transform.CreateChild(muscle3.name).gameObject.AddComponent<BoxCollider>();
						((ParBox)par).collider = collider4;
					}
					if (par != null)
					{
						par.muscle = muscle3;
						par.baseCollider.gameObject.layer = base.gameObject.layer;
						ExtendedMonoBehaviour.CopyCollider(par.baseCollider, collider);
						m_pares.Add(par);
					}
				}
			}
		}

		public void SyncColliders()
		{
			if (m_PuppetMaster.initiated && m_PuppetMaster.enabled && m_PuppetMaster.mode != PuppetMaster.Mode.Disabled)
			{
				for (int i = 0; i < m_pares.Count; i++)
				{
					m_pares[i].Sync(this, 1f, 1f);
				}
			}
		}

		public override void OnUpdateEvent1()
		{
			SyncColliders();
		}
	}
}
