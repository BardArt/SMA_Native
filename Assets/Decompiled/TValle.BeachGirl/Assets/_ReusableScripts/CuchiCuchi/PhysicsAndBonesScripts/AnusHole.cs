using System;
using System.Collections.Generic;
using Assets.Base.Joints;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.SoftBody;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public sealed class AnusHole : Circular8BoneChain, IFemaleHole, IHole, IPenetrable, IComponentStartable, IPhysicsHole, IAnusHole
	{
		[ReadOnlyUI]
		[SerializeField]
		private int m_layer;

		public bool activarCopiadores = true;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_entradaTransform;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_fondoTransform;

		[SerializeField]
		[ReadOnlyUI]
		private CircularChainPointStretcherJoint m_1030;

		[SerializeField]
		[ReadOnlyUI]
		private CircularChainPointStretcherJoint m_12;

		[SerializeField]
		[ReadOnlyUI]
		private CircularChainPointStretcherJoint m_130;

		[SerializeField]
		[ReadOnlyUI]
		private CircularChainPointStretcherJoint m_3;

		[SerializeField]
		[ReadOnlyUI]
		private CircularChainPointStretcherJoint m_430;

		[SerializeField]
		[ReadOnlyUI]
		private CircularChainPointStretcherJoint m_6;

		[SerializeField]
		[ReadOnlyUI]
		private CircularChainPointStretcherJoint m_730;

		[SerializeField]
		[ReadOnlyUI]
		private CircularChainPointStretcherJoint m_9;

		[Range(0.1f, 10f)]
		[SerializeField]
		private float m_suavidad = 1f;

		private float m_lastSuavidad = 1f;

		[Range(0.1f, 10f)]
		[SerializeField]
		private float m_suavidadVertical = 1f;

		private float m_lastSuavidadVertical = 1f;

		[Range(0.1f, 10f)]
		[SerializeField]
		private float m_suavidadHorizontal = 1f;

		private float m_lastSuavidadHorizontal = 1f;

		private float m_defaultStaticFricc;

		private float m_defaultDynamicFricc;

		private float? m_LastModFriccionGeneral;

		public ModificableDeFloat modificableDeFriccionGeneral = new ModificableDeFloat(1f);

		private PhysicsMaterial m_PhysicMaterialWalls;

		public HoleWallPointCollider.Configuracion colliderConfig = new HoleWallPointCollider.Configuracion();

		public CircularChainPointStretcherCreator.Configuracion creatorConfig = new CircularChainPointStretcherCreator.Configuracion();

		private AnusHoleMap m_BoneMap;

		private Transform m_Root;

		private Dictionary<CircularChainPointStretcherJoint, HoleWallPointCollider> m_CollidersDePntos = new Dictionary<CircularChainPointStretcherJoint, HoleWallPointCollider>();

		private List<CircularChainPointCopier> m_bonesCopiadores = new List<CircularChainPointCopier>();

		private Character m_owner;

		private IFemaleChar m_FemaleChar;

		[NonSerialized]
		private HoleVirtualHardPoint m_hardPointDeRectus = new HoleVirtualHardPoint();

		[NonSerialized]
		private HoleVirtualHardPoint m_hardPointDeIntestines = new HoleVirtualHardPoint();

		private IAnusInternals m_AnusInternals;

		public sealed override ICharacter owner => m_owner;

		public override int updateEvent3Index => 0;

		public Transform entradaTransform => m_entradaTransform;

		public override Transform fondoPhysics => m_fondoTransform;

		public override Transform centroDePuntos => entradaTransform;

		[Obsolete]
		public override FondoOfHole fondoOfHole => null;

		public override CircularChainPointStretcherJoint _1030 => m_1030;

		public override CircularChainPointStretcherJoint _12 => m_12;

		public override CircularChainPointStretcherJoint _130 => m_130;

		public override CircularChainPointStretcherJoint _3 => m_3;

		public override CircularChainPointStretcherJoint _430 => m_430;

		public override CircularChainPointStretcherJoint _6 => m_6;

		public override CircularChainPointStretcherJoint _730 => m_730;

		public override CircularChainPointStretcherJoint _9 => m_9;

		public float suavidad
		{
			get
			{
				return m_suavidad;
			}
			set
			{
				m_suavidad = value;
				OnSuavidadCambio();
			}
		}

		public float suavidadVertical
		{
			get
			{
				return m_suavidadVertical;
			}
			set
			{
				m_suavidadVertical = value;
				OnSuavidadVerticalCambio();
			}
		}

		public float suavidadHorizontal
		{
			get
			{
				return m_suavidadHorizontal;
			}
			set
			{
				m_suavidadHorizontal = value;
				OnSuavidadHorizontalCambio();
			}
		}

		protected override bool chainRigidbodyIsKinematic => true;

		protected override bool useScaleBroadcaster => true;

		public float defaultStaticFriccion => m_defaultStaticFricc;

		public float defaultDynamicFriccion => m_defaultDynamicFricc;

		public PhysicsMaterial currentPhysicMaterial => m_PhysicMaterialWalls;

		public IFemaleChar femaleChar => m_FemaleChar;

		public Character characterOwner => m_owner;

		IFemaleChar IFemaleHole.femaleChar => m_FemaleChar;

		public override IHoleInternals internals => m_AnusInternals;

		public void ObtenerHolesCollidersDelCharExcluyendo(List<Collider> result, IHole hole)
		{
			if (hole == null)
			{
				result.AddRange(m_FemaleChar.vagColliders);
				result.AddRange(m_FemaleChar.anusColliders);
				result.AddRange(m_FemaleChar.bocaColliders);
				return;
			}
			if (hole != m_FemaleChar.vagHole && m_FemaleChar.vagColliders != null)
			{
				result.AddRange(m_FemaleChar.vagColliders);
			}
			if (hole != m_FemaleChar.anusHole && m_FemaleChar.anusColliders != null)
			{
				result.AddRange(m_FemaleChar.anusColliders);
			}
			if (hole != m_FemaleChar.bocaHole && m_FemaleChar.bocaColliders != null)
			{
				result.AddRange(m_FemaleChar.bocaColliders);
			}
		}

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			penetrationJointConfig.zDriveDamperV2 *= 1.5f;
			polaridadLimiterConfig.toleranceMod = 0.2f;
			holeConfig.wallCollidersProfundidad = 0.015f;
		}

		protected override void AwakeUnityEvent()
		{
			m_AnusInternals = this.GetComponentEnRoot<IAnusInternals>();
			m_hardPointDeRectus.id = "RECTUS";
			m_hardPointDeRectus.SetProfundidadLocal(0.04f);
			m_hardPointDeRectus.SetRadiusLocal(0.015f);
			m_hardPointDeRectus.resistenciaMod = 1f;
			m_hardPointDeRectus.passResistenciaMod = 2f;
			m_hardPointDeRectus.maxDesgastePorSegundo = 0.04f;
			m_hardPointDeRectus.aiWeight = 0.2f;
			AddOrReplacePunto(m_hardPointDeRectus);
			m_hardPointDeIntestines.id = "INTESTINES";
			m_hardPointDeIntestines.SetProfundidadLocal(0.12f);
			m_hardPointDeIntestines.SetRadiusLocal(0.025f);
			m_hardPointDeIntestines.resistenciaMod = 1f;
			m_hardPointDeIntestines.passResistenciaMod = 4f;
			m_hardPointDeIntestines.maxDesgastePorSegundo = 0.02f;
			m_hardPointDeIntestines.aiWeight = 1f;
			AddOrReplacePunto(m_hardPointDeIntestines);
			m_layer = Singleton<ConfiguracionGeneral>.instance.layers.holeSegundario;
			m_BoneMap = Singleton<MapasDeHuesos>.instance.mapas.anusHoleMap;
			if (m_BoneMap == null)
			{
				throw new ArgumentNullException("m_BoneMap", "m_BoneMap null reference.");
			}
			m_entradaTransform = base.transform.Find(m_BoneMap.entrada);
			if (m_entradaTransform == null)
			{
				throw new ArgumentNullException("m_entradaTransform", "m_entradaTransform null reference.");
			}
			base.AwakeUnityEvent();
			m_Root = base.transform.FindDeepParent(m_BoneMap.root);
			if (m_Root == null)
			{
				throw new ArgumentNullException("m_Root", "m_Root null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			IgnorarCollisionesConSigoMismo();
		}

		protected override void StartUnityEvent()
		{
			m_owner = GetComponentInParent<Character>();
			m_FemaleChar = m_owner as IFemaleChar;
			if (m_FemaleChar == null)
			{
				throw new ArgumentNullException("m_FemaleChar", "m_FemaleChar null reference.");
			}
			base.transform.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = m_layer;
			});
			DefaultGenerarFondoTransform(ref m_fondoTransform);
			AsignarPuntos();
			base.StartUnityEvent();
			foreach (CircularChainPointCopier bonesCopiadore in m_bonesCopiadores)
			{
				bonesCopiadore.ManualStart();
			}
			HoleDeformationScaleAdmin componentNotNull = this.GetComponentNotNull<HoleDeformationScaleAdmin>();
			Transform targetToDef = m_Root.FindDeepChild(m_BoneMap.entradaDef);
			componentNotNull.Init(targetToDef);
			InitSuavidad();
			IgnorarCollisionesConSigoMismo();
			HolePBDController.TrySetupAnus(this);
		}

		protected sealed override bool CercaDeHardPointsExtra()
		{
			return false;
		}

		public override void OnUpdateEvent3()
		{
			float num = modificableDeFriccionGeneral.ModificarValor(1f);
			if (!m_LastModFriccionGeneral.HasValue || !ExtendedMonoBehaviour.AlmostEqual(m_LastModFriccionGeneral.Value, num, 0.01f))
			{
				m_LastModFriccionGeneral = num;
				m_PhysicMaterialWalls.dynamicFriction = m_defaultDynamicFricc * num;
				m_PhysicMaterialWalls.staticFriction = m_defaultStaticFricc * num;
			}
		}

		protected override void OnValidateUnityEvent()
		{
			base.OnValidateUnityEvent();
			if (m_lastSuavidad != m_suavidad)
			{
				m_lastSuavidad = m_suavidad;
				OnSuavidadCambio();
			}
			if (m_lastSuavidadVertical != m_suavidadVertical)
			{
				m_lastSuavidadVertical = m_suavidadVertical;
				OnSuavidadVerticalCambio();
			}
			if (m_lastSuavidadHorizontal != m_suavidadHorizontal)
			{
				m_lastSuavidadHorizontal = m_suavidadHorizontal;
				OnSuavidadHorizontalCambio();
			}
		}

		public void AsignarPuntos()
		{
			if (m_BoneMap == null)
			{
				throw new ArgumentNullException("m_BoneMap", "m_BoneMap null reference.");
			}
			try
			{
				if (colliderConfig.material == null)
				{
					colliderConfig.material = Singleton<ColecionDePhysicsMaterials>.instance.innerAnus;
				}
				m_PhysicMaterialWalls = UnityEngine.Object.Instantiate(colliderConfig.material);
				colliderConfig.material = m_PhysicMaterialWalls;
				m_defaultStaticFricc = m_PhysicMaterialWalls.staticFriction;
				m_defaultDynamicFricc = m_PhysicMaterialWalls.dynamicFriction;
				Transform some = base.transform.Find(m_BoneMap.inners._12);
				CircularChainPointCopier componentNotNull = some.GetComponentNotNull<CircularChainPointCopier>();
				CircularChainPointStretcherCreator componentNotNull2 = some.Copy().GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull2, base.transform.Find(m_BoneMap.outers._12), Punto._12, componentNotNull);
				m_12 = componentNotNull2.chainPointStretcherJoint;
				CreateRefAndInit(m_BoneMap.inners._1030, m_BoneMap.outers._1030, Punto._1030, ref m_1030);
				CreateRefAndInit(m_BoneMap.inners._130, m_BoneMap.outers._130, Punto._130, ref m_130);
				CreateRefAndInit(m_BoneMap.inners._3, m_BoneMap.outers._3, Punto._3, ref m_3);
				CreateRefAndInit(m_BoneMap.inners._430, m_BoneMap.outers._430, Punto._430, ref m_430);
				CreateRefAndInit(m_BoneMap.inners._6, m_BoneMap.outers._6, Punto._6, ref m_6);
				CreateRefAndInit(m_BoneMap.inners._730, m_BoneMap.outers._730, Punto._730, ref m_730);
				CreateRefAndInit(m_BoneMap.inners._9, m_BoneMap.outers._9, Punto._9, ref m_9);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, base.gameObject);
			}
		}

		private void CreateRefAndInit(string boneInnerName, string boneOutterName, Punto punto, ref CircularChainPointStretcherJoint reff)
		{
			Transform some = base.transform.Find(boneInnerName);
			CircularChainPointCopier componentNotNull = some.GetComponentNotNull<CircularChainPointCopier>();
			CircularChainPointStretcherCreator componentNotNull2 = some.Copy().GetComponentNotNull<CircularChainPointStretcherCreator>();
			InitCreadorDePunto(componentNotNull2, base.transform.Find(boneOutterName), punto, componentNotNull);
			reff = componentNotNull2.chainPointStretcherJoint;
		}

		protected override Vector3 GetEdgeOfColliderWorldPosition(CircularChainPointStretcherJoint chainPoint)
		{
			return m_CollidersDePntos[chainPoint].GetEdgeOfColliderWorldPosition();
		}

		protected override Vector3 GetColliderLocalOffset(CircularChainPointStretcherJoint chainPoint)
		{
			return m_CollidersDePntos[chainPoint].GetAddedLocalOffset();
		}

		protected sealed override void UpdateWallColliders()
		{
			bool num = isPenetrated;
			float a = (num ? 0.001f : 0.005f);
			float b = (num ? 0.01f : 0.02f);
			float penetrationAnchuraW = Mathf.InverseLerp(a, b, base.estadoDePuntos.actualLocal.maxLimpiaLocalHole);
			m_CollidersDePntos[m_1030].UpdateCollider(penetrationAnchuraW, smooth: true);
			m_CollidersDePntos[m_12].UpdateCollider(penetrationAnchuraW, smooth: true);
			m_CollidersDePntos[m_130].UpdateCollider(penetrationAnchuraW, smooth: true);
			m_CollidersDePntos[m_3].UpdateCollider(penetrationAnchuraW, smooth: true);
			m_CollidersDePntos[m_430].UpdateCollider(penetrationAnchuraW, smooth: true);
			m_CollidersDePntos[m_6].UpdateCollider(penetrationAnchuraW, smooth: true);
			m_CollidersDePntos[m_730].UpdateCollider(penetrationAnchuraW, smooth: true);
			m_CollidersDePntos[m_9].UpdateCollider(penetrationAnchuraW, smooth: true);
		}

		private void InitCreadorDePunto(CircularChainPointStretcherCreator creadorDePunto, Transform outter, Punto p, CircularChainPointCopier bone = null)
		{
			creadorDePunto.SetManualStart();
			creadorDePunto.configuracion = creatorConfig;
			creadorDePunto.configTipo = ChainPointStretcherJoint.ConfigTipo.anus;
			Rigidbody componentNotNull = creadorDePunto.GetComponentNotNull<Rigidbody>();
			componentNotNull.isKinematic = true;
			componentNotNull.useGravity = false;
			HoleWallPointCollider componentNotNull2 = creadorDePunto.GetComponentNotNull<HoleWallPointCollider>();
			componentNotNull2.SetManualStart();
			componentNotNull2.configuracion = colliderConfig;
			componentNotNull2.CrearColliders(this, Vector3.forward, (int)p);
			creadorDePunto.ManualStart();
			creadorDePunto.CrearPunto(outter);
			m_CollidersDePntos.Add(creadorDePunto.chainPointStretcherJoint, componentNotNull2);
			componentNotNull2.InitColliders();
			componentNotNull2.ManualStart();
			if (bone != null && activarCopiadores)
			{
				bone.Init(creadorDePunto.chainPointStretcherJoint);
				m_bonesCopiadores.Add(bone);
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_PhysicMaterialWalls != null)
			{
				UnityEngine.Object.DestroyImmediate(m_PhysicMaterialWalls);
			}
		}

		private void OnSuavidadCambio()
		{
			if (m_points == null)
			{
				return;
			}
			foreach (CircularChainPointStretcherJoint point in m_points)
			{
				if ((bool)point)
				{
					point.suavidad = m_suavidad;
				}
			}
		}

		private void OnSuavidadVerticalCambio()
		{
			if (m_points == null)
			{
				return;
			}
			foreach (CircularChainPointStretcherJoint point in m_points)
			{
				if ((bool)point)
				{
					point.suavidadVertical = m_suavidadVertical;
				}
			}
		}

		private void OnSuavidadHorizontalCambio()
		{
			if (m_points == null)
			{
				return;
			}
			foreach (CircularChainPointStretcherJoint point in m_points)
			{
				if ((bool)point)
				{
					point.suavidadHorizontal = m_suavidadHorizontal;
				}
			}
		}

		public void IgnorarCollisionesConSigoMismo()
		{
			List<Collider> list = new List<Collider>();
			if (m_points != null && m_points.Count > 0)
			{
				foreach (CircularChainPointStretcherJoint point in m_points)
				{
					list.AddRange(point.ObtenerCollidersDePunto());
				}
			}
			list.Colisionar(delegate(Collider a, Collider b)
			{
				Physics.IgnoreCollision(a, b);
			});
		}

		private void InitSuavidad()
		{
			m_lastSuavidad = m_suavidad;
			m_lastSuavidadVertical = m_suavidadVertical;
			m_lastSuavidadHorizontal = m_suavidadHorizontal;
			if (m_suavidad != 1f)
			{
				OnSuavidadCambio();
			}
			if (1f != m_suavidadVertical)
			{
				OnSuavidadVerticalCambio();
			}
			if (1f != m_suavidadHorizontal)
			{
				OnSuavidadHorizontalCambio();
			}
		}

		GameObject IHole.gameObject => base.gameObject;
	}
}
