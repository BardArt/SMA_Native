using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class MaleHitSkin : MaleHitSkinBasica, IStepVelocitySaverEmulated, IStepVelocitySaver
	{
		private ModificableDeFloat m_modificableDeFriccionGeneral = new ModificableDeFloat(1f);

		private float m_defaultStaticFricc;

		private float m_defaultDynamicFricc;

		private float? m_LastModFriccionGeneral;

		private EmulatedStepVelocitySaver m_Saver;

		private Character m_myCharacter;

		[SerializeField]
		[ReadOnlyUI]
		private Rigidbody m_rigid;

		[SerializeField]
		[ReadOnlyUI]
		private ParteQuePuedeEstimular m_parte;

		[SerializeField]
		private bool m_autofollowTarget = true;

		private PhysicsMaterial m_OwnPhysicMaterial;

		public sealed override int updateEvent1Index => 66;

		public sealed override Rigidbody rigid => m_rigid;

		public IMassModifier massModifier => m_Saver.massModifier;

		public Vector3 velocidadEnDeltaTime => m_Saver.velocidadEnDeltaTime;

		[Obsolete("", true)]
		public Vector3 velocidadEnFixedDeltaTime => default(Vector3);

		public Vector3 metrosPorSegundo => m_Saver.metrosPorSegundo;

		public bool usaRigidBody => m_Saver.usaRigidBody;

		public Vector3 physicsMetrosPorSegundo => m_Saver.physicsMetrosPorSegundo;

		public bool autoFollowTarget
		{
			get
			{
				return m_autofollowTarget;
			}
			set
			{
				m_autofollowTarget = value;
			}
		}

		public float defaultStaticFriccion => m_defaultStaticFricc;

		public float defaultDynamicFriccion => m_defaultDynamicFricc;

		public ModificableDeFloat modificableDeFriccionGeneral => m_modificableDeFriccionGeneral;

		public PhysicsMaterial ownPhysicMaterial
		{
			get
			{
				if (m_OwnPhysicMaterial == null)
				{
					m_OwnPhysicMaterial = ObtenerClonePhysicMaterial();
					if (m_OwnPhysicMaterial == null)
					{
						throw new ArgumentNullException("m_OwnPhysicMaterial", "m_OwnPhysicMaterial null reference.");
					}
					m_defaultStaticFricc = m_OwnPhysicMaterial.staticFriction;
					m_defaultDynamicFricc = m_OwnPhysicMaterial.dynamicFriction;
				}
				return m_OwnPhysicMaterial;
			}
		}

		protected virtual bool? isKinematic => true;

		public sealed override ParteQuePuedeEstimular parteQuePuedeEstimular => m_parte;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_rigid = this.GetComponentNotNull<Rigidbody>();
			if (isKinematic.HasValue)
			{
				m_rigid.isKinematic = isKinematic.Value;
			}
		}

		public virtual void Init(ParteQuePuedeEstimular parte, Transform boneTarget, Skin VisualSkin)
		{
			m_parte = parte;
			m_Saver = rigid.transform.GetComponentNotNull<EmulatedStepVelocitySaver>();
			m_myCharacter = GetComponentInParent<Character>();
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

		public bool ContieneCollider(Collider collider)
		{
			return skinCollidersSet.Contains(collider);
		}

		protected virtual PhysicsMaterial ObtenerClonePhysicMaterial()
		{
			return UnityEngine.Object.Instantiate(Singleton<ColecionDePhysicsMaterials>.instance.skin);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_OwnPhysicMaterial != null)
			{
				UnityEngine.Object.DestroyImmediate(m_OwnPhysicMaterial);
			}
		}

		public void ObtenerCollider(List<Collider> result)
		{
			GetComponentsInChildren(result);
		}

		public override void OnUpdateEvent1()
		{
			float num = m_modificableDeFriccionGeneral.ModificarValor(1f);
			if (!m_LastModFriccionGeneral.HasValue || !ExtendedMonoBehaviour.AlmostEqual(m_LastModFriccionGeneral.Value, num, 0.01f))
			{
				m_LastModFriccionGeneral = num;
				m_OwnPhysicMaterial.dynamicFriction = m_defaultDynamicFricc * num;
				m_OwnPhysicMaterial.staticFriction = m_defaultStaticFricc * num;
			}
			if (m_autofollowTarget)
			{
				FollowTargetBone();
			}
		}

		string IStepVelocitySaver.name => base.name;

		bool IStepVelocitySaver.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

		Transform IStepVelocitySaver.transform => base.transform;
	}
}
