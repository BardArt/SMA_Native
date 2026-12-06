using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class NotBodyHitSkin : HitSkinBasica
	{
		private float m_defaultStaticFricc;

		private float m_defaultDynamicFricc;

		private PhysicsMaterial m_OwnPhysicMaterial;

		[SerializeField]
		[ReadOnlyUI]
		private Rigidbody m_rigid;

		public sealed override int updateEvent1Index
		{
			get
			{
				if (!autoFollowTarget)
				{
					return -1;
				}
				return 66;
			}
		}

		protected override bool updateTouchedBy => false;

		public override Side side => Side.none;

		public override BodyPartEnum? requiereBodyPartEnumCalculo => null;

		public override EstimuledBy touchedBy => null;

		public PhysicsMaterial ownPhysicMaterial => m_OwnPhysicMaterial;

		public override Rigidbody rigid => m_rigid;

		protected virtual bool isKinematic => true;

		protected virtual bool autoFollowTarget => true;

		public override bool IsTouchedBy(ICharacter character, List<EstimuloTactil> toques)
		{
			return false;
		}

		public override bool TryCalcularPartesImpactadasDeCollision(Collision collision, Collider collider, out RaycastHit hit, IList<BodyPartEnum> result, Vector3? impactDirection = null, Vector3? impactPoint = null, bool debugDraw = false)
		{
			if (!CalcularPuntoYNormal(collision, collider, out hit, impactDirection, impactPoint, debugDraw))
			{
				return false;
			}
			return true;
		}

		public sealed override bool TryCalcularPartesImpactadasDeCollision(Vector3 collisionPunto, Vector3 collisionNormal, Collider ownCollider, out RaycastHit hit, IList<BodyPartEnum> result, bool debugDraw = false)
		{
			if (!CalcularPuntoYNormal(collisionPunto, collisionNormal, ownCollider, out hit, debugDraw))
			{
				return false;
			}
			return true;
		}

		protected bool CalcularPuntoYNormal(Collision collision, Collider collider, out RaycastHit hit, Vector3? impactDirection = null, Vector3? impactPoint = null, bool debugDraw = false)
		{
			return collision.TryCastCollision(promediarContactos: true, castearDosDirecciones: true, out hit, collider, impactDirection, impactPoint, debugDraw);
		}

		protected bool CalcularPuntoYNormal(Vector3 collisionPunto, Vector3 collisionNormal, Collider ownCollider, out RaycastHit hit, bool debugDraw = false)
		{
			return ExtendedMonoBehaviour.TryGetHitFormCollider(ownCollider, collisionPunto, collisionNormal, castBothDirections: true, out hit, ownCollider.contactOffset, 1f, debugDraw);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_rigid = this.GetComponentNotNull<Rigidbody>();
			m_rigid.isKinematic = isKinematic;
		}

		public virtual void Init(PhysicsMaterial physicMaterial, Transform boneTarget, Skin VisualSkin)
		{
			m_OwnPhysicMaterial = UnityEngine.Object.Instantiate(physicMaterial);
			m_defaultStaticFricc = m_OwnPhysicMaterial.staticFriction;
			m_defaultDynamicFricc = m_OwnPhysicMaterial.dynamicFriction;
			InitBasica(boneTarget, VisualSkin);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (!base.isHitSkinInit)
			{
				Debug.LogWarning("Skin: " + GetType().Name + " no fue iniciada.", base.gameObject);
				throw new InvalidOperationException();
			}
			foreach (Collider skinCollider in skinColliders)
			{
				skinCollider.sharedMaterial = ownPhysicMaterial;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_OwnPhysicMaterial != null)
			{
				UnityEngine.Object.Destroy(m_OwnPhysicMaterial);
			}
		}

		public sealed override void OnUpdateEvent1()
		{
			if (autoFollowTarget)
			{
				FollowTargetBone();
			}
		}
	}
}
