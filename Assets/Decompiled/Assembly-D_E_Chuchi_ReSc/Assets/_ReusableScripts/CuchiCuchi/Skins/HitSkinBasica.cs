using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class HitSkinBasica : Skin, ISideable, IBoneReferenceable, IEstimulablePorToques, IComponentStartable, IHitSkin, IPenetrable
	{
		private bool m_IsHitSkinInit;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_boneTarget;

		[SerializeField]
		[ReadOnlyUI]
		private Skin m_visualSkin;

		public sealed override int updateEvent6Index
		{
			get
			{
				if (!updateTouchedBy)
				{
					return -1;
				}
				return 69;
			}
		}

		public Transform boneTarget => m_boneTarget;

		public Skin visualSkin => m_visualSkin;

		public override bool skinMeshIsHidden => true;

		public abstract Side side { get; }

		public abstract List<Collider> skinColliders { get; }

		public abstract HashSet<Collider> skinCollidersSet { get; }

		public abstract Rigidbody rigid { get; }

		Transform IBoneReferenceable.bone => boneTarget;

		public bool isHitSkinInit => m_IsHitSkinInit;

		public abstract EstimuledBy touchedBy { get; }

		protected virtual bool updateTouchedBy => true;

		public abstract BodyPartEnum? requiereBodyPartEnumCalculo { get; }

		public static HitSkinBasica ObtenerSkinDeCollider(Collider arg1)
		{
			if (arg1.TryGetComponent<ColliderDeEmulatedHitSkin>(out var component))
			{
				return component.owner;
			}
			Rigidbody attachedRigidbody = arg1.attachedRigidbody;
			if (attachedRigidbody != null && attachedRigidbody.TryGetComponent<HitSkinBasica>(out var component2))
			{
				return component2;
			}
			return null;
		}

		public abstract bool TryCalcularPartesImpactadasDeCollision(Vector3 collisionPunto, Vector3 collisionNormal, Collider ownCollider, out RaycastHit hit, IList<BodyPartEnum> result, bool debugDraw = false);

		public abstract bool TryCalcularPartesImpactadasDeCollision(Collision collision, Collider collider, out RaycastHit hit, IList<BodyPartEnum> result, Vector3? impactDirection = null, Vector3? impactPoint = null, bool debugDraw = false);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (m_IsHitSkinInit && base.isStared)
			{
				((IFemaleSkins)base.owner).ReIgnoreSkinSelfCollisions();
			}
		}

		public abstract bool IsTouchedBy(ICharacter character, List<EstimuloTactil> toques);

		protected void InitBasica(Transform boneTarget, Skin VisualSkin)
		{
			if (boneTarget == null)
			{
				throw new ArgumentNullException("boneTarget", "boneTarget null reference.");
			}
			m_IsHitSkinInit = true;
			m_boneTarget = boneTarget;
			m_visualSkin = VisualSkin;
			Initialize();
			FollowTargetBone();
			ManualStart();
		}

		public sealed override void OnUpdateEvent6()
		{
			if (touchedBy != null)
			{
				touchedBy.Update_();
			}
		}

		public void FollowTargetBone()
		{
			base.transform.position = m_boneTarget.position;
			base.transform.rotation = m_boneTarget.rotation;
		}

		public void IgnorarCollisiones(Collider other, bool ignore)
		{
			ExtendedMonoBehaviour.IgnorarCollisiones(other, skinColliders, ignore);
		}

		public abstract bool PointIsInside(Vector3 worldPoint);
	}
}
