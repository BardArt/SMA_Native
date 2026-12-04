using System;
using Assets.Base.Joints.Runtime.Chains;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.PhysicsAndBonesScripts.Nalgas.Abstracts
{
	[RequireComponent(typeof(SphereCollider))]
	[RequireComponent(typeof(SingleInvertedPointChain))]
	public abstract class NalgaApertura : CustomUpdatedMonobehaviourBase
	{
		[ReadOnlyUI]
		[SerializeField]
		private Transform m_bone;

		[ReadOnlyUI]
		[SerializeField]
		private SingleInvertedPointChain m_chain;

		[SerializeField]
		private float m_forwardOffset;

		[SerializeField]
		private float m_rightOffset;

		[ReadOnlyUI]
		[SerializeField]
		private SphereCollider m_sphereCollider;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_anusRoot;

		[ReadOnlyUI]
		[SerializeField]
		private BoneHijo m_kinematicBone;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_glutenScaler;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_glutenControl;

		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultColliderRadius;

		private Vector3 m_defaultAnusRootLocalPosition;

		[SerializeField]
		private ModificadorDeFloat m_xLocalPosition;

		[SerializeField]
		private ModificadorDeFloat m_yLocalPosition;

		[SerializeField]
		private ModificadorDeFloat m_zLocalPosition;

		public float cambioDeRadiusPositivo = 1f;

		public float cambioDeRadiusNegativo = 1f;

		[NonSerialized]
		private bool m_flagHasChanged;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.beforeDynamicColliders;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.afterDynamicColliders;

		public SphereCollider mainCollider => m_sphereCollider;

		public Transform bone => m_bone;

		public BoneHijo kinematicBone => m_kinematicBone;

		protected abstract Transform InitGetNalgaScaler(ICharacterRoot character);

		protected abstract Transform InitGetNalgaControl(ICharacterRoot character);

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_sphereCollider = GetComponent<SphereCollider>();
			if (m_sphereCollider == null)
			{
				throw new ArgumentNullException("m_sphereCollider", "m_sphereCollider null reference.");
			}
			m_defaultColliderRadius = m_sphereCollider.radius;
			m_bone = base.transform;
			base.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.holeExtras;
			Rigidbody rigidbody = m_bone.CreateChild(m_bone.name + "_Kinematic").gameObject.AddComponent<Rigidbody>();
			rigidbody.isKinematic = true;
			Transform transform = rigidbody.transform;
			transform.position = m_bone.position + (m_bone.forward * m_forwardOffset + m_bone.right * m_rightOffset);
			transform.parent = m_bone.parent;
			m_kinematicBone = transform.gameObject.AddComponent<BoneHijo>();
			m_kinematicBone.controlaPosicionLocal = true;
			m_xLocalPosition = m_kinematicBone.modificableDePosicionLocal.x.modificable.ObtenerModificadorNotNull(this);
			m_yLocalPosition = m_kinematicBone.modificableDePosicionLocal.y.modificable.ObtenerModificadorNotNull(this);
			m_zLocalPosition = m_kinematicBone.modificableDePosicionLocal.z.modificable.ObtenerModificadorNotNull(this);
			m_chain = GetComponent<SingleInvertedPointChain>();
			m_chain.SetManualStart();
			m_chain.SetInicializable();
			m_chain.Init(m_bone, transform);
			Character componentInParent = GetComponentInParent<Character>();
			m_anusRoot = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.AnusRoot, componentInParent.bodyAnimator);
			if (m_anusRoot == null)
			{
				throw new ArgumentNullException("anusRoot", "anusRoot null reference.");
			}
			if (m_anusRoot.parent != m_bone.parent)
			{
				throw new NotSupportedException("padres deben ser iguales");
			}
			m_defaultAnusRootLocalPosition = m_anusRoot.localPosition;
			m_anusRoot.hasChanged = false;
			m_glutenScaler = InitGetNalgaScaler(componentInParent);
			m_glutenControl = InitGetNalgaControl(componentInParent);
			m_chain.punto.usaScaleChangedBroadcaster = true;
			m_chain.punto.scaleChangedTargets.Add(new ScaleChangedBroadcaster.Target(m_glutenScaler, checkLocalScale: true));
			m_chain.punto.scaleChangedTargets.Add(new ScaleChangedBroadcaster.Target(m_glutenControl, checkLocalScale: false));
			m_chain.punto.volumeGetterDelegate = delegate
			{
				float num = m_glutenControl.lossyScale.Escala();
				return MathfExtension.InverseLerpUnclamped(0f, m_defaultColliderRadius * num, m_sphereCollider.radius * num);
			};
			m_chain.punto.beforeFixAction += Punto_beforeFixAction;
			m_chain.config.jointBodyAdmin.useSetDensity = true;
			m_chain.config.jointBodyAdmin.density = 50f;
			m_chain.ManualStart();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_xLocalPosition?.TryRemoverDeOwner();
			m_yLocalPosition?.TryRemoverDeOwner();
			m_zLocalPosition?.TryRemoverDeOwner();
			if (m_chain?.punto != null)
			{
				m_chain.punto.beforeFixAction -= Punto_beforeFixAction;
			}
		}

		private void Punto_beforeFixAction(RecalculableJointBase obj)
		{
			Vector3 localScale = m_glutenScaler.localScale;
			float num = new Vector3(localScale.x, localScale.y, localScale.z).Escala();
			if (num >= 1f)
			{
				m_sphereCollider.radius = Mathf.LerpUnclamped(m_defaultColliderRadius, m_defaultColliderRadius * num, cambioDeRadiusPositivo);
			}
			else
			{
				m_sphereCollider.radius = Mathf.LerpUnclamped(m_defaultColliderRadius, m_defaultColliderRadius * num, cambioDeRadiusNegativo);
			}
		}

		public override void OnUpdateEvent1()
		{
			if (m_anusRoot.hasChanged)
			{
				try
				{
					Vector3 vector = m_anusRoot.localPosition - m_defaultAnusRootLocalPosition;
					m_xLocalPosition.valor.valor = vector.x;
					m_yLocalPosition.valor.valor = vector.y;
					m_zLocalPosition.valor.valor = vector.z;
				}
				finally
				{
					m_flagHasChanged = true;
				}
			}
		}

		public override void OnUpdateEvent2()
		{
			if (m_flagHasChanged)
			{
				bool flagHasChanged = (m_anusRoot.hasChanged = false);
				m_flagHasChanged = flagHasChanged;
			}
		}
	}
}
