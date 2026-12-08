using System;
using System.Collections.Generic;
using Assets.Base.Joints;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.SoftBody;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public sealed class VagHole : Circular8BoneChain, IFemaleHole, IHole, IPenetrable, IComponentStartable, IPhysicsHole, IVagHole
	{
		[ReadOnlyUI]
		[SerializeField]
		private int m_layer;

		private Transform m_vagRoot;

		private Transform m_clitBaseTransform;

		private Transform m_backLabiaPointIn;

		private VagHoleMap m_vagBoneMap;

		private ClitAndMiddleBoneMap m_clitAndMiddleBoneMap;

		private VagLabiaBonesMap m_vagLabiaBonesMap;

		public CircularChainPointStretcherCreator.Configuracion creatorConfig = new CircularChainPointStretcherCreator.Configuracion();

		public VagPointCollider.Configuracion colliderConfig = new VagPointCollider.Configuracion();

		public VagHoleJoint.Configuracion holeJointConfig = new VagHoleJoint.Configuracion();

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

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_entradaTransform;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_fondoTransform;

		[Obsolete]
		private FondoOfHole m_FondoOfHole;

		[SerializeField]
		[ReadOnlyUI]
		private VagHoleJoint m_VagHoleJoint;

		private float m_defaultStaticFricc;

		private float m_defaultDynamicFricc;

		private float? m_LastModFriccionGeneral;

		public ModificableDeFloat modificableDeFriccionGeneral = new ModificableDeFloat(1f);

		private PhysicsMaterial m_PhysicMaterialVagWalls;

		private Dictionary<CircularChainPointStretcherJoint, VagPointCollider> m_CollidersDePntos = new Dictionary<CircularChainPointStretcherJoint, VagPointCollider>();

		private Character m_owner;

		private IFemaleChar m_FemaleChar;

		[NonSerialized]
		private HoleVirtualHardPoint m_hardPointDeCervix = new HoleVirtualHardPoint();

		private IVagInternals m_VagInternals;

		public sealed override ICharacter owner => m_owner;

		public override int updateEvent3Index => 0;

		protected override bool useScaleBroadcaster => true;

		public VagHoleMap vagBoneMap => m_vagBoneMap;

		public ClitAndMiddleBoneMap clitAndMiddleBoneMap => m_clitAndMiddleBoneMap;

		public VagLabiaBonesMap vagLabiaBonesMap => m_vagLabiaBonesMap;

		public Transform vagRoot => m_vagRoot;

		public Transform clitBaseTransform => m_clitBaseTransform;

		public Transform backLabiaPointIn => m_backLabiaPointIn;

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

		public override CircularChainPointStretcherJoint _1030 => m_1030;

		public override CircularChainPointStretcherJoint _12 => m_12;

		public override CircularChainPointStretcherJoint _130 => m_130;

		public override CircularChainPointStretcherJoint _3 => m_3;

		public override CircularChainPointStretcherJoint _430 => m_430;

		public override CircularChainPointStretcherJoint _6 => m_6;

		public override CircularChainPointStretcherJoint _730 => m_730;

		public override CircularChainPointStretcherJoint _9 => m_9;

		public Transform entradaTransform => m_entradaTransform;

		public override Transform fondoPhysics => m_fondoTransform;

		public override Transform centroDePuntos => entradaTransform;

		[Obsolete]
		public override FondoOfHole fondoOfHole => m_FondoOfHole;

		public float defaultStaticFriccion => m_defaultStaticFricc;

		public float defaultDynamicFriccion => m_defaultDynamicFricc;

		public PhysicsMaterial currentPhysicMaterial => m_PhysicMaterialVagWalls;

		protected override bool chainRigidbodyIsKinematic => false;

		public IFemaleChar femaleChar => m_FemaleChar;

		public Character characterOwner => m_owner;

		IFemaleChar IFemaleHole.femaleChar => m_FemaleChar;

		public override IHoleInternals internals => m_VagInternals;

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

		protected override void AwakeUnityEvent()
		{
			m_VagInternals = this.GetComponentEnRoot<IVagInternals>();
			m_hardPointDeCervix.id = "CERVIX";
			m_hardPointDeCervix.SetProfundidadLocal(0.0975f);
			m_hardPointDeCervix.SetRadiusLocal(0.01666f);
			m_hardPointDeCervix.resistenciaMod = 1f;
			m_hardPointDeCervix.passResistenciaMod = 25f;
			m_hardPointDeCervix.maxDesgastePorSegundo = 0.01f;
			m_hardPointDeCervix.aiWeight = 1f;
			AddOrReplacePunto(m_hardPointDeCervix);
			m_layer = Singleton<ConfiguracionGeneral>.instance.layers.holePrimario;
			m_vagBoneMap = Singleton<MapasDeHuesos>.instance.mapas.vagHoleMap;
			m_vagLabiaBonesMap = Singleton<MapasDeHuesos>.instance.mapas.vagLabiaBonesMap;
			m_clitAndMiddleBoneMap = Singleton<MapasDeHuesos>.instance.mapas.clitAndMiddleBoneMap;
			if (m_vagBoneMap == null)
			{
				throw new ArgumentNullException("m_vagBoneMap", "m_vagBoneMap null reference.");
			}
			if (m_vagLabiaBonesMap == null)
			{
				throw new ArgumentNullException("m_vagLabiaBonesMap", "m_vagLabiaBonesMap null reference.");
			}
			if (m_clitAndMiddleBoneMap == null)
			{
				throw new ArgumentNullException("m_clitAndMiddleBoneMap", "m_clitAndMiddleBoneMap null reference.");
			}
			m_entradaTransform = base.transform.Find(m_vagBoneMap.entrada);
			if (m_entradaTransform == null)
			{
				throw new ArgumentNullException("m_entradaTransform", "m_entradaTransform null reference.");
			}
			creatorConfig.center = m_entradaTransform;
			base.AwakeUnityEvent();
			m_vagRoot = base.transform.FindDeepParent(m_vagBoneMap.vagRoot);
			if (m_vagRoot == null)
			{
				Debug.LogWarning("no se encontro vag root");
				m_vagRoot = base.transform.parent;
			}
		}

		protected override void StartUnityEvent()
		{
			m_owner = GetComponentInParent<Character>();
			m_FemaleChar = m_owner as IFemaleChar;
			if (m_FemaleChar == null)
			{
				Debug.LogWarning("m_FemaleChar null reference.", this);
			}
			base.transform.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = m_layer;
			});
			m_clitBaseTransform = m_vagRoot.FindDeepChild(m_clitAndMiddleBoneMap.clitBase01Root);
			if (m_clitBaseTransform == null)
			{
				throw new ArgumentNullException("clitBaseTransform", "clitBaseTransform null reference.");
			}
			m_backLabiaPointIn = m_vagRoot.FindDeepChild(m_vagLabiaBonesMap.vagLabiaInBack);
			if (m_backLabiaPointIn == null)
			{
				throw new ArgumentNullException("m_backLabiaPoint", "m_backLabiaPoint null reference.");
			}
			DefaultGenerarFondoTransform(ref m_fondoTransform);
			AsignarPuntos();
			base.StartUnityEvent();
			HoleDeformationScaleAdmin componentNotNull = this.GetComponentNotNull<HoleDeformationScaleAdmin>();
			Transform targetToDef = m_vagRoot.FindDeepChild(m_vagBoneMap.entradaDef);
			componentNotNull.Init(targetToDef);
			InitSuavidad();
			StartJointHole();
			IgnorarCollisionesConSigoMismo();
			HolePBDController.TrySetupVag(this);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			IgnorarCollisionesConSigoMismo();
		}

		public override void OnUpdateEvent3()
		{
			float num = modificableDeFriccionGeneral.ModificarValor(1f);
			if (!m_LastModFriccionGeneral.HasValue || !ExtendedMonoBehaviour.AlmostEqual(m_LastModFriccionGeneral.Value, num, 0.01f))
			{
				m_LastModFriccionGeneral = num;
				m_PhysicMaterialVagWalls.dynamicFriction = m_defaultDynamicFricc * num;
				m_PhysicMaterialVagWalls.staticFriction = m_defaultStaticFricc * num;
			}
		}

		private void StartJointHole()
		{
			m_VagHoleJoint = this.GetComponentNotNull<VagHoleJoint>();
			m_VagHoleJoint.configuracion = holeJointConfig;
		}

		protected sealed override bool CercaDeHardPointsExtra()
		{
			return false;
		}

		[Obsolete]
		private void AddFondoCollider()
		{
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

		public void ActualizarAperturaDefault(float apertura)
		{
			throw new NotImplementedException();
		}

		public void AsignarPuntos()
		{
			if (m_vagBoneMap == null)
			{
				throw new ArgumentNullException("m_vagBoneMap", "m_vagBoneMap null reference.");
			}
			try
			{
				if (colliderConfig.material == null)
				{
					colliderConfig.material = Singleton<ColecionDePhysicsMaterials>.instance.innerVag;
				}
				m_PhysicMaterialVagWalls = UnityEngine.Object.Instantiate(colliderConfig.material);
				colliderConfig.material = m_PhysicMaterialVagWalls;
				m_defaultStaticFricc = m_PhysicMaterialVagWalls.staticFriction;
				m_defaultDynamicFricc = m_PhysicMaterialVagWalls.dynamicFriction;
				CircularChainPointStretcherCreator componentNotNull = base.transform.Find(m_vagBoneMap._12).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull, Punto._12);
				m_12 = componentNotNull.chainPointStretcherJoint;
				CircularChainPointStretcherCreator componentNotNull2 = base.transform.Find(m_vagBoneMap._1030).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull2, Punto._1030);
				m_1030 = componentNotNull2.chainPointStretcherJoint;
				CircularChainPointStretcherCreator componentNotNull3 = base.transform.Find(m_vagBoneMap._130).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull3, Punto._130);
				m_130 = componentNotNull3.chainPointStretcherJoint;
				CircularChainPointStretcherCreator componentNotNull4 = base.transform.Find(m_vagBoneMap._3).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull4, Punto._3);
				m_3 = componentNotNull4.chainPointStretcherJoint;
				CircularChainPointStretcherCreator componentNotNull5 = base.transform.Find(m_vagBoneMap._430).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull5, Punto._430);
				m_430 = componentNotNull5.chainPointStretcherJoint;
				CircularChainPointStretcherCreator componentNotNull6 = base.transform.Find(m_vagBoneMap._6).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull6, Punto._6);
				m_6 = componentNotNull6.chainPointStretcherJoint;
				CircularChainPointStretcherCreator componentNotNull7 = base.transform.Find(m_vagBoneMap._730).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull7, Punto._730);
				m_730 = componentNotNull7.chainPointStretcherJoint;
				CircularChainPointStretcherCreator componentNotNull8 = base.transform.Find(m_vagBoneMap._9).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull8, Punto._9);
				m_9 = componentNotNull8.chainPointStretcherJoint;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, base.gameObject);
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

		protected override Vector3 GetEdgeOfColliderWorldPosition(CircularChainPointStretcherJoint chainPoint)
		{
			return m_CollidersDePntos[chainPoint].GetEdgeOfColliderWorldPosition();
		}

		protected override Vector3 GetColliderLocalOffset(CircularChainPointStretcherJoint chainPoint)
		{
			return m_CollidersDePntos[chainPoint].GetAddedLocalOffset();
		}

		protected override void UpdateWallColliders()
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

		private void InitCreadorDePunto(CircularChainPointStretcherCreator creadorDePunto, Punto p)
		{
			creadorDePunto.SetManualStart();
			creadorDePunto.configuracion = creatorConfig;
			creadorDePunto.configTipo = ChainPointStretcherJoint.ConfigTipo.vag;
			Rigidbody componentNotNull = creadorDePunto.GetComponentNotNull<Rigidbody>();
			componentNotNull.isKinematic = true;
			componentNotNull.useGravity = false;
			VagPointCollider componentNotNull2 = creadorDePunto.GetComponentNotNull<VagPointCollider>();
			componentNotNull2.SetManualStart();
			componentNotNull2.configuracion = colliderConfig;
			componentNotNull2.CrearColliders(this, p);
			if (p != Punto._6)
			{
				creadorDePunto.CrearPuntoCreandoStretchBase(base.transform, 0f);
				m_CollidersDePntos.Add(creadorDePunto.chainPointStretcherJoint, componentNotNull2);
			}
			switch (p)
			{
			case Punto._12:
				componentNotNull2.CrearColliderApertura(this);
				break;
			case Punto._6:
				creadorDePunto.CrearPuntoCreandoStretchBase(base.transform, -0.006f);
				m_CollidersDePntos.Add(creadorDePunto.chainPointStretcherJoint, componentNotNull2);
				break;
			case Punto._130:
			case Punto._1030:
			{
				VagPointCollider vagPointCollider = m_CollidersDePntos[_12];
				componentNotNull2.CrearColliderApertura(this);
				componentNotNull2.ActualizarAperturaDireccionPorDefecto(vagPointCollider.coliderSegundarioTransform.forward);
				break;
			}
			}
			componentNotNull2.InitColliders();
			componentNotNull2.ManualStart();
			creadorDePunto.ManualStart();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_PhysicMaterialVagWalls != null)
			{
				UnityEngine.Object.DestroyImmediate(m_PhysicMaterialVagWalls);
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

		GameObject IHole.gameObject => base.gameObject;
	}
}
