using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Assets.Base.Joints;
using Assets.PhysicsAndBonesScripts;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Holes;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[RequireComponent(typeof(Rigidbody))]
	public abstract class BoneStretchedChain : ChainStretched, IPhysicsHole, IHole, IPenetrable, IComponentStartable
	{
		protected class PointDistances
		{
			public float apertura;

			public float profundidad;
		}

		public enum PuntoSimple
		{
			_12,
			_6
		}

		[Serializable]
		public class HoleConfig
		{
			public bool hasVirtualProfundidad;

			public float fixedVirtualProfundidad = -1f;

			public Vector3 fondoLocalPosition = -Vector3.forward * 0.1f;

			public float wallCollidersProfundidad = 0.03f;

			[Obsolete("", true)]
			public float profundidad = 0.1f;

			[Obsolete("", true)]
			public Transform entrada;

			[Tooltip("direccion hacia afuera local de entrada")]
			public Vector3 outLocalDirection = Vector3.forward;

			public Vector3 upLocalDirection = Vector3.up;

			[Obsolete("controlado por internals", true)]
			public float maxProfundidadVirtual = 0.07f;

			public float maxAnchuraVirtual = 0.025f;

			public float maxMotionPerSecVirtual = 0.001f;

			public float castProfundidad => fondoLocalPosition.magnitude;
		}

		[Serializable]
		public class EstadoDePuntos
		{
			[Serializable]
			public class CentroDePuntos : Base
			{
				private Iniciales m_inis;

				[SerializeField]
				[ReadOnlyUI]
				protected Vector3 m_centroLocal;

				[SerializeField]
				[ReadOnlyUI]
				protected float m_movimientoLocal;

				public Vector3 centroLocal => m_centroLocal;

				public float movimientoLocal => m_movimientoLocal;

				public CentroDePuntos(BoneStretchedChain owner, Iniciales inis)
					: base(owner)
				{
					if (inis == null)
					{
						throw new ArgumentNullException("inis", "inis null reference.");
					}
					m_inis = inis;
				}

				public virtual void Actializar()
				{
					m_centroLocal = m_owner.ObtenerCentroDePuntosLocal();
					m_movimientoLocal = Vector3.Distance(m_inis.centroDePuntos, m_centroLocal);
					m_movimientoLocal = ConvertirDeLocalHoleToLocalInternals(m_movimientoLocal);
				}

				protected override void OnCopiarA(Base other)
				{
					((CentroDePuntos)other).m_centroLocal = m_centroLocal;
				}
			}

			[Serializable]
			public class Iniciales : Basicos
			{
				[SerializeField]
				[ReadOnlyUI]
				protected Vector3 m_centroDePuntos;

				public Vector3 centroDePuntos => m_centroDePuntos;

				public Iniciales(BoneStretchedChain owner)
					: base(owner)
				{
				}

				public void ActualizarApeturaInicial()
				{
					try
					{
						CircularChainPointStretcherJoint _ = m_owner._6;
						CircularChainPointStretcherJoint _2 = m_owner._12;
						ConfigurableJoint joint = _.joint;
						ConfigurableJoint joint2 = _2.joint;
						Transform transform = joint2.transform;
						Transform transform2 = joint.transform;
						Vector3 colliderLocalOffset = m_owner.GetColliderLocalOffset(m_owner._12);
						Vector3 colliderLocalOffset2 = m_owner.GetColliderLocalOffset(m_owner._6);
						if (transform.parent != transform2.parent)
						{
							throw new InvalidOperationException();
						}
						float num = Vector3.Distance(transform.localPosition + colliderLocalOffset, transform2.localPosition + colliderLocalOffset2);
						float num2 = _.jointDistancesAdmin.ScaleToOtherBody();
						float num3 = ((num2 != 0f) ? (joint.targetPosition.z / num2) : 0f);
						float num4 = _2.jointDistancesAdmin.ScaleToOtherBody();
						float num5 = ((num4 != 0f) ? (joint2.targetPosition.z / num4) : 0f);
						m_aperturaLocalHole = num - (num3 + num5);
						m_aperturaLocalHole = ((m_aperturaLocalHole < 0f) ? 0f : m_aperturaLocalHole);
						m_aperturaLocalInternals = ConvertirDeLocalHoleToLocalInternals(m_aperturaLocalHole);
						m_centroDePuntos = m_owner.ObtenerCentroDePuntosLocal();
					}
					catch (Exception)
					{
						throw;
					}
				}

				protected override void OnInit()
				{
					base.OnInit();
					ActualizarApeturaInicial();
				}

				protected override void OnCopiarA(Base other)
				{
					base.OnCopiarA(other);
					((Iniciales)other).m_centroDePuntos = m_centroDePuntos;
				}
			}

			[Serializable]
			public sealed class ActualLocal : RangeLocal
			{
				private Iniciales m_iniciales;

				[SerializeField]
				[ReadOnlyUI]
				private float m_maxLimpiaLocalHole;

				[SerializeField]
				[ReadOnlyUI]
				private float m_maxLimpiaLocalInternals;

				[SerializeField]
				[ReadOnlyUI]
				private float m_fromHolePenetratedDepth;

				[SerializeField]
				[ReadOnlyUI]
				private float m_fromInternalsPenetratedDepth;

				[SerializeField]
				[ReadOnlyUI]
				private float m_penisPenetratedDepthLocalHole;

				[SerializeField]
				[ReadOnlyUI]
				private float m_penisPenetratedDepthLocalInternals;

				public float maxLimpiaLocalHole => m_maxLimpiaLocalHole;

				public float maxLimpiaLocalInternals => m_maxLimpiaLocalInternals;

				public float penetratedDepthLocalHole => m_fromHolePenetratedDepth;

				public float penetratedDepthLocalInternals => m_fromInternalsPenetratedDepth;

				public float penisPenetratedDepthLocalHole => m_penisPenetratedDepthLocalHole;

				public float penisPenetratedDepthLocalInternals => m_penisPenetratedDepthLocalInternals;

				public float penetratedDepthModUnClamp
				{
					get
					{
						if (m_fromInternalsPenetratedDepth <= 0f)
						{
							return 0f;
						}
						float maxProfundidadPhysicsLocal = m_owner.maxProfundidadPhysicsLocal;
						return MathfExtension.InverseLerpUnclamped(0f, maxProfundidadPhysicsLocal, m_fromInternalsPenetratedDepth);
					}
				}

				public ActualLocal(BoneStretchedChain owner, GetterDeRangoLocalOrGlobal getter, Iniciales iniciales)
					: base(owner, getter)
				{
					if (iniciales == null)
					{
						throw new ArgumentNullException("iniciales", "iniciales null reference.");
					}
					m_iniciales = iniciales;
				}

				public sealed override void Actializar()
				{
					base.Actializar();
					m_maxLimpiaLocalInternals = base.maxLocalInternals - m_iniciales.aperturaLocalInternals;
					if (m_maxLimpiaLocalInternals < 0f)
					{
						m_maxLimpiaLocalInternals = 0f;
					}
					m_maxLimpiaLocalHole = base.maxLocalHole - m_iniciales.aperturaLocalHole;
					if (m_maxLimpiaLocalHole < 0f)
					{
						m_maxLimpiaLocalHole = 0f;
					}
					UpdateDeep();
				}

				private void UpdateDeep()
				{
					BoneStretchedChain owner = m_owner;
					Penetraciones penetraciones = owner.penetraciones;
					if (!penetraciones.isPenetratedByAny)
					{
						m_penisPenetratedDepthLocalHole = 0f;
						m_penisPenetratedDepthLocalInternals = 0f;
						m_fromHolePenetratedDepth = 0f;
						m_fromInternalsPenetratedDepth = 0f;
					}
					else
					{
						Penetrador penis = penetraciones.currentHits.primero.penis;
						Vector3 tipPhysicsWorldPosition = penis.penisLinearChain.tipPhysicsWorldPosition;
						m_fromHolePenetratedDepth = owner.entrada.InverseTransformPoint(tipPhysicsWorldPosition).magnitude;
						m_fromInternalsPenetratedDepth = ConvertirDeLocalHoleToLocalInternals(m_fromHolePenetratedDepth);
						m_penisPenetratedDepthLocalHole = penis.penetratingWorldLength / owner.worldHoleScale;
						m_penisPenetratedDepthLocalInternals = penis.penetratingWorldLength / owner.worldScaleReal;
					}
				}

				protected override void OnCopiarA(Base other)
				{
					base.OnCopiarA(other);
					ActualLocal obj = (ActualLocal)other;
					obj.m_maxLimpiaLocalHole = m_maxLimpiaLocalHole;
					obj.m_maxLimpiaLocalInternals = m_maxLimpiaLocalInternals;
					obj.m_fromHolePenetratedDepth = m_fromHolePenetratedDepth;
					obj.m_fromInternalsPenetratedDepth = m_fromInternalsPenetratedDepth;
					obj.m_penisPenetratedDepthLocalHole = m_penisPenetratedDepthLocalHole;
					obj.m_penisPenetratedDepthLocalInternals = m_penisPenetratedDepthLocalInternals;
				}
			}

			[Serializable]
			public class RangeLocal : RangeBase
			{
				public float minLocalHole => base.minValue;

				public float maxLocalHole => base.maxValue;

				public float minLocalInternals => ConvertirDeLocalHoleToLocalInternals(base.minValue);

				public float maxLocalInternals => ConvertirDeLocalHoleToLocalInternals(base.maxValue);

				public RangeLocal(BoneStretchedChain owner, GetterDeRangoLocalOrGlobal getter)
					: base(owner, getter)
				{
				}
			}

			[Serializable]
			public class RangeGlobal : RangeBase
			{
				public RangeGlobal(BoneStretchedChain owner, GetterDeRangoLocalOrGlobal getter)
					: base(owner, getter)
				{
				}
			}

			[Serializable]
			public abstract class RangeBase : Base
			{
				public delegate void GetterDeRangoLocalOrGlobal(out float max, out float min);

				protected GetterDeRangoLocalOrGlobal m_getter;

				[SerializeField]
				[ReadOnlyUI]
				private float m_min;

				[SerializeField]
				[ReadOnlyUI]
				private float m_max;

				public float minValue => m_min;

				public float maxValue => m_max;

				public RangeBase(BoneStretchedChain owner, GetterDeRangoLocalOrGlobal getter)
					: base(owner)
				{
					if (getter == null)
					{
						throw new ArgumentNullException("getter", "getter null reference.");
					}
					m_getter = getter;
				}

				public virtual void Actializar()
				{
					m_getter(out m_max, out m_min);
				}

				protected override void OnCopiarA(Base other)
				{
					RangeBase obj = (RangeBase)other;
					obj.m_min = m_min;
					obj.m_max = m_max;
				}
			}

			[Serializable]
			public class Basicos : Base
			{
				[SerializeField]
				[ReadOnlyUI]
				protected float m_aperturaLocalInternals;

				[SerializeField]
				[ReadOnlyUI]
				protected float m_aperturaLocalHole;

				public float aperturaLocalInternals => m_aperturaLocalInternals;

				public float aperturaLocalHole => m_aperturaLocalHole;

				public Basicos(BoneStretchedChain owner)
					: base(owner)
				{
				}

				protected override void OnCopiarA(Base other)
				{
					Basicos obj = (Basicos)other;
					obj.m_aperturaLocalInternals = m_aperturaLocalInternals;
					obj.m_aperturaLocalHole = m_aperturaLocalHole;
				}
			}

			[Serializable]
			public abstract class Base
			{
				protected BoneStretchedChain m_owner;

				public Base(BoneStretchedChain owner)
				{
					if (owner == null)
					{
						throw new ArgumentNullException("owner", "owner null reference.");
					}
					m_owner = owner;
					OnInit();
				}

				protected virtual void OnInit()
				{
				}

				public void CopiarA(Base other)
				{
					OnCopiarA(other);
				}

				protected abstract void OnCopiarA(Base other);

				protected float ConvertirDeLocalHoleToLocalInternals(float value)
				{
					value *= m_owner.m_worldHoleScale;
					value /= m_owner.m_worldInternalScale;
					return value;
				}
			}

			private BoneStretchedChain m_owner;

			[SerializeField]
			private Iniciales m_Iniciales;

			[SerializeField]
			private RangeGlobal m_GlobalActual;

			[SerializeField]
			private ActualLocal m_ActualLocal;

			[SerializeField]
			private CentroDePuntos m_centroDePuntos;

			public Iniciales iniciales => m_Iniciales;

			public RangeGlobal globalActual => m_GlobalActual;

			public ActualLocal actualLocal => m_ActualLocal;

			public CentroDePuntos centroDePuntos => m_centroDePuntos;

			public BoneStretchedChain owner => m_owner;

			public EstadoDePuntos(BoneStretchedChain owner)
			{
				if (owner == null)
				{
					throw new ArgumentNullException("owner", "owner null reference.");
				}
				m_owner = owner;
				m_Iniciales = new Iniciales(owner);
				m_GlobalActual = new RangeGlobal(owner, owner.ObtenerAperturaEntreColliderDePuntosUnidadesGlobales);
				m_ActualLocal = new ActualLocal(owner, owner.ObtenerAperturaEntreColliderDePuntos, m_Iniciales);
				m_centroDePuntos = new CentroDePuntos(owner, m_Iniciales);
			}

			public void CopiarA(EstadoDePuntos other)
			{
				if (other == null)
				{
					throw new ArgumentNullException("other", "other null reference.");
				}
				m_Iniciales.CopiarA(other.m_Iniciales);
				m_GlobalActual.CopiarA(other.m_GlobalActual);
				m_ActualLocal.CopiarA(other.m_ActualLocal);
				m_centroDePuntos.CopiarA(other.m_centroDePuntos);
			}
		}

		private Dictionary<string, HoleVirtualHardPoint> m_hardPoints = new Dictionary<string, HoleVirtualHardPoint>();

		[SerializeField]
		private List<HoleVirtualHardPoint> m_hardPointsList = new List<HoleVirtualHardPoint>();

		public bool isDebugPenetraciones;

		public bool canBePenetrated = true;

		public HoleConfig holeConfig = new HoleConfig();

		public PenetrationJointCreator.Configuracion penetrationJointConfig = new PenetrationJointCreator.Configuracion();

		public Penetraciones.Config penetracionesConfig = new Penetraciones.Config();

		public LimitarPolaridadDeAxis.Configuracion polaridadLimiterConfig = new LimitarPolaridadDeAxis.Configuracion(AxisPolarizado.yPositive);

		public LimitarPolaridadDeAxis.Configuracion polaridadLimiterConfig2 = new LimitarPolaridadDeAxis.Configuracion(AxisPolarizado.None);

		[SerializeField]
		private bool m_escondePenetradores;

		[SerializeField]
		[ReadOnlyUI]
		protected bool m_tieneInternals;

		[SerializeField]
		[ReadOnlyUI]
		private float m_worldHoleScale = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_worldInternalScale = 1f;

		[Obsolete("usar fondo real physcis", true)]
		private Transform m_fondoVirtual;

		[SerializeField]
		private EstadoDePuntos m_EstadoDePuntos;

		private Penetraciones m_penetraciones;

		private PenetrationJointCreator m_PenetrationJointCreator;

		private ScaleChangedBroadcaster m_ScaleChangedBroadcaster;

		private Rigidbody m_centroDePuntosRigid;

		private Rigidbody m_Rigidbody;

		protected ReadOnlyCollection<CircularChainPointStretcherJoint> m_points;

		protected HashSet<CircularChainPointStretcherJoint> m_pointsSet;

		protected Dictionary<CircularChainPointStretcherJoint, PointDistances> m_distancesDic = new Dictionary<CircularChainPointStretcherJoint, PointDistances>();

		private HolePointsDataCollector m_HolePointsDataCollector;

		public float maxProfundidadPhysicsLocal
		{
			get
			{
				if (!holeConfig.hasVirtualProfundidad)
				{
					return castProfundidad;
				}
				return holeConfig.fixedVirtualProfundidad;
			}
		}

		public bool maximaProfundidadPhysicsAlcanzada => m_EstadoDePuntos.actualLocal.penetratedDepthLocalInternals >= maxProfundidadPhysicsLocal;

		public float profundidadPhysicsUnClampWeigth => m_EstadoDePuntos.actualLocal.penetratedDepthModUnClamp;

		public float defaultAnchuraPhysicsLocal => m_EstadoDePuntos.iniciales.aperturaLocalInternals;

		[Obsolete("controlado por internals", true)]
		public float maxProfundidadVirtualLocal => holeConfig.maxProfundidadVirtual;

		[Obsolete("controlado por internals", true)]
		public bool maximaProfundidadVirtualAlcanzada => m_EstadoDePuntos.actualLocal.penetratedDepthLocalInternals >= maxProfundidadVirtualLocal;

		[Obsolete("controlado por internals", true)]
		public float profundidadVirtualUnClampWeigth => Mathf.Clamp(MathfExtension.InverseLerpUnclamped(0f, maxProfundidadVirtualLocal, m_EstadoDePuntos.actualLocal.penetratedDepthLocalInternals), 0f, float.MaxValue);

		public float maxAnchuraVirtualLocal => holeConfig.maxAnchuraVirtual;

		public bool maximaAnchuraVirtualAlcanzada => m_EstadoDePuntos.actualLocal.maxLocalInternals >= maxAnchuraVirtualLocal;

		public float anchuraVirtualUnClampWeigth => Mathf.Clamp(MathfExtension.InverseLerpUnclamped(0f, maxAnchuraVirtualLocal, m_EstadoDePuntos.actualLocal.maxLocalInternals), 0f, float.MaxValue);

		public float maxMotionPerSecVirtualLocal => holeConfig.maxMotionPerSecVirtual;

		public bool maxMotionPerSecVirtualAlcanzada => m_HolePointsDataCollector.stepData.localHoleDeepVelocity >= maxMotionPerSecVirtualLocal;

		public float motionVirtualUnClampWeigth => Mathf.Clamp(MathfExtension.InverseLerpUnclamped(0f, maxMotionPerSecVirtualLocal, m_HolePointsDataCollector.stepData.localHoleDeepVelocity), 0f, float.MaxValue);

		public IReadOnlyDictionary<string, HoleVirtualHardPoint> hardPoints => m_hardPoints;

		public IReadOnlyList<HoleVirtualHardPoint> hardPointsList => m_hardPointsList;

		public bool escondePenetradores => m_escondePenetradores;

		public float anchuraHoleLocalActual => m_EstadoDePuntos.actualLocal.maxLocalHole;

		public float profundidadHoleLocalActual => m_EstadoDePuntos.actualLocal.penetratedDepthLocalHole;

		public float anchuraInternalsLocalActual => m_EstadoDePuntos.actualLocal.maxLocalInternals;

		public float profundidadInternalsLocalActual => m_EstadoDePuntos.actualLocal.penetratedDepthLocalInternals;

		IReadOnlyList<IPhysicsHolePoint> IPhysicsHole.points => m_points;

		public PenetrationJointCreator penetrationJointCreator => m_PenetrationJointCreator;

		public Penetraciones penetraciones => m_penetraciones;

		public virtual bool isPenetrated => m_penetraciones.isPenetratedByAny;

		public float castProfundidad => holeConfig.castProfundidad;

		public float wallCollidersProfundidad => holeConfig.wallCollidersProfundidad;

		public Transform entrada => centroDePuntos;

		public Vector3 worldOutHole => centroDePuntos.position - fondoPhysics.position;

		public Vector3 worldOutHoleDirection
		{
			get
			{
				try
				{
					return (centroDePuntos.position - fondoPhysics.position).normalized;
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		public Vector3 worldUpHoleDirection => centroDePuntos.TransformDirection(holeConfig.upLocalDirection).normalized;

		public EstadoDePuntos estadoDePuntos => m_EstadoDePuntos;

		public ScaleChangedBroadcaster scaleChangedBroadcaster => m_ScaleChangedBroadcaster;

		public Rigidbody centroDePuntosRigid => m_centroDePuntosRigid;

		public Rigidbody chainRigidbody => m_Rigidbody;

		public IReadOnlyCollection<CircularChainPointStretcherJoint> points => m_points;

		public object checkeadorDeProximidad
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		protected abstract bool useScaleBroadcaster { get; }

		public abstract Transform centroDePuntos { get; }

		public abstract Transform fondoPhysics { get; }

		public abstract IHoleInternals internals { get; }

		public bool tieneInternals => m_tieneInternals;

		protected abstract bool chainRigidbodyIsKinematic { get; }

		public virtual bool usarLimitadorDePolaridad => true;

		public abstract CircularChainPointStretcherJoint _12 { get; }

		public abstract CircularChainPointStretcherJoint _6 { get; }

		[Obsolete("dividido en dos, visual(hole) y real(internals)", true)]
		public float worldScale => m_worldHoleScale;

		public float worldHoleScale => m_worldHoleScale;

		public float worldScaleReal => m_worldInternalScale;

		[Obsolete("era virtual, ahora se usa uno real: fondoPhysics")]
		public Transform fondo => fondoPhysics;

		public abstract ICharacter owner { get; }

		public event Action<BoneStretchedChain> beforeStartPoints;

		public void AddOrReplacePunto(HoleVirtualHardPoint data)
		{
			if (base.isStared)
			{
				throw new NotSupportedException();
			}
			if (m_hardPoints.ContainsKey(data.id))
			{
				m_hardPoints[data.id] = data;
				m_hardPointsList = m_hardPoints.Values.ToList();
			}
			else
			{
				m_hardPoints.Add(data.id, data);
				m_hardPointsList.Add(data);
			}
		}

		public float HardPointCurrentWeigth(int index)
		{
			HoleVirtualHardPoint holeVirtualHardPoint = m_hardPointsList[index];
			if (holeVirtualHardPoint.resistenciaMod <= 0f)
			{
				return 0f;
			}
			return holeVirtualHardPoint.ToCenterWeightResistanciaInfluenced(m_EstadoDePuntos.actualLocal.penetratedDepthLocalInternals);
		}

		public bool CercaDeHardPoints()
		{
			float num = profundidadPhysicsUnClampWeigth;
			if (num > 0.9f && num < 1.1f)
			{
				return true;
			}
			for (int i = 0; i < m_hardPointsList.Count; i++)
			{
				if (HardPointCurrentWeigth(i) > 0f)
				{
					return true;
				}
			}
			return CercaDeHardPointsExtra();
		}

		protected abstract bool CercaDeHardPointsExtra();

		protected override void AwakeUnityEvent()
		{
			m_worldInternalScale = (m_worldHoleScale = 1f);
			holeConfig.upLocalDirection = holeConfig.upLocalDirection.normalized;
			m_Rigidbody = GetComponent<Rigidbody>();
			base.AwakeUnityEvent();
			m_centroDePuntosRigid = centroDePuntos.GetComponentNotNull<Rigidbody>();
			m_centroDePuntosRigid.isKinematic = true;
			m_PenetrationJointCreator = this.GetComponentNotNull<PenetrationJointCreator>();
			m_HolePointsDataCollector = this.GetComponentNotNull<HolePointsDataCollector>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			LoadPhysics();
			StartPoints();
			m_EstadoDePuntos = new EstadoDePuntos(this);
			if (useScaleBroadcaster)
			{
				LoadBroadcasters();
			}
			AddPenetration();
			m_worldHoleScale = entrada.lossyScale.Escala();
			m_tieneInternals = internals != null;
			m_worldInternalScale = (m_tieneInternals ? internals.root.lossyScale.Escala() : m_worldHoleScale);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		private void LoadPhysics()
		{
			m_Rigidbody.centerOfMass = Vector3.zero;
			m_Rigidbody.useGravity = false;
			m_Rigidbody.isKinematic = chainRigidbodyIsKinematic;
		}

		protected void StartPoints()
		{
			try
			{
				m_pointsSet = new HashSet<CircularChainPointStretcherJoint>();
				LoadPointsToSet(m_pointsSet);
				CircularChainPointStretcherJoint[] array = m_pointsSet.ToArray();
				m_points = new ReadOnlyCollection<CircularChainPointStretcherJoint>(array);
				CircularChainPointStretcherJoint[] array2 = array;
				foreach (CircularChainPointStretcherJoint circularChainPointStretcherJoint in array2)
				{
					circularChainPointStretcherJoint.SetManualStart();
					circularChainPointStretcherJoint.parentChain = this;
					if (usarLimitadorDePolaridad && polaridadLimiterConfig.axisPolarizado != AxisPolarizado.None)
					{
						circularChainPointStretcherJoint.gameObject.AddComponent<LimitarPolaridadDeAxis>().configuracion = polaridadLimiterConfig;
					}
					if (usarLimitadorDePolaridad && polaridadLimiterConfig2.axisPolarizado != AxisPolarizado.None)
					{
						circularChainPointStretcherJoint.gameObject.AddComponent<LimitarPolaridadDeAxis>().configuracion = polaridadLimiterConfig2;
					}
				}
				OnBeforeStartPoints();
				array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].ManualStart();
				}
				foreach (CircularChainPointStretcherJoint item in m_pointsSet)
				{
					m_distancesDic.Add(item, new PointDistances());
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		protected virtual void LoadPointsToSet(HashSet<CircularChainPointStretcherJoint> target)
		{
			target.Add(_12);
			target.Add(_6);
		}

		protected virtual void OnBeforeStartPoints()
		{
			this.beforeStartPoints?.Invoke(this);
		}

		private void LoadBroadcasters()
		{
			m_ScaleChangedBroadcaster = this.GetComponentNotNull<ScaleChangedBroadcaster>();
			m_ScaleChangedBroadcaster.AddTarget(base.transform);
			m_ScaleChangedBroadcaster.updateEvent = GlobalUpdater.UpdateType.fixedUpdate1;
			m_ScaleChangedBroadcaster.ScaleChanged += ScaleChanged;
		}

		protected virtual void ScaleChanged(object target)
		{
			foreach (CircularChainPointStretcherJoint point in m_points)
			{
				point.RestaurarPosicion();
				point.EliminarFuerzas();
			}
			m_EstadoDePuntos.iniciales.ActualizarApeturaInicial();
			m_worldHoleScale = centroDePuntos.lossyScale.Escala();
		}

		private void AddPenetration()
		{
			CalculadorDePenetracion componentNotNull = this.GetComponentNotNull<CalculadorDePenetracion>();
			CalculadorDePenetracion.RayTransformConfig rayTransformConfig = new CalculadorDePenetracion.RayTransformConfig();
			rayTransformConfig.entrada = centroDePuntos;
			rayTransformConfig.fondo = fondoPhysics;
			componentNotNull.rayTransformConfig = rayTransformConfig;
			CalculadorDePenetracion.RayConfig rayConfig = new CalculadorDePenetracion.RayConfig();
			rayConfig.layerMaskHelper = Singleton<ConfiguracionGeneral>.instance.layers.penes.ToLayerMask();
			rayConfig.layerMaskPenesInHole = Singleton<ConfiguracionGeneral>.instance.layers.layerDeteccionDePenes;
			rayConfig.ancho = m_EstadoDePuntos.iniciales.aperturaLocalInternals;
			componentNotNull.rayConfig = rayConfig;
			m_penetraciones = new Penetraciones(penetracionesConfig, this, componentNotNull, () => m_EstadoDePuntos.globalActual.minValue);
			m_penetraciones.isDebug = (m_PenetrationJointCreator.debug = isDebugPenetraciones);
			m_PenetrationJointCreator.configuracion = penetrationJointConfig;
			m_PenetrationJointCreator.Init(m_penetraciones);
			m_penetraciones.tryingPenetration += M_penetraciones_tryingPenetration;
		}

		private void M_penetraciones_tryingPenetration(Penetraciones.TryPenetrationArgs args, PenisPart parte, PenisPartHit hit, Penetraciones penetracionesChecker)
		{
			if (!canBePenetrated)
			{
				args.DenyPenetration();
			}
		}

		protected abstract void UpdateWallColliders();

		public sealed override void OnUpdateEvent6()
		{
			UpdateWallColliders();
		}

		public sealed override void OnUpdateEvent1()
		{
			m_worldInternalScale = (m_tieneInternals ? internals.worldScale : m_worldHoleScale);
			m_penetraciones.UpdatePenetrationState();
			m_EstadoDePuntos.globalActual.Actializar();
			m_EstadoDePuntos.actualLocal.Actializar();
			m_EstadoDePuntos.centroDePuntos.Actializar();
			UpdateFondoTransform();
		}

		public sealed override void OnUpdateEvent2()
		{
			if (isPenetrated)
			{
				FixDriversPorAperturaYProfundidad();
			}
		}

		public void FixDriversPorAperturaYProfundidad()
		{
			CircularChainPointStretcherJoint circularChainPointStretcherJoint = null;
			float num = 0f;
			CircularChainPointStretcherJoint circularChainPointStretcherJoint2 = null;
			float num2 = 0f;
			foreach (CircularChainPointStretcherJoint item in m_pointsSet)
			{
				ObtenerAperturaYProfundidad(item, out var apertura, out var profundidad);
				profundidad = Mathf.Abs(profundidad);
				if (circularChainPointStretcherJoint == null || apertura < num)
				{
					num = apertura;
					circularChainPointStretcherJoint = item;
				}
				if (circularChainPointStretcherJoint2 == null || apertura > num2)
				{
					num2 = apertura;
					circularChainPointStretcherJoint2 = item;
				}
				PointDistances pointDistances = m_distancesDic[item];
				pointDistances.apertura = apertura;
				pointDistances.profundidad = profundidad;
			}
			foreach (CircularChainPointStretcherJoint item2 in m_pointsSet)
			{
				PointDistances pointDistances2 = m_distancesDic[item2];
				if (item2.isStared)
				{
					item2.UpdateDrives(pointDistances2.apertura, pointDistances2.profundidad, num);
				}
			}
		}

		public void GetWallColliders(List<Collider> result)
		{
			for (int i = 0; i < m_points.Count; i++)
			{
				CircularChainPointStretcherJoint circularChainPointStretcherJoint = m_points[i];
				result.AddRange(circularChainPointStretcherJoint.ObtenerCollidersDePunto());
			}
		}

		public void ExpulsarPenes()
		{
			if (isPenetrated)
			{
				penetraciones.flagedToCleanPenetrations = true;
			}
		}

		protected abstract Vector3 GetEdgeOfColliderWorldPosition(CircularChainPointStretcherJoint chainPoint);

		protected abstract Vector3 GetColliderLocalOffset(CircularChainPointStretcherJoint chainPoint);

		public virtual void ObtenerAperturaEntreColliderDePuntosUnidadesGlobales(out float max, out float min)
		{
			Vector3 edgeOfColliderWorldPosition = GetEdgeOfColliderWorldPosition(_12);
			Vector3 edgeOfColliderWorldPosition2 = GetEdgeOfColliderWorldPosition(_6);
			Vector3 planeNormal = worldOutHoleDirection;
			Vector3 position = centroDePuntos.position;
			edgeOfColliderWorldPosition = Math3d.ProjectPointOnPlane(planeNormal, position, edgeOfColliderWorldPosition);
			edgeOfColliderWorldPosition2 = Math3d.ProjectPointOnPlane(planeNormal, position, edgeOfColliderWorldPosition2);
			min = (max = Vector3.Distance(edgeOfColliderWorldPosition, edgeOfColliderWorldPosition2));
		}

		public virtual void ObtenerAperturaEntreColliderDePuntos(out float max, out float min)
		{
			Transform obj = centroDePuntos;
			Vector3 point = obj.InverseTransformPoint(GetEdgeOfColliderWorldPosition(_12));
			Vector3 point2 = obj.InverseTransformPoint(GetEdgeOfColliderWorldPosition(_6));
			Vector3 planeNormal = obj.InverseTransformDirection(worldOutHoleDirection);
			Vector3 zero = Vector3.zero;
			point = Math3d.ProjectPointOnPlane(planeNormal, zero, point);
			point2 = Math3d.ProjectPointOnPlane(planeNormal, zero, point2);
			min = (max = Vector3.Distance(point, point2));
		}

		public virtual Vector3 ObtenerCentroDePuntosLocal()
		{
			if (_12.transform.parent != centroDePuntos.parent || _12.otherBody.transform.parent != centroDePuntos.parent)
			{
				throw new NotSupportedException("este algoritmo se desarrollo teniendo en cuenta q los puntos tendrian el mismo padre, para amentar el rendimiento");
			}
			Vector3 localPosition = _12.otherBody.transform.localPosition;
			Vector3 localPosition2 = _6.otherBody.transform.localPosition;
			return (localPosition + localPosition2) / 2f;
		}

		public float ObtenerProfundidad(PuntoSimple punto)
		{
			CircularChainPointStretcherJoint circularChainPointStretcherJoint = ObtenerPunto(punto);
			return centroDePuntos.InverseTransformPoint(circularChainPointStretcherJoint.otherBody.transform.position).z;
		}

		public Vector3 ObtenerCentroDePuntosGlobal()
		{
			Vector3 position = ObtenerCentroDePuntosLocal();
			return centroDePuntos.parent.TransformPoint(position);
		}

		protected void ObtenerAperturaYProfundidad(CircularChainPointStretcherJoint point, out float apertura, out float profundidad)
		{
			Vector3 vector = centroDePuntos.InverseTransformPoint(point.otherBody.transform.position);
			profundidad = vector.z;
			vector.z = 0f;
			apertura = vector.magnitude;
		}

		public CircularChainPointStretcherJoint ObtenerPunto(PuntoSimple point)
		{
			return point switch
			{
				PuntoSimple._12 => _12, 
				PuntoSimple._6 => _6, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		public PuntoSimple ObtenerPuntoSimpleEnum(CircularChainPointStretcherJoint point)
		{
			if (_12 == point)
			{
				return PuntoSimple._12;
			}
			if (_6 == point)
			{
				return PuntoSimple._6;
			}
			throw new InvalidOperationException();
		}

		public float ObtenerApertura(int punto)
		{
			CircularChainPointStretcherJoint circularChainPointStretcherJoint = ObtenerPunto(punto);
			Vector3 vector = centroDePuntos.InverseTransformPoint(circularChainPointStretcherJoint.otherBody.transform.position);
			vector.z = 0f;
			return vector.magnitude;
		}

		public float ObtenerProfundidad(int punto)
		{
			CircularChainPointStretcherJoint circularChainPointStretcherJoint = ObtenerPunto(punto);
			return centroDePuntos.InverseTransformPoint(circularChainPointStretcherJoint.otherBody.transform.position).z;
		}

		public void ObtenerAperturaYProfundidad(int punto, out float apertura, out float profundidad)
		{
			CircularChainPointStretcherJoint point = ObtenerPunto(punto);
			ObtenerAperturaYProfundidad(point, out apertura, out profundidad);
		}

		public virtual int ObtenerPunto(CircularChainPointStretcherJoint point)
		{
			if (_12 == point)
			{
				return 0;
			}
			if (_6 == point)
			{
				return 1;
			}
			throw new ArgumentOutOfRangeException();
		}

		public virtual CircularChainPointStretcherJoint ObtenerPunto(int point)
		{
			return point switch
			{
				0 => _12, 
				1 => _6, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		public bool IsPenetratedBy(Collider other)
		{
			PenetradorHits currentHits = m_penetraciones.currentHits;
			if (currentHits.ContainsCollider(other))
			{
				return true;
			}
			return currentHits.primero.penisPart.ChainContiene(other);
		}

		public IPene PenetradoPor()
		{
			Penetrador penetrador = m_penetraciones.currentHits?.primero?.penis;
			if (penetrador == null)
			{
				return null;
			}
			return penetrador;
		}

		public IPene Cercano()
		{
			return m_penetraciones.PeneCercano();
		}

		protected void DefaultGenerarFondoTransform(ref Transform target)
		{
			if (target == null)
			{
				target = new GameObject(base.name + "_Fondo").transform;
			}
			Transform transform = centroDePuntos;
			target.gameObject.layer = base.gameObject.layer;
			target.parent = transform.parent;
			target.position = transform.TransformPoint(holeConfig.fondoLocalPosition);
			target.rotation = Quaternion.LookRotation(transform.position - target.position, transform.rotation * holeConfig.upLocalDirection);
			target.localScale = Vector3.one;
		}

		protected void UpdateFondoTransform()
		{
			Matrix4x4 matrix4x = ((!m_tieneInternals) ? entrada.localToWorldMatrix : Matrix4x4.TRS(entrada.position, entrada.rotation, Vector3.one * internals.worldScale));
			fondoPhysics.position = matrix4x.MultiplyPoint3x4(holeConfig.fondoLocalPosition);
			fondoPhysics.rotation = Quaternion.LookRotation(entrada.position - fondoPhysics.position, entrada.rotation * holeConfig.upLocalDirection);
			fondoPhysics.localScale = Vector3.one;
		}

		GameObject IHole.gameObject => base.gameObject;
	}
}
