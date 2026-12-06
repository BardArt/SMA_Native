using System;
using System.Collections.Generic;
using Assets.Base.Joints;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts
{
	[Obsolete("", true)]
	public abstract class GenericFemaleHole8 : Circular8BoneChain, IFemaleHole, IHole, IPenetrable, IComponentStartable, IPhysicsHole
	{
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

		public CircularChainPointStretcherCreator.Configuracion creatorConfig = new CircularChainPointStretcherCreator.Configuracion();

		public HoleWallPointCollider.Configuracion colliderConfig = new HoleWallPointCollider.Configuracion();

		private Transform m_Root;

		[ReadOnlyUI]
		[SerializeField]
		protected int m_layer;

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

		private float m_defaultStaticFricc;

		private float m_defaultDynamicFricc;

		private float? m_LastModFriccionGeneral;

		public ModificableDeFloat modificableDeFriccionGeneral = new ModificableDeFloat(1f);

		private PhysicsMaterial m_PhysicMaterialWalls;

		private Dictionary<CircularChainPointStretcherJoint, HoleWallPointCollider> m_CollidersDePntos = new Dictionary<CircularChainPointStretcherJoint, HoleWallPointCollider>();

		private Character m_owner;

		private IFemaleChar m_FemaleChar;

		public Transform root => m_Root;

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

		public float defaultStaticFriccion => m_defaultStaticFricc;

		public float defaultDynamicFriccion => m_defaultDynamicFricc;

		public PhysicsMaterial currentPhysicMaterial => m_PhysicMaterialWalls;

		protected override bool chainRigidbodyIsKinematic => false;

		public sealed override ICharacter owner => m_owner;

		public IFemaleChar femaleChar => m_FemaleChar;

		public Character characterOwner => m_owner;

		IFemaleChar IFemaleHole.femaleChar => m_FemaleChar;

		protected abstract PhysicsMaterial wallMaterial { get; }

		protected abstract string boneRootName { get; }

		protected abstract string boneEntradaName { get; }

		protected virtual string boneFondoName { get; }

		protected virtual string boneEntradaDefName { get; }

		protected abstract string _12Name { get; }

		protected abstract string _130Name { get; }

		protected abstract string _3Name { get; }

		protected abstract string _430Name { get; }

		protected abstract string _6Name { get; }

		protected abstract string _730Name { get; }

		protected abstract string _9Name { get; }

		protected abstract string _1030Name { get; }

		protected abstract ChainPointStretcherJoint.ConfigTipo wallJointsConfigTipo { get; }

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
			m_layer = Singleton<ConfiguracionGeneral>.instance.layers.holePrimario;
			m_entradaTransform = base.transform.FindDeepChild(boneEntradaName);
			if (m_entradaTransform == null)
			{
				throw new ArgumentNullException("m_entradaTransform", "m_entradaTransform null reference.");
			}
			creatorConfig.center = m_entradaTransform;
			base.AwakeUnityEvent();
			m_Root = base.transform.FindDeepParent(boneRootName);
			if (m_Root == null)
			{
				Debug.LogWarning("no se encontro vag root");
				m_Root = base.transform.parent;
			}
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
			m_fondoTransform = base.transform.FindDeepChild(boneFondoName, printDebug: false);
			DefaultGenerarFondoTransform(ref m_fondoTransform);
			AsignarPuntos();
			base.StartUnityEvent();
			if (!string.IsNullOrEmpty(boneEntradaDefName))
			{
				HoleDeformationScaleAdmin componentNotNull = this.GetComponentNotNull<HoleDeformationScaleAdmin>();
				Transform targetToDef = m_Root.FindDeepChild(boneEntradaDefName);
				componentNotNull.Init(targetToDef);
			}
			InitSuavidad();
			IgnorarCollisionesConSigoMismo();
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

		public void ActualizarAperturaDefault(float apertura)
		{
			throw new NotImplementedException();
		}

		public void AsignarPuntos()
		{
			try
			{
				m_PhysicMaterialWalls = UnityEngine.Object.Instantiate(wallMaterial);
				colliderConfig.material = m_PhysicMaterialWalls;
				m_defaultStaticFricc = m_PhysicMaterialWalls.staticFriction;
				m_defaultDynamicFricc = m_PhysicMaterialWalls.dynamicFriction;
				CircularChainPointStretcherCreator componentNotNull = base.transform.FindDeepChild(_12Name).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull, 0);
				m_12 = componentNotNull.chainPointStretcherJoint;
				CircularChainPointStretcherCreator componentNotNull2 = base.transform.FindDeepChild(_1030Name).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull2, 6);
				m_1030 = componentNotNull2.chainPointStretcherJoint;
				CircularChainPointStretcherCreator componentNotNull3 = base.transform.FindDeepChild(_130Name).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull3, 4);
				m_130 = componentNotNull3.chainPointStretcherJoint;
				CircularChainPointStretcherCreator componentNotNull4 = base.transform.FindDeepChild(_3Name).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull4, 2);
				m_3 = componentNotNull4.chainPointStretcherJoint;
				CircularChainPointStretcherCreator componentNotNull5 = base.transform.FindDeepChild(_430Name).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull5, 5);
				m_430 = componentNotNull5.chainPointStretcherJoint;
				CircularChainPointStretcherCreator componentNotNull6 = base.transform.FindDeepChild(_6Name).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull6, 1);
				m_6 = componentNotNull6.chainPointStretcherJoint;
				CircularChainPointStretcherCreator componentNotNull7 = base.transform.FindDeepChild(_730Name).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull7, 7);
				m_730 = componentNotNull7.chainPointStretcherJoint;
				CircularChainPointStretcherCreator componentNotNull8 = base.transform.FindDeepChild(_9Name).GetComponentNotNull<CircularChainPointStretcherCreator>();
				InitCreadorDePunto(componentNotNull8, 3);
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

		private void InitCreadorDePunto(CircularChainPointStretcherCreator creadorDePunto, int p)
		{
			creadorDePunto.SetManualStart();
			creadorDePunto.configuracion = creatorConfig.Copy();
			creadorDePunto.configTipo = wallJointsConfigTipo;
			Rigidbody componentNotNull = creadorDePunto.GetComponentNotNull<Rigidbody>();
			componentNotNull.isKinematic = true;
			componentNotNull.useGravity = false;
			HoleWallPointCollider componentNotNull2 = creadorDePunto.GetComponentNotNull<HoleWallPointCollider>();
			componentNotNull2.SetManualStart();
			componentNotNull2.configuracion = colliderConfig;
			CrearColliders(componentNotNull2, p);
			CrearPuntoCreandoStretchBase(creadorDePunto, base.transform, 0f, p);
			m_CollidersDePntos.Add(creadorDePunto.chainPointStretcherJoint, componentNotNull2);
			componentNotNull2.InitColliders();
			componentNotNull2.ManualStart();
			creadorDePunto.ManualStart();
		}

		protected virtual void CrearColliders(HoleWallPointCollider col, int puntoID)
		{
			if (!creatorConfig.overrideOutDirection)
			{
				col.CrearColliders(this, Vector3.forward, puntoID);
			}
			else
			{
				col.CrearColliders(this, puntoID, creatorConfig.overridingOutDirection.normalized);
			}
		}

		protected virtual void CrearPuntoCreandoStretchBase(CircularChainPointStretcherCreator creadorDePunto, Transform pointParent, float upOffset, int puntoID)
		{
			creadorDePunto.CrearPuntoCreandoStretchBase(base.transform, upOffset);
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

		GameObject IHole.gameObject => base.gameObject;
	}
}
