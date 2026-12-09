using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.Constraints.Penes;
using Assets._ReusableScripts.CuchiCuchi.Penes;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using Assets._ReusableScripts.PhysicsScripts.JointAdmins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	[RequireComponent(typeof(PenisLinearChain))]
	public abstract class Penetrador : CustomUpdatedMonobehaviourBase, IPenisPenetratiosCallbacks, IPeneConPartes, IPene, IPertenecibleDeCharacter, IComponentStartable, IPeneSimple, IPeneCallbacks, IPeneCresiente, IPeneRigido, IPeneEstirable, IEstirable, IJointSuavisableV2, IFixableSuavisableJointAdmin, IFixableJointAdmin, IPeneIntentadorDePenetracion
	{
		private class HoleEntry
		{
			public WeakReference<IHole> hole;

			public float distance;

			public int frameID;
		}

		[Serializable]
		public class Configuracion
		{
			public float erectionPositiveVelocity = 30f;

			public float erectionNegativeVelocity = 10f;

			public float minErectionMod = 0.1f;

			public float erectionModificatorsInPower = 20f;

			public float erectionSizeOutPower = 3f;

			public float minErectionAnchoModV2 = 0.666f;

			public float minErectionLargoModV2 = 0.666f;

			public float minErectionAngularModV2 = 0.01f;

			public float minErectionZModV2 = 0.1f;

			public float minErectionJointModPower = 15f;

			public float angleOnGravityWhenSoft = 10f;
		}

		public const float minErectionBeforeHide = 1f;

		private List<HoleEntry> m_holesIntentando = new List<HoleEntry>(4);

		public PenisPart.Config partesConfig = new PenisPart.Config();

		[SerializeField]
		private GlobalUpdater.UpdateType m_UpdateEvent = GlobalUpdater.UpdateType.yieldFixedUpdate3;

		[NonSerialized]
		private int m_layer;

		public Quaternion userLocalRotation = Quaternion.identity;

		private Quaternion m_defaultLocalRotation;

		protected ICharacter m_inmediateOwner;

		private IHitSkinnedCharacter m_hitSkinnedCharacter;

		private PenisLinearChain m_penisLinearChain;

		private Dictionary<PenisPoint, PenisPart> m_dicPointToPart = new Dictionary<PenisPoint, PenisPart>();

		[ReadOnlyUI]
		[SerializeField]
		private List<PenisPart> m_penisPartsInOrder = new List<PenisPart>();

		private PhysicsMaterial m_PhysicMaterial;

		public float currentAngleAgainsGravity;

		[SerializeField]
		private ModificableDeFloat m_anguloContraGravedadAdder = new ModificableDeFloat(0f);

		public float timeTryingToOpenHoleModificador = 1f;

		[NonSerialized]
		private float m_lastAngleAgainsGravity;

		public bool apuntarAHoleEnPenetracion = true;

		public float apuntarVelocidadAlEntrar = 120f;

		public float apuntarVelocidadAlSalir = 400f;

		public float apuntarAHoleEnPenetracionMaxAngle = 360f;

		[SerializeField]
		private List<ModificadorDeDriversDeJoint> m_modificadoresDeEreccion = new List<ModificadorDeDriversDeJoint>();

		private ModificableDeFloat m_erectionModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private bool m_flagToInstantHide;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_blocked;

		[Header("TODO: por ahora la escala debe ser linear, osea largo alterara tambien ancho")]
		[Range(0f, 10f)]
		[SerializeField]
		protected float m_largo = 1f;

		private float m_largoErectionMod = 1f;

		private float m_largoLast;

		[Range(0f, 10f)]
		[SerializeField]
		protected float m_ancho = 1f;

		private float m_anchoErectionMod = 1f;

		private float m_anchoLast;

		[Range(0.1f, 10f)]
		[SerializeField]
		private float m_rigidez = 1f;

		private float m_rigidezLast;

		[SerializeField]
		private ModificadorDeDriversDeJoint m_RigidezMod;

		[ReadOnlyUI]
		[SerializeField]
		protected Transform m_skinSurfaceTransform;

		[Range(0f, 100f)]
		[SerializeField]
		private float m_ErectionTarget;

		[ReadOnlyUI]
		[SerializeField]
		private float m_worldScale = 1f;

		[ReadOnlyUI]
		[SerializeField]
		private float m_worldLossyScale = 1f;

		[ReadOnlyUI]
		[SerializeField]
		private float m_worldlargo;

		[ReadOnlyUI]
		[SerializeField]
		private float m_worldLengthFromUnderSkin;

		[ReadOnlyUI]
		[SerializeField]
		private float m_realCurrentWorldLengthFromUnderSkin;

		[ReadOnlyUI]
		[SerializeField]
		private float m_worldLengthUnderSkin;

		[ReadOnlyUI]
		[SerializeField]
		private float m_worldTipPartlargo;

		[ReadOnlyUI]
		[SerializeField]
		private float m_worldTipPartAncho;

		[ReadOnlyUI]
		[SerializeField]
		private float m_worldMaxPartWidth;

		[ReadOnlyUI]
		[SerializeField]
		private float m_worldMaxWidthOrTipLength;

		[ReadOnlyUI]
		[SerializeField]
		private float m_worldlargoInsideHole;

		[ReadOnlyUI]
		[SerializeField]
		private float m_worldlargoInsideHoleMod;

		private float m_CurrentErection = 100f;

		private float m_CurrentErectionAngularMod = 1f;

		private float m_CurrentErectionZMod = 1f;

		[SerializeField]
		private bool m_flagUpdateSize;

		private bool m_HiddenLast;

		private Dictionary<int, Tuple<TrasnformCopier, ModificadorDeFloat, ModificadorDeFloat>> m_modificadoresDeAnchoDePenePorIndex = new Dictionary<int, Tuple<TrasnformCopier, ModificadorDeFloat, ModificadorDeFloat>>();

		public Configuracion configuracion = new Configuracion();

		bool IEstirable.defaultEstirableEstate => false;

		bool IEstirable.currentEstirableEstate => m_penisLinearChain.puedeEstirar;

		ModificableDeBool IEstirable.estirandoOR => m_penisLinearChain.puedeEstirarModificable;

		DriversDeJointModificable IJointSuavisableV2.suavisable => ((IJointSuavisableV2)m_penisLinearChain).suavisable;

		public abstract Renderer mainRenderer { get; }

		public abstract IReadOnlyList<Renderer> allRenderer { get; }

		public bool isVisible => mainRenderer?.isVisible ?? true;

		public ICharacter inmediateOwner => m_inmediateOwner;

		public int countDePartes => penisLinearChain.cantidadDePuntos + 1;

		public sealed override int updateEvent1Index => (int)m_UpdateEvent;

		public PenisPart @base => m_dicPointToPart[m_penisLinearChain.rootPunto];

		public PenisPart punta => m_dicPointToPart[m_penisLinearChain.last];

		public PenisPart puntaParte => punta;

		public PenisLinearChain penisLinearChain => m_penisLinearChain;

		public PhysicsMaterial physicMaterial => m_PhysicMaterial;

		public ModificableDeFloat anguloContraGravedadAdder => m_anguloContraGravedadAdder;

		float IPene.timeTryingToOpenHoleMod => timeTryingToOpenHoleModificador;

		public ModificableDeFloat erectionModificable => m_erectionModificable;

		public bool hidden => ExtendedMonoBehaviour.AlmostEqual(m_CurrentErection, 0f, 0.002f);

		[Obsolete("", true)]
		public float erection
		{
			get
			{
				return m_ErectionTarget;
			}
			set
			{
				m_ErectionTarget = Mathf.Clamp(value, 0f, 100f);
			}
		}

		public float cleanErectionTarget => m_ErectionTarget;

		public float moddedErectionTarget => Mathf.Clamp(m_erectionModificable.ModificarValor(m_ErectionTarget), 1f, 100f);

		public float currentRealErectionValue => m_CurrentErection;

		public float largo
		{
			get
			{
				return m_largo;
			}
			set
			{
				m_largo = Mathf.Clamp(value, 0f, 10f);
			}
		}

		public float ancho
		{
			get
			{
				return m_ancho;
			}
			set
			{
				m_ancho = Mathf.Clamp(value, 0f, 10f);
			}
		}

		public float rigidez
		{
			get
			{
				return m_rigidez;
			}
			set
			{
				m_rigidez = Mathf.Clamp(value, 0.1f, 10f);
			}
		}

		public Transform skinSurfaceTransform => m_skinSurfaceTransform;

		public Vector3 posicionDeBase => m_penisLinearChain.rootPunto.jointRigidbody.position;

		public int lastInsideIndex
		{
			get
			{
				for (int num = m_penisPartsInOrder.Count - 1; num >= 0; num--)
				{
					if (m_penisPartsInOrder[num].inside)
					{
						return num;
					}
				}
				return -1;
			}
		}

		public int firstInsideIndex
		{
			get
			{
				for (int i = 0; i < m_penisPartsInOrder.Count; i++)
				{
					if (m_penisPartsInOrder[i].inside)
					{
						return i;
					}
				}
				return -1;
			}
		}

		public IReadOnlyList<PenisPart> partesEnOrden => m_penisPartsInOrder;

		public IEnumerable<PenisPart> enumerator => m_penisPartsInOrder;

		public int lastInMiddleIndex
		{
			get
			{
				for (int num = m_penisPartsInOrder.Count - 1; num >= 0; num--)
				{
					if (m_penisPartsInOrder[num].inMiddle)
					{
						return num;
					}
				}
				return -1;
			}
		}

		public bool isPenetrating
		{
			get
			{
				for (int i = 0; i < m_penisPartsInOrder.Count; i++)
				{
					if (m_penisPartsInOrder[i].inside)
					{
						return true;
					}
				}
				return false;
			}
		}

		public bool wasBlocked => m_blocked;

		public Transform scalerTransform => m_penisLinearChain.puntoBaseTransform;

		[Obsolete("Las partes tienen anchos diferentes", true)]
		public float worldWidth => m_worldTipPartAncho;

		[Obsolete("Las partes tienen largos diferentes", true)]
		public float worldPartLength => m_worldTipPartlargo;

		public float worldTipPartWidth => m_worldTipPartAncho;

		public float worldTipPartLength => m_worldTipPartlargo;

		public float worldLength => m_worldlargo;

		public float worldLengthFromUnderSkin => m_worldLengthFromUnderSkin;

		public float realCurrentWorldLengthFromUnderSkin => m_realCurrentWorldLengthFromUnderSkin;

		public float penetratingLengthMod => m_worldlargoInsideHoleMod;

		public float penetratingWorldLength => m_worldlargoInsideHole;

		public Transform tipPhysics => m_penisLinearChain.tipPhysicBone;

		public Transform root => m_penisLinearChain.puntoBaseTransform;

		Transform IPene.parteBase => @base.physicBone.transform;

		Transform IPene.partePunta => punta.physicBone.transform;

		public GameObject peneObjeto => base.gameObject;

		public float worldScaleIgnorandoEreccion => m_worldScale / m_largoErectionMod;

		public float worldScale => m_worldScale;

		public float worldLossyScale => m_worldLossyScale;

		public float totalMass => m_penisLinearChain.totalMass;

		public Vector3 rootDefaultForwardWorldDirection => m_penisLinearChain.currentDefaultWorldForwardDirection;

		public float worldMaxWidth => m_worldMaxPartWidth;

		public float worldMaxWidthOrTipLength => m_worldMaxWidthOrTipLength;

		public abstract Transform lookAtTarget { get; }

		public event IPenePenetratingHandler entered;

		public event IPenePenetratingHandler stayed;

		public event IPenePenetratingHandler exited;

		public event IPeneCallbacksHandler peneTryingEnterInHole;

		public event IPeneCallbacksHandler peneEnteredInHole;

		public event IPeneCallbacksHandler peneStayedInHole;

		public event IPeneCallbacksHandler peneExitedInHole;

		public event Action onHiddenStateChanged;

		public event Action onUpdated;

		private float CalculateDistanceFromTipToHoleEntrada(IHole to)
		{
			Vector3 position = to.entrada.position;
			GetPuntaStartTipWorldPositions(1f, out var startWorldPosition, out var tipWorldPosition, out var _);
			return Vector3.Distance(Math3d.ProjectPointOnLineSegment(startWorldPosition, tipWorldPosition, position), position);
		}

		void IPeneIntentadorDePenetracion.DeclararIntentando(IHole to, int frameID)
		{
			if (to == null)
			{
				return;
			}
			float distance = CalculateDistanceFromTipToHoleEntrada(to);
			for (int num = m_holesIntentando.Count - 1; num >= 0; num--)
			{
				HoleEntry holeEntry = m_holesIntentando[num];
				if (!holeEntry.hole.TryGetTarget(out var target) || target == null)
				{
					m_holesIntentando.RemoveAt(num);
				}
				else if (target == to)
				{
					holeEntry.distance = distance;
					holeEntry.frameID = frameID;
					return;
				}
			}
			m_holesIntentando.Add(new HoleEntry
			{
				hole = new WeakReference<IHole>(to),
				distance = distance,
				frameID = frameID
			});
		}

		bool IPeneIntentadorDePenetracion.Closest(IHole to)
		{
			if (to == null)
			{
				return false;
			}
			if (m_holesIntentando.Count == 0)
			{
				return true;
			}
			IHole hole = null;
			float num = float.MaxValue;
			int id = UpdateAutoId.current.id;
			for (int num2 = m_holesIntentando.Count - 1; num2 >= 0; num2--)
			{
				HoleEntry holeEntry = m_holesIntentando[num2];
				if (!holeEntry.hole.TryGetTarget(out var target) || target == null)
				{
					m_holesIntentando.RemoveAt(num2);
				}
				else if (id - holeEntry.frameID > 1)
				{
					m_holesIntentando.RemoveAt(num2);
				}
				else if (holeEntry.distance < num)
				{
					hole = target;
					num = holeEntry.distance;
				}
			}
			if (m_holesIntentando.Count != 0 && hole != null)
			{
				return hole == to;
			}
			return true;
		}

		void IFixableSuavisableJointAdmin.FixSuavizacion()
		{
			((IFixableSuavisableJointAdmin)m_penisLinearChain).FixSuavizacion();
		}

		void IFixableJointAdmin.Fix()
		{
			((IFixableJointAdmin)m_penisLinearChain).Fix();
		}

		public void SetErectionTarget(float value)
		{
			m_ErectionTarget = Mathf.Clamp(value, 0f, 100f);
		}

		public PenisPart ObtenerParte(PenisPoint point)
		{
			if (m_dicPointToPart.TryGetValue(point, out var value))
			{
				return value;
			}
			return null;
		}

		public abstract bool IsBlocked();

		public void ShrinkToRoot()
		{
			Vector3 position = penisLinearChain.rootPunto.jointRigidbody.transform.position;
			Quaternion rotation = penisLinearChain.rootPunto.jointRigidbody.transform.rotation;
			foreach (PenisPart item in m_penisPartsInOrder)
			{
				item.physicBone.transform.position = position;
				item.physicBone.transform.rotation = rotation;
			}
		}

		public void SetPhysicMaterial(PhysicsMaterial m)
		{
			if (base.isStared)
			{
				throw new InvalidOperationException();
			}
			m_PhysicMaterial = UnityEngine.Object.Instantiate(m);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_hitSkinnedCharacter = this.GetComponentEnRoot<IHitSkinnedCharacter>();
			m_layer = Singleton<ConfiguracionGeneral>.instance.layers.penes;
			m_penisLinearChain = GetComponent<PenisLinearChain>();
			m_penisLinearChain.customUpdatedConfig.manualStart = true;
			m_penisLinearChain.scaleChanged += M_penisLinearChain_scaleChanged;
		}

		public void SetSkinSurfaceTransform(Transform skinSurfaceTransform)
		{
			if (base.isStared)
			{
				throw new NotSupportedException();
			}
			m_skinSurfaceTransform = skinSurfaceTransform;
		}

		protected override void StartUnityEvent()
		{
			if (m_PhysicMaterial == null)
			{
				m_PhysicMaterial = UnityEngine.Object.Instantiate(Singleton<ColecionDePhysicsMaterials>.instance.pene);
			}
			base.StartUnityEvent();
			if (m_skinSurfaceTransform == null)
			{
				m_skinSurfaceTransform = this.GetComponentEnRoot<PeneMaleConstraintsAdder>()?.baseDePene?.target;
			}
			base.transform.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = m_layer;
			});
			try
			{
				m_penisLinearChain.ManualStart();
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				throw ex;
			}
			AddPartes();
			m_defaultLocalRotation = penisLinearChain.puntoBaseTransform.localRotation;
			m_inmediateOwner = GetComponentInParent<ICharacter>();
			m_penisLinearChain.ObtenerModificadores("Mod_Ereccion_Penis", m_modificadoresDeEreccion, incluirRoot: false);
			if (m_penisLinearChain.tipBone != null)
			{
				m_penisLinearChain.tipBone.parent = punta.charBone;
			}
			for (int num = 0; num < partesEnOrden.Count; num++)
			{
				PenisPart parte = partesEnOrden[num];
				PenisPoint punto = parte.puntoConnectadoAEstaParte;
				ModificadorDeFloat modMain = parte.mainCollider.modificableDeAncho.ObtenerModificadorNotNull(this);
				ModificadorDeFloat item = parte.complementoCollider.modificableDeAncho.ObtenerModificadorNotNull(this);
				if (punto.trasnformCopier == null)
				{
					throw new ArgumentNullException("punto.trasnformCopier", "punto.trasnformCopier null reference.");
				}
				m_modificadoresDeAnchoDePenePorIndex.Add(num, new Tuple<TrasnformCopier, ModificadorDeFloat, ModificadorDeFloat>(punto.trasnformCopier, modMain, item));
				punto.bodyAdmin.volumenGetter = delegate
				{
					if (modMain == null)
					{
						throw new ArgumentNullException("modMain", "modMain null reference.");
					}
					float valor = modMain.valor.valor;
					if (valor <= 0f)
					{
						Debug.LogError("ancho mod de parte " + parte.name + " es zero o menor", parte);
					}
					return JointBodyAdmin.GetVol(Vector3.Scale(new Vector3(valor, valor, 1f), punto.scaleProxy.lossyScale));
				};
			}
			m_RigidezMod = ((IJointSuavisableV2)m_penisLinearChain).suavisable.ObtenerModificadorNotNull(this);
			m_hitSkinnedCharacter?.ReIgnoreSkinSelfCollisions();
			m_flagUpdateSize = true;
		}

		public void FlagUpdateSizesData()
		{
			m_flagUpdateSize = true;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_PhysicMaterial != null)
			{
				UnityEngine.Object.DestroyImmediate(m_PhysicMaterial);
			}
			if ((bool)m_penisLinearChain)
			{
				m_penisLinearChain.scaleChanged += M_penisLinearChain_scaleChanged;
			}
			((IJointSuavisableV2)m_penisLinearChain)?.suavisable?.RemoverModificador(m_RigidezMod);
		}

		public BoneStretchedChain TryGetPenetratingHole()
		{
			int num = lastInMiddleIndex;
			if (num < 0)
			{
				return null;
			}
			BoneStretchedChain currentPenetratingHole = m_penisPartsInOrder[num].currentPenetratingHole;
			if (currentPenetratingHole == null)
			{
				return null;
			}
			return currentPenetratingHole;
		}

		public bool IsPenetratingHole(out BoneStretchedChain hole)
		{
			hole = null;
			if (isPenetrating)
			{
				hole = TryGetPenetratingHole();
				return hole != null;
			}
			return false;
		}

		private void M_penisLinearChain_scaleChanged(LinearChainTipo2<PenisPoint, PenisPoint.Configuracion> obj)
		{
			m_flagUpdateSize = true;
		}

		public override void OnUpdateEvent1()
		{
			m_worldScale = scalerTransform.lossyScale.Escala();
			m_worldLossyScale = m_inmediateOwner.escala;
			for (int i = 0; i < m_penisPartsInOrder.Count; i++)
			{
				m_penisPartsInOrder[i].UpdateState();
			}
			int lastPenetratingIndex = firstInsideIndex;
			for (int num = m_penisPartsInOrder.Count - 1; num >= 0; num--)
			{
				m_penisPartsInOrder[num].UpdateDeep(lastPenetratingIndex, m_worldScale, 1f);
			}
			for (int num2 = m_penisPartsInOrder.Count - 1; num2 >= 0; num2--)
			{
				m_penisPartsInOrder[num2].UpdateCollider();
			}
			if (apuntarAHoleEnPenetracion)
			{
				FixPenisDirection();
			}
			UpdateRigidez();
			UpdateErectionState();
			UpdateSize();
			bool flag = UpdateHiddeState();
			for (int j = 0; j < partesEnOrden.Count; j++)
			{
				PenisPart penisPart = partesEnOrden[j];
				Tuple<TrasnformCopier, ModificadorDeFloat, ModificadorDeFloat> tuple = m_modificadoresDeAnchoDePenePorIndex[j];
				tuple.Item1.forceZeroScale = penisPart.penetrationState == PenisPart.PenetrationState.adentroDesactivado;
				if (tuple.Item1.usaScaleMod)
				{
					tuple.Item1.scaleMod = new Vector3(m_anchoLast, m_anchoLast, 1f);
				}
			}
			m_penisLinearChain.SetUserLocalRotation(userLocalRotation);
			float num3 = m_anguloContraGravedadAdder.AdicinarValorIncluyendo(currentAngleAgainsGravity);
			if (num3 != m_lastAngleAgainsGravity)
			{
				m_lastAngleAgainsGravity = num3;
				float num4 = Mathf.Lerp(0f - configuracion.angleOnGravityWhenSoft, m_penisLinearChain.angleAgaintsGravity, m_CurrentErection / 100f);
				num4 += num3;
				m_penisLinearChain.SetAngleAgainsGravity(num4);
				m_defaultLocalRotation = penisLinearChain.puntoBaseTransform.localRotation;
			}
			if (flag)
			{
				for (int k = 0; k < m_penisPartsInOrder.Count; k++)
				{
					m_penisPartsInOrder[k].UpdateHiddenState();
				}
				this.onHiddenStateChanged?.Invoke();
			}
			this.onUpdated?.Invoke();
		}

		public void Hide()
		{
			m_flagToInstantHide = true;
		}

		private void UpdateRigidez()
		{
			if (!ExtendedMonoBehaviour.AlmostEqual(m_rigidezLast, m_rigidez))
			{
				m_rigidezLast = m_rigidez;
				if (m_rigidezLast > 1f)
				{
					m_RigidezMod.SetAllTo(m_rigidezLast, Mathf.Lerp(1f, m_rigidezLast, 0.333f), silence: true);
				}
				else
				{
					m_RigidezMod.SetAllTo(m_rigidezLast, silence: true);
				}
			}
		}

		private void UpdateSize()
		{
			float num = m_largo * m_largoErectionMod;
			if (num == 0f)
			{
				throw new NotImplementedException();
			}
			float num2 = m_ancho * m_anchoErectionMod / num;
			m_realCurrentWorldLengthFromUnderSkin = (m_penisLinearChain.puntoBaseTransform.position - m_penisLinearChain.tipBone.position).magnitude;
			if (m_flagUpdateSize || !ExtendedMonoBehaviour.AlmostEqual(m_anchoLast, num2, 0.0001f) || !ExtendedMonoBehaviour.AlmostEqual(m_largoLast, num, 0.0001f))
			{
				m_flagUpdateSize = false;
				m_anchoLast = num2;
				m_largoLast = num;
				scalerTransform.localScale = new Vector3(num, num, num);
				for (int i = 0; i < partesEnOrden.Count; i++)
				{
					PenisPart penisPart = partesEnOrden[i];
					Tuple<TrasnformCopier, ModificadorDeFloat, ModificadorDeFloat> tuple = m_modificadoresDeAnchoDePenePorIndex[i];
					tuple.Item2.valor.valor = num2;
					tuple.Item3.valor.valor = num2;
					penisPart.mainCollider.UpdateSize(forceUpdateOnOwner: false);
					penisPart.complementoCollider.UpdateSize(forceUpdateOnOwner: false);
					penisPart.puntoConnectadoAEstaParte.bodyAdmin.Fix();
				}
				Vector3 vector = m_penisLinearChain.puntoBaseTransform.TransformPoint(m_penisLinearChain.defaultTipLocalPositionFromBase);
				m_worldLengthFromUnderSkin = (m_penisLinearChain.puntoBaseTransform.position - vector).magnitude;
				if (m_skinSurfaceTransform != null)
				{
					m_worldLengthUnderSkin = Vector3.Distance(m_penisLinearChain.puntoBaseTransform.position, m_skinSurfaceTransform.position);
				}
				else
				{
					m_worldLengthUnderSkin = 0f;
				}
				m_worldlargo = Mathf.Clamp(m_worldLengthFromUnderSkin - m_worldLengthUnderSkin, 0f, float.MaxValue);
				m_worldTipPartAncho = m_worldScale * m_penisLinearChain.anchoLocalDePunta;
				m_worldTipPartlargo = m_worldScale * m_penisLinearChain.largoLocalDePunta;
				m_worldMaxPartWidth = 0f;
				for (int j = 0; j < m_penisPartsInOrder.Count; j++)
				{
					m_worldMaxPartWidth = Mathf.Max(m_worldMaxPartWidth, m_penisPartsInOrder[j].maxRadius);
				}
				m_worldMaxPartWidth *= 2f * m_worldScale;
				float a = puntaParte.maxWorldHeight * 0.666f;
				m_worldMaxWidthOrTipLength = Mathf.Max(a, m_worldMaxPartWidth);
			}
		}

		public Vector3 ProyectTo(Vector3 worldPosition, out IPeneParte proyectedToParte)
		{
			for (int num = partesEnOrden.Count - 1; num >= 0; num--)
			{
				PenisPart penisPart = partesEnOrden[num];
				Vector3 lastColliderBaseWorldPosition = penisPart.mainCollider.GetLastColliderBaseWorldPosition();
				Vector3 lastColliderTipWorldPosition = penisPart.mainCollider.GetLastColliderTipWorldPosition();
				Vector3 point = Math3d.ProjectPointOnLine(lastColliderBaseWorldPosition, lastColliderTipWorldPosition - lastColliderBaseWorldPosition, worldPosition);
				if (Math3d.PointOnWhichSideOfLineSegment(lastColliderBaseWorldPosition, lastColliderTipWorldPosition, point) == 0)
				{
					proyectedToParte = penisPart;
					return Math3d.ProjectPointOnLine(lastColliderBaseWorldPosition, (lastColliderTipWorldPosition - lastColliderBaseWorldPosition).normalized, worldPosition);
				}
			}
			proyectedToParte = null;
			return Math3d.ProjectPointOnLineSegment(@base.mainCollider.GetLastColliderBaseWorldPosition(), tipPhysics.position, worldPosition);
		}

		public void GetPuntaStartTipWorldPositions(float lengthBonusAPuntaMod, out Vector3 startWorldPosition, out Vector3 tipWorldPosition, out Vector3 tipForward)
		{
			PenisPointCollider complementoCollider = punta.complementoCollider;
			startWorldPosition = complementoCollider.GetLastColliderBaseWorldPosition();
			tipWorldPosition = complementoCollider.GetLastColliderTipWorldPosition();
			Vector3 vector = tipWorldPosition - startWorldPosition;
			if (lengthBonusAPuntaMod != 1f)
			{
				tipWorldPosition = startWorldPosition + vector * lengthBonusAPuntaMod;
			}
			tipForward = vector.normalized;
		}

		public int PuntaPenetration(Vector3 worldPoint, float lengthBonusAPuntaMod, out Vector3 tipEndWorldPosition, out Vector3 tipStartWorldPosition, out Vector3 proyectedWorldPoint, out float t, out IPeneParte puntaParte)
		{
			puntaParte = punta;
			GetPuntaStartTipWorldPositions(lengthBonusAPuntaMod, out tipStartWorldPosition, out tipEndWorldPosition, out var tipForward);
			worldPoint = Math3d.ProjectPointOnLine(tipStartWorldPosition, tipEndWorldPosition - tipStartWorldPosition, worldPoint);
			int num = Math3d.PointOnWhichSideOfLineSegment(tipStartWorldPosition, tipEndWorldPosition, worldPoint);
			switch (num)
			{
			case 0:
				proyectedWorldPoint = Math3d.ProjectPointOnLine(tipStartWorldPosition, tipForward, worldPoint);
				t = MathfExtension.InverseLerp(tipEndWorldPosition, tipStartWorldPosition, proyectedWorldPoint);
				break;
			case 1:
				proyectedWorldPoint = tipStartWorldPosition;
				t = 1f;
				break;
			case 2:
				proyectedWorldPoint = tipEndWorldPosition;
				t = 0f;
				break;
			default:
				throw new ArgumentOutOfRangeException(num.ToString());
			}
			return num;
		}

		private void UpdateErectionState()
		{
			bool flag = IsBlocked();
			float num = configuracion.erectionPositiveVelocity * Time.deltaTime;
			float x = Mathf.Lerp(configuracion.minErectionMod, 1f, m_CurrentErection / 100f);
			float num2 = moddedErectionTarget;
			if (m_flagToInstantHide || !m_CurrentErection.AlmostEqualV2(num2) || flag != m_blocked)
			{
				m_blocked = flag;
				if (num2 < m_CurrentErection)
				{
					num = configuracion.erectionNegativeVelocity * Time.deltaTime;
				}
				if (m_flagToInstantHide || m_blocked)
				{
					num2 = (m_ErectionTarget = 0f);
					num = float.MaxValue;
				}
				m_flagToInstantHide = false;
				m_CurrentErection = Mathf.MoveTowards(m_CurrentErection, num2, num);
				x = Mathf.Lerp(configuracion.minErectionMod, 1f, m_CurrentErection / 100f);
				float anchoErectionMod = Mathf.Lerp(configuracion.minErectionAnchoModV2, 1f, x.OutPow(configuracion.erectionSizeOutPower));
				m_anchoErectionMod = anchoErectionMod;
				float largoErectionMod = Mathf.Lerp(configuracion.minErectionLargoModV2, 1f, x.OutPow(configuracion.erectionSizeOutPower));
				m_largoErectionMod = largoErectionMod;
				float angleAgainsGravity = Mathf.Lerp(0f - configuracion.angleOnGravityWhenSoft, m_penisLinearChain.angleAgaintsGravity, m_CurrentErection / 100f);
				m_penisLinearChain.SetAngleAgainsGravity(angleAgainsGravity);
				m_defaultLocalRotation = penisLinearChain.puntoBaseTransform.localRotation;
				for (int i = 0; i < m_penisPartsInOrder.Count; i++)
				{
					m_penisPartsInOrder[i].physicBone.WakeUp();
				}
			}
			float num3 = Mathf.Lerp(configuracion.minErectionAngularModV2, 1f, x.InPow(configuracion.erectionModificatorsInPower));
			float num4 = Mathf.Lerp(configuracion.minErectionZModV2, 1f, x.InPow(configuracion.erectionModificatorsInPower));
			if (!m_CurrentErectionAngularMod.AlmostEqualV2(num3) || !m_CurrentErectionZMod.AlmostEqualV2(num4))
			{
				m_CurrentErectionAngularMod = Mathf.MoveTowards(m_CurrentErectionAngularMod, num3, num / 100f);
				m_CurrentErectionZMod = Mathf.MoveTowards(m_CurrentErectionZMod, num4, num / 100f);
				for (int j = 0; j < m_modificadoresDeEreccion.Count; j++)
				{
					ModificadorDeDriversDeJoint modificadorDeDriversDeJoint = m_modificadoresDeEreccion[j];
					float x2 = Mathf.InverseLerp(0f, m_modificadoresDeEreccion.Count, j + 1);
					x2 = x2.OutPow(configuracion.minErectionJointModPower);
					float value = Mathf.Lerp(1f, m_CurrentErectionAngularMod, x2);
					float value2 = Mathf.Lerp(1f, m_CurrentErectionZMod, x2);
					modificadorDeDriversDeJoint.SetAllAngularTo(value, silence: true);
					modificadorDeDriversDeJoint.SetZTo(value2, silence: true);
					modificadorDeDriversDeJoint.ForceFixOwner();
				}
			}
		}

		private bool UpdateHiddeState()
		{
			if (isPenetrating)
			{
				return false;
			}
			if (hidden == m_HiddenLast)
			{
				return false;
			}
			m_HiddenLast = hidden;
			ChangeHiddenSateOfParts(m_HiddenLast);
			if (!hidden)
			{
				m_hitSkinnedCharacter?.ReIgnoreSkinSelfCollisions();
			}
			return true;
		}

		public bool EsPuntaOrLastPart(Collider collider)
		{
			PenisPart penisPart = m_penisPartsInOrder[m_penisPartsInOrder.Count - 1];
			if (!penisPart.mainCollider.collidersSet.Contains(collider))
			{
				return penisPart.complementoCollider.collidersSet.Contains(collider);
			}
			return true;
		}

		public void GetColliders(List<Collider> todosResult)
		{
			GetColliders(todosResult, null);
		}

		public void GetColliders(List<Collider> todosResult, List<Collider> puntasResult)
		{
			for (int i = 0; i < m_penisPartsInOrder.Count; i++)
			{
				PenisPart penisPart = m_penisPartsInOrder[i];
				bool flag = i.IsLastIndex(m_penisPartsInOrder.Count);
				PenisPointCollider complementoCollider = penisPart.complementoCollider;
				if ((object)complementoCollider != null && complementoCollider.collidersV2?.Count > 0)
				{
					todosResult.AddRange(penisPart.complementoCollider.collidersV2);
					if (flag)
					{
						puntasResult?.AddRange(penisPart.complementoCollider.collidersV2);
					}
				}
				PenisPointCollider mainCollider = penisPart.mainCollider;
				if ((object)mainCollider != null && mainCollider.collidersV2?.Count > 0)
				{
					todosResult.AddRange(penisPart.mainCollider.collidersV2);
					if (flag)
					{
						puntasResult?.AddRange(penisPart.mainCollider.collidersV2);
					}
				}
			}
		}

		private void ChangeHiddenSateOfParts(bool hidden)
		{
			if (allRenderer != null)
			{
				for (int i = 0; i < allRenderer.Count; i++)
				{
					if (allRenderer[i] != null)
					{
						allRenderer[i].enabled = !hidden;
					}
				}
			}
			for (int j = 0; j < m_penisPartsInOrder.Count; j++)
			{
				m_penisPartsInOrder[j].hidden = hidden;
			}
		}

		public void FixPenisDirection()
		{
			Transform parent = penisLinearChain.puntoBaseTransform.parent;
			Transform puntoBaseTransform = penisLinearChain.puntoBaseTransform;
			Quaternion quaternion = parent.rotation * m_defaultLocalRotation;
			if (IsPenetratingHole(out var hole))
			{
				Transform entrada = hole.entrada;
				Quaternion quaternion2 = Math3d.DampedTrackRotation(puntoBaseTransform, entrada, m_defaultLocalRotation, m_penisLinearChain.localForward, drawAxis: false);
				if (apuntarAHoleEnPenetracionMaxAngle < 360f)
				{
					quaternion2 = Quaternion.RotateTowards(quaternion, quaternion2, apuntarAHoleEnPenetracionMaxAngle);
				}
				PonitAt(quaternion2, apuntarVelocidadAlEntrar * Time.fixedDeltaTime);
			}
			else if (!ExtendedMonoBehaviour.AlmostEqual(m_defaultLocalRotation, penisLinearChain.puntoBaseTransform.localRotation))
			{
				PonitAt(quaternion, apuntarVelocidadAlSalir * Time.fixedDeltaTime);
			}
		}

		public void PonitAt(Quaternion targetRotation, float step)
		{
			Transform puntoBaseTransform = penisLinearChain.puntoBaseTransform;
			puntoBaseTransform.rotation = Quaternion.RotateTowards(puntoBaseTransform.rotation, targetRotation, step);
		}

		private void AddPartes()
		{
			foreach (KeyValuePair<int, PenisPoint> item in penisLinearChain.ObtenerPuntos())
			{
				int i = item.Key + 1;
				PenisPoint value = item.Value;
				Rigidbody connectedBody = value.joint.connectedBody;
				PenisPart penisPart = (value.isLast ? connectedBody.GetComponentNotNull<PenisPartPunta>() : connectedBody.GetComponentNotNull<PenisPart>());
				Transform charBoneTarget = value.chain.GetCharBoneTarget(value.index + 1);
				penisPart.SetManualStart();
				penisPart.SetParam(this, i, value, charBoneTarget);
				penisPart.config = partesConfig;
				m_dicPointToPart.Add(value, penisPart);
				m_penisPartsInOrder.Add(penisPart);
			}
			m_penisPartsInOrder.Sort((PenisPart a, PenisPart b) => a.index.CompareTo(b.index));
			foreach (PenisPart item2 in m_penisPartsInOrder)
			{
				item2.ManualStart();
				CapsuleCollider mainCollider = item2.complementoCollider.mainCollider;
				PhysicsMaterial sharedMaterial = (item2.mainCollider.mainCollider.sharedMaterial = m_PhysicMaterial);
				mainCollider.sharedMaterial = sharedMaterial;
			}
		}

		private void UpdateCurrentDeep(Transform holeEntrada)
		{
			if (!(m_worldlargo > 0f))
			{
				m_worldlargoInsideHole = 0f;
				m_worldlargoInsideHoleMod = 0f;
				return;
			}
			PenisPart penisPart = m_penisPartsInOrder[0];
			float num = penisPart.worldDistanceParteTipToHole + penisPart.GetRealWorldPartLargo() * (2f / 3f);
			float num2 = ((num < 0f) ? m_worldLengthFromUnderSkin : num);
			num2 -= m_worldLengthUnderSkin;
			num2 = Mathf.Clamp(num2, 0f, m_worldlargo);
			m_worldlargoInsideHole = m_worldlargo - num2;
			m_worldlargoInsideHoleMod = Mathf.Clamp01(m_worldlargoInsideHole / m_worldlargo);
		}

		void IPenisPenetratiosCallbacks.TryingEnter(Penetraciones.TryPenetrationArgs args, Penetraciones penetracionesChecker)
		{
			this.peneTryingEnterInHole?.Invoke(penetracionesChecker.hole, this);
			if (isPenetrating || m_blocked || m_CurrentErection < 66f)
			{
				args.DenyPenetration();
			}
		}

		void IPenisPenetratiosCallbacks.OnEnter(Penetraciones penetracionesChecker)
		{
			UpdateCurrentDeep(penetracionesChecker.hole.entrada);
			this.peneEnteredInHole?.Invoke(penetracionesChecker.hole, this);
			this.entered?.Invoke(this, penetracionesChecker.hole);
		}

		void IPenisPenetratiosCallbacks.OnStay(Penetraciones penetracionesChecker)
		{
			UpdateCurrentDeep(penetracionesChecker.hole.entrada);
			this.peneStayedInHole?.Invoke(penetracionesChecker.hole, this);
			this.stayed?.Invoke(this, penetracionesChecker.hole);
		}

		void IPenisPenetratiosCallbacks.OnExit(Penetraciones penetracionesChecker)
		{
			m_worldlargoInsideHoleMod = 0f;
			m_worldlargoInsideHole = 0f;
			this.peneExitedInHole?.Invoke(penetracionesChecker.hole, this);
			this.exited?.Invoke(this, penetracionesChecker.hole);
		}

		IHole IPene.TryGetPenetratingHole()
		{
			return TryGetPenetratingHole();
		}

		IPenetrable IPeneSimple.TryGetPenetratingObject()
		{
			return TryGetPenetratingHole();
		}

		bool IPene.isDestroyed => base.isDestroyed;

		bool IPene.isActiveAndEnabled => base.isActiveAndEnabled;

		string IPene.name => base.name;
	}
}
