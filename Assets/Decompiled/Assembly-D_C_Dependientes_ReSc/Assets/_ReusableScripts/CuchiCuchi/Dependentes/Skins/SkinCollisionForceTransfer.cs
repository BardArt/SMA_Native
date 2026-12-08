using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Skins
{
	[RequireComponent(typeof(FemaleSkins))]
	public class SkinCollisionForceTransfer : CustomUpdatedMonobehaviourBase
	{
		public delegate void OnFuerzasPorPenetracionHandler(Vector3 point, Vector3 realForce, Vector3 usedForce, ColisionBasicaV2 collision, SkinCollisionForceTransfer sender);

		public bool debugDraw;

		public bool debugLog;

		[SerializeField]
		private LayerKeyFloatValueDictionary m_modsDeLayer = new LayerKeyFloatValueDictionary();

		[SerializeField]
		private float m_defaultLayerMod = 0.1f;

		private FemaleSkins m_FemaleSkins;

		private PuppetMasterUpdater m_PuppetMasterUpdater;

		private IColisionableContraColliders m_vagWallsCollisionable;

		private IColisionableContraColliders m_anusWallsCollisionable;

		private IColisionableContraColliders m_bocaWallsCollisionable;

		private IColisionableContraColliders m_vagFondoCollisionable;

		private IColisionableContraColliders m_anusFondoCollisionable;

		private IColisionableContraColliders m_bocaFondoCollisionable;

		private IColisionableContraColliders m_vagAnchoCollisionable;

		private IColisionableContraColliders m_anusAnchoCollisionable;

		private IColisionableContraColliders m_bocaAnchoCollisionable;

		private IColisionableContraColliders m_vagEntradaCollisionable;

		private IColisionableContraColliders m_anusEntradaCollisionable;

		private IColisionableContraColliders m_bocaEntradaCollisionable;

		private IColisionableContraColliders m_headCollisionable;

		private IColisionableContraColliders m_torzoCollisionable;

		private IColisionableContraColliders m_brazo_R;

		private IColisionableContraColliders m_antebrazo_R;

		private IColisionableContraColliders m_mano_R;

		private IColisionableContraColliders m_brazo_L;

		private IColisionableContraColliders m_antebrazo_L;

		private IColisionableContraColliders m_mano_L;

		private IColisionableContraColliders m_piena_R;

		private IColisionableContraColliders m_canilla_R;

		private IColisionableContraColliders m_pie_R;

		private IColisionableContraColliders m_piena_L;

		private IColisionableContraColliders m_canilla_L;

		private IColisionableContraColliders m_pie_L;

		private IColisionableContraColliders nalga_R;

		private IColisionableContraColliders nalga_L;

		private IColisionableContraColliders Seno_000_R;

		private IColisionableContraColliders Seno_000_L;

		private IColisionableContraColliders Seno_001_R;

		private IColisionableContraColliders Seno_001_L;

		private IColisionableContraColliders Seno_002_R;

		private IColisionableContraColliders Seno_002_L;

		[NonSerialized]
		private Muscle m_HipMuscle;

		[NonSerialized]
		private Muscle m_neckMuscle;

		[NonSerialized]
		private Muscle m_ChestMuscle;

		[NonSerialized]
		private Muscle m_SpineMuscle;

		[NonSerialized]
		private Muscle m_headMuscle;

		[NonSerialized]
		private Muscle m_shoulderLMuscle;

		[NonSerialized]
		private Muscle m_shoulderRMuscle;

		[NonSerialized]
		private Muscle m_thingsLMuscle;

		[NonSerialized]
		private Muscle m_thingsRMuscle;

		[NonSerialized]
		private Muscle m_armLMuscle;

		[NonSerialized]
		private Muscle m_armRMuscle;

		[NonSerialized]
		private Muscle m_calfLMuscle;

		[NonSerialized]
		private Muscle m_calfRMuscle;

		[NonSerialized]
		private Muscle m_forearmLMuscle;

		[NonSerialized]
		private Muscle m_forearmRMuscle;

		[NonSerialized]
		private Muscle m_feetLMuscle;

		[NonSerialized]
		private Muscle m_feetRMuscle;

		[NonSerialized]
		private Muscle m_handLMuscle;

		[NonSerialized]
		private Muscle m_handRMuscle;

		public float headInForceMod = 1f;

		public float cuelloInForceMod = 1f;

		public float pechoInForceMod = 1.1f;

		public float cinturaInForceMod = 1.1f;

		public float hipsInForceMod = 1.1f;

		public float thingsInForceMod = 1f;

		public float armsInForceMod = 1f;

		public float nalgaInForceMod = 1.25f;

		public float senosInForceMod = 0.66f;

		public float vagInForceMod = 2f;

		public float anusInForceMod = 2f;

		public float bocaInForceMod = 2f;

		public float vagwallsInForceMod = 6.25f;

		public float anuswallsInForceMod = 12.5f;

		public float bocawallsInForceMod = 1.25f;

		public float vagFondoAnchoInForceMod = 3f;

		public float anusFondoAnchoInForceMod = 3f;

		public float bocaFondoAnchoInForceMod = 1f;

		public float vagEntradaInForceMod = 20f;

		public float anusEntradaInForceMod = 30f;

		public float bocaEntradaInForceMod = 1f;

		[SerializeField]
		private BufferDeFuerzas m_headBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_neckBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_spine2Buffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_spine1Buffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_HipsBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_shouldersLBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_shouldersRBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_thingsLBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_thingsRBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_armsLBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_armsRBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_calfLBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_calfRBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_forearmsLBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_forearmsRBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_feetLBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_feetRBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_handsLBuffer = new BufferDeFuerzas();

		[SerializeField]
		private BufferDeFuerzas m_handsRBuffer = new BufferDeFuerzas();

		private BocaHoleController m_BocaHoleController;

		private AnusHoleController m_AnusHoleController;

		private VagHoleController m_VagHoleController;

		private BufferDeFuerzas.FuerzaAplicadaHandler m_ToBehaviourForceSender;

		private PuppetCollidersToConvexAdderV3 m_selfToConvexColliders;

		private Dictionary<Muscle, MuscleCollisionBroadcaster> m_lazyLoadedBroadcasterDeMuscle = new Dictionary<Muscle, MuscleCollisionBroadcaster>();

		[NonSerialized]
		private float[] m_layerModsCache;

		[NonSerialized]
		private int m_layerModsCacheCount = -1;

		private void EnsureLayerModsCache()
		{
			if (m_layerModsCache != null && m_layerModsCacheCount == m_modsDeLayer.Count)
			{
				return;
			}
			if (m_layerModsCache == null)
			{
				m_layerModsCache = new float[32];
			}
			float def = m_modsDeLayer.TryGetValue(new DiccLayer { layer = 0 }, out var d0) ? d0 : m_defaultLayerMod;
			for (int i = 0; i < 32; i++)
			{
				m_layerModsCache[i] = m_modsDeLayer.TryGetValue(new DiccLayer { layer = i }, out var val) ? val : def;
			}
			m_layerModsCacheCount = m_modsDeLayer.Count;
		}

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.fixedUpdate2;

		public event OnFuerzasPorPenetracionHandler onFuerzasPorPenetracion;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			LoadDefaultsModsLayer();
		}

		private void LoadDefaultsModsLayer()
		{
			m_modsDeLayer.Add(0, m_defaultLayerMod);
			ConfiguracionGlobal.Layers layers = MapaSingleton<ConfiguracionGlobal>.instance.layers;
			m_modsDeLayer.Add(layers.penes, 1f);
			m_modsDeLayer.Add(layers.touchingHand, 2f);
			m_modsDeLayer.Add(layers.ragdoll, 1f);
		}

		protected sealed override void AwakeUnityEvent()
		{
			if (m_modsDeLayer == null)
			{
				LoadDefaultsModsLayer();
			}
			base.AwakeUnityEvent();
			m_ToBehaviourForceSender = OnFuerzaAplicadaHandler;
			m_FemaleSkins = GetComponent<FemaleSkins>();
			m_PuppetMasterUpdater = m_FemaleSkins.GetComponentInChildren<PuppetMasterUpdater>();
			if (m_PuppetMasterUpdater == null)
			{
				throw new ArgumentNullException("m_PuppetMasterUpdater", "m_PuppetMasterUpdater null reference.");
			}
			if (!m_PuppetMasterUpdater.isAwaken)
			{
				m_PuppetMasterUpdater.ManualAwake();
			}
			if (m_PuppetMasterUpdater.puppet == null)
			{
				throw new ArgumentNullException("m_PuppetMasterUpdater.puppet", "m_PuppetMasterUpdater.puppet null reference.");
			}
			PuppetMaster puppet = m_PuppetMasterUpdater.puppet;
			puppet.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Combine(puppet.OnPostInitiate, new PuppetMaster.UpdateDelegate(PuppetInitiated));
			if (!m_FemaleSkins.hitSkins.useSkins)
			{
				Debug.LogWarning("No se estan usando hit skins, no se van a transferir las collisiones.", base.gameObject);
			}
			else
			{
				m_FemaleSkins.stared += M_FemaleSkins_stared;
			}
		}

		private void M_FemaleSkins_stared(object obj)
		{
			m_BocaHoleController = this.GetComponentEnRoot<BocaHoleController>();
			m_AnusHoleController = this.GetComponentEnRoot<AnusHoleController>();
			m_VagHoleController = this.GetComponentEnRoot<VagHoleController>();
			if (m_BocaHoleController == null)
			{
				throw new ArgumentNullException("m_BocaHoleController", "m_BocaHoleController null reference.");
			}
			if (m_AnusHoleController == null)
			{
				throw new ArgumentNullException("m_AnusHoleController", "m_AnusHoleController null reference.");
			}
			if (m_VagHoleController == null)
			{
				throw new ArgumentNullException("m_VagHoleController", "m_VagHoleController null reference.");
			}
			m_vagWallsCollisionable = m_FemaleSkins.hitSkins.partes.vagParedes;
			if (m_vagWallsCollisionable == null)
			{
				Debug.LogError("No se pudo obtener collisionable de vag walls", this);
			}
			m_anusWallsCollisionable = m_FemaleSkins.hitSkins.partes.anusParedes;
			if (m_anusWallsCollisionable == null)
			{
				Debug.LogError("No se pudo obtener collisionable de anus walls", this);
			}
			m_bocaWallsCollisionable = m_FemaleSkins.hitSkins.partes.bocaParedes;
			if (m_bocaWallsCollisionable == null)
			{
				Debug.LogError("No se pudo obtener collisionable de boca walls", this);
			}
			m_vagFondoCollisionable = m_FemaleSkins.hitSkins.partes.vagFondo;
			if (m_vagFondoCollisionable == null)
			{
				Debug.LogError("No se pudo obtener collisionable de vag fondo", this);
			}
			m_anusFondoCollisionable = m_FemaleSkins.hitSkins.partes.anusFondo;
			if (m_anusFondoCollisionable == null)
			{
				Debug.LogError("No se pudo obtener collisionable de anus fondo", this);
			}
			m_bocaFondoCollisionable = m_FemaleSkins.hitSkins.partes.bocaFondo;
			if (m_bocaFondoCollisionable == null)
			{
				Debug.LogError("No se pudo obtener collisionable de boca fondo", this);
			}
			m_vagAnchoCollisionable = m_FemaleSkins.hitSkins.partes.vagAncho;
			if (m_vagAnchoCollisionable == null)
			{
				Debug.LogError("No se pudo obtener collisionable de vag Ancho", this);
			}
			m_anusAnchoCollisionable = m_FemaleSkins.hitSkins.partes.anusAncho;
			if (m_anusAnchoCollisionable == null)
			{
				Debug.LogError("No se pudo obtener collisionable de anus Ancho", this);
			}
			m_bocaAnchoCollisionable = m_FemaleSkins.hitSkins.partes.bocaAncho;
			if (m_bocaAnchoCollisionable == null)
			{
				Debug.LogError("No se pudo obtener collisionable de boca Ancho", this);
			}
			m_vagEntradaCollisionable = m_FemaleSkins.hitSkins.partes.vagEntrada;
			if (m_vagEntradaCollisionable == null)
			{
				Debug.LogError("No se pudo obtener collisionable de vag entrada", this);
			}
			m_anusEntradaCollisionable = m_FemaleSkins.hitSkins.partes.anusEntrada;
			if (m_anusEntradaCollisionable == null)
			{
				Debug.LogError("No se pudo obtener collisionable de anus entrada", this);
			}
			m_bocaEntradaCollisionable = m_FemaleSkins.hitSkins.partes.bocaEntrada;
			if (m_bocaEntradaCollisionable == null)
			{
				Debug.LogError("No se pudo obtener collisionable de boca entrada", this);
			}
			m_torzoCollisionable = m_FemaleSkins.hitSkins.partes.torzo;
			if (m_torzoCollisionable == null)
			{
				Debug.LogError("No se pudo obtener collisionable de torzo", this);
			}
			m_headCollisionable = m_FemaleSkins.hitSkins.partes.cabeza;
			if (m_headCollisionable == null)
			{
				Debug.LogError("No se pudo obtener collisionable de head", this);
			}
			m_piena_L = m_FemaleSkins.hitSkins.partes.piernas.l;
			m_piena_R = m_FemaleSkins.hitSkins.partes.piernas.r;
			if (m_piena_L == null || m_piena_R == null)
			{
				Debug.LogError("No se pudo obtener collisionable de pienas", this);
			}
			m_brazo_L = m_FemaleSkins.hitSkins.partes.brazos.l;
			m_brazo_R = m_FemaleSkins.hitSkins.partes.brazos.r;
			if (m_brazo_L == null || m_brazo_R == null)
			{
				Debug.LogError("No se pudo obtener collisionable de brazos", this);
			}
			m_canilla_L = m_FemaleSkins.hitSkins.partes.canillas.l;
			m_canilla_R = m_FemaleSkins.hitSkins.partes.canillas.r;
			if (m_canilla_L == null || m_canilla_R == null)
			{
				Debug.LogError("No se pudo obtener collisionable de canillas", this);
			}
			m_antebrazo_L = m_FemaleSkins.hitSkins.partes.anteBrazos.l;
			m_antebrazo_R = m_FemaleSkins.hitSkins.partes.anteBrazos.r;
			if (m_antebrazo_L == null || m_antebrazo_R == null)
			{
				Debug.LogError("No se pudo obtener collisionable de antebrazos", this);
			}
			m_pie_L = m_FemaleSkins.hitSkins.partes.pies.l;
			m_pie_R = m_FemaleSkins.hitSkins.partes.pies.r;
			if (m_pie_L == null || m_pie_R == null)
			{
				Debug.LogError("No se pudo obtener collisionable de pies", this);
			}
			m_mano_L = m_FemaleSkins.hitSkins.partes.manos.l;
			m_mano_R = m_FemaleSkins.hitSkins.partes.manos.r;
			if (m_mano_L == null || m_mano_R == null)
			{
				Debug.LogError("No se pudo obtener collisionable de manos", this);
			}
			nalga_R = m_FemaleSkins.hitSkins.partes.nalgas.r;
			nalga_L = m_FemaleSkins.hitSkins.partes.nalgas.l;
			Seno_000_R = m_FemaleSkins.hitSkins.partes.senos000.r;
			Seno_000_L = m_FemaleSkins.hitSkins.partes.senos000.l;
			Seno_001_R = m_FemaleSkins.hitSkins.partes.senos001.r;
			Seno_001_L = m_FemaleSkins.hitSkins.partes.senos001.l;
			Seno_002_R = m_FemaleSkins.hitSkins.partes.senos002.r;
			Seno_002_L = m_FemaleSkins.hitSkins.partes.senos002.l;
			if (nalga_R == null)
			{
				throw new ArgumentNullException("nalga_R", "nalga_R null reference.");
			}
			if (nalga_L == null)
			{
				throw new ArgumentNullException("nalga_L", "nalga_L null reference.");
			}
			if (Seno_002_R == null)
			{
				throw new ArgumentNullException("Seno_002_R", "Seno_002_R null reference.");
			}
			if (Seno_002_L == null)
			{
				throw new ArgumentNullException("Seno_002_L", "Seno_002_L null reference.");
			}
			if (Seno_001_R == null)
			{
				throw new ArgumentNullException("Seno_001_R", "Seno_001_R null reference.");
			}
			if (Seno_001_L == null)
			{
				throw new ArgumentNullException("Seno_001_L", "Seno_001_L null reference.");
			}
			if (Seno_000_R == null)
			{
				throw new ArgumentNullException("Seno_000_R", "Seno_000_R null reference.");
			}
			if (Seno_000_L == null)
			{
				throw new ArgumentNullException("Seno_000_L", "Seno_000_L null reference.");
			}
			m_selfToConvexColliders = this.GetComponentEnRoot<PuppetCollidersToConvexAdderV3>();
			if (m_selfToConvexColliders == null)
			{
				throw new ArgumentNullException("m_toConvexColliders", "m_toConvexColliders null reference.");
			}
			if (base.isActiveAndEnabled)
			{
				Subscribe();
			}
		}

		private void PuppetInitiated()
		{
			PuppetMaster puppet = m_PuppetMasterUpdater.puppet;
			puppet.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Remove(puppet.OnPostInitiate, new PuppetMaster.UpdateDelegate(PuppetInitiated));
			Muscle[] muscles = m_PuppetMasterUpdater.puppet.muscles;
			foreach (Muscle muscle in muscles)
			{
				switch (muscle.grupo)
				{
				case Muscle.GroupCompleto.Hips:
					m_HipMuscle = muscle;
					break;
				case Muscle.GroupCompleto.Spine:
					m_SpineMuscle = muscle;
					break;
				case Muscle.GroupCompleto.Head:
					m_headMuscle = muscle;
					break;
				case Muscle.GroupCompleto.Arm:
					if (muscle.name.EndsWith(".L"))
					{
						m_armLMuscle = muscle;
						break;
					}
					if (muscle.name.EndsWith(".R"))
					{
						m_armRMuscle = muscle;
						break;
					}
					throw new NotSupportedException();
				case Muscle.GroupCompleto.Hand:
					if (muscle.name.EndsWith(".L"))
					{
						m_handLMuscle = muscle;
						break;
					}
					if (muscle.name.EndsWith(".R"))
					{
						m_handRMuscle = muscle;
						break;
					}
					throw new NotSupportedException();
				case Muscle.GroupCompleto.Leg:
					if (muscle.name.EndsWith(".L"))
					{
						m_thingsLMuscle = muscle;
						break;
					}
					if (muscle.name.EndsWith(".R"))
					{
						m_thingsRMuscle = muscle;
						break;
					}
					throw new NotSupportedException();
				case Muscle.GroupCompleto.Foot:
					if (muscle.name.EndsWith(".L"))
					{
						m_feetLMuscle = muscle;
						break;
					}
					if (muscle.name.EndsWith(".R"))
					{
						m_feetRMuscle = muscle;
						break;
					}
					throw new NotSupportedException();
				case Muscle.GroupCompleto.Neck:
					m_neckMuscle = muscle;
					break;
				case Muscle.GroupCompleto.Chest:
					m_ChestMuscle = muscle;
					break;
				case Muscle.GroupCompleto.ForeArm:
					if (muscle.name.EndsWith(".L"))
					{
						m_forearmLMuscle = muscle;
						break;
					}
					if (muscle.name.EndsWith(".R"))
					{
						m_forearmRMuscle = muscle;
						break;
					}
					throw new NotSupportedException();
				case Muscle.GroupCompleto.Calf:
					if (muscle.name.EndsWith(".L"))
					{
						m_calfLMuscle = muscle;
						break;
					}
					if (muscle.name.EndsWith(".R"))
					{
						m_calfRMuscle = muscle;
						break;
					}
					throw new NotSupportedException();
				case Muscle.GroupCompleto.Shoulder:
					if (muscle.name.EndsWith(".L"))
					{
						m_shoulderLMuscle = muscle;
						break;
					}
					if (muscle.name.EndsWith(".R"))
					{
						m_shoulderRMuscle = muscle;
						break;
					}
					throw new NotSupportedException();
				default:
					throw new ArgumentOutOfRangeException(muscle.grupo.ToString());
				case Muscle.GroupCompleto.Tail:
				case Muscle.GroupCompleto.Prop:
					break;
				}
			}
			m_headBuffer.Init(m_headMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.1f
			}, m_headMuscle);
			m_neckBuffer.Init(m_neckMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.1f
			}, m_neckMuscle);
			m_spine2Buffer.Init(m_ChestMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.075f
			}, m_ChestMuscle);
			m_spine1Buffer.Init(m_SpineMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.075f
			}, m_SpineMuscle);
			m_HipsBuffer.Init(m_HipMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.125f
			}, m_HipMuscle);
			m_shouldersLBuffer.Init(m_shoulderLMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.05f
			}, m_shoulderLMuscle);
			m_shouldersRBuffer.Init(m_shoulderRMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.05f
			}, m_shoulderRMuscle);
			m_thingsLBuffer.Init(m_thingsLMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.125f
			}, m_thingsLMuscle);
			m_thingsRBuffer.Init(m_thingsRMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.125f
			}, m_thingsRMuscle);
			m_armsLBuffer.Init(m_armLMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.05f
			}, m_armLMuscle);
			m_armsRBuffer.Init(m_armRMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.05f
			}, m_armRMuscle);
			m_calfLBuffer.Init(m_calfLMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.05f
			}, m_calfLMuscle);
			m_calfRBuffer.Init(m_calfRMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.05f
			}, m_calfRMuscle);
			m_forearmsLBuffer.Init(m_forearmLMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.05f
			}, m_forearmLMuscle);
			m_forearmsRBuffer.Init(m_forearmRMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.05f
			}, m_forearmRMuscle);
			m_feetLBuffer.Init(m_feetLMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.05f
			}, m_feetLMuscle);
			m_feetRBuffer.Init(m_feetRMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.05f
			}, m_feetRMuscle);
			m_handsLBuffer.Init(m_handLMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.05f
			}, m_handLMuscle);
			m_handsRBuffer.Init(m_handRMuscle.rigidbody, new BufferDeFuerzasConfig
			{
				time = 0.05f
			}, m_handRMuscle);
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (m_FemaleSkins.isStared && m_FemaleSkins.hitSkins.useSkins)
			{
				Subscribe();
			}
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Unsubscribe();
		}

		private void Subscribe()
		{
			m_vagWallsCollisionable.collisionEnterBase += M_vagWallsCollisionable_collision;
			m_vagWallsCollisionable.collisionStayBase += M_vagWallsCollisionable_collision;
			m_anusWallsCollisionable.collisionEnterBase += M_anusWallsCollisionable_collision;
			m_anusWallsCollisionable.collisionStayBase += M_anusWallsCollisionable_collision;
			m_bocaWallsCollisionable.collisionEnterBase += M_bocaWallsCollisionable_collision;
			m_bocaWallsCollisionable.collisionStayBase += M_bocaWallsCollisionable_collision;
			m_vagFondoCollisionable.collisionEnterBase += M_vagFondoAnchoCollisionable_collision;
			m_vagFondoCollisionable.collisionStayBase += M_vagFondoAnchoCollisionable_collision;
			m_anusFondoCollisionable.collisionEnterBase += M_anusFondoAnchoCollisionable_collision;
			m_anusFondoCollisionable.collisionStayBase += M_anusFondoAnchoCollisionable_collision;
			m_bocaFondoCollisionable.collisionEnterBase += M_bocaFondoAnchoCollisionable_collision;
			m_bocaFondoCollisionable.collisionStayBase += M_bocaFondoAnchoCollisionable_collision;
			m_vagAnchoCollisionable.collisionEnterBase += M_vagFondoAnchoCollisionable_collision;
			m_vagAnchoCollisionable.collisionStayBase += M_vagFondoAnchoCollisionable_collision;
			m_anusAnchoCollisionable.collisionEnterBase += M_anusFondoAnchoCollisionable_collision;
			m_anusAnchoCollisionable.collisionStayBase += M_anusFondoAnchoCollisionable_collision;
			m_bocaAnchoCollisionable.collisionEnterBase += M_bocaFondoAnchoCollisionable_collision;
			m_bocaAnchoCollisionable.collisionStayBase += M_bocaFondoAnchoCollisionable_collision;
			m_vagEntradaCollisionable.collisionEnterBase += M_vagEntradaCollisionable_collision;
			m_vagEntradaCollisionable.collisionStayBase += M_vagEntradaCollisionable_collision;
			m_anusEntradaCollisionable.collisionEnterBase += M_anusEntradaCollisionable_collision;
			m_anusEntradaCollisionable.collisionStayBase += M_anusEntradaCollisionable_collision;
			m_bocaEntradaCollisionable.collisionEnterBase += M_bocaEntradaCollisionable_collision;
			m_bocaEntradaCollisionable.collisionStayBase += M_bocaEntradaCollisionable_collision;
			m_headCollisionable.collisionEnterBase += M_headCollisionable_collision;
			m_headCollisionable.collisionStayBase += M_headCollisionable_collision;
			m_torzoCollisionable.collisionEnterBase += M_torzoCollisionable_collision;
			m_torzoCollisionable.collisionStayBase += M_torzoCollisionable_collision;
			m_brazo_R.collisionEnterBase += M_brazo_R_collision;
			m_brazo_R.collisionStayBase += M_brazo_R_collision;
			m_antebrazo_R.collisionEnterBase += M_antebrazo_R_collision;
			m_antebrazo_R.collisionStayBase += M_antebrazo_R_collision;
			m_mano_R.collisionEnterBase += M_mano_R_collision;
			m_mano_R.collisionStayBase += M_mano_R_collision;
			m_brazo_L.collisionEnterBase += M_brazo_L_collision;
			m_brazo_L.collisionStayBase += M_brazo_L_collision;
			m_antebrazo_L.collisionEnterBase += M_antebrazo_L_collision;
			m_antebrazo_L.collisionStayBase += M_antebrazo_L_collision;
			m_mano_L.collisionEnterBase += M_mano_L_collision;
			m_mano_L.collisionStayBase += M_mano_L_collision;
			m_piena_R.collisionEnterBase += M_piena_R_collision;
			m_piena_R.collisionStayBase += M_piena_R_collision;
			m_canilla_R.collisionEnterBase += M_canilla_R_collision;
			m_canilla_R.collisionStayBase += M_canilla_R_collision;
			m_pie_R.collisionEnterBase += M_pie_R_collision;
			m_pie_R.collisionStayBase += M_pie_R_collision;
			m_piena_L.collisionEnterBase += M_piena_L_collision;
			m_piena_L.collisionStayBase += M_piena_L_collision;
			m_canilla_L.collisionEnterBase += M_canilla_L_collision;
			m_canilla_L.collisionStayBase += M_canilla_L_collision;
			m_pie_L.collisionEnterBase += M_pie_L_collision;
			m_pie_L.collisionStayBase += M_pie_L_collision;
			nalga_R.collisionEnterBase += Nalga_R_collision;
			nalga_R.collisionStayBase += Nalga_R_collision;
			nalga_L.collisionEnterBase += Nalga_L_collision;
			nalga_L.collisionStayBase += Nalga_L_collision;
			Seno_000_R.collisionEnterBase += Seno_R_collision;
			Seno_000_R.collisionStayBase += Seno_R_collision;
			Seno_001_R.collisionEnterBase += Seno_R_collision;
			Seno_001_R.collisionStayBase += Seno_R_collision;
			Seno_002_R.collisionEnterBase += Seno_R_collision;
			Seno_002_R.collisionStayBase += Seno_R_collision;
			Seno_000_L.collisionEnterBase += Seno_L_collision;
			Seno_000_L.collisionStayBase += Seno_L_collision;
			Seno_001_L.collisionEnterBase += Seno_L_collision;
			Seno_001_L.collisionStayBase += Seno_L_collision;
			Seno_002_L.collisionEnterBase += Seno_L_collision;
			Seno_002_L.collisionStayBase += Seno_L_collision;
		}

		private void Unsubscribe()
		{
			if (Seno_000_R != null)
			{
				Seno_000_R.collisionEnterBase -= Seno_R_collision;
				Seno_000_R.collisionStayBase -= Seno_R_collision;
			}
			if (Seno_001_R != null)
			{
				Seno_001_R.collisionEnterBase -= Seno_R_collision;
				Seno_001_R.collisionStayBase -= Seno_R_collision;
			}
			if (Seno_002_R != null)
			{
				Seno_002_R.collisionEnterBase -= Seno_R_collision;
				Seno_002_R.collisionStayBase -= Seno_R_collision;
			}
			if (Seno_000_L != null)
			{
				Seno_000_L.collisionEnterBase -= Seno_L_collision;
				Seno_000_L.collisionStayBase -= Seno_L_collision;
			}
			if (Seno_001_L != null)
			{
				Seno_001_L.collisionEnterBase -= Seno_L_collision;
				Seno_001_L.collisionStayBase -= Seno_L_collision;
			}
			if (Seno_002_L != null)
			{
				Seno_002_L.collisionEnterBase -= Seno_L_collision;
				Seno_002_L.collisionStayBase -= Seno_L_collision;
			}
			if (nalga_R != null)
			{
				nalga_R.collisionEnterBase -= Nalga_R_collision;
				nalga_R.collisionStayBase -= Nalga_R_collision;
			}
			if (nalga_L != null)
			{
				nalga_L.collisionEnterBase -= Nalga_L_collision;
				nalga_L.collisionStayBase -= Nalga_L_collision;
			}
			if (m_torzoCollisionable != null)
			{
				m_torzoCollisionable.collisionEnterBase -= M_torzoCollisionable_collision;
				m_torzoCollisionable.collisionStayBase -= M_torzoCollisionable_collision;
			}
			if (m_headCollisionable != null)
			{
				m_headCollisionable.collisionEnterBase -= M_headCollisionable_collision;
				m_headCollisionable.collisionStayBase -= M_headCollisionable_collision;
			}
			if (m_brazo_R != null)
			{
				m_brazo_R.collisionEnterBase -= M_brazo_R_collision;
				m_brazo_R.collisionStayBase -= M_brazo_R_collision;
			}
			if (m_antebrazo_R != null)
			{
				m_antebrazo_R.collisionEnterBase -= M_antebrazo_R_collision;
				m_antebrazo_R.collisionStayBase -= M_antebrazo_R_collision;
			}
			if (m_mano_R != null)
			{
				m_mano_R.collisionEnterBase -= M_mano_R_collision;
				m_mano_R.collisionStayBase -= M_mano_R_collision;
			}
			if (m_brazo_L != null)
			{
				m_brazo_L.collisionEnterBase -= M_brazo_L_collision;
				m_brazo_L.collisionStayBase -= M_brazo_L_collision;
			}
			if (m_antebrazo_L != null)
			{
				m_antebrazo_L.collisionEnterBase -= M_antebrazo_L_collision;
				m_antebrazo_L.collisionStayBase -= M_antebrazo_L_collision;
			}
			if (m_mano_L != null)
			{
				m_mano_L.collisionEnterBase -= M_mano_L_collision;
				m_mano_L.collisionStayBase -= M_mano_L_collision;
			}
			if (m_piena_R != null)
			{
				m_piena_R.collisionEnterBase -= M_piena_R_collision;
				m_piena_R.collisionStayBase -= M_piena_R_collision;
			}
			if (m_canilla_R != null)
			{
				m_canilla_R.collisionEnterBase -= M_canilla_R_collision;
				m_canilla_R.collisionStayBase -= M_canilla_R_collision;
			}
			if (m_pie_R != null)
			{
				m_pie_R.collisionEnterBase -= M_pie_R_collision;
				m_pie_R.collisionStayBase -= M_pie_R_collision;
			}
			if (m_piena_L != null)
			{
				m_piena_L.collisionEnterBase -= M_piena_L_collision;
				m_piena_L.collisionStayBase -= M_piena_L_collision;
			}
			if (m_canilla_L != null)
			{
				m_canilla_L.collisionEnterBase -= M_canilla_L_collision;
				m_canilla_L.collisionStayBase -= M_canilla_L_collision;
			}
			if (m_pie_L != null)
			{
				m_pie_L.collisionEnterBase -= M_pie_L_collision;
				m_pie_L.collisionStayBase -= M_pie_L_collision;
			}
			if (m_vagFondoCollisionable != null)
			{
				m_vagFondoCollisionable.collisionEnterBase -= M_vagFondoAnchoCollisionable_collision;
				m_vagFondoCollisionable.collisionStayBase -= M_vagFondoAnchoCollisionable_collision;
			}
			if (m_anusFondoCollisionable != null)
			{
				m_anusFondoCollisionable.collisionEnterBase -= M_anusFondoAnchoCollisionable_collision;
				m_anusFondoCollisionable.collisionStayBase -= M_anusFondoAnchoCollisionable_collision;
			}
			if (m_bocaFondoCollisionable != null)
			{
				m_bocaFondoCollisionable.collisionEnterBase -= M_bocaFondoAnchoCollisionable_collision;
				m_bocaFondoCollisionable.collisionStayBase -= M_bocaFondoAnchoCollisionable_collision;
			}
			if (m_vagAnchoCollisionable != null)
			{
				m_vagAnchoCollisionable.collisionEnterBase -= M_vagFondoAnchoCollisionable_collision;
				m_vagAnchoCollisionable.collisionStayBase -= M_vagFondoAnchoCollisionable_collision;
			}
			if (m_anusAnchoCollisionable != null)
			{
				m_anusAnchoCollisionable.collisionEnterBase -= M_anusFondoAnchoCollisionable_collision;
				m_anusAnchoCollisionable.collisionStayBase -= M_anusFondoAnchoCollisionable_collision;
			}
			if (m_bocaAnchoCollisionable != null)
			{
				m_bocaAnchoCollisionable.collisionEnterBase -= M_bocaFondoAnchoCollisionable_collision;
				m_bocaAnchoCollisionable.collisionStayBase -= M_bocaFondoAnchoCollisionable_collision;
			}
			if (m_vagEntradaCollisionable != null)
			{
				m_vagEntradaCollisionable.collisionEnterBase -= M_vagEntradaCollisionable_collision;
				m_vagEntradaCollisionable.collisionStayBase -= M_vagEntradaCollisionable_collision;
			}
			if (m_anusEntradaCollisionable != null)
			{
				m_anusEntradaCollisionable.collisionEnterBase -= M_anusEntradaCollisionable_collision;
				m_anusEntradaCollisionable.collisionStayBase -= M_anusEntradaCollisionable_collision;
			}
			if (m_bocaEntradaCollisionable != null)
			{
				m_bocaEntradaCollisionable.collisionEnterBase -= M_bocaEntradaCollisionable_collision;
				m_bocaEntradaCollisionable.collisionStayBase -= M_bocaEntradaCollisionable_collision;
			}
			if (m_vagWallsCollisionable != null)
			{
				m_vagWallsCollisionable.collisionEnterBase -= M_vagWallsCollisionable_collision;
				m_vagWallsCollisionable.collisionStayBase -= M_vagWallsCollisionable_collision;
			}
			if (m_anusWallsCollisionable != null)
			{
				m_anusWallsCollisionable.collisionEnterBase -= M_anusWallsCollisionable_collision;
				m_anusWallsCollisionable.collisionStayBase -= M_anusWallsCollisionable_collision;
			}
			if (m_bocaWallsCollisionable != null)
			{
				m_bocaWallsCollisionable.collisionEnterBase -= M_bocaWallsCollisionable_collision;
				m_bocaWallsCollisionable.collisionStayBase -= M_bocaWallsCollisionable_collision;
			}
		}

		private void M_vagWallsCollisionable_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_VagWalls(obj);
		}

		private void M_anusWallsCollisionable_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_AnusWalls(obj);
		}

		private void M_bocaWallsCollisionable_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_BocaWalls(obj);
		}

		private void M_vagFondoAnchoCollisionable_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_VagFondoAncho(obj);
		}

		private void M_anusFondoAnchoCollisionable_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_AnusFondoAncho(obj);
		}

		private void M_bocaFondoAnchoCollisionable_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_BocaFondoAncho(obj);
		}

		private void M_vagEntradaCollisionable_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_VagEntrada(obj);
		}

		private void M_anusEntradaCollisionable_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_AnusEntrada(obj);
		}

		private void M_bocaEntradaCollisionable_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_BocaEntrada(obj);
		}

		private void M_torzoCollisionable_collision(ColisionBasicaV2 obj)
		{
			if (obj is IColisionContraBodyPartes)
			{
				ResolveCollision_ConPartes(obj);
			}
			else
			{
				ResolveCollision_Pecho(obj);
			}
		}

		private void M_headCollisionable_collision(ColisionBasicaV2 obj)
		{
			if (obj is IColisionContraBodyPartes)
			{
				ResolveCollision_ConPartes(obj);
			}
			else
			{
				ResolveCollision_Head(obj);
			}
		}

		private void M_pie_L_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_Pie_L(obj);
		}

		private void M_canilla_L_collision(ColisionBasicaV2 obj)
		{
			if (obj is IColisionContraBodyPartes)
			{
				ResolveCollision_ConPartes(obj);
			}
			else
			{
				ResolveCollision_Canilla_L(obj);
			}
		}

		private void M_piena_L_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_Muslo_L(obj);
		}

		private void M_pie_R_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_Pie_R(obj);
		}

		private void M_canilla_R_collision(ColisionBasicaV2 obj)
		{
			if (obj is IColisionContraBodyPartes)
			{
				ResolveCollision_ConPartes(obj);
			}
			else
			{
				ResolveCollision_Canilla_R(obj);
			}
		}

		private void M_piena_R_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_Muslo_R(obj);
		}

		private void M_mano_L_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_Hand_L(obj);
		}

		private void M_antebrazo_L_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_Forearms_L(obj);
		}

		private void M_brazo_L_collision(ColisionBasicaV2 obj)
		{
			if (obj is IColisionContraBodyPartes)
			{
				ResolveCollision_ConPartes(obj);
			}
			else
			{
				ResolveCollision_Arms_L(obj);
			}
		}

		private void M_mano_R_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_Hand_R(obj);
		}

		private void M_antebrazo_R_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_Forearms_R(obj);
		}

		private void M_brazo_R_collision(ColisionBasicaV2 obj)
		{
			if (obj is IColisionContraBodyPartes)
			{
				ResolveCollision_ConPartes(obj);
			}
			else
			{
				ResolveCollision_Arms_R(obj);
			}
		}

		private void Seno_R_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_Seno_R(obj);
		}

		private void Seno_L_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_Seno_L(obj);
		}

		private void Nalga_R_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_Nalga_R(obj);
		}

		private void Nalga_L_collision(ColisionBasicaV2 obj)
		{
			ResolveCollision_Nalga_L(obj);
		}

		private void ResolveCollision_ConPartes(ColisionBasicaV2 obj)
		{
			IColisionContraBodyPartes colisionContraBodyPartes = (IColisionContraBodyPartes)obj;
			if (colisionContraBodyPartes.partesImpactadas.Count == 0)
			{
				Debug.LogError("Collison en " + obj.nosotrosVelocitySaver.name + ", no tiene ninguna parte registrada", this);
				return;
			}
			float inForceMod = 1f / (float)colisionContraBodyPartes.partesImpactadas.Count;
			for (int i = 0; i < colisionContraBodyPartes.partesImpactadas.Count; i++)
			{
				BodyPartEnum bodyPartEnum = colisionContraBodyPartes.partesImpactadas[i];
				switch (bodyPartEnum)
				{
				case BodyPartEnum.cabeza:
				case BodyPartEnum.mandibula:
				case BodyPartEnum.boca:
				case BodyPartEnum.nariz:
				case BodyPartEnum.mejilla_L:
				case BodyPartEnum.mejilla_R:
				case BodyPartEnum.ojo_L:
				case BodyPartEnum.ojo_R:
				case BodyPartEnum.ojoInterno_L:
				case BodyPartEnum.ojoInterno_R:
				case BodyPartEnum.ceja_L:
				case BodyPartEnum.ceja_R:
				case BodyPartEnum.ciene_L:
				case BodyPartEnum.ciene_R:
				case BodyPartEnum.frente:
				case BodyPartEnum.lengua:
					ResolveCollision_Head(obj, inForceMod);
					break;
				case BodyPartEnum.cuello:
					ResolveCollision_Neck(obj, inForceMod);
					break;
				case BodyPartEnum.seno_L:
				case BodyPartEnum.pezon_L:
					ResolveCollision_Seno_L(obj, inForceMod);
					break;
				case BodyPartEnum.seno_R:
				case BodyPartEnum.pezon_R:
					ResolveCollision_Seno_R(obj, inForceMod);
					break;
				case BodyPartEnum.hombro_L:
				case BodyPartEnum.axila_L:
					ResolveCollision_Shoulder_L(obj, inForceMod);
					break;
				case BodyPartEnum.hombro_R:
				case BodyPartEnum.axila_R:
					ResolveCollision_Shoulder_R(obj, inForceMod);
					break;
				case BodyPartEnum.pecho:
				case BodyPartEnum.espalda:
					ResolveCollision_Pecho(obj, inForceMod);
					break;
				case BodyPartEnum.coxis:
				case BodyPartEnum.vientre:
				case BodyPartEnum.vagina:
				case BodyPartEnum.perineo:
				case BodyPartEnum.clitoris:
				case BodyPartEnum.labiosVaginales:
					ResolveCollision_Cadera(obj, inForceMod);
					break;
				case BodyPartEnum.cadera_R:
				case BodyPartEnum.nalga_R:
					ResolveCollision_Nalga_R(obj, inForceMod);
					break;
				case BodyPartEnum.cadera_L:
				case BodyPartEnum.nalga_L:
					ResolveCollision_Nalga_L(obj, inForceMod);
					break;
				case BodyPartEnum.pierna_R:
					ResolveCollision_Muslo_R(obj, inForceMod);
					break;
				case BodyPartEnum.pierna_L:
					ResolveCollision_Muslo_L(obj, inForceMod);
					break;
				case BodyPartEnum.abdomen:
				case BodyPartEnum.cintura:
				case BodyPartEnum.hombligo:
					ResolveCollision_Cintura(obj, inForceMod);
					break;
				case BodyPartEnum.brazo_L:
					ResolveCollision_Arms_L(obj, inForceMod);
					break;
				case BodyPartEnum.brazo_R:
					ResolveCollision_Arms_R(obj, inForceMod);
					break;
				case BodyPartEnum.bocaInterno:
					ResolveCollision_Boca(obj, inForceMod);
					break;
				case BodyPartEnum.vagHole:
					ResolveCollision_Vag(obj, inForceMod);
					break;
				case BodyPartEnum.anoHole:
					ResolveCollision_Anus(obj, inForceMod);
					break;
				case BodyPartEnum.anteBrazo_L:
					ResolveCollision_Forearms_L(obj, inForceMod);
					break;
				case BodyPartEnum.anteBrazo_R:
					ResolveCollision_Forearms_R(obj, inForceMod);
					break;
				case BodyPartEnum.mano_L:
					ResolveCollision_Hand_L(obj, inForceMod);
					break;
				case BodyPartEnum.mano_R:
					ResolveCollision_Hand_R(obj, inForceMod);
					break;
				case BodyPartEnum.rodilla_L:
					ResolveCollision_Rodilla_L(obj, inForceMod);
					break;
				case BodyPartEnum.rodilla_R:
					ResolveCollision_Rodilla_R(obj, inForceMod);
					break;
				case BodyPartEnum.canilla_L:
					ResolveCollision_Canilla_L(obj, inForceMod);
					break;
				case BodyPartEnum.canilla_R:
					ResolveCollision_Canilla_R(obj, inForceMod);
					break;
				case BodyPartEnum.pie_L:
					ResolveCollision_Pie_L(obj, inForceMod);
					break;
				case BodyPartEnum.pie_R:
					ResolveCollision_Pie_R(obj, inForceMod);
					break;
				case BodyPartEnum.fondoVag:
				case BodyPartEnum.anchoVag:
					ResolveCollision_VagFondoAncho(obj, inForceMod);
					break;
				case BodyPartEnum.fondoAnus:
				case BodyPartEnum.anchoAnus:
					ResolveCollision_AnusFondoAncho(obj, inForceMod);
					break;
				case BodyPartEnum.fondoBoca:
				case BodyPartEnum.anchoBoca:
					ResolveCollision_BocaFondoAncho(obj, inForceMod);
					break;
				case BodyPartEnum.entradaVag:
					ResolveCollision_VagEntrada(obj, inForceMod);
					break;
				case BodyPartEnum.entradaAnus:
					ResolveCollision_AnusEntrada(obj, inForceMod);
					break;
				case BodyPartEnum.entradaBoca:
					ResolveCollision_BocaEntrada(obj, inForceMod);
					break;
				default:
					throw new ArgumentOutOfRangeException(bodyPartEnum.ToString());
				}
			}
		}

		private bool EsAgainsConvexCollider(ColisionBasicaV2 obj)
		{
			Collider colliderChocandonos = obj.colliderChocandonos;
			return m_selfToConvexColliders.toConvexCollidersSet.Contains(colliderChocandonos);
		}

		private void ResolveCollision_VagWalls(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, vagwallsInForceMod * inForceMod, obj, m_HipsBuffer, debugDraw, debugLog, 0f, 1f);
			}
		}

		private void ResolveCollision_AnusWalls(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, anuswallsInForceMod * inForceMod, obj, m_HipsBuffer, debugDraw, debugLog, 0f, 1f);
			}
		}

		private void ResolveCollision_BocaWalls(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, bocawallsInForceMod * inForceMod * 0.6667f, obj, m_headBuffer, debugDraw, debugLog, 0f, 1f);
				ResolveCollision(m_modsDeLayer, bocawallsInForceMod * inForceMod * 0.3334f, obj, m_neckBuffer, debugDraw, debugLog, 0f, 1f);
			}
		}

		private void ResolveCollision_VagFondoAncho(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollisionPorPenetracion(m_modsDeLayer, vagFondoAnchoInForceMod * inForceMod, obj, m_HipsBuffer, debugDraw, debugLog, 0f, 1f);
			}
		}

		private void ResolveCollision_AnusFondoAncho(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollisionPorPenetracion(m_modsDeLayer, anusFondoAnchoInForceMod * inForceMod, obj, m_HipsBuffer, debugDraw, debugLog, 0f, 1f);
			}
		}

		private void ResolveCollision_BocaFondoAncho(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollisionPorPenetracion(m_modsDeLayer, bocaFondoAnchoInForceMod * inForceMod * 0.6667f, obj, m_headBuffer, debugDraw, debugLog, 0f, 1f);
				ResolveCollisionPorPenetracion(m_modsDeLayer, bocaFondoAnchoInForceMod * inForceMod * 0.3334f, obj, m_neckBuffer, debugDraw, debugLog, 0f, 1f);
			}
		}

		private void ResolveCollision_VagEntrada(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollisionPorPenetracion(m_modsDeLayer, vagEntradaInForceMod * inForceMod, obj, m_HipsBuffer, debugDraw, debugLog, 0f, 1f);
			}
		}

		private void ResolveCollision_AnusEntrada(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollisionPorPenetracion(m_modsDeLayer, anusEntradaInForceMod * inForceMod, obj, m_HipsBuffer, debugDraw, debugLog, 0f, 1f);
			}
		}

		private void ResolveCollision_BocaEntrada(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollisionPorPenetracion(m_modsDeLayer, bocaEntradaInForceMod * inForceMod * 0.6667f, obj, m_headBuffer, debugDraw, debugLog, 0f, 1f);
				ResolveCollisionPorPenetracion(m_modsDeLayer, bocaEntradaInForceMod * inForceMod * 0.3334f, obj, m_neckBuffer, debugDraw, debugLog, 0f, 1f);
			}
		}

		private void ResolveCollision_Head(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, headInForceMod * inForceMod, obj, m_headBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Neck(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, cuelloInForceMod * inForceMod, obj, m_neckBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Pecho(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, pechoInForceMod * inForceMod, obj, m_spine2Buffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Cintura(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, cinturaInForceMod * inForceMod, obj, m_spine1Buffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Cadera(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, hipsInForceMod * inForceMod, obj, m_HipsBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Seno_R(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				Collider colliderChocandonos = obj.colliderChocandonos;
				if (!Seno_000_L.ContieneCollider(colliderChocandonos) && !Seno_001_L.ContieneCollider(colliderChocandonos) && !Seno_002_L.ContieneCollider(colliderChocandonos) && !(m_FemaleSkins.hitSkins.partes.senos000VsConvex.l.ownCollider == colliderChocandonos) && !(m_FemaleSkins.hitSkins.partes.senos001VsConvex.l.ownCollider == colliderChocandonos))
				{
					ResolveCollision(m_modsDeLayer, senosInForceMod * inForceMod, obj, m_spine2Buffer, debugDraw, debugLog);
				}
			}
		}

		private void ResolveCollision_Seno_L(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				Collider colliderChocandonos = obj.colliderChocandonos;
				if (!Seno_000_R.ContieneCollider(colliderChocandonos) && !Seno_001_R.ContieneCollider(colliderChocandonos) && !Seno_002_R.ContieneCollider(colliderChocandonos) && !(m_FemaleSkins.hitSkins.partes.senos000VsConvex.r.ownCollider == colliderChocandonos) && !(m_FemaleSkins.hitSkins.partes.senos001VsConvex.r.ownCollider == colliderChocandonos))
				{
					ResolveCollision(m_modsDeLayer, senosInForceMod * inForceMod, obj, m_spine2Buffer, debugDraw, debugLog);
				}
			}
		}

		private void ResolveCollision_Nalga_R(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, nalgaInForceMod * 0.5f * inForceMod, obj, m_thingsRBuffer, debugDraw, debugLog);
				ResolveCollision(m_modsDeLayer, nalgaInForceMod * 0.5f * inForceMod, obj, m_HipsBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Nalga_L(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, nalgaInForceMod * 0.5f * inForceMod, obj, m_thingsLBuffer, debugDraw, debugLog);
				ResolveCollision(m_modsDeLayer, nalgaInForceMod * 0.5f * inForceMod, obj, m_HipsBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Shoulder_R(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, armsInForceMod * inForceMod, obj, m_shouldersRBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Shoulder_L(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, armsInForceMod * inForceMod, obj, m_shouldersLBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Arms_R(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, armsInForceMod * inForceMod, obj, m_armsRBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Arms_L(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, armsInForceMod * inForceMod, obj, m_armsLBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Forearms_R(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, armsInForceMod * inForceMod, obj, m_forearmsRBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Forearms_L(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, armsInForceMod * inForceMod, obj, m_forearmsLBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Hand_R(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, armsInForceMod * inForceMod, obj, m_handsRBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Hand_L(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, armsInForceMod * inForceMod, obj, m_handsLBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Muslo_R(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, thingsInForceMod * inForceMod, obj, m_thingsRBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Muslo_L(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, thingsInForceMod * inForceMod, obj, m_thingsLBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Rodilla_R(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, thingsInForceMod * inForceMod * 0.5f, obj, m_thingsRBuffer, debugDraw, debugLog);
				ResolveCollision(m_modsDeLayer, thingsInForceMod * inForceMod * 0.5f, obj, m_calfRBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Rodilla_L(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, thingsInForceMod * inForceMod * 0.5f, obj, m_thingsLBuffer, debugDraw, debugLog);
				ResolveCollision(m_modsDeLayer, thingsInForceMod * inForceMod * 0.5f, obj, m_calfLBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Canilla_R(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, thingsInForceMod * inForceMod, obj, m_calfRBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Canilla_L(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, thingsInForceMod * inForceMod, obj, m_calfLBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Pie_R(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, thingsInForceMod * inForceMod, obj, m_feetRBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Pie_L(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, thingsInForceMod * inForceMod, obj, m_feetLBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Boca(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, bocaInForceMod * inForceMod * 0.666f, obj, m_headBuffer, debugDraw, debugLog);
				ResolveCollision(m_modsDeLayer, bocaInForceMod * inForceMod * 0.333f, obj, m_neckBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Vag(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, vagInForceMod * inForceMod, obj, m_HipsBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollision_Anus(ColisionBasicaV2 obj, float inForceMod = 1f)
		{
			if (!EsAgainsConvexCollider(obj))
			{
				ResolveCollision(m_modsDeLayer, anusInForceMod * inForceMod, obj, m_HipsBuffer, debugDraw, debugLog);
			}
		}

		private void ResolveCollisionPorPenetracion(IDictionary<DiccLayer, float> modDeForcePorColliderLayer, float inForceMod, ColisionBasicaV2 collision, BufferDeFuerzas buffer, bool debugDraw, bool debugLog, float emulatedMod = 0.2f, float physcisMod = 0.8f)
		{
			EnsureLayerModsCache();
			if (ResolveCollision(out var point, out var realForce, out var usedForce, m_layerModsCache, inForceMod, collision, buffer, debugDraw, debugLog, emulatedMod, physcisMod))
			{
				this.onFuerzasPorPenetracion?.Invoke(point, realForce, usedForce, collision, this);
			}
		}

		private void ResolveCollision(IDictionary<DiccLayer, float> modDeForcePorColliderLayer, float inForceMod, ColisionBasicaV2 collision, BufferDeFuerzas buffer, bool debugDraw, bool debugLog, float emulatedMod = 0.2f, float physcisMod = 0.8f)
		{
			EnsureLayerModsCache();
			ResolveCollision(out var _, out var _, out var _, m_layerModsCache, inForceMod, collision, buffer, debugDraw, debugLog, emulatedMod, physcisMod);
		}

		private static bool ResolveCollision(out Vector3 point, out Vector3 realForce, out Vector3 usedForce, float[] layerModsCache, float inForceMod, ColisionBasicaV2 collision, BufferDeFuerzas buffer, bool debugDraw, bool debugLog, float emulatedMod = 0.2f, float physcisMod = 0.8f)
		{
			point = Vector3.zero;
			realForce = Vector3.zero;
			usedForce = Vector3.zero;
			int layer = collision.colliderChocandonos.gameObject.layer;
			float value = ((uint)layer < 32u) ? layerModsCache[layer] : layerModsCache[0];
			inForceMod *= value;
			float num = 0f;
			if (collision.chocandonosTieneRigidbody)
			{
				num = collision.rigidbodyChocandonos.mass;
			}
			float currentMassMod = collision.otherVelocitySaver.massModifier.currentMassMod;
			Vector3 vector = ((!collision.usaPhyscisVelocidadRelativa) ? collision.velocidadEmuladaRelativa : (collision.velocidadEmuladaRelativa * emulatedMod + collision.physcisVelocidadRelativa * physcisMod));
			usedForce = vector * ((num <= 0f) ? currentMassMod : (num * currentMassMod)) * inForceMod;
			realForce = vector * num;
			if (!(realForce.sqrMagnitude > 0f) && !(usedForce.sqrMagnitude > 0f))
			{
				return false;
			}
			point = collision.point.ObtenerVectorGlobal();
			buffer.AddForce(point, usedForce);
			if (debugLog)
			{
				Debug.Log("buffer: " + buffer.target.name + " By: " + collision.otherVelocitySaver.name + " On: " + collision.nosotrosVelocitySaver.name + " forceMag: " + usedForce.magnitude + " velMag: " + vector.magnitude + " mass: " + num + " depenVel: " + (collision.rigidbodyChocandonos?.maxDepenetrationVelocity).GetValueOrDefault() + " ownDepenVel: " + (collision.nosotrosVelocitySaver.rigid?.maxDepenetrationVelocity).GetValueOrDefault());
			}
			if (debugDraw)
			{
				_ = collision.usaPhyscisVelocidadRelativa;
			}
			return true;
		}

		public override void OnUpdateEvent1()
		{
			m_HipsBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_spine2Buffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_spine1Buffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_thingsLBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_thingsRBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_neckBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_headBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_shouldersLBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_shouldersRBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_armsLBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_armsRBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_calfLBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_calfRBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_forearmsLBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_forearmsRBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_feetLBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_feetRBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_handsLBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
			m_handsRBuffer.DoFixedUpdate(m_ToBehaviourForceSender);
		}

		public void OnFuerzaAplicadaHandler(Vector3 force, Vector3 position, BufferDeFuerzas sender)
		{
			if (m_PuppetMasterUpdater?.puppet == null || !(sender.targetObj is Muscle muscle))
			{
				return;
			}
			if (!m_lazyLoadedBroadcasterDeMuscle.TryGetValue(muscle, out var value))
			{
				if (muscle.rigidbody?.TryGetComponent<MuscleCollisionBroadcaster>(out value) != true)
				{
					return;
				}
				m_lazyLoadedBroadcasterDeMuscle.Add(muscle, value);
			}
			for (int i = 0; i < m_PuppetMasterUpdater.puppet.behaviours.Length; i++)
			{
				BehaviourBase obj = m_PuppetMasterUpdater.puppet.behaviours[i];
				MuscleHit hit = new MuscleHit(value.muscleIndex, (force * Time.fixedDeltaTime).magnitude, Vector3.zero, position);
				obj.OnMuscleHit(hit);
			}
		}
	}
}
