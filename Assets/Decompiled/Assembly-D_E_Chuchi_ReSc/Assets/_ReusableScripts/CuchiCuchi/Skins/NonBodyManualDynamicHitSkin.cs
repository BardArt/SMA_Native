using System;
using System.Collections.Generic;
using Assets.TValle.MeshCalcules.BeachGirl.Runtime.ColliderBaker;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class NonBodyManualDynamicHitSkin : NotBodyHitSkin, IColliderBakerUserListiner
	{
		private List<Collider> m_collidersDeVirtalSkin;

		private HashSet<Collider> m_collidersDeVirtalSkinSet;

		protected MeshCollider m_dynamicCollider;

		protected Mesh m_dynamicMesh;

		protected EntityId m_dynamicMeshID;

		public bool reportarColliderCookingAlProfiler;

		private bool m_failed;

		[SerializeField]
		protected bool m_flagCanBake;

		public sealed override List<Collider> skinColliders
		{
			get
			{
				if (m_collidersDeVirtalSkin == null)
				{
					m_collidersDeVirtalSkin = new List<Collider>();
				}
				if (m_collidersDeVirtalSkin.Count == 0)
				{
					GetComponentsInChildren(includeInactive: true, m_collidersDeVirtalSkin);
				}
				return m_collidersDeVirtalSkin;
			}
		}

		public sealed override HashSet<Collider> skinCollidersSet
		{
			get
			{
				if (m_collidersDeVirtalSkinSet == null || m_collidersDeVirtalSkinSet.Count == 0)
				{
					m_collidersDeVirtalSkinSet = new HashSet<Collider>(skinColliders);
				}
				return m_collidersDeVirtalSkinSet;
			}
		}

		public MeshCollider dynamicCollider => m_dynamicCollider;

		public bool flagCanBake
		{
			get
			{
				return m_flagCanBake;
			}
			set
			{
				m_flagCanBake = value;
			}
		}

		public override bool PointIsInside(Vector3 worldPoint)
		{
			return m_dynamicCollider.IsPointInsideCollider(worldPoint);
		}

		public void Init(PhysicsMaterial physicMaterial, Transform boneTarget, Skin VisualSkin, ManualDynamicHitSkin.BakerType bakerType)
		{
			m_dynamicCollider = this.GetComponentNotNull<MeshCollider>();
			m_dynamicMesh = UnityEngine.Object.Instantiate(base.skinnedMeshRenderer.sharedMesh);
			m_dynamicMesh.name = base.skinnedMeshRenderer.sharedMesh.name + "_Dynamic";
			m_dynamicMesh.MarkDynamic();
			m_dynamicMeshID = m_dynamicMesh.GetEntityId();
			base.Init(physicMaterial, boneTarget, VisualSkin);
			switch (bakerType)
			{
			case ManualDynamicHitSkin.BakerType.Light:
				base.gameObject.AddComponent<ColliderBakerLightUser>();
				break;
			case ManualDynamicHitSkin.BakerType.Heavy:
				base.gameObject.AddComponent<ColliderBakerHeavyUser>();
				break;
			case ManualDynamicHitSkin.BakerType.AltaPresicion:
				base.gameObject.AddComponent<ColliderBakerAltaPresicionUser>();
				break;
			default:
				throw new ArgumentOutOfRangeException(bakerType.ToString());
			}
			base.owner.IgnoreSkinCollisionsVersus(dynamicCollider);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared && base.isInitiated)
			{
				if (!m_dynamicCollider.enabled)
				{
					m_dynamicCollider.enabled = true;
				}
				base.owner.IgnoreSkinCollisionsVersus(dynamicCollider);
			}
		}

		protected virtual void Scheduling()
		{
		}

		void IColliderBakerUserListiner.Scheduling(bool firstSchedulingForUser, out EntityId meshID, out bool convex, out bool doBake)
		{
			Scheduling();
			bool flag = base.isHitSkinInit && !m_failed && m_dynamicCollider.enabled && (firstSchedulingForUser || m_flagCanBake);
			m_flagCanBake = false;
			doBake = flag;
			meshID = m_dynamicMeshID;
			convex = base.isHitSkinInit && m_dynamicCollider.convex;
			if (flag)
			{
				base.skinnedMeshRenderer.BakeMesh(m_dynamicMesh);
			}
		}

		void IColliderBakerUserListiner.Completed(bool didBake)
		{
			if (didBake)
			{
				m_dynamicCollider.sharedMesh = m_dynamicMesh;
				if (m_dynamicCollider.bounds.extents == Vector3.zero && m_dynamicCollider.attachedRigidbody == null)
				{
					m_failed = true;
					FixCollider();
				}
			}
		}

		public void FixCollider()
		{
			dynamicCollider.enabled = false;
			Invoke("disable", 0.1f);
			Invoke("reStart", 0.2f);
		}

		private void disable()
		{
			base.gameObject.SetActive(value: false);
		}

		private void reStart()
		{
			m_failed = false;
			dynamicCollider.enabled = true;
			base.gameObject.SetActive(value: true);
			base.owner.IgnoreSkinCollisionsVersus(dynamicCollider);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (!quitting)
			{
				UnityEngine.Object.Destroy(m_dynamicMesh);
			}
		}
	}
}
