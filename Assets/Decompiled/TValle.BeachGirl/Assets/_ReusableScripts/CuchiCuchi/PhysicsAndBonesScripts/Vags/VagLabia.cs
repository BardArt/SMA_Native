using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Vags
{
	public sealed class VagLabia : CustomUpdatedMonobehaviourBase
	{
		public class MaximasAperturas
		{
			public float _000 = 0.035f;

			public float _001 = 0.04f;

			public float _002 = 0.045f;

			public float _003 = 0.05f;

			public float _004 = 0.045f;

			public float _005 = 0.04f;

			public float _006 = 0.035f;
		}

		[NonSerialized]
		public VagLabiaBonesMap map;

		public VagLabiaPointColliders.Configuracion colliderConfig = new VagLabiaPointColliders.Configuracion();

		public VagLipMiddleBackPointCreator.Configuracion backPointCreatorConfig = new VagLipMiddleBackPointCreator.Configuracion(1.2f, 1.2f);

		public VagLipPointToPointJoint.Configuraciones pointToPointJointConfig = new VagLipPointToPointJoint.Configuraciones();

		public VagLabiaPoint.VagLabiaPointConfiguracion vagLabiaPointConfiguracion = new VagLabiaPoint.VagLabiaPointConfiguracion();

		[NonSerialized]
		[Obsolete]
		public MaxMovementLimiter.Configuracion movementLimiterConfig = new MaxMovementLimiter.Configuracion(0.005f);

		private VagLabiaSide m_VagLabiaSideR;

		private VagLabiaSide m_VagLabiaSideL;

		private VagLipMiddleBackPointCreator m_VagLipMiddleBackPointCreator;

		public MaximasAperturas maximasAperturas = new MaximasAperturas();

		private float m_defaultStaticFricc;

		private float m_defaultDynamicFricc;

		private float? m_LastModFriccionGeneral;

		public ModificableDeFloat modificableDeFriccionGeneral = new ModificableDeFloat(1f);

		private PhysicsMaterial m_currentMaterial;

		private Transform m_vagRoot;

		private VagHole m_VagHole;

		private float m_worldScale = 1f;

		public override int updateEvent1Index => 0;

		public override GlobalUpdater.UpdateType? updateEvent3 => GlobalUpdater.UpdateType.beforePhyscisConstraints;

		public override GlobalUpdater.UpdateType? updateEvent6 => GlobalUpdater.UpdateType.beforeFixedUpdates3;

		public VagLabiaSide r => m_VagLabiaSideR;

		public VagLabiaSide l => m_VagLabiaSideL;

		public VagLabiaPoint backPoint
		{
			get
			{
				if (m_VagLipMiddleBackPointCreator == null)
				{
					return null;
				}
				return m_VagLipMiddleBackPointCreator.vagLabiaPoint;
			}
		}

		public float defaultStaticFriccion => m_defaultStaticFricc;

		public float defaultDynamicFriccion => m_defaultDynamicFricc;

		public PhysicsMaterial currentPhysicMaterial => m_currentMaterial;

		public Transform vagRoot => m_vagRoot;

		protected override void AwakeUnityEvent()
		{
			m_worldScale = base.transform.lossyScale.Escala();
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_VagHole = this.GetComponentEnRoot<VagHole>();
			map = Singleton<MapasDeHuesos>.instance.mapas.vagLabiaBonesMap;
			m_vagRoot = base.transform.FindDeepParent(map.vagRoot);
			if (colliderConfig.material == null)
			{
				colliderConfig.material = Singleton<ColecionDePhysicsMaterials>.instance.vagLabia;
			}
			m_currentMaterial = (colliderConfig.material = UnityEngine.Object.Instantiate(colliderConfig.material));
			m_defaultStaticFricc = m_currentMaterial.staticFriction;
			m_defaultDynamicFricc = m_currentMaterial.dynamicFriction;
			CreateMiddleBack();
			CrearSides();
			this.GetComponentNotNull<VagLabiaScalerAnusStateMover>();
		}

		public override void OnUpdateEvent1()
		{
			float num = modificableDeFriccionGeneral.ModificarValor(1f);
			if (!m_LastModFriccionGeneral.HasValue || !ExtendedMonoBehaviour.AlmostEqual(m_LastModFriccionGeneral.Value, num, 0.01f))
			{
				m_LastModFriccionGeneral = num;
				m_currentMaterial.dynamicFriction = m_defaultDynamicFricc * num;
				m_currentMaterial.staticFriction = m_defaultStaticFricc * num;
			}
		}

		public override void OnUpdateEvent6()
		{
			m_worldScale = base.transform.lossyScale.Escala();
			float maxAnchuraLimpiaLocal = GetMaxAnchuraLimpiaLocal();
			float penetrationAnchuraW = ((!m_VagHole.isPenetrated) ? 0f : Mathf.InverseLerp(0.001f, 0.006f, maxAnchuraLimpiaLocal));
			backPoint.vagLabiaPointColliders.UpdateCollider(penetrationAnchuraW, smooth: true);
		}

		public override void OnUpdateEvent3()
		{
			var root = transform;
			var left = m_VagLabiaSideL.puntos;
			var right = m_VagLabiaSideR.puntos;
			for (int i = 0; i < left.Count; i++)
			{
				left[i].LimitSurfaceDepth(root);
				right[i].LimitSurfaceDepth(root);
			}
		}

		public float GetMaxAnchuraLimpiaLocal()
		{
			return m_VagHole.estadoDePuntos.actualLocal.maxLimpiaLocalHole * m_VagHole.worldHoleScale / m_worldScale;
		}

		public VagLabiaSide GetSide(Side side)
		{
			return side switch
			{
				Side.L => m_VagLabiaSideL, 
				Side.R => m_VagLabiaSideR, 
				_ => throw new InvalidOperationException(), 
			};
		}

		[Obsolete]
		public void IgnoreSelfCollisions()
		{
		}

		private void CreateMiddleBack()
		{
			Transform transform = vagRoot.FindDeepChild(map.vagLabiaRoot).FindDeepChild(map.vagLabiaInBack);
			if (transform == null)
			{
				throw new ArgumentNullException("backT", "backT null reference.");
			}
			m_VagLipMiddleBackPointCreator = transform.GetComponentNotNull<VagLipMiddleBackPointCreator>();
			m_VagLipMiddleBackPointCreator.SetManualStart();
			m_VagLipMiddleBackPointCreator.vagLabia = this;
			m_VagLipMiddleBackPointCreator.vagLabiaPointConfiguracion = vagLabiaPointConfiguracion;
			m_VagLipMiddleBackPointCreator.configuracion = backPointCreatorConfig;
			m_VagLipMiddleBackPointCreator.colliderConfig = colliderConfig.Clone();
			m_VagLipMiddleBackPointCreator.colliderConfig.initialRadius *= backPointCreatorConfig.radiusModInitialMod;
			m_VagLipMiddleBackPointCreator.colliderConfig.penetratedRadius *= backPointCreatorConfig.radiusModPenMod;
			m_VagLipMiddleBackPointCreator.colliderConfig.initialOffset *= backPointCreatorConfig.initiaOffsetMod;
			m_VagLipMiddleBackPointCreator.colliderConfig.penetratedOffset *= backPointCreatorConfig.penOffsetMod;
			m_VagLipMiddleBackPointCreator.ManualStart();
		}

		private void CrearSides()
		{
			this.ClearComponents<VagLabiaSide>();
			m_VagLabiaSideR = base.gameObject.AddComponent<VagLabiaSide>();
			m_VagLabiaSideR.SetManualStart();
			m_VagLabiaSideR.colliderConfig = colliderConfig;
			m_VagLabiaSideR.side = Side.R;
			m_VagLabiaSideR.map = map;
			m_VagLabiaSideR.vagLabia = this;
			m_VagLabiaSideR.vagLabiaPointConfiguracion = vagLabiaPointConfiguracion;
			m_VagLabiaSideR.pointToPointJointConfig = pointToPointJointConfig;
			m_VagLabiaSideR.ManualStart();
			m_VagLabiaSideL = base.gameObject.AddComponent<VagLabiaSide>();
			m_VagLabiaSideL.SetManualStart();
			m_VagLabiaSideL.colliderConfig = colliderConfig;
			m_VagLabiaSideL.side = Side.L;
			m_VagLabiaSideL.map = map;
			m_VagLabiaSideL.vagLabia = this;
			m_VagLabiaSideL.vagLabiaPointConfiguracion = vagLabiaPointConfiguracion;
			m_VagLabiaSideL.pointToPointJointConfig = pointToPointJointConfig;
			m_VagLabiaSideL.ManualStart();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_currentMaterial != null)
			{
				UnityEngine.Object.DestroyImmediate(m_currentMaterial);
				m_currentMaterial = (colliderConfig.material = null);
			}
		}
	}
}
