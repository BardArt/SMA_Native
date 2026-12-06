using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.MeshCalcules.BeachGirl.Runtime.ColliderBaker;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class ManualDynamicHitSkin : HitSkin, IColliderBakerUserListiner
	{
		public enum BakerType
		{
			Light,
			Heavy,
			AltaPresicion
		}

		private List<Collider> m_collidersDeVirtalSkin;

		private HashSet<Collider> m_collidersDeVirtalSkinSet;

		private Side m_side;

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

		public override Side side => m_side;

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

		public override BodyPartEnum? requiereBodyPartEnumCalculo => null;

		public event Action onMeshColliderUpdated;

		public override bool PointIsInside(Vector3 worldPoint)
		{
			return m_dynamicCollider.IsPointInsideCollider(worldPoint);
		}

		public void Init(HitPartEnum hitParte, Transform boneTarget, Skin VisualSkin, Side side, BakerType bakerType)
		{
			m_side = side;
			m_dynamicCollider = this.GetComponentNotNull<MeshCollider>();
			m_dynamicMesh = UnityEngine.Object.Instantiate(base.skinnedMeshRenderer.sharedMesh);
			m_dynamicMesh.name = base.skinnedMeshRenderer.sharedMesh.name + "_Dynamic";
			m_dynamicMesh.MarkDynamic();
			m_dynamicMeshID = m_dynamicMesh.GetEntityId();
			base.Init(hitParte, boneTarget, VisualSkin);
			switch (bakerType)
			{
			case BakerType.Light:
				base.gameObject.AddComponent<ColliderBakerLightUser>();
				break;
			case BakerType.Heavy:
				base.gameObject.AddComponent<ColliderBakerHeavyUser>();
				break;
			case BakerType.AltaPresicion:
				base.gameObject.AddComponent<ColliderBakerAltaPresicionUser>();
				break;
			default:
				throw new ArgumentOutOfRangeException(bakerType.ToString());
			}
		}

		private void SetFlags()
		{
			int bakingOptions = (int)Singleton<ConfiguracionGeneral>.instance.physics.bakingOptions;
			int cookingOptions = (int)m_dynamicCollider.cookingOptions;
			if (bakingOptions != cookingOptions)
			{
				m_dynamicCollider.cookingOptions = (MeshColliderCookingOptions)bakingOptions;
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
				m_dynamicCollider.hasModifiableContacts = false;
				m_dynamicCollider.hasModifiableContacts = true;
				if (m_dynamicCollider.bounds.extents == Vector3.zero && m_dynamicCollider.attachedRigidbody == null)
				{
					m_failed = true;
					FixCollider();
				}
				else
				{
					this.onMeshColliderUpdated?.Invoke();
				}
			}
		}

		[Obsolete("", true)]
		public virtual void UpdateCollider()
		{
			if (!Singleton<ConfiguracionGeneral>.instance.bakeColliders)
			{
				return;
			}
			try
			{
				if (!m_failed && !(base.skinnedMeshRenderer == null) && m_dynamicCollider.enabled)
				{
					BeforeUpdateCollider();
					_ = reportarColliderCookingAlProfiler;
					base.skinnedMeshRenderer.BakeMesh(m_dynamicMesh);
					_ = reportarColliderCookingAlProfiler;
					_ = reportarColliderCookingAlProfiler;
					m_dynamicCollider.sharedMesh = m_dynamicMesh;
					if (m_dynamicCollider.bounds.extents == Vector3.zero && m_dynamicCollider.attachedRigidbody == null)
					{
						m_failed = true;
						FixCollider();
					}
					_ = reportarColliderCookingAlProfiler;
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Exception ahead, " + base.name, base.gameObject);
				throw ex;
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
			base.owner.ReIgnoreSkinSelfCollisions();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (!quitting)
			{
				UnityEngine.Object.DestroyImmediate(m_dynamicMesh);
			}
		}

		protected sealed override bool CalcularPartesImpactadas(RaycastHit hit, IList<BodyPartEnum> result)
		{
			if (requiereBodyPartEnumCalculo.HasValue)
			{
				result.Add(requiereBodyPartEnumCalculo.Value);
				return true;
			}
			return Singleton<FemaleHeroBodyPartHitCalculador>.instance.CalcularPartesImpactadas(base.hitParte, m_dynamicCollider, hit, result);
		}

		[Obsolete("", true)]
		protected virtual void BeforeUpdateCollider()
		{
		}
	}
}
